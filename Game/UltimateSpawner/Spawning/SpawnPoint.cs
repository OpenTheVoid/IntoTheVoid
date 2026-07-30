// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnPoint : EndPointSpawner
{
  [SerializeField]
  [HideInInspector]
  private SpawnLocation location;
  private HashSet<Collider> colliding3D = new HashSet<Collider>();
  private HashSet<Collider2D> colliding2D = new HashSet<Collider2D>();
  private Stack<Component> createdComponents = new Stack<Component>();
  [Tooltip("Is the spawn point intended to be placed on a ground plane. When true, this will cause the spawn point colliders to be moved above the surface to prevent collisions with the ground from interfering with the occupied check")]
  [SerializeField]
  private bool isAboveGround = true;
  [Tooltip("Is the spawn point liable to move in the scene. If false, the spawn location will be re-synced automatically. Note: You can move a static spawn point but you should call 'Rebuild()' to update the spawn point afterwards")]
  [SerializeField]
  private bool isStatic = true;
  [Tooltip("The radius of the spawn point. Used for occupied checks")]
  [SerializeField]
  private float spawnRadius = 0.5f;
  [Tooltip("The method used to determine whether the spawn point is occupied or not")]
  [SerializeField]
  private OccupiedCheck occupiedCheck;
  [Tooltip("The layer to check collisions on for occupied checks")]
  [DisplayCondition("occupiedCheck", OccupiedCheck.None, ConditionType.NotEqual, DisplayType.Hidden, null)]
  public LayerMask collisionLayer = (LayerMask) 1;
  [Tooltip("Should the spawner apply rotation to the spawned item or should only the position element of the transform be modified")]
  public SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation;

  public override bool Is2DSpawner
  {
    get => base.Is2DSpawner;
    set
    {
      base.Is2DSpawner = value;
      this.RebuildColliders();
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

  public float SpawnRadius
  {
    get => this.spawnRadius;
    set
    {
      this.spawnRadius = value;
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

  public override int SpawnableItemCapacity => 1;

  public override int AvailableSpawnableItemCapacity => this.IsAvailable ? 1 : 0;

  public Vector3 Center
  {
    get
    {
      Vector3 position = this.transform.position;
      if (this.isAboveGround)
        position.y += this.spawnRadius;
      return position;
    }
  }

  public override void Awake()
  {
    base.Awake();
    this.location = new SpawnLocation((Spawner) this, this.Center, this.transform.rotation);
    if (this.occupiedCheck == OccupiedCheck.PhysicsTrigger)
      this.RebuildColliders();
    if (this.location.IsValid)
      return;
    this.Rebuild();
  }

  public void Update()
  {
    if (this.isStatic)
      return;
    this.Rebuild();
  }

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    if (!this.IsAvailable)
    {
      Debug.LogWarning((object) "Failed to spawn - No available spawn location");
      return (Transform) null;
    }
    Transform spawnableItem = this.CreateSpawnableItem(totalPointsLeft, itemRef, this.location, this.applyRotation);
    if (!((Object) spawnableItem == (Object) null))
      return spawnableItem;
    Debug.LogWarning((object) "Failed to create spawnable item");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    return this.IsAvailable && this.location.Spawn(toSpawn, this.applyRotation);
  }

  public override SpawnLocation GetLocation() => this.location;

  public override IEnumerator<Spawner> GetEnumerator()
  {
    yield break;
  }

  public void Rebuild() => this.location.Update(this.Center, this.transform.rotation);

  public void RebuildColliders()
  {
    if (!Application.isPlaying)
      return;
    while (this.createdComponents.Count > 0)
      Object.Destroy((Object) this.createdComponents.Pop());
    if (this.occupiedCheck != OccupiedCheck.PhysicsTrigger)
      return;
    if (this.is2DSpawner)
    {
      Collider2D collider2D = this.GetComponent<Collider2D>();
      if ((Object) collider2D == (Object) null)
      {
        collider2D = (Collider2D) this.gameObject.AddComponent<CircleCollider2D>();
        this.createdComponents.Push((Component) collider2D);
      }
      CircleCollider2D circleCollider2D = collider2D as CircleCollider2D;
      if (!((Object) circleCollider2D != (Object) null))
        return;
      circleCollider2D.radius = this.spawnRadius;
      circleCollider2D.isTrigger = true;
      if (!this.isAboveGround)
        return;
      circleCollider2D.offset = new Vector2(0.0f, this.spawnRadius);
    }
    else
    {
      Collider collider = this.GetComponent<Collider>();
      if ((Object) collider == (Object) null)
      {
        collider = (Collider) this.gameObject.AddComponent<SphereCollider>();
        this.createdComponents.Push((Component) collider);
      }
      SphereCollider sphereCollider = collider as SphereCollider;
      if (!((Object) sphereCollider != (Object) null))
        return;
      sphereCollider.center = new Vector3(0.0f, this.isAboveGround ? this.spawnRadius : 0.0f, 0.0f);
      sphereCollider.radius = this.spawnRadius;
      sphereCollider.isTrigger = true;
      if (!this.isAboveGround)
        return;
      sphereCollider.center = new Vector3(0.0f, this.spawnRadius, 0.0f);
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

  private bool IsOccupied()
  {
    OccupiedCheck occupiedCheck = this.occupiedCheck;
    if (!Application.isPlaying)
      occupiedCheck = OccupiedCheck.PhysicsOverlap;
    switch (occupiedCheck)
    {
      case OccupiedCheck.PhysicsOverlap:
        if (this.is2DSpawner)
        {
          int num = Physics2D.OverlapCircleNonAlloc((Vector2) this.Center, this.spawnRadius, EndPointSpawner.sharedCollider2DBuffer, (int) this.collisionLayer);
          if (num == 256 /*0x0100*/)
            Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
          for (int index = 0; index < num; ++index)
          {
            if (!EndPointSpawner.sharedCollider2DBuffer[index].isTrigger)
              return true;
          }
          break;
        }
        int num1 = Physics.OverlapSphereNonAlloc(this.Center, this.spawnRadius, EndPointSpawner.sharedColliderBuffer, (int) this.collisionLayer);
        if (num1 == 256 /*0x0100*/)
          Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
        for (int index = 0; index < num1; ++index)
        {
          if (!EndPointSpawner.sharedColliderBuffer[index].isTrigger)
            return true;
        }
        break;
      case OccupiedCheck.PhysicsTrigger:
        return this.colliding2D.Count + this.colliding3D.Count != 0;
    }
    return false;
  }
}
