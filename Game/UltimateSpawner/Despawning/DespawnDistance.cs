// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.DespawnDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public class DespawnDistance : Despawner
{
  public DespawnDistanceMode despawnMode;
  public float distance = 5f;
  public string despawnTargetTag;

  public void Update()
  {
    if (!this.ShouldAllowDespawn)
      return;
    string despawnTargetTag = this.IsTaggedCondition() ? this.despawnTargetTag : (string) null;
    SpawnerTarget spawnerTarget = !this.IsNearestTargetCondtiion() ? SpawnerTarget.FindFarthestSpawnerTarget(this.transform.position, despawnTargetTag) : SpawnerTarget.FindNearestSpawnerTarget(this.transform.position, despawnTargetTag);
    if ((Object) spawnerTarget == (Object) null)
      return;
    float num = Vector3.Distance(this.transform.position, spawnerTarget.transform.position);
    if (this.IsNearestDistanceCondition())
    {
      if ((double) num >= (double) this.distance)
        return;
      this.MarkDespawnConditionAsMet();
      this.Despawn();
    }
    else
    {
      if ((double) num <= (double) this.distance)
        return;
      this.MarkDespawnConditionAsMet();
      this.Despawn();
    }
  }

  public override void CloneFrom(Despawner cloneFrom)
  {
    DespawnDistance despawnDistance = cloneFrom as DespawnDistance;
    if (!((Object) despawnDistance != (Object) null))
      return;
    this.despawnMode = despawnDistance.despawnMode;
    this.distance = despawnDistance.distance;
    this.despawnTargetTag = despawnDistance.despawnTargetTag;
  }

  private bool IsTaggedCondition()
  {
    return this.despawnMode == DespawnDistanceMode.FurthestTargetWithTagGreaterThan || this.despawnMode == DespawnDistanceMode.FurthestTargetWithTagLessThan || this.despawnMode == DespawnDistanceMode.NearestTargetWithTagGreaterThan || this.despawnMode == DespawnDistanceMode.NearestTargetWithTagLessThan;
  }

  private bool IsNearestTargetCondtiion()
  {
    return this.despawnMode == DespawnDistanceMode.NearestTargetGreaterThan || this.despawnMode == DespawnDistanceMode.NearestTargetLessThan || this.despawnMode == DespawnDistanceMode.NearestTargetWithTagGreaterThan || this.despawnMode == DespawnDistanceMode.NearestTargetWithTagLessThan;
  }

  private bool IsNearestDistanceCondition()
  {
    return this.despawnMode == DespawnDistanceMode.FurthestTargetLessThan || this.despawnMode == DespawnDistanceMode.FurthestTargetWithTagLessThan || this.despawnMode == DespawnDistanceMode.NearestTargetLessThan || this.despawnMode == DespawnDistanceMode.NearestTargetWithTagLessThan;
  }
}
