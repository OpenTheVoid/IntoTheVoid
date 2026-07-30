// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.DespawnAfterTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public class DespawnAfterTime : Despawner
{
  private bool waitForSpawn = true;
  public float despawnAfterTime = 5f;

  public IEnumerator Start()
  {
    DespawnAfterTime despawnAfterTime = this;
    if (despawnAfterTime.ShouldAllowDespawn)
    {
      if ((Object) despawnAfterTime.GetComponent<SpawnableIdentity>() == (Object) null)
        despawnAfterTime.waitForSpawn = false;
      while (despawnAfterTime.waitForSpawn)
        yield return (object) null;
      yield return (object) new WaitForSecondsNonAlloc(despawnAfterTime.despawnAfterTime);
      despawnAfterTime.MarkDespawnConditionAsMet();
      despawnAfterTime.Despawn();
    }
  }

  public override void OnSpawned(SpawnLocation location)
  {
    base.OnSpawned(location);
    this.waitForSpawn = false;
  }

  public override void CloneFrom(Despawner cloneFrom)
  {
    DespawnAfterTime despawnAfterTime = cloneFrom as DespawnAfterTime;
    if (!((Object) despawnAfterTime != (Object) null))
      return;
    this.despawnAfterTime = despawnAfterTime.despawnAfterTime;
  }
}
