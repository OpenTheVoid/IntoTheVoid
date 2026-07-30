// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.EnemySeekPointGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class EnemySeekPointGroup : 
  SpawnerGroup,
  EnemyPointAreaInter,
  SpawnerAreaInter,
  FindSpawnerInter,
  TetherInter
{
  public int ID;
  private TetherCtrl tetherCtrl;

  public string areaName => this.name;

  public UltimateSpawner.Spawning.Spawner[] allSpanwers => this.spawners;

  public override void Awake()
  {
    base.Awake();
    this.tetherCtrl = new TetherCtrl();
    this.tetherCtrl.Initial(this.transform);
  }

  public SpawnLocation GetLocationBySpawnerName(string childName)
  {
    if (string.IsNullOrEmpty(childName))
    {
      LogManager.LogError("Dont Find Spawner By Name==childName");
      return new SpawnLocation();
    }
    UltimateSpawner.Spawning.Spawner spawnerWithName = this.FindSpawnerWithName(childName);
    if ((Object) spawnerWithName != (Object) null)
      return spawnerWithName.GetLocation();
    LogManager.LogError("Dont Find Spawner By Name==childName");
    return new SpawnLocation();
  }

  public UltimateSpawner.Spawning.Spawner GetTargetSpawner()
  {
    return this.FindNextSelectiveSpawner((SpawnableItemRef) null);
  }

  public bool GetPosInSmallTP(int emyUID, out int tetherID, out Vector3 pos)
  {
    return this.tetherCtrl.GetPosInSmallTP(emyUID, out tetherID, out pos);
  }

  public bool GetPosInBigTP(int emyUID, int needVolume, out int tetherID, out Vector3 pos)
  {
    return this.tetherCtrl.GetPosInBigTP(emyUID, needVolume, out tetherID, out pos);
  }

  public void AddEmyToTP(int emyID, int tetherID, int costVolume)
  {
    this.tetherCtrl.AddEmyToTP(emyID, tetherID, costVolume);
  }

  public void RmvEmyVolume(int emyID, int tetherID)
  {
    this.tetherCtrl.RmvEmyVolume(emyID, tetherID);
  }

  public void RmvEmyFromTP(int emyID) => this.tetherCtrl.RmvEmyFromTP(emyID);

  public List<EnemyUnit> CheckTPEnemyCount(int tetherID)
  {
    return this.tetherCtrl.CheckTPEnemyCount(tetherID);
  }

  public void RefreshTPData() => this.tetherCtrl.RefreshTPData();

  public void Dispose() => this.tetherCtrl?.Dispose();

  public Dictionary<int, TetherPoint> GetAllTetherPts() => this.tetherCtrl.GetAllTetherPts();

  public List<TetherPoint> GetValidRateTPs(int needVolume, int filterEmyID = -1)
  {
    return this.tetherCtrl.GetValidRateTPs(needVolume, filterEmyID);
  }

  public void ResetSpawnerWeightData()
  {
    foreach (UltimateSpawner.Spawning.Spawner spawner in this.spawners)
    {
      if (spawner is SpawnWeigthInterface spawnWeigthInterface)
        spawnWeigthInterface.ResetWeightData();
    }
  }
}
