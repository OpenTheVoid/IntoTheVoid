// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnNavMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnNavMesh : EndPointSpawner
{
  private Bounds navMeshBounds;
  private Vector3 navMeshOffset;
  private float navMeshRange;
  public bool isAboveGround = true;
  public SpawnRotationApplyMode applyRandomRotation = SpawnRotationApplyMode.YRotation;
  [Tooltip("The method used to determine whether the selected nav mesh location is occupied or not")]
  public OccupiedCheck occupiedCheck;
  [DisplayCondition("occupiedCheck", OccupiedCheck.PhysicsOverlap, ConditionType.Equal, DisplayType.Hidden, null)]
  public float spawnRadius = 0.5f;
  [Tooltip("The layer to check collisions on for occupied checks")]
  [DisplayCondition("occupiedCheck", OccupiedCheck.PhysicsOverlap, ConditionType.Equal, DisplayType.Hidden, null)]
  public LayerMask collisionLayer = (LayerMask) 1;
  [DisplayCondition("occupiedCheck", OccupiedCheck.PhysicsOverlap, ConditionType.Equal, DisplayType.Hidden, null)]
  public int maxSearchAttemptsPerFrame = 10;
  public SpawnNavMeshMode navMeshMode;
  [DisplayConditionMethod("IsSpawnModeRangedOrMaximum", DisplayType.Hidden, null)]
  public float maxDistanceToTarget = 16f;
  [DisplayConditionMethod("IsSpawnModeRanged", DisplayType.Hidden, null)]
  public float minDistanceFromTarget = 6f;
  public string spawnerTargetTag;
  [NavMeshArea]
  public int areaMask = -1;

  public override bool IsAvailable => true;

  public override int SpawnableItemCapacity => 999;

  public override int AvailableSpawnableItemCapacity => 999;

  public override void Awake()
  {
    base.Awake();
    this.RebuildBounds();
  }

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    SpawnLocation location = this.GetLocation();
    if (!location.IsValid)
    {
      Debug.LogWarning((object) "Failed to spawn - No valid NavMesh location could be sampled from the active scene. Make sure navigation meshes are baked");
      return (Transform) null;
    }
    Transform spawnableItem = this.CreateSpawnableItem(totalPointsLeft, itemRef, location, this.applyRandomRotation);
    if (!((Object) spawnableItem == (Object) null))
      return spawnableItem;
    Debug.LogWarning((object) "Failed to create spawnable item");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    SpawnLocation location = this.GetLocation();
    if (location.IsValid)
      return location.Spawn(toSpawn, this.applyRandomRotation);
    Debug.LogWarning((object) "Failed to spawn - No valid NavMesh location could be sampled from the active scene. Make sure navigation meshes are baked");
    return false;
  }

  public override SpawnLocation GetLocation()
  {
    int num1 = this.maxSearchAttemptsPerFrame > 0 ? this.maxSearchAttemptsPerFrame : 1;
    int num2 = 0;
    if (this.occupiedCheck == OccupiedCheck.PhysicsTrigger)
      Debug.LogWarning((object) "'PhysicsTrigger' occupied check is not supported by the nav mesh spawner. Use 'PhysicsOverlap' or 'None'");
    for (; num2 < num1; ++num2)
    {
      Vector3 sampleLocation = this.GetSampleLocation();
      Quaternion rotation = Random.rotation;
      NavMeshHit navMeshHit;
      if (NavMesh.SamplePosition(sampleLocation + this.navMeshOffset, out navMeshHit, this.navMeshRange, this.areaMask))
      {
        Vector3 position = (navMeshHit).position;
        if (this.isAboveGround)
          position += new Vector3(0.0f, 0.5f, 0.0f);
        if (this.occupiedCheck == OccupiedCheck.None)
          return new SpawnLocation((Spawner) this, position, rotation);
        if (!this.IsOccupied(position))
          return new SpawnLocation((Spawner) this, position, rotation);
      }
    }
    if (num2 >= num1)
      Debug.LogWarning((object) "Failed to find suitable nav mesh spawn location within the allowed number of iterations");
    return SpawnLocation.invalid;
  }

  public void RebuildBounds()
  {
    float maxValue = (float) ushort.MaxValue;
    this.navMeshBounds = new Bounds();
    NavMeshHit navMeshHit;
    if (NavMesh.SamplePosition(Vector3.left * maxValue, out navMeshHit, maxValue, this.areaMask))
      this.navMeshBounds.min = new Vector3(navMeshHit.position.x, this.navMeshBounds.min.y, this.navMeshBounds.min.z);
    if (NavMesh.SamplePosition(Vector3.right * maxValue, out navMeshHit, maxValue, this.areaMask))
      this.navMeshBounds.max = new Vector3(navMeshHit.position.x, this.navMeshBounds.max.y, this.navMeshBounds.max.z);
    if (NavMesh.SamplePosition(Vector3.forward * maxValue, out navMeshHit, maxValue, this.areaMask))
      this.navMeshBounds.max = new Vector3(this.navMeshBounds.max.x, this.navMeshBounds.max.y, (navMeshHit).position.z);
    if (NavMesh.SamplePosition(Vector3.back * maxValue, out navMeshHit, maxValue, this.areaMask))
      this.navMeshBounds.min = new Vector3(this.navMeshBounds.min.x, this.navMeshBounds.min.y, (navMeshHit).position.z);
    this.navMeshOffset = this.navMeshBounds.center;
    this.navMeshRange = (float) (((double) this.navMeshBounds.extents.x + (double) this.navMeshBounds.extents.z) / 2.0);
    this.navMeshRange = Mathf.Sqrt((float) ((double) this.navMeshRange * (double) this.navMeshRange + (double) this.navMeshRange * (double) this.navMeshRange));
  }

  public bool IsOccupied(Vector3 navMeshPosition)
  {
    if (this.is2DSpawner)
    {
      int num = Physics2D.OverlapCircleNonAlloc((Vector2) navMeshPosition, this.spawnRadius, EndPointSpawner.sharedCollider2DBuffer, (int) this.collisionLayer);
      if (num == 256 /*0x0100*/)
        Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
      for (int index = 0; index < num; ++index)
      {
        if (!EndPointSpawner.sharedCollider2DBuffer[index].isTrigger)
          return true;
      }
    }
    else
    {
      int num = Physics.OverlapSphereNonAlloc(navMeshPosition, this.spawnRadius, EndPointSpawner.sharedColliderBuffer, (int) this.collisionLayer);
      if (num == 256 /*0x0100*/)
        Debug.LogWarning((object) "Overlap check has filled the shared buffer. It is possible that some colliders have been missed by the check. You may need to increase the buffer size if your scene has a large amount of physics objects");
      for (int index = 0; index < num; ++index)
      {
        if (!EndPointSpawner.sharedColliderBuffer[index].isTrigger)
          return true;
      }
    }
    return false;
  }

  private Vector3 GetSampleLocation()
  {
    SpawnerTarget target = this.GetTarget();
    Vector3 sampleLocation = Vector3.zero;
    if ((Object) target != (Object) null)
    {
      float num = this.navMeshRange;
      if (this.IsSpawnModeRangedOrMaximum())
        num = this.maxDistanceToTarget;
      if (this.IsSpawnModeRanged())
        num -= this.minDistanceFromTarget;
      Vector3 vector3_1 = Random.insideUnitSphere * num;
      if (Random.Range(0, 1) == 0)
        vector3_1.x = -vector3_1.x;
      if (Random.Range(0, 1) == 0)
        vector3_1.z = -vector3_1.z;
      Vector3 vector3_2 = target.transform.position + vector3_1;
      if (this.IsSpawnModeRanged())
      {
        Vector3 vector3_3 = vector3_1.normalized * this.minDistanceFromTarget;
        sampleLocation = target.transform.position + vector3_3 + vector3_1;
      }
    }
    else
      sampleLocation = Random.insideUnitSphere * this.navMeshRange;
    return sampleLocation;
  }

  private SpawnerTarget GetTarget()
  {
    string tag = (string) null;
    if (this.IsSpawnModeTagged())
      tag = this.spawnerTargetTag;
    if (this.IsSpawnModeNearest())
      return SpawnerTarget.FindNearestSpawnerTarget(this.transform.position, tag);
    if (this.IsSpawnModeFurthest())
      return SpawnerTarget.FindFarthestSpawnerTarget(this.transform.position, tag);
    return this.IsSpawnModeRandom() ? SpawnerTarget.FindRandomSpawnerTarget(tag) : (SpawnerTarget) null;
  }

  private bool IsSpawnModeRangedOrMaximum()
  {
    return this.IsSpawnModeRanged() || this.IsSpawnModeMaximum();
  }

  public bool IsSpawnModeDistanceBased() => this.navMeshMode != 0;

  private bool IsSpawnModeTagged()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.NearestTargetWithTagRanged:
      case SpawnNavMeshMode.NearestTargetWithTagMaximum:
      case SpawnNavMeshMode.FurthestTargetWithTagRanged:
      case SpawnNavMeshMode.FurthestTargetWithTagMaximum:
      case SpawnNavMeshMode.RandomTargetWithTagRanged:
      case SpawnNavMeshMode.RandomTargetWithTagMaximum:
        return true;
      default:
        return false;
    }
  }

  private bool IsSpawnModeRanged()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.NearestTargetRanged:
      case SpawnNavMeshMode.NearestTargetWithTagRanged:
      case SpawnNavMeshMode.FurthestTargetRanged:
      case SpawnNavMeshMode.FurthestTargetWithTagRanged:
      case SpawnNavMeshMode.RandomTargetRanged:
      case SpawnNavMeshMode.RandomTargetWithTagRanged:
        return true;
      default:
        return false;
    }
  }

  private bool IsSpawnModeMaximum()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.NearestTargetMaximum:
      case SpawnNavMeshMode.NearestTargetWithTagMaximum:
      case SpawnNavMeshMode.FurthestTargetMaximum:
      case SpawnNavMeshMode.FurthestTargetWithTagMaximum:
      case SpawnNavMeshMode.RandomTargetMaximum:
      case SpawnNavMeshMode.RandomTargetWithTagMaximum:
        return true;
      default:
        return false;
    }
  }

  private bool IsSpawnModeNearest()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.NearestTargetRanged:
      case SpawnNavMeshMode.NearestTargetWithTagRanged:
      case SpawnNavMeshMode.NearestTargetMaximum:
      case SpawnNavMeshMode.NearestTargetWithTagMaximum:
        return true;
      default:
        return false;
    }
  }

  private bool IsSpawnModeFurthest()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.FurthestTargetRanged:
      case SpawnNavMeshMode.FurthestTargetWithTagRanged:
      case SpawnNavMeshMode.FurthestTargetMaximum:
      case SpawnNavMeshMode.FurthestTargetWithTagMaximum:
        return true;
      default:
        return false;
    }
  }

  private bool IsSpawnModeRandom()
  {
    switch (this.navMeshMode)
    {
      case SpawnNavMeshMode.RandomTargetRanged:
      case SpawnNavMeshMode.RandomTargetWithTagRanged:
      case SpawnNavMeshMode.RandomTargetMaximum:
      case SpawnNavMeshMode.RandomTargetWithTagMaximum:
        return true;
      default:
        return false;
    }
  }
}
