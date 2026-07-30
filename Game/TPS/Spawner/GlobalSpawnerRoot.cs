// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.GlobalSpawnerRoot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UltimateSpawner.Spawning;

#nullable disable
namespace TPS.Spawner;

public class GlobalSpawnerRoot : SpawnerAreaInter, FindSpawnerInter
{
  private string m_areaName = "";
  private List<UltimateSpawner.Spawning.Spawner> spawners;
  private List<SpawnWeightBounds> spawnerWeight;

  public UltimateSpawner.Spawning.Spawner[] allSpanwers => this.spawners.ToArray();

  public void ResetSpawnerWeightData()
  {
    this.spawnerWeight?.ForEach((Action<SpawnWeightBounds>) (x => x.hadSpawnerCount = 0));
    foreach (UltimateSpawner.Spawning.Spawner spawner in this.spawners)
    {
      if (spawner is SpawnWeigthInterface spawnWeigthInterface)
        spawnWeigthInterface.ResetWeightData();
    }
  }

  public string areaName => this.m_areaName;

  public GlobalSpawnerRoot(string areaName)
  {
    if (string.IsNullOrEmpty(areaName))
      return;
    this.spawners = new List<UltimateSpawner.Spawning.Spawner>();
    this.spawnerWeight = new List<SpawnWeightBounds>();
    this.m_areaName = areaName;
  }

  public bool AddSpawner(UltimateSpawner.Spawning.Spawner spawner)
  {
    if (!(spawner is SpawnWeigthInterface spawnWeigthInterface))
      return false;
    this.spawners.Add(spawner);
    this.spawnerWeight.Add(spawnWeigthInterface.globalWeightBounds);
    return true;
  }

  public bool AddRangeSpawner(UltimateSpawner.Spawning.Spawner[] spawnerArray)
  {
    if (spawnerArray == null)
      return false;
    for (int index = 0; index < spawnerArray.Length; ++index)
    {
      if (spawnerArray[index] is SpawnWeigthInterface spawner)
      {
        this.spawners.Add(spawnerArray[index]);
        this.spawnerWeight.Add(spawner.globalWeightBounds);
      }
    }
    return true;
  }

  public UltimateSpawner.Spawning.Spawner FindNextSelectiveSpawner(SpawnableItemRef itemRef = null)
  {
    UltimateSpawner.Spawning.Spawner selectiveSpawner = (UltimateSpawner.Spawning.Spawner) null;
    List<SpawnWeightBounds> spawnerItems = RandomPool.GetSpawnerItems<SpawnWeightBounds>(this.spawnerWeight);
    if (spawnerItems != null && spawnerItems.Count > 0)
    {
      if ((UnityEngine.Object) spawnerItems[0].spawner != (UnityEngine.Object) null)
        selectiveSpawner = spawnerItems[0].spawner;
      else
        LogManager.LogError("[GlobalSpawnerRoot]=>spawner is Null AreaName=" + this.m_areaName);
    }
    if (spawnerItems != null)
      IPool<SpawnWeightBounds>.Release(spawnerItems);
    return selectiveSpawner;
  }

  public UltimateSpawner.Spawning.Spawner GetTargetSpawner()
  {
    UltimateSpawner.Spawning.Spawner selectiveSpawner = this.FindNextSelectiveSpawner((SpawnableItemRef) null);
    if ((bool) (UnityEngine.Object) selectiveSpawner && selectiveSpawner is SpawnerRoomGroup spawnerRoomGroup)
      selectiveSpawner = spawnerRoomGroup.FindNextSelectiveSpawner((SpawnableItemRef) null);
    return selectiveSpawner;
  }
}
