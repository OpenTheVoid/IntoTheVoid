// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RandomPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace TPS.Spawner;

public class RandomPool
{
  private static readonly object LockObj = new object();
  private static readonly int MaxLoopCount = 10;

  public static bool PoolToItems<T>(
    T poolSht,
    ref Dictionary<int, int> outDic,
    int allCount = 1,
    int singleCount = 1)
    where T : EERowData
  {
    if ((object) poolSht != null)
    {
      if (outDic == null)
        outDic = new Dictionary<int, int>();
      for (int index = 0; index < allCount; ++index)
      {
        List<LoopItemData> dictData = RandomPool.GetDictData(LoopItemData.ConstructList<T>(poolSht), ref outDic, singleCount);
        if (dictData != null)
          IPool<LoopItemData>.Release(dictData);
      }
      foreach (KeyValuePair<int, int> keyValuePair in outDic)
      {
        double num = (double) keyValuePair.Value / (double) (allCount * singleCount);
      }
    }
    return outDic != null && outDic.Count >= 0;
  }

  public static List<LoopItemData> GetDictData(
    List<LoopItemData> itemList,
    ref Dictionary<int, int> outDic,
    int singleCount = 1)
  {
    lock (RandomPool.LockObj)
    {
      if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) itemList))
        return (List<LoopItemData>) null;
      List<RandomPool.RandomLoopData> randomLoopDataList = IPool<RandomPool.RandomLoopData>.Get();
      RandomPool.RandomLoopData randomLoopData = new RandomPool.RandomLoopData()
      {
        itemList = itemList,
        spawnerCount = singleCount,
        poolType = itemList[0].poolType
      };
      randomLoopDataList.Add(randomLoopData);
      List<RandomPool.RandomLoopData> list1 = IPool<RandomPool.RandomLoopData>.Get();
      List<LoopItemData> dictData = IPool<LoopItemData>.Get();
      for (int index1 = 0; index1 < RandomPool.MaxLoopCount; ++index1)
      {
        List<List<LoopItemData>> list2 = RandomPool.RandomLoopToList(randomLoopDataList);
        list1.Clear();
        foreach (List<LoopItemData> loopItemDataList1 in list2)
        {
          LoopItemData loopItemData1 = loopItemDataList1[0];
          System.Type poolShtType = RandomPool.GetPoolShtType(loopItemData1 != null ? loopItemData1.poolType : PoolType.Null);
          foreach (LoopItemData loopItemData2 in loopItemDataList1)
          {
            LoopItemData t1 = loopItemData2;
            int spawnerCount = t1.spawnerCount;
            if (spawnerCount > 0)
            {
              if (poolShtType != (System.Type) null)
              {
                EERowData eeRowData = Singleton<ExcelDataLoader>.GetInstance().Get(t1.itemId, poolShtType);
                if (eeRowData != null)
                {
                  List<LoopItemData> loopItemDataList2 = LoopItemData.ConstructList<EERowData>(eeRowData);
                  if (loopItemDataList2 != null)
                  {
                    loopItemDataList2.ForEach((Action<LoopItemData>) (loop =>
                    {
                      loop.originUID = t1.originUID;
                      loop.order = t1.order;
                    }));
                    list1.Add(new RandomPool.RandomLoopData()
                    {
                      itemList = loopItemDataList2,
                      spawnerCount = RandomPool.GetPoolSpawnerCount<EERowData>(eeRowData, spawnerCount),
                      poolType = loopItemDataList2[0].poolType
                    });
                  }
                }
                else
                  LogManager.SpawnerLogError($"@策划 检测到同一个Pool的Item类型不同一，type={poolShtType.FullName},itemID={t1.itemId}");
              }
              else
                dictData.Add(t1);
            }
          }
        }
        for (int index2 = 0; index2 < list2.Count; ++index2)
        {
          List<LoopItemData> list3 = list2[index2];
          if (list3 != null)
            IPool<LoopItemData>.Release(list3);
        }
        IPool<List<LoopItemData>>.Release(list2);
        if (list1.Count > 0)
        {
          if (randomLoopDataList != list1)
            IPool<RandomPool.RandomLoopData>.Release(randomLoopDataList);
          randomLoopDataList = list1;
        }
        else
          break;
      }
      int count = list1.Count;
      IPool<RandomPool.RandomLoopData>.Release(list1);
      foreach (LoopItemData loopItemData in dictData)
      {
        if (outDic.ContainsKey(loopItemData.itemId))
        {
          int num = outDic[loopItemData.itemId];
          outDic[loopItemData.itemId] = num + loopItemData.spawnerCount;
        }
        else
          outDic[loopItemData.itemId] = loopItemData.spawnerCount;
      }
      return dictData;
    }
  }

  private static int GetPoolSpawnerCount<T>(T poolSht, int oriCount) where T : EERowData
  {
    return poolSht is ItemPoolSht poolSht1 ? poolSht1.GetItemPoolCount() : oriCount;
  }

  private static System.Type GetPoolShtType(PoolType poolType)
  {
    System.Type poolShtType;
    switch (poolType)
    {
      case PoolType.PoolSht:
        poolShtType = typeof (PoolSht);
        break;
      case PoolType.ItemPoolSht:
        poolShtType = typeof (ItemPoolSht);
        break;
      case PoolType.RoomPoolSht:
        poolShtType = typeof (RoomPoolSht);
        break;
      default:
        poolShtType = (System.Type) null;
        break;
    }
    return poolShtType;
  }

  public static List<List<LoopItemData>> RandomLoopToList(
    List<RandomPool.RandomLoopData> itemDataList)
  {
    List<List<LoopItemData>> list = IPool<List<LoopItemData>>.Get();
    if (itemDataList != null)
    {
      for (int index = 0; index < itemDataList.Count; ++index)
      {
        List<LoopItemData> spawnerItems = RandomPool.GetSpawnerItems<LoopItemData>(itemDataList[index].itemList, count: itemDataList[index].spawnerCount);
        if (spawnerItems != null && spawnerItems.Count > 0)
          list.Add(spawnerItems);
      }
    }
    return list;
  }

  public static List<T> GetSpawnerItems<T>(
    List<T> list,
    bool keepData = true,
    int count = 1,
    bool allowRepeat = true,
    List<int> ignoreItems = null)
    where T : IPool
  {
    if (list == null)
      return (List<T>) null;
    int num1 = 0;
    int num2 = 0;
    foreach (T obj in list)
      num2 += obj.min;
    if (num2 > count)
      return (List<T>) null;
    for (int index = 0; index < list.Count; ++index)
      list[index].spawnerCount = 0;
    if (!keepData)
    {
      for (int index = 0; index < list.Count; ++index)
      {
        T obj = list[index];
        // ISSUE: explicit non-virtual call
        if (ignoreItems == null || !(ignoreItems.Contains(obj.itemId)))
        {
          num1 += Mathf.Max(0, obj.min);
          obj.spawnerCount += Mathf.Max(0, obj.min);
        }
      }
    }
    else
    {
      for (int index = 0; index < list.Count; ++index)
      {
        T obj = list[index];
        // ISSUE: explicit non-virtual call
        if (ignoreItems == null || !(ignoreItems.Contains(obj.itemId)))
        {
          int offsetMinCount = obj.GetOffsetMinCount();
          if (offsetMinCount > 0)
          {
            num1 += offsetMinCount;
            obj.spawnerCount += offsetMinCount;
            obj.hadSpawnerCount += offsetMinCount;
          }
        }
      }
    }
    int num3;
    for (; count - num1 >= 1; num1 += num3)
    {
      Dictionary<int, List<T>> dictionary = DictionaryPool<int, List<T>>.Get();
      num3 = RandomPool.PrivorityFilter<T>(list, keepData, 1, allowRepeat, dictionary, ignoreItems);
      if (dictionary != null)
        LinqExtensions.ForEach<List<T>>((IEnumerable<List<T>>) dictionary.Values, (Action<List<T>>) (x => x?.Clear()));
      dictionary?.Clear();
      DictionaryPool<int, List<T>>.Release(dictionary);
      if (num3 <= 0)
        break;
    }
    List<T> spawnerItems = IPool<T>.Get();
    for (int index = 0; index < list.Count; ++index)
    {
      if (list[index].spawnerCount > 0)
        spawnerItems.Add(list[index]);
    }
    return spawnerItems;
  }

  private static int PrivorityFilter<T>(
    List<T> items,
    bool keepData,
    int needCount,
    bool allowRepeat,
    Dictionary<int, List<T>> dict,
    List<int> ignoreItemList)
    where T : IPool
  {
    foreach (T obj in items)
    {
      // ISSUE: explicit non-virtual call
      if (!obj.IsHasMax(keepData) && (obj.spawnerCount <= 0 || allowRepeat) && (ignoreItemList == null || !(ignoreItemList.Contains(obj.itemId))))
      {
        if (dict.ContainsKey(obj.priority))
          dict[obj.priority].Add(obj);
        else
          dict[obj.priority] = new List<T>() { obj };
      }
    }
    if (dict.Count <= 0)
      return 0;
    int[] numArray = new int[dict.Count];
    int index1 = 0;
    foreach (int key in dict.Keys)
    {
      numArray[index1] = key;
      ++index1;
    }
    LinqExtensions.Sort<int>((IList<int>) numArray, (Comparison<int>) ((t1, t2) =>
    {
      if (t1 == t2)
        return 0;
      return t1 < t2 ? -1 : 1;
    }));
    for (int index2 = 0; index2 < numArray.Length; ++index2)
    {
      T randomWeightedItem = RandomPool.GetRandomWeightedItem<T>(dict[numArray[index2]]);
      if ((object) randomWeightedItem != null)
      {
        int num = Mathf.Clamp(randomWeightedItem.CanSpawnCount(keepData), 0, needCount);
        randomWeightedItem.spawnerCount += num;
        if (keepData)
          randomWeightedItem.hadSpawnerCount += num;
        return num;
      }
    }
    return 0;
  }

  private static T GetRandomWeightedItem<T>(List<T> items) where T : IPool
  {
    if (items == null || items.Count == 0)
      return default (T);
    int num1 = 0;
    T randomWeightedItem;
    for (int index = 0; index < items.Count; ++index)
    {
      randomWeightedItem = items[index];
      if (randomWeightedItem.weight >= 0)
      {
        int num2 = num1;
        randomWeightedItem = items[index];
        int weight = randomWeightedItem.weight;
        num1 = num2 + weight;
      }
    }
    float num3 = UnityEngine.Random.value * (float) num1;
    float num4 = 0.0f;
    for (int index = 0; index < items.Count; ++index)
    {
      randomWeightedItem = items[index];
      if ((double) randomWeightedItem.weight > 0.0)
      {
        double num5 = (double) num4;
        randomWeightedItem = items[index];
        double weight = (double) randomWeightedItem.weight;
        num4 = (float) (num5 + weight);
        if ((double) num3 < (double) num4)
          return items[index];
      }
    }
    randomWeightedItem = default (T);
    return randomWeightedItem;
  }

  public class RandomLoopData
  {
    public List<LoopItemData> itemList;
    public int spawnerCount;
    public PoolType poolType;
  }
}
