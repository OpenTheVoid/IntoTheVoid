// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnTetherPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[RequireComponent(typeof (TetherPoint))]
public class SpawnTetherPoint : EndPointSpawner
{
  [Tooltip("Should the spawner apply rotation to the spawned item or should only the position element of the transform be modified")]
  public SpawnRotationApplyMode applyRotation = SpawnRotationApplyMode.FullRotation;

  public override bool IsAvailable => true;

  public override int SpawnableItemCapacity => 1;

  public override int AvailableSpawnableItemCapacity => 1;

  public override Transform Spawn(int totalPointsLeft, SpawnableItemRef itemRef = null)
  {
    Transform spawnableItem = this.CreateSpawnableItem(totalPointsLeft, itemRef, this.GetLocation(), this.applyRotation);
    if (!((Object) spawnableItem == (Object) null))
      return spawnableItem;
    Debug.LogWarning((object) "Failed to create spawnable item");
    return (Transform) null;
  }

  public override bool Spawn(Transform toSpawn, ref Vector3 vec)
  {
    return this.GetLocation().Spawn(toSpawn, this.applyRotation);
  }

  public override SpawnLocation GetLocation()
  {
    return new SpawnLocation((Spawner) this, this.transform.position, this.transform.rotation);
  }
}
