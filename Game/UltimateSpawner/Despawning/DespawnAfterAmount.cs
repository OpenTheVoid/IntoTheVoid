// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.DespawnAfterAmount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public class DespawnAfterAmount : Despawner
{
  public int maxAllowedCount = 10;

  public void Update()
  {
    if (!((Object) this.spawnItemIdentity != (Object) null) || this.spawnItemIdentity.SpawnMaster.SpawnedItemPool.SpawnedCount <= this.maxAllowedCount)
      return;
    SpawnableIdentity spawnableItemInstance = this.spawnItemIdentity.SpawnMaster.SpawnedItemPool.FirstSpawnableItemInstance;
    if (!((Object) spawnableItemInstance != (Object) null) || !((Object) spawnableItemInstance == (Object) this.spawnItemIdentity))
      return;
    this.MarkDespawnConditionAsMet();
    this.Despawn();
  }

  public override void CloneFrom(Despawner cloneFrom)
  {
    DespawnAfterAmount despawnAfterAmount = cloneFrom as DespawnAfterAmount;
    if (!((Object) despawnAfterAmount != (Object) null))
      return;
    this.maxAllowedCount = despawnAfterAmount.maxAllowedCount;
  }
}
