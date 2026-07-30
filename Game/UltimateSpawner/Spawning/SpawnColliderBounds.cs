// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnColliderBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UltimateSpawner.Util;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public class SpawnColliderBounds : EndPointSpawner
{
  private Collider collider3D;
  [Tooltip("Should the spawner apply rotation to the spawned item or should only the position element of the transform be modified")]
  public SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation;
  public SpawnRotationApplyMode applyRandomRotation;

  public override bool IsAvailable => true;

  public override int SpawnableItemCapacity => 999;

  public override int AvailableSpawnableItemCapacity => 999;

  public override void Awake()
  {
    base.Awake();
    this.collider3D = this.GetComponent<Collider>();
    if (!((UnityEngine.Object) this.collider3D == (UnityEngine.Object) null))
      return;
    Debug.LogWarningFormat("Spawner '{0}' will notaccept spawn request because a collider component has not been attached", new object[1]
    {
      (object) this.ToString()
    });
  }

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    SpawnLocation location = this.GetLocation();
    if (!location.IsValid)
    {
      Debug.LogWarning((object) "Failed to spawn - No valid collider location could be sampled from the active scene. Make sure collider components are attached");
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
    SpawnLocation location = this.GetLocation();
    if (location.IsValid)
      return location.Spawn(toSpawn, this.applyRotation);
    Debug.LogWarning((object) "Failed to spawn - No valid collider location could be sampled from the active scene. Make sure collider components are attached");
    return false;
  }

  public override SpawnLocation GetLocation()
  {
    if (!this.is2DSpawner && (UnityEngine.Object) this.collider3D == (UnityEngine.Object) null)
      return SpawnLocation.invalid;
    Bounds randomBounds = new Bounds();
    if (!this.is2DSpawner)
      randomBounds = this.collider3D.bounds;
    if (this.is2DSpawner)
      throw new NotSupportedException("SpawnBounds is not supported for 2D colliders in this Unity version");
    Vector3 randomPosition1 = SpawnRandomizer.GetRandomPosition(randomBounds);
    Vector3 randomPosition2 = SpawnRandomizer.GetRandomPosition(randomBounds);
    return new SpawnLocation((Spawner) this, this.transform.TransformPoint(Vector3.Lerp(this.collider3D.ClosestPoint(randomPosition1), this.collider3D.ClosestPoint(randomPosition2), UnityEngine.Random.Range(0.0f, 1f))), SpawnerUtility.GetRotationForSpawnable(this.transform, this.applyRotation, this.applyRandomRotation));
  }
}
