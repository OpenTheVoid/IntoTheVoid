// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RORInteractionSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public sealed class RORInteractionSpawner : SpawnerBase
{
  public List<InteractiveUnit> interactionObjects;
  private List<LoopItemData> itemDatas;
  private InteractionSpawnerData entitySpawnerData;
  private Dictionary<int, int> refDict;
  private List<LoopItemData> cacheList;
  private List<LoopItemData> waveList;
  private Dictionary<string, SpawnerAreaInter> areaDict;

  public RORInteractionSpawner(SpawnerDataBase spawnerData)
    : base(spawnerData)
  {
    this.entitySpawnerData = spawnerData as InteractionSpawnerData;
    this.refDict = new Dictionary<int, int>();
    this.cacheList = new List<LoopItemData>(5);
    this.waveList = new List<LoopItemData>(5);
    this.areaDict = new Dictionary<string, SpawnerAreaInter>();
    if (!this.CheckSpawnerIsSecurity())
      return;
    this.Initial();
  }

  public override void EndSpawner()
  {
    base.EndSpawner();
    if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) this.itemDatas))
    {
      foreach (LoopItemData itemData in this.itemDatas)
      {
        // ISSUE: explicit non-virtual call
        if ((itemData != null ? (!(itemData.IsRelease) ? 1 : 0) : 1) != 0)
          ReferencePool.Release((IReference) itemData);
      }
    }
    this.itemDatas?.Clear();
  }

  protected override bool CheckSpawnerIsSecurity()
  {
    if (this.entitySpawnerData.spawnerSht == null)
      return false;
    int poolId = this.entitySpawnerData.m_poolID;
    PoolSht poolData = (PoolSht) Singleton<ExcelDataLoader>.GetInstance().Get(poolId, typeof (PoolSht));
    if (poolData == null)
    {
      LogManager.SpawnerLogError($"策划 没有发现 PoolSht ID={poolId}");
      return false;
    }
    this.itemDatas = LoopItemData.ConstructList<PoolSht>(poolData);
    if (this.itemDatas == null || this.itemDatas.Count <= 0)
    {
      LogManager.SpawnerLogError($"策划 获取不到任何Item PoolSht ID={poolId}");
      return false;
    }
    for (int index = this.itemDatas.Count - 1; index >= 0; --index)
    {
      string areaName = this.itemDatas[index].areaName;
      if (!string.IsNullOrEmpty(areaName))
      {
        SpawnerAreaInter spawnerGroupByName = this.m_spawnerData.areaCtrl?.GetSpawnerGroupByName(areaName);
        if (spawnerGroupByName == null)
          this.itemDatas.RemoveAt(index);
        else
          this.areaDict[areaName] = spawnerGroupByName;
      }
    }
    return true;
  }

  protected override void SpawnerWaveItem()
  {
    this.cacheList.Clear();
    foreach (LoopItemData itemData in this.itemDatas)
    {
      if ((double) itemData.itemCost <= (double) this.CreditEarn)
        this.cacheList.Add(itemData);
    }
    this.waveList.Clear();
    List<LoopItemData> dictData = RandomPool.GetDictData(this.cacheList, ref this.refDict);
    if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) dictData))
    {
      this.waveList.AddRange((IEnumerable<LoopItemData>) dictData);
      IPool<LoopItemData>.Release(dictData);
    }
    if (this.waveList == null || this.waveList.Count <= 0)
    {
      if (this.hadWave <= 1)
      {
        int hadSpawnedObjCount = this.HadSpawnedObjCount;
      }
      this.source.SafeCancel();
      Singleton<RORSpawnManager>.instance.EndSpawner((SpawnerBase) this);
    }
    else
      this.stageSpawner.SpawnerItems(this.waveList).Forget();
  }

  protected override void InitialCreditEarn()
  {
    this.initialCreditEarn = (float) this.m_spawnerData.spawnerSht.Credit;
    this.CreditEarn = (float) this.m_spawnerData.spawnerSht.Credit;
  }

  protected override bool NextWaveCondIsAgreed() => true;

  public override UltimateSpawner.Spawning.Spawner GetBoundSpawner(string areaName)
  {
    if (string.IsNullOrEmpty(areaName))
      return (UltimateSpawner.Spawning.Spawner) null;
    if (!this.areaDict.ContainsKey(areaName))
      return (UltimateSpawner.Spawning.Spawner) null;
    UltimateSpawner.Spawning.Spawner targetSpawner = this.areaDict[areaName].GetTargetSpawner();
    if ((bool) (Object) targetSpawner)
      return targetSpawner;
    for (int index = this.itemDatas.Count - 1; index >= 0; --index)
    {
      if (this.itemDatas[index].areaName == areaName)
      {
        this.itemDatas.RemoveAt(index);
        break;
      }
    }
    return (UltimateSpawner.Spawning.Spawner) null;
  }

  protected override void RegisterObj(BeUnit unit, int itemCost, SpawnerItemData stageData)
  {
    this.RegisterInteractionObject(unit);
  }

  public override void Dispose()
  {
    base.Dispose();
    if (LinqExtensions.IsNullOrEmpty<InteractiveUnit>((IList<InteractiveUnit>) this.interactionObjects))
      return;
    foreach (InteractiveUnit interactionObject in this.interactionObjects)
      interactionObject?.OnDestroy();
    this.interactionObjects.Clear();
    this.areaDict.Clear();
  }

  private void RegisterInteractionObject(BeUnit unit)
  {
    if (unit == null)
      LogManager.SpawnerLogError("InteractionUnit is null ");
    else if (unit is InteractiveUnit interactiveUnit)
    {
      this.interactionObjects = this.interactionObjects ?? new List<InteractiveUnit>();
      this.interactionObjects.Add(interactiveUnit);
    }
    else
      LogManager.SpawnerLogError("SpanwerInteraction 类型不匹配");
  }
}
