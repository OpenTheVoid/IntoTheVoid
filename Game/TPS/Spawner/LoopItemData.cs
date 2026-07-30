// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.LoopItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class LoopItemData : IPool, IPoolReleaseInterface, IReference
{
  public int itemCost;
  public PoolType poolType;
  private int _weight;
  private int _poolID;
  private int _originUID;
  private int _privority;
  private int _maxCount;
  private int _minCount;
  private int _order;
  private string _areaName;
  private Vector3 _point;
  private int _spawnerCount;
  public int[] costArray;
  private int _hadSpawnerCount;
  private int _uid;
  private string _strUID;
  private static List<LoopItemData> allLoopItems = new List<LoopItemData>();

  public int itemId { get; set; }

  public int priority
  {
    get => this._privority;
    set => this._privority = value;
  }

  public int max
  {
    get => this._maxCount;
    set => this._maxCount = value;
  }

  public int min
  {
    get => this._minCount;
    set => this._minCount = value;
  }

  public int order
  {
    get => this._order;
    set => this._order = value;
  }

  public int spawnerCount
  {
    get => this._spawnerCount;
    set => this._spawnerCount = Mathf.Max(0, value);
  }

  public int hadSpawnerCount
  {
    get => this._hadSpawnerCount;
    set => this._hadSpawnerCount = Mathf.Max(0, value);
  }

  public int weight
  {
    get => this._weight;
    set => this._weight = value;
  }

  public int UID
  {
    get => this._uid;
    set => this._uid = value;
  }

  public string strUID
  {
    get => this._strUID;
    set => this._strUID = value;
  }

  public int poolID
  {
    get => this._poolID;
    set => this._poolID = value;
  }

  public int originUID
  {
    get => this._originUID;
    set => this._originUID = value;
  }

  public string areaName
  {
    get => this._areaName;
    set => this._areaName = value;
  }

  public Vector3 point
  {
    get => this._point;
    set => this._point = value;
  }

  public bool IsRelease { get; set; }

  public LoopItemData() => this.IsRelease = false;

  public int GetItemCost(int index)
  {
    return this.costArray != null && this.costArray.Length > index ? this.costArray[index] : this.itemCost;
  }

  public int GetOffsetMinCount() => this._minCount - this.hadSpawnerCount;

  public bool IsHasMax(bool keepData)
  {
    if (this._maxCount == -1)
      return false;
    return !keepData ? this._maxCount <= this._spawnerCount : this._maxCount <= this._hadSpawnerCount;
  }

  public int CanSpawnCount(bool keepData)
  {
    if (this._maxCount == -1)
      return int.MaxValue;
    return !keepData ? this._maxCount - this._spawnerCount : this._maxCount - this.hadSpawnerCount;
  }

  public bool ResetMin(int minNum)
  {
    if (this.max != -1 && this.max < minNum)
      return false;
    this.min = minNum;
    return true;
  }

  public bool ResetMax(int maxNum)
  {
    if (maxNum != -1 && this.min > maxNum)
      return false;
    this.max = maxNum;
    return true;
  }

  public void ResetData(int uid, int oriID, int itemID, PoolType pType)
  {
    this.IsRelease = false;
    this.UID = uid;
    this.originUID = oriID;
    this.itemId = itemID;
    this.poolType = pType;
  }

  public static void Dispose()
  {
    lock (LoopItemData.allLoopItems)
    {
      if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) LoopItemData.allLoopItems))
      {
        foreach (LoopItemData allLoopItem in LoopItemData.allLoopItems)
        {
          // ISSUE: explicit non-virtual call
          if ((allLoopItem != null ? ((allLoopItem.IsRelease) ? 1 : 0) : 1) == 0)
            ((IReference) allLoopItem).Release();
        }
      }
      LoopItemData.allLoopItems?.Clear();
    }
  }

  public void Clear()
  {
    this.IsRelease = true;
    this.UID = 0;
    this.originUID = 0;
    this.itemId = 0;
    this.poolType = PoolType.Null;
    this.hadSpawnerCount = 0;
    this.spawnerCount = 0;
    this.itemCost = 0;
    this.weight = 0;
    this.priority = 0;
    this.min = 0;
    this.max = 0;
  }

  public static List<LoopItemData> ConstructList<T>(T poolData) where T : EERowData
  {
    switch (poolData)
    {
      case LevelPoolSht levelPoolSht:
        return LoopItemData.WrapPoolData(levelPoolSht.PoolType, levelPoolSht.ID, levelPoolSht.SubItem, levelPoolSht.Weight, levelPoolSht.Max, levelPoolSht.Min, levelPoolSht.Priority, new int[levelPoolSht.SubItem.Length]);
      case PoolSht poolSht:
        return LoopItemData.WrapPoolData(poolSht.PoolType, poolSht.ID, poolSht.SubItem, poolSht.Weight, poolSht.Max, poolSht.Min, poolSht.Priority, poolSht.Cost, Array.ConvertAll<AreaName, string>(poolSht.AreaName, (Converter<AreaName, string>) (x => x.ToString())));
      case RoomPoolSht roomPoolSht:
        return LoopItemData.WrapPoolData(roomPoolSht.PoolType, roomPoolSht.ID, roomPoolSht.SubItem, roomPoolSht.Weight, roomPoolSht.Max, roomPoolSht.Min, roomPoolSht.Priority, new int[roomPoolSht.SubItem.Length], order: roomPoolSht.Order);
      case ItemPoolSht itemPoolSht:
        return LoopItemData.WrapItemPoolData(itemPoolSht);
      default:
        return (List<LoopItemData>) null;
    }
  }

  private static List<LoopItemData> WrapItemPoolData(ItemPoolSht itemPoolSht)
  {
    if (itemPoolSht.SubItem.IntArrayIsEmpty())
    {
      LogManager.LogError($"@正康ItemPoolSht  id={itemPoolSht.ID} SubItem 的配置有问题");
      return (List<LoopItemData>) null;
    }
    if (itemPoolSht.RandomType != RandomType.Fixed)
      return LoopItemData.WrapPoolData(itemPoolSht.PoolType, itemPoolSht.ID, itemPoolSht.SubItem, itemPoolSht.Weight, itemPoolSht.Max, itemPoolSht.Min, itemPoolSht.Priority, itemPoolSht.SubItem);
    if (itemPoolSht.Amount.IntArrayIsEmpty())
    {
      LogManager.LogError($"@正康ItemPoolSht  id={itemPoolSht.ID} Amount 的配置有问题");
      return (List<LoopItemData>) null;
    }
    if (itemPoolSht.Amount.Length != itemPoolSht.SubItem.Length)
    {
      LogManager.LogError($"@正康ItemPoolSht id={itemPoolSht.ID}的配置有问题");
      return (List<LoopItemData>) null;
    }
    List<LoopItemData> loopItemDataList = new List<LoopItemData>();
    for (int index = 0; index < itemPoolSht.Amount.Length; ++index)
    {
      if (itemPoolSht.SubItem[index] > 0)
      {
        LoopItemData loopItemData = LoopItemData.GetLoopItemData();
        loopItemData.ResetData(index, index, itemPoolSht.SubItem[index], itemPoolSht.PoolType);
        loopItemData.itemCost = 10000;
        loopItemData.weight = 1;
        loopItemData.priority = 1;
        loopItemData.min = itemPoolSht.Amount[index];
        loopItemData.max = itemPoolSht.Amount[index];
        loopItemData.order = 0;
        loopItemData.areaName = "";
        loopItemData.hadSpawnerCount = 0;
        loopItemData.spawnerCount = 0;
        loopItemData.poolID = itemPoolSht.ID;
        loopItemDataList.Add(loopItemData);
      }
    }
    return loopItemDataList;
  }

  private static List<LoopItemData> WrapPoolData(
    PoolType poolType,
    int poolID,
    int[] item,
    int[] weight,
    int[] max,
    int[] min,
    int[] pri,
    int[] cost,
    string[] areaName = null,
    int[] order = null)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) areaName) || areaName[0].StringIsNull())
      areaName = new string[item.Length];
    order = order ?? new int[item.Length];
    List<LoopItemData> loopItemDataList = new List<LoopItemData>();
    int num = item.Length > weight.Length || item.Length > max.Length || item.Length > min.Length || item.Length > pri.Length || item.Length > cost.Length || item.Length > order.Length ? 0 : (item.Length <= areaName.Length ? 1 : 0);
    for (int index = 0; index < item.Length; ++index)
    {
      if (item[index] > 0)
      {
        LoopItemData loopItemData = LoopItemData.GetLoopItemData();
        loopItemData.ResetData(index, index, item[index], poolType);
        loopItemData.itemCost = cost[Util.ClamArrayIndex(index, cost.Length)];
        loopItemData.weight = weight[Util.ClamArrayIndex(index, weight.Length)];
        loopItemData.priority = pri[Util.ClamArrayIndex(index, pri.Length)];
        loopItemData.min = min[Util.ClamArrayIndex(index, min.Length)];
        loopItemData.max = max[Util.ClamArrayIndex(index, max.Length)];
        loopItemData.order = order[Util.ClamArrayIndex(index, order.Length)];
        loopItemData.areaName = areaName[Util.ClamArrayIndex(index, areaName.Length)];
        loopItemData.hadSpawnerCount = 0;
        loopItemData.spawnerCount = 0;
        loopItemData.poolID = poolID;
        loopItemDataList.Add(loopItemData);
      }
    }
    return loopItemDataList;
  }

  public static List<LoopItemData> WrapPoolData(
    int shtID,
    int[] emyIDs,
    int[] emyLvs,
    EnemyArea[] areas,
    int[] countArray)
  {
    List<LoopItemData> loopItemDataList = new List<LoopItemData>();
    int? length1 = emyIDs?.Length;
    int? length2 = countArray?.Length;
    if ((!((length1 ?? default) == (length2 ?? default) & length1.HasValue == length2.HasValue) ? 0 : (!LinqExtensions.IsNullOrEmpty<EnemyArea>((IList<EnemyArea>) areas) ? 1 : 0)) == 0)
    {
      LogManager.SpawnerLogError($"@策划=》EnemySetSht id{shtID} table is wrong id=" + shtID.ToString());
      return (List<LoopItemData>) null;
    }
    for (int index = 0; index < emyIDs.Length; ++index)
    {
      if (emyIDs[index] > 0)
      {
        LoopItemData loopItemData = LoopItemData.GetLoopItemData();
        loopItemData.ResetData(index, index, emyIDs[index], PoolType.EnemySht);
        loopItemData.areaName = index >= areas.Length ? areas[areas.Length - 1].ToString() : areas[index].ToString();
        loopItemData.order = index >= emyLvs.Length ? emyLvs[emyLvs.Length - 1] : emyLvs[index];
        loopItemData.hadSpawnerCount = 0;
        loopItemData.itemCost = 0;
        loopItemData.spawnerCount = countArray[index];
        loopItemData.poolID = shtID;
        loopItemDataList.Add(loopItemData);
      }
    }
    return loopItemDataList;
  }

  public static List<LoopItemData> WrapPoolData(WaveSpawnerAsset waveSpawnerAsset, int[] emyLvArray)
  {
    List<LoopItemData> loopItemDataList = new List<LoopItemData>();
    EnemySpawnAsset[] enemySpawnAssets = waveSpawnerAsset.EnemySpawnAssets;
    for (int index1 = 0; index1 < enemySpawnAssets.Length; ++index1)
    {
      EnemySpawnAsset enemySpawnAsset = enemySpawnAssets[index1];
      EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(enemySpawnAsset.EnemyLevelId);
      if (enemyLevelSht == null)
      {
        LogManager.LogError($"@策划 没有找到ID={enemySpawnAssets[index1].EnemyLevelId}的EnemyLevelSht数据");
      }
      else
      {
        int num = 1;
        int index2 = (int) (enemyLevelSht.EnmType - 1);
        if (emyLvArray != null && index2 <= emyLvArray.Length)
          num = emyLvArray[index2];
        LoopItemData loopItemData = LoopItemData.GetLoopItemData();
        loopItemData.ResetData(index1, index1, enemySpawnAsset.EnemyLevelId, PoolType.EnemySht);
        loopItemData.strUID = enemySpawnAsset.appearUID;
        loopItemData.point = enemySpawnAsset.position;
        loopItemData.order = num;
        loopItemData.hadSpawnerCount = 0;
        loopItemData.itemCost = 0;
        loopItemData.spawnerCount = 1;
        loopItemData.poolID = 0;
        loopItemDataList.Add(loopItemData);
      }
    }
    return loopItemDataList;
  }

  private static LoopItemData GetLoopItemData()
  {
    LoopItemData loopItemData = ReferencePool.Acquire<LoopItemData>();
    loopItemData.IsRelease = false;
    if (LoopItemData.allLoopItems == null)
      LoopItemData.allLoopItems = new List<LoopItemData>();
    LoopItemData.allLoopItems.Add(loopItemData);
    return loopItemData;
  }

  public string GetPrefabPath()
  {
    switch (this.poolType)
    {
      case PoolType.EnemySht:
        EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.itemId);
        if (enemyLevelSht == null)
        {
          LogManager.LogError($"@策划 没有找到 ID={this.itemId}的EnemyLevelSht表");
          return (string) null;
        }
        EnemySht enemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(enemyLevelSht.EnemyID);
        if (enemySht == null)
        {
          LogManager.LogError($"@策划 没有在EnemyLevelSht 表中找到EnemyID={enemyLevelSht.EnemyID} 的怪物表数据");
          return (string) null;
        }
        string path1 = "";
        return !ResourceSheetMananger.GetPath(enemySht.Prefab, ref path1) ? (string) null : path1;
      case PoolType.EntitySht:
        EntitySht entitySht = (EntitySht) Singleton<ExcelDataLoader>.GetInstance().Get(this.itemId, typeof (EntitySht));
        if (entitySht == null)
          return (string) null;
        string path2 = "";
        return !ResourceSheetMananger.GetPath(entitySht.Prefab, ref path2) ? (string) null : path2;
      case PoolType.InteractionSht:
        InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(this.itemId);
        if (interactionLevelSht == null)
          return (string) null;
        InteractionSht interactionSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionSht>(interactionLevelSht.InteractionID);
        if (interactionSht == null)
          return (string) null;
        string path3 = "";
        return !ResourceSheetMananger.GetPath(interactionSht.Prefab, ref path3) ? (string) null : path3;
      default:
        return "";
    }
  }
}
