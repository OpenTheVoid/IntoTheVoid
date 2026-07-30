// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Util;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public class SpawnBounds : EndPointSpawner
{
  [Tooltip("Should the spawner apply the rotation of its transform component to the spawned item or should only the position element of the transform be modified")]
  public SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation;
  public SpawnRotationApplyMode applyRandomRotation;
  public Bounds spawnBounds = new Bounds(Vector3.zero, Vector3.one);
  [Tooltip("坐标点是否不用astar校正")]
  public bool NonProjecting;

  public override bool IsAvailable => true;

  public override int SpawnableItemCapacity => 999;

  public override int AvailableSpawnableItemCapacity => 999;

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    SpawnLocation location = this.GetLocation();
    if (!location.IsValid)
    {
      Debug.LogWarning((object) "Failed to spawn - No valid collider location could be sampled from the active scene. Make sure collider components are attached");
      return (Transform) null;
    }
    Transform spawnableItem = this.CreateSpawnableItem(totalPointsLeft, itemRef, location, this.applyRotation);
    if (!((Object) spawnableItem == (Object) null))
      return spawnableItem;
    Debug.LogWarning((object) "Failed to create spawnable item");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    SpawnLocation location = this.GetLocation();
    if (!location.IsValid)
    {
      Debug.LogWarning((object) "Failed to spawn - No valid collider location could be sampled from the active scene. Make sure collider components are attached");
      return false;
    }
    vec = location.SpawnPosition;
    return location.Spawn(toSpawn, this.applyRotation);
  }

  public override SpawnLocation GetLocation()
  {
    return new SpawnLocation((Spawner) this, this.transform.TransformPoint(SpawnRandomizer.GetRandomPosition(this.spawnBounds)), SpawnerUtility.GetRotationForSpawnable(this.transform, this.applyRotation, this.applyRandomRotation));
  }

  public void OnDrawGizmos()
  {
    Gizmos.color = this.CubeColor;
    Gizmos.matrix = this.transform.localToWorldMatrix;
    Gizmos.DrawCube(this.spawnBounds.center, this.spawnBounds.size);
  }
}
