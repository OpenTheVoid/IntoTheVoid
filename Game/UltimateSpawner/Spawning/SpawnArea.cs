// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnArea
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnArea : EndPointSpawner
{
  [SerializeField]
  [HideInInspector]
  private List<SpawnArea.SpawnAreaLocation> spawnLocations = new List<SpawnArea.SpawnAreaLocation>();
  private List<Collider> colliding3D = new List<Collider>();
  private List<Collider2D> colliding2D = new List<Collider2D>();
  private Stack<Component> createdComponents = new Stack<Component>();
  [Tooltip("Is the spawn point intended to be placed on a ground plane. When true, this will cause the spawn point colliders to be moved above the surface to prevent collisions with the ground from interfering with the occupied check")]
  [SerializeField]
  private bool isAboveGround = true;
  [Tooltip("Is the spawn point liable to move in the scene. If false, the spawn location will be re-synced automatically. Note: You can move a static spawn point but you should call 'Rebuild()' to update the spawn point afterwards")]
  [SerializeField]
  private bool isStatic = true;
  [SerializeField]
  private Vector2 size = new Vector2(6f, 4f);
  [Tooltip("The radius of the spawn point. Used for occupied checks")]
  [SerializeField]
  private float spawnRadius = 0.5f;
  [DisplayCondition("is2DSpawner", false, ConditionType.Equal, DisplayType.Hidden, null)]
  [SerializeField]
  private float ceilingHeight = 1f;
  [Tooltip("The method used to determine whether the spawn point is occupied or not")]
  [SerializeField]
  private OccupiedCheck occupiedCheck = OccupiedCheck.PhysicsOverlap;
  [Tooltip("The layer to check collisions on for occupied checks")]
  [DisplayCondition("occupiedCheck", OccupiedCheck.None, ConditionType.NotEqual, DisplayType.Hidden, null)]
  public LayerMask collisionLayer = (LayerMask) 1;
  [Tooltip("Should the spawner apply rotation to the spawned item or should only the position element of the transform be modified")]
  public SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation;
  public int maxAvailableLocations = 16 /*0x10*/;

  public override bool Is2DSpawner
  {
    get => base.Is2DSpawner;
    set
    {
      base.Is2DSpawner = value;
      this.RebuildColliders();
      this.RebuildSpawnLocations();
    }
  }

  public bool IsAboveGround
  {
    get => this.isAboveGround;
    set
    {
      this.isAboveGround = value;
      this.RebuildColliders();
    }
  }

  public bool IsStatic
  {
    get => this.isStatic;
    set
    {
      this.isStatic = value;
      this.Rebuild();
    }
  }

  public Vector2 Size
  {
    get => this.size;
    set
    {
      this.size = value;
      this.RebuildColliders();
      this.RebuildSpawnLocations();
    }
  }

  public float SpawnRadius
  {
    get => this.spawnRadius;
    set
    {
      this.spawnRadius = value;
      this.RebuildSpawnLocations();
    }
  }

  public float CeilingHeight
  {
    get => this.ceilingHeight;
    set
    {
      this.ceilingHeight = value;
      this.RebuildColliders();
    }
  }

  public OccupiedCheck OccupiedCheck
  {
    get => this.occupiedCheck;
    set
    {
      this.occupiedCheck = value;
      this.RebuildColliders();
    }
  }

  public override bool IsAvailable => !this.IsOccupied();

  public override int SpawnableItemCapacity
  {
    get
    {
      int spawnableItemCapacity = this.spawnLocations.Count;
      if (this.maxAvailableLocations != -1 && this.maxAvailableLocations < spawnableItemCapacity)
        spawnableItemCapacity = this.maxAvailableLocations;
      return spawnableItemCapacity;
    }
  }

  [Spawner.SpawnerInfo("Available Capacity")]
  public override int AvailableSpawnableItemCapacity
  {
    get
    {
      int spawnableItemCapacity = 0;
      foreach (SpawnArea.SpawnAreaLocation spawnLocation in this.spawnLocations)
      {
        if (!spawnLocation.isOccupied)
          ++spawnableItemCapacity;
      }
      if (this.maxAvailableLocations != -1 && this.maxAvailableLocations < spawnableItemCapacity)
        spawnableItemCapacity = this.maxAvailableLocations;
      return spawnableItemCapacity;
    }
  }

  public Rect LocalPlane
  {
    get
    {
      float spawnDiameter = this.SpawnDiameter;
      return new Rect(this.size.x / 2f + spawnDiameter, (float) ((double) this.size.y / 2.0 + (double) spawnDiameter / 2.0), this.size.x - spawnDiameter, this.size.y - spawnDiameter);
    }
  }

  public float SpawnDiameter => this.spawnRadius * 2f;

  public override void Awake()
  {
    base.Awake();
    if (this.occupiedCheck != OccupiedCheck.PhysicsTrigger)
      return;
    this.RebuildColliders();
  }

  public void Start() => this.UpdateAvailableSpawnLocations();

  public void Update()
  {
    if (this.isStatic)
      return;
    this.Rebuild();
  }

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    SpawnLocation location;
    if (!this.FindNextSpawnLocation(out location))
    {
      Debug.LogWarning((object) "Failed to spawn - No available spawn location");
      return (Transform) null;
    }
    Transform spawnableItem = this.CreateSpawnableItem(totalPointsLeft, itemRef, location, this.applyRotation);
    if (!((UnityEngine.Object) spawnableItem == (UnityEngine.Object) null))
      return spawnableItem;
    Debug.LogWarning((object) "Failed to create spawnable item");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    SpawnLocation location;
    return this.FindNextSpawnLocation(out location) && location.Spawn(toSpawn, this.applyRotation);
  }

  public override SpawnLocation GetLocation()
  {
    SpawnLocation location;
    return !this.FindNextSpawnLocation(out location) ? SpawnLocation.invalid : location;
  }

  public override IEnumerator<Spawner> GetEnumerator()
  {
    yield break;
  }

  public void UpdateAvailableSpawnLocations()
  {
    this.SetAllSpawnLocationsOccupied(false);
    OccupiedCheck occupiedCheck = this.occupiedCheck;
    if (!Application.isPlaying)
      occupiedCheck = OccupiedCheck.PhysicsOverlap;
    if (occupiedCheck == OccupiedCheck.None)
      return;
    if (this.is2DSpawner)
    {
      int num = 0;
      IList<Collider2D> collider2DList = (IList<Collider2D>) null;
      switch (occupiedCheck)
      {
        case OccupiedCheck.PhysicsOverlap:
          num = Physics2D.OverlapBoxNonAlloc((Vector2) this.transform.position, this.size, this.transform.rotation.z, EndPointSpawner.sharedCollider2DBuffer, (int) this.collisionLayer);
          if (num == 256 /*0x0100*/)
            Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
          collider2DList = (IList<Collider2D>) EndPointSpawner.sharedCollider2DBuffer;
          break;
        case OccupiedCheck.PhysicsTrigger:
          num = this.colliding3D.Count;
          collider2DList = (IList<Collider2D>) this.colliding2D;
          break;
      }
      if (num >= this.SpawnableItemCapacity)
      {
        this.SetAllSpawnLocationsOccupied(true);
      }
      else
      {
        foreach (SpawnArea.SpawnAreaLocation spawnLocation in this.spawnLocations)
        {
          bool flag = false;
          for (int index = 0; index < num; ++index)
          {
            Collider2D collider2D = collider2DList[index];
            if (!collider2D.isTrigger)
            {
              Vector3 vector3 = (collider2D.transform.position - spawnLocation.location.SpawnPosition).normalized * this.spawnRadius;
              if (collider2D.bounds.Contains(spawnLocation.location.SpawnPosition + vector3))
              {
                flag = true;
                break;
              }
            }
          }
          if (flag)
            spawnLocation.isOccupied = true;
        }
      }
    }
    else
    {
      int num = 0;
      IList<Collider> colliderList = (IList<Collider>) null;
      switch (occupiedCheck)
      {
        case OccupiedCheck.PhysicsOverlap:
          num = Physics.OverlapBoxNonAlloc(this.transform.position + new Vector3(0.0f, this.ceilingHeight / 2f, 0.0f), new Vector3(this.size.x, this.ceilingHeight, this.size.y), EndPointSpawner.sharedColliderBuffer, this.transform.rotation, (int) this.collisionLayer);
          if (num == 256 /*0x0100*/)
            Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
          colliderList = (IList<Collider>) EndPointSpawner.sharedColliderBuffer;
          break;
        case OccupiedCheck.PhysicsTrigger:
          num = this.colliding3D.Count;
          colliderList = (IList<Collider>) this.colliding3D;
          break;
      }
      if (num >= this.SpawnableItemCapacity)
      {
        this.SetAllSpawnLocationsOccupied(true);
      }
      else
      {
        foreach (SpawnArea.SpawnAreaLocation spawnLocation in this.spawnLocations)
        {
          bool flag = false;
          for (int index = 0; index < num; ++index)
          {
            Collider collider = colliderList[index];
            if (!collider.isTrigger)
            {
              Vector3 vector3 = (collider.transform.position - spawnLocation.location.SpawnPosition).normalized * this.spawnRadius;
              Ray ray = new Ray(spawnLocation.location.SpawnPosition + vector3 - new Vector3(0.0f, this.ceilingHeight / 2f, 0.0f), this.transform.up * this.ceilingHeight);
              if (collider.bounds.IntersectRay(ray))
              {
                flag = true;
                break;
              }
            }
          }
          if (flag)
            spawnLocation.isOccupied = true;
        }
      }
    }
  }

  public void Rebuild()
  {
    foreach (SpawnArea.SpawnAreaLocation spawnLocation in this.spawnLocations)
      spawnLocation.location.Update(this.transform.position + spawnLocation.localOffest, this.transform.rotation);
  }

  public void RebuildColliders()
  {
    if (!Application.isPlaying)
      return;
    while (this.createdComponents.Count > 0)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.createdComponents.Pop());
    if (this.occupiedCheck != OccupiedCheck.PhysicsTrigger)
      return;
    if (this.is2DSpawner)
    {
      BoxCollider2D boxCollider2D = this.GetComponent<BoxCollider2D>();
      if ((UnityEngine.Object) boxCollider2D == (UnityEngine.Object) null)
      {
        boxCollider2D = this.gameObject.AddComponent<BoxCollider2D>();
        this.createdComponents.Push((Component) boxCollider2D);
      }
      boxCollider2D.size = this.size;
      boxCollider2D.isTrigger = true;
    }
    else
    {
      BoxCollider boxCollider = this.GetComponent<BoxCollider>();
      if ((UnityEngine.Object) boxCollider == (UnityEngine.Object) null)
      {
        boxCollider = this.gameObject.AddComponent<BoxCollider>();
        this.createdComponents.Push((Component) boxCollider);
      }
      boxCollider.size = new Vector3(this.size.x, this.ceilingHeight, this.size.y);
      boxCollider.isTrigger = true;
      if (!this.isAboveGround)
        return;
      boxCollider.center = new Vector3(0.0f, this.ceilingHeight / 2f, 0.0f);
    }
  }

  public void RebuildSpawnLocations()
  {
    foreach (Component component in this.transform)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component.gameObject);
    this.spawnLocations.Clear();
    Rect localPlane = this.LocalPlane;
    float spawnDiameter = this.SpawnDiameter;
    int num1 = (int) ((double) localPlane.width / (double) spawnDiameter) + 1;
    int num2 = (int) ((double) localPlane.height / (double) spawnDiameter) + 1;
    Vector2 vector2_1 = new Vector2(localPlane.width - spawnDiameter * (float) num1, localPlane.height - spawnDiameter * (float) num2);
    vector2_1.x /= (float) (num1 + 1);
    vector2_1.y /= (float) (num2 + 1);
    for (int index1 = 0; index1 < num1; ++index1)
    {
      for (int index2 = 0; index2 < num2; ++index2)
      {
        Vector2 vector2_2 = new Vector2((float) ((double) localPlane.width / 2.0 - (double) spawnDiameter - (double) index1 * (double) spawnDiameter), (float) ((double) localPlane.height / 2.0 - (double) spawnDiameter - (double) index2 * (double) spawnDiameter)) + new Vector2(spawnDiameter, spawnDiameter);
        float y = this.isAboveGround ? this.ceilingHeight / 2f : 0.0f;
        Vector3 position = new Vector3(vector2_2.x, y, vector2_2.y);
        if (this.is2DSpawner)
          position = new Vector3(vector2_2.x, vector2_2.y, 0.0f);
        position = this.transform.TransformPoint(position);
        SpawnLocation spawnLocation = new SpawnLocation((Spawner) this, position, this.transform.rotation);
        this.spawnLocations.Add(new SpawnArea.SpawnAreaLocation()
        {
          location = spawnLocation,
          localOffest = (Vector3) vector2_2,
          isOccupied = false
        });
      }
    }
    this.RandomizeLocations();
  }

  public void RandomizeLocations()
  {
    System.Random random = new System.Random();
    for (int index1 = this.spawnLocations.Count - 1; index1 > 1; --index1)
    {
      int index2 = random.Next(index1 + 1);
      SpawnArea.SpawnAreaLocation spawnLocation = this.spawnLocations[index2];
      this.spawnLocations[index2] = this.spawnLocations[index1];
      this.spawnLocations[index1] = spawnLocation;
    }
  }

  public void OnTriggerEnter(Collider other)
  {
    if (other.isTrigger || this.colliding3D.Contains(other))
      return;
    this.colliding3D.Add(other);
  }

  public void OnTriggerExit(Collider other)
  {
    if (other.isTrigger || !this.colliding3D.Contains(other))
      return;
    this.colliding3D.Remove(other);
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (other.isTrigger || this.colliding2D.Contains(other))
      return;
    this.colliding2D.Add(other);
  }

  public void OnTriggerExit2D(Collider2D other)
  {
    if (other.isTrigger || !this.colliding2D.Contains(other))
      return;
    this.colliding2D.Remove(other);
  }

  private bool IsOccupied() => !this.FindNextSpawnLocation(out SpawnLocation _);

  private bool FindNextSpawnLocation(out SpawnLocation location)
  {
    this.UpdateAvailableSpawnLocations();
    int spawnableItemCapacity = this.AvailableSpawnableItemCapacity;
    if (spawnableItemCapacity == 0)
    {
      location = SpawnLocation.invalid;
      return false;
    }
    SpawnLocation spawnLocation1 = SpawnLocation.invalid;
    int num1 = UnityEngine.Random.Range(0, spawnableItemCapacity);
    int num2 = 0;
    foreach (SpawnArea.SpawnAreaLocation spawnLocation2 in this.spawnLocations)
    {
      if (!spawnLocation2.isOccupied)
      {
        if (num1 == num2)
        {
          spawnLocation1 = spawnLocation2.location;
          break;
        }
        ++num2;
      }
    }
    location = spawnLocation1;
    return spawnLocation1.IsValid;
  }

  private void SetAllSpawnLocationsOccupied(bool occupied)
  {
    foreach (SpawnArea.SpawnAreaLocation spawnLocation in this.spawnLocations)
      spawnLocation.isOccupied = occupied;
  }

  [Serializable]
  private class SpawnAreaLocation
  {
    public SpawnLocation location;
    public Vector3 localOffest = Vector3.zero;
    [HideInInspector]
    public bool isOccupied;
  }
}
