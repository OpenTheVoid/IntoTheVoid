// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicCollection`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Editor;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynamicCollection<T> : DynamicCollectionBase
{
  private Dictionary<DynamicParmasKey, T> dict;
  private Dictionary<DynamicParmasKey, int> refCountDict;
  private Dictionary<DynamicParmasKey, float> lastAccessTimeDict;
  private Dictionary<int, List<DynamicParmasKey>> uidIndex;
  private readonly SortedDictionary<float, List<DynamicParmasKey>> accessTimeIndex = new SortedDictionary<float, List<DynamicParmasKey>>();
  private const float CLEANUP_THRESHOLD = 0.8f;
  private const float LAZY_CLEANUP_INTERVAL = 0.1f;
  private const int LAZY_CLEANUP_BATCH_SIZE = 3;
  private float lastLazyCleanupTime;
  private Queue<DynamicParmasKey> lazyRemovalQueue = new Queue<DynamicParmasKey>();
  private bool lazyCleanupInitialized;

  public DynamicCollection()
  {
    this.dict = new Dictionary<DynamicParmasKey, T>(200);
    this.refCountDict = new Dictionary<DynamicParmasKey, int>(200);
    this.lastAccessTimeDict = new Dictionary<DynamicParmasKey, float>(200);
    this.uidIndex = new Dictionary<int, List<DynamicParmasKey>>(200);
  }

  public void SetLocalParams(int excelID, int hashKey, int uid, object @params)
  {
    this.CheckLazyCleanup();
    DynamicParmasKey key = new DynamicParmasKey(excelID, uid, hashKey);
    this.dict[key] = (T) @params;
    this.refCountDict[key] = 1;
    this.UpdateAccessTime(key, Time.realtimeSinceStartup);
    if (uid != -1)
    {
      List<DynamicParmasKey> dynamicParmasKeyList;
      if (!this.uidIndex.TryGetValue(uid, out dynamicParmasKeyList))
      {
        dynamicParmasKeyList = new List<DynamicParmasKey>(4);
        this.uidIndex[uid] = dynamicParmasKeyList;
      }
      if (!dynamicParmasKeyList.Contains(key))
        dynamicParmasKeyList.Add(key);
    }
    this.CheckCacheSize();
  }

  public T GetParams(int excelID, int hashKey, int uid)
  {
    this.CheckLazyCleanup();
    DynamicParmasKey key = new DynamicParmasKey(excelID, uid, hashKey);
    T obj;
    if (!this.dict.TryGetValue(key, out obj))
      return this.GetLocalParams(excelID, hashKey, uid);
    int num;
    this.refCountDict[key] = !this.refCountDict.TryGetValue(key, out num) ? 1 : num + 1;
    this.UpdateAccessTime(key, Time.realtimeSinceStartup);
    return obj;
  }

  private T GetLocalParams(int excelID, int hashKey, int uid)
  {
    DynamicParmasKey key = new DynamicParmasKey(excelID, -1, hashKey);
    T localParams;
    if (!this.dict.TryGetValue(key, out localParams))
      return this.LoadLocalParams(excelID, hashKey);
    int num;
    this.refCountDict[key] = !this.refCountDict.TryGetValue(key, out num) ? 1 : num + 1;
    this.UpdateAccessTime(key, Time.realtimeSinceStartup);
    return localParams;
  }

  private void CheckCacheSize()
  {
    if ((double) this.dict.Count <= (double) DynamicParamsPool.MAX_CACHE_SIZE * 1.2000000476837158)
      return;
    this.QuickCleanup();
  }

  private void QuickCleanup()
  {
    int num1 = this.dict.Count - (int) ((double) DynamicParamsPool.MAX_CACHE_SIZE * 0.699999988079071);
    int num2 = 0;
    List<DynamicParmasKey> dynamicParmasKeyList = new List<DynamicParmasKey>();
    foreach (KeyValuePair<float, List<DynamicParmasKey>> keyValuePair in this.accessTimeIndex)
    {
      foreach (DynamicParmasKey key in keyValuePair.Value)
      {
        if (num2 < num1)
        {
          int num3;
          if (key.Uid != -1 && (!this.refCountDict.TryGetValue(key, out num3) || num3 < 1))
          {
            dynamicParmasKeyList.Add(key);
            ++num2;
          }
        }
        else
          break;
      }
      if (num2 >= num1)
        break;
    }
    foreach (DynamicParmasKey key in dynamicParmasKeyList)
      this.RemoveKey(key);
  }

  private void CheckLazyCleanup()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) this.lastLazyCleanupTime < 0.10000000149011612)
      return;
    this.lastLazyCleanupTime = realtimeSinceStartup;
    if ((double) this.dict.Count < (double) DynamicParamsPool.MAX_CACHE_SIZE * 0.800000011920929)
    {
      this.lazyCleanupInitialized = false;
      this.lazyRemovalQueue.Clear();
    }
    else
    {
      if (!this.lazyCleanupInitialized)
        this.InitializeLazyCleanup();
      this.PerformLazyCleanup();
    }
  }

  private void InitializeLazyCleanup()
  {
    this.lazyRemovalQueue.Clear();
    int num1 = (int) ((double) this.dict.Count * 0.30000001192092896);
    int num2 = 0;
    foreach (KeyValuePair<float, List<DynamicParmasKey>> keyValuePair in this.accessTimeIndex)
    {
      foreach (DynamicParmasKey key in keyValuePair.Value)
      {
        if (num2 < num1)
        {
          int num3;
          if (key.Uid != -1 && (!this.refCountDict.TryGetValue(key, out num3) || num3 < 1))
          {
            this.lazyRemovalQueue.Enqueue(key);
            ++num2;
          }
        }
        else
          break;
      }
      if (num2 >= num1)
        break;
    }
    this.lazyCleanupInitialized = true;
  }

  private void UpdateAccessTime(DynamicParmasKey key, float newTime)
  {
    float key1;
    List<DynamicParmasKey> dynamicParmasKeyList1;
    if (this.lastAccessTimeDict.TryGetValue(key, out key1) && this.accessTimeIndex.TryGetValue(key1, out dynamicParmasKeyList1))
    {
      dynamicParmasKeyList1.Remove(key);
      if (dynamicParmasKeyList1.Count == 0)
        this.accessTimeIndex.Remove(key1);
    }
    this.lastAccessTimeDict[key] = newTime;
    List<DynamicParmasKey> dynamicParmasKeyList2;
    if (!this.accessTimeIndex.TryGetValue(newTime, out dynamicParmasKeyList2))
    {
      dynamicParmasKeyList2 = new List<DynamicParmasKey>();
      this.accessTimeIndex[newTime] = dynamicParmasKeyList2;
    }
    dynamicParmasKeyList2.Add(key);
  }

  private void PerformLazyCleanup()
  {
    int num1 = 0;
    while (this.lazyRemovalQueue.Count > 0 && num1 < 3)
    {
      DynamicParmasKey key = this.lazyRemovalQueue.Dequeue();
      int num2;
      if (!this.refCountDict.TryGetValue(key, out num2) || num2 < 1)
      {
        this.RemoveKey(key);
        ++num1;
      }
    }
    if (this.lazyRemovalQueue.Count != 0)
      return;
    this.lazyCleanupInitialized = false;
  }

  private void RemoveKey(DynamicParmasKey key)
  {
    this.dict.Remove(key);
    this.refCountDict.Remove(key);
    float key1;
    if (this.lastAccessTimeDict.TryGetValue(key, out key1))
    {
      this.lastAccessTimeDict.Remove(key);
      List<DynamicParmasKey> dynamicParmasKeyList;
      if (this.accessTimeIndex.TryGetValue(key1, out dynamicParmasKeyList))
      {
        dynamicParmasKeyList.Remove(key);
        if (dynamicParmasKeyList.Count == 0)
          this.accessTimeIndex.Remove(key1);
      }
    }
    List<DynamicParmasKey> dynamicParmasKeyList1;
    if (!this.uidIndex.TryGetValue(key.Uid, out dynamicParmasKeyList1))
      return;
    dynamicParmasKeyList1.Remove(key);
    if (dynamicParmasKeyList1.Count != 0)
      return;
    this.uidIndex.Remove(key.Uid);
  }

  public override void ReleaseEntityParams(int uid)
  {
    List<DynamicParmasKey> collection;
    if (uid <= 0 || !this.uidIndex.TryGetValue(uid, out collection) || collection.Count == 0)
      return;
    foreach (DynamicParmasKey key in new List<DynamicParmasKey>((IEnumerable<DynamicParmasKey>) collection))
      this.RemoveKey(key);
  }

  public override void CleanupBattleParams()
  {
    foreach (DynamicParmasKey key in this.dict.Keys.Where<DynamicParmasKey>((Func<DynamicParmasKey, bool>) (k => k.Uid != -1)).ToList<DynamicParmasKey>())
      this.RemoveKey(key);
  }

  public T LoadLocalParams(int excelID, int hashKey)
  {
    if (this.EntityFirstID == -1)
      this.EntityFirstID = Singleton<ExcelDataLoader>.GetInstance().GetList<EntitySht>()[0].ID;
    if (this.BuffFirstID == -1)
      this.BuffFirstID = Singleton<ExcelDataLoader>.GetInstance().GetList<BuffSht>()[0].ID;
    if (excelID == 0)
    {
      LogManager.LogError($"@策划 动态参数丢失 @excelId: {excelID}  @hashKey: {hashKey} ");
      return default (T);
    }
    string empty = string.Empty;
    VariableData variableData = ResourceManager.LoadAssetSync<VariableData>(excelID < this.EntityFirstID ? (excelID < this.BuffFirstID ? GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{0}.asset", excelID) : GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/BuffDynVar/BuffDynVar_{0}.asset", excelID)) : GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/EntityDynVar/EntityDynVar_{0}.asset", excelID));
    DynamicParamsPool.LoadDynVars(variableData);
    ResourceManager.UnloadAsset((object) variableData);
    T obj;
    return this.dict.TryGetValue(new DynamicParmasKey(excelID, -1, hashKey), out obj) ? obj : default (T);
  }

  public override void Clear()
  {
    this.dict.Clear();
    this.refCountDict.Clear();
    this.lastAccessTimeDict.Clear();
    this.uidIndex.Clear();
    this.accessTimeIndex.Clear();
    this.lazyRemovalQueue.Clear();
    this.lazyCleanupInitialized = false;
    this.lastLazyCleanupTime = 0.0f;
  }

  public override string Log(int excelID, int uid) => string.Empty;
}
