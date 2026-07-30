// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnedPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace UltimateSpawner.Spawning;

public sealed class SpawnedPool
{
  private SpawnableItem spawnItem;
  private List<SpawnableIdentity> spawnedItemInstances = new List<SpawnableIdentity>();

  public SpawnableIdentity FirstSpawnableItemInstance
  {
    get
    {
      return this.spawnedItemInstances.Count <= 0 ? (SpawnableIdentity) null : this.spawnedItemInstances[0];
    }
  }

  public IList<SpawnableIdentity> SpawnedItemInstances
  {
    get => (IList<SpawnableIdentity>) this.spawnedItemInstances;
  }

  public int SpawnedCount => this.spawnedItemInstances.Count;

  public SpawnedPool(SpawnableItem spawnItem) => this.spawnItem = spawnItem;

  public void AddSpawnedItem(SpawnableIdentity identity)
  {
    if (identity.SpawnMaster != this.spawnItem)
      throw new InvalidOperationException("Attempted to add a spawned instance which does not match the spawn item master type");
    this.spawnedItemInstances.Add(identity);
  }

  public void RemoveSpawnedItem(SpawnableIdentity identity)
  {
    if (!this.spawnedItemInstances.Contains(identity))
      return;
    this.spawnedItemInstances.Remove(identity);
  }
}
