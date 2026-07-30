// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.Despawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public abstract class Despawner : MonoBehaviour, ISpawnEventReceiver
{
  private bool isDespawned;
  private bool isDespawnConditionMet;
  [SerializeField]
  [HideInInspector]
  private bool applyDespawnerToSpawnedItems = true;
  protected SpawnableIdentity spawnItemIdentity;

  public virtual bool IsDespawnConditionMet => this.isDespawnConditionMet;

  public bool ApplyDespawnerToSpawnedItems
  {
    get => this.applyDespawnerToSpawnedItems;
    set => this.applyDespawnerToSpawnedItems = value;
  }

  public bool ShouldAllowDespawn => (Object) this.GetComponent<Spawner>() == (Object) null;

  public abstract void CloneFrom(Despawner cloneFrom);

  public virtual void OnSpawned(SpawnLocation location)
  {
    this.spawnItemIdentity = this.GetComponent<SpawnableIdentity>();
  }

  protected void MarkDespawnConditionAsMet() => this.isDespawnConditionMet = true;

  protected virtual void Despawn()
  {
    if (this.isDespawned)
      return;
    if ((Object) this.spawnItemIdentity != (Object) null)
      UltimateSpawner.Despawn(this.spawnItemIdentity);
    else
      UltimateSpawner.Despawn((Object) this.gameObject);
    this.isDespawned = true;
  }
}
