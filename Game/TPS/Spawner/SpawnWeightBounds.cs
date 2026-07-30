// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnWeightBounds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

[Serializable]
public class SpawnWeightBounds : IPool, IDynamicPriority
{
  public UltimateSpawner.Spawning.Spawner spawner;
  [SerializeField]
  protected int _weight = 1;
  [SerializeField]
  protected int _max = -1;
  [SerializeField]
  protected int _min;
  [SerializeField]
  protected int _priority;
  protected int _spawnerCount;
  protected int _hadSpawnerCount;
  protected int _uid;
  protected int _poolID;
  private int defaultPriority;
  private bool changedPriority;

  public int UID
  {
    get => this._uid;
    set => this._uid = value;
  }

  public int weight
  {
    get => this._weight;
    set => this._weight = value;
  }

  public int priority
  {
    get => this._priority;
    set => this._priority = value;
  }

  public int max
  {
    get => this._max;
    set => this._max = value;
  }

  public int min
  {
    get => this._min;
    set => this._min = value;
  }

  public int itemId { get; set; }

  public int spawnerCount
  {
    get => this._spawnerCount;
    set => this._spawnerCount = value;
  }

  public int hadSpawnerCount
  {
    get => this._hadSpawnerCount;
    set => this._hadSpawnerCount = value;
  }

  public int poolID
  {
    get => -1;
    set => this._poolID = value;
  }

  public int GetOffsetMinCount() => this._min - this.hadSpawnerCount;

  public bool IsHasMax(bool keepData)
  {
    if (this._max == -1)
      return false;
    return !keepData ? this._max <= this.spawnerCount : this._max <= this.hadSpawnerCount;
  }

  public int CanSpawnCount(bool keepData)
  {
    if (this._max == -1)
      return int.MaxValue;
    return !keepData ? this._max - this._spawnerCount : this._max - this.hadSpawnerCount;
  }

  public void SetDynamicPriority(int pri)
  {
    if (!this.changedPriority)
    {
      this.changedPriority = true;
      this.defaultPriority = this._priority;
    }
    this.priority = pri;
  }

  public void ResetPriority()
  {
    if (!this.changedPriority)
      return;
    this._priority = this.defaultPriority;
  }
}
