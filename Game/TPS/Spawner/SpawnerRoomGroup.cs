// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerRoomGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Map;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnerRoomGroup : SpawnerGroup, SpawnWeigthInterface
{
  public int ID;
  public List<IgnoreBounds> ignoreBonuds = new List<IgnoreBounds>();
  [SerializeField]
  private SpawnWeightBounds _weightBounds;
  [SerializeField]
  private SpawnWeightBounds _globalWeightBounds;

  public SpawnWeightBounds weightBounds
  {
    get => this._weightBounds;
    set => this._weightBounds = value;
  }

  public SpawnWeightBounds globalWeightBounds
  {
    get => this._globalWeightBounds;
    set => this._globalWeightBounds = value;
  }

  public RoomBase roomBase { get; set; }

  public override void Awake()
  {
    base.Awake();
    this._weightBounds.spawner = (UltimateSpawner.Spawning.Spawner) this;
    this._globalWeightBounds.spawner = (UltimateSpawner.Spawning.Spawner) this;
    this.SetUID();
  }

  public IgnoreBounds GetIngoreBonud(SpawnIgnoreBounds bound)
  {
    List<IgnoreBounds> list = this.ignoreBonuds.Where<IgnoreBounds>((Func<IgnoreBounds, bool>) (data => (double) data.transform.localPosition.y > (double) bound.transform.localPosition.y)).OrderBy<IgnoreBounds, float>((Func<IgnoreBounds, float>) (data => data.transform.localPosition.y)).ToList<IgnoreBounds>();
    if (list != null && list.Count > 0)
    {
      Vector3 spaScale = new Vector3(bound.transform.localScale.x * (bound.spawnBounds.extents.x * 2f), 1f, bound.transform.localScale.z * (bound.spawnBounds.extents.z * 2f));
      float x1 = bound.transform.localPosition.x + bound.spawnBounds.center.x;
      float z1 = bound.transform.localPosition.z + bound.spawnBounds.center.z;
      Vector3 spawner = new Vector3(x1, bound.transform.position.y, z1);
      for (int index = 0; index < list.Count; ++index)
      {
        Vector3 ignScale = new Vector3(list[index].transform.localScale.x * (list[index].ignoreBounds.extents.x * 2f), 1f, list[index].transform.localScale.z * (list[index].ignoreBounds.extents.z * 2f));
        float x2 = list[index].transform.localPosition.x + list[index].ignoreBounds.center.x;
        float z2 = list[index].transform.localPosition.z + list[index].ignoreBounds.center.z;
        Vector3 ignore = new Vector3(x2, list[index].transform.localPosition.y, z2);
        if (SpawnerRoomGroup.IsCross(spawner, spaScale, ignore, ignScale))
          return list[index];
      }
    }
    return (IgnoreBounds) null;
  }

  public static bool IsCross(Vector3 spawner, Vector3 spaScale, Vector3 ignore, Vector3 ignScale)
  {
    Vector3 vector3_1 = ignore;
    Vector3 vector3_2 = ignScale;
    Vector3 vector3_3 = spawner;
    Vector3 vector3_4 = spaScale;
    float num1 = (float) ((double) vector3_2.x * 0.5 + (double) vector3_4.x * 0.5);
    float num2 = (float) ((double) vector3_2.z * 0.5 + (double) vector3_4.z * 0.5);
    float num3 = Mathf.Abs(vector3_1.x - vector3_3.x);
    float num4 = Mathf.Abs(vector3_1.z - vector3_3.z);
    return (double) num3 <= (double) num1 && (double) num4 <= (double) num2;
  }

  public void SetRoomBase(RoomBase roomBase)
  {
    if (roomBase == null)
      return;
    foreach (UltimateSpawner.Spawning.Spawner spawner in this.spawners)
    {
      if (spawner is SpawnWeigthInterface spawnWeigthInterface)
        spawnWeigthInterface.SetRoomBase(roomBase);
    }
    this.roomBase = roomBase;
  }

  public void ResetWeightData()
  {
    if (this.weightBounds != null)
    {
      this.weightBounds.hadSpawnerCount = 0;
      this.weightBounds.spawnerCount = 0;
    }
    if (this.globalWeightBounds == null)
      return;
    this.globalWeightBounds.hadSpawnerCount = 0;
    this.globalWeightBounds.spawnerCount = 0;
  }
}
