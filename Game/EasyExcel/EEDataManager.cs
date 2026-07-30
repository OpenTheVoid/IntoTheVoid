// Decompiled with JetBrains decompiler
// Type: EasyExcel.EEDataManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace EasyExcel;

public class EEDataManager
{
  private readonly IEEDataLoader dataLoader;
  private readonly Dictionary<System.Type, Dictionary<int, EERowData>> dataCollectionDictInt = new Dictionary<System.Type, Dictionary<int, EERowData>>();
  private readonly Dictionary<System.Type, Dictionary<string, EERowData>> dataCollectionDictStr = new Dictionary<System.Type, Dictionary<string, EERowData>>();
  private readonly Dictionary<System.Type, object> typedCache = new Dictionary<System.Type, object>();
  private readonly Dictionary<System.Type, List<EERowData>> cache = new Dictionary<System.Type, List<EERowData>>();
  private readonly HashSet<System.Type> cacheInitialized = new HashSet<System.Type>();
  private readonly HashSet<System.Type> loadedCollectionTypes = new HashSet<System.Type>();
  private readonly Dictionary<System.Type, System.Type> allTypes = new Dictionary<System.Type, System.Type>();
  private Assembly mainAssembly;
  private readonly Dictionary<System.Type, float> lastAccessTime = new Dictionary<System.Type, float>();
  private readonly Dictionary<System.Type, int> accessCount = new Dictionary<System.Type, int>();
  private int maxCachedTables = 20;
  private float lastCleanupTime;
  private float cleanupInterval = 180f;
  private readonly HashSet<System.Type> frameAccessedTypes = new HashSet<System.Type>();
  private int lastUpdateFrame = -1;
  private bool needsCleanupCheck;

  public void SetMaxCachedTables(int count) => this.maxCachedTables = Mathf.Max(5, count);

  public void SetCleanupInterval(float seconds) => this.cleanupInterval = Mathf.Max(60f, seconds);

  public EEDataManager(IEEDataLoader _dataLoader = null)
  {
    this.dataLoader = _dataLoader ?? (IEEDataLoader) new ExcelDataLoader.DataLoaderABRes();
  }

  public void Init()
  {
    this.mainAssembly = EEUtility.GetSourceAssembly();
    foreach (System.Type type in ((IEnumerable<System.Type>) this.mainAssembly.GetTypes()).Where<System.Type>((Func<System.Type, bool>) (t => t.IsSubclassOf(typeof (EERowDataCollection)))).ToList<System.Type>())
      this.allTypes.Add(EEDataManager.GetRowDataClassType(this.mainAssembly, this.GetExcelFileNameFromCollectionType(type), type), type);
    Singleton<ExcelDataLoader>.GetInstance().Get<DataTableVersionSht>(1);
  }

  public T Get<T>(int key) where T : EERowData
  {
    this.EnsureDataLoaded<T>();
    return this.Get(key, typeof (T)) as T;
  }

  public T Get<T>(string key) where T : EERowData
  {
    this.EnsureDataLoaded<T>();
    return this.Get(key, typeof (T)) as T;
  }

  public EERowData Get(int key, System.Type type)
  {
    this.EnsureDataLoaded(type);
    Dictionary<int, EERowData> dictionary;
    this.dataCollectionDictInt.TryGetValue(type, out dictionary);
    if (dictionary == null)
      return (EERowData) null;
    EERowData eeRowData;
    dictionary.TryGetValue(key, out eeRowData);
    return eeRowData;
  }

  public EERowData Get(string key, System.Type type)
  {
    this.EnsureDataLoaded(type);
    Dictionary<string, EERowData> dictionary;
    this.dataCollectionDictStr.TryGetValue(type, out dictionary);
    if (dictionary == null)
      return (EERowData) null;
    EERowData eeRowData;
    dictionary.TryGetValue(key, out eeRowData);
    return eeRowData;
  }

  public List<T> GetList<T>() where T : EERowData
  {
    this.EnsureDataLoaded<T>();
    System.Type type = typeof (T);
    this.UpdateAccessInfoOptimized(type);
    object list;
    if (this.typedCache.TryGetValue(type, out list))
      return (List<T>) list;
    if (!this.cacheInitialized.Contains(type))
      this.InitializeCache<T>(type);
    return this.typedCache.TryGetValue(type, out list) ? (List<T>) list : (List<T>) null;
  }

  private void InitializeCache<T>(System.Type type) where T : EERowData
  {
    Dictionary<int, EERowData> dictionary1;
    if (this.dataCollectionDictInt.TryGetValue(type, out dictionary1) && dictionary1 != null && dictionary1.Count > 0)
    {
      List<T> objList = new List<T>(dictionary1.Count);
      foreach (EERowData eeRowData in dictionary1.Values)
        objList.Add((T) eeRowData);
      this.typedCache[type] = (object) objList;
      List<EERowData> eeRowDataList = new List<EERowData>((IEnumerable<EERowData>) dictionary1.Values);
      this.cache[type] = eeRowDataList;
      this.cacheInitialized.Add(type);
    }
    else
    {
      Dictionary<string, EERowData> dictionary2;
      if (this.dataCollectionDictStr.TryGetValue(type, out dictionary2) && dictionary2 != null && dictionary2.Count > 0)
      {
        List<T> objList = new List<T>(dictionary2.Count);
        foreach (EERowData eeRowData in dictionary2.Values)
          objList.Add((T) eeRowData);
        this.typedCache[type] = (object) objList;
        List<EERowData> eeRowDataList = new List<EERowData>((IEnumerable<EERowData>) dictionary2.Values);
        this.cache[type] = eeRowDataList;
        this.cacheInitialized.Add(type);
      }
      else
        this.cacheInitialized.Add(type);
    }
  }

  public List<EERowData> GetList(System.Type type)
  {
    this.EnsureDataLoaded(type);
    this.UpdateAccessInfoOptimized(type);
    List<EERowData> list1;
    if (this.cache.TryGetValue(type, out list1))
      return list1;
    Dictionary<int, EERowData> dictionary1;
    if (this.dataCollectionDictInt.TryGetValue(type, out dictionary1) && dictionary1 != null)
    {
      List<EERowData> list2 = new List<EERowData>((IEnumerable<EERowData>) dictionary1.Values);
      this.cache[type] = list2;
      return list2;
    }
    Dictionary<string, EERowData> dictionary2;
    if (!this.dataCollectionDictStr.TryGetValue(type, out dictionary2) || dictionary2 == null)
      return (List<EERowData>) null;
    List<EERowData> list3 = new List<EERowData>((IEnumerable<EERowData>) dictionary2.Values);
    this.cache[type] = list3;
    return list3;
  }

  private void EnsureDataLoaded<T>() where T : EERowData => this.EnsureDataLoaded(typeof (T));

  private void EnsureDataLoaded(System.Type rowDataType)
  {
    this.CheckFrameReset();
    if (this.dataCollectionDictInt.ContainsKey(rowDataType) || this.dataCollectionDictStr.ContainsKey(rowDataType))
    {
      if (this.frameAccessedTypes.Contains(rowDataType))
        return;
      this.UpdateAccessInfoOptimized(rowDataType);
      this.frameAccessedTypes.Add(rowDataType);
    }
    else if (this.allTypes.ContainsKey(rowDataType))
    {
      this.LoadDataCollection(this.mainAssembly, this.allTypes[rowDataType]);
      this.lastAccessTime[rowDataType] = Time.realtimeSinceStartup;
      this.accessCount[rowDataType] = 1;
      this.frameAccessedTypes.Add(rowDataType);
    }
    else
      EELog.LogWarning("找不到对应的数据集合类型: " + rowDataType.Name);
  }

  private void CheckFrameReset()
  {
    int frameCount = Time.frameCount;
    if (frameCount == this.lastUpdateFrame)
      return;
    this.frameAccessedTypes.Clear();
    this.lastUpdateFrame = frameCount;
    if (!this.needsCleanupCheck)
      return;
    this.CheckCleanupCache();
    this.needsCleanupCheck = false;
  }

  private void UpdateAccessInfoOptimized(System.Type type)
  {
    this.lastAccessTime[type] = Time.realtimeSinceStartup;
    int num;
    this.accessCount[type] = !this.accessCount.TryGetValue(type, out num) ? 1 : num + 1;
    this.needsCleanupCheck = true;
  }

  private void CheckCleanupCache()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) this.lastCleanupTime <= (double) this.cleanupInterval)
      return;
    this.CleanupUnusedCache();
    this.lastCleanupTime = realtimeSinceStartup;
  }

  public void ForceCleanupUnusedCache() => this.CleanupUnusedCache();

  private void CleanupUnusedCache()
  {
    if (this.dataCollectionDictInt.Count + this.dataCollectionDictStr.Count <= this.maxCachedTables)
      return;
    int num1 = this.dataCollectionDictInt.Count + this.dataCollectionDictStr.Count - this.maxCachedTables;
    if (num1 <= 0)
      return;
    List<System.Type> list = this.lastAccessTime.OrderBy<KeyValuePair<System.Type, float>, float>((Func<KeyValuePair<System.Type, float>, float>) (kv => kv.Value)).Select<KeyValuePair<System.Type, float>, System.Type>((Func<KeyValuePair<System.Type, float>, System.Type>) (kv => kv.Key)).ToList<System.Type>();
    int num2 = 0;
    foreach (System.Type type in list)
    {
      if ((double) Time.realtimeSinceStartup - (double) this.lastAccessTime[type] >= 60.0)
      {
        int num3;
        if (this.accessCount.TryGetValue(type, out num3) && num3 > 10)
        {
          this.accessCount[type] = num3 / 2;
        }
        else
        {
          this.RemoveCacheForType(type);
          ++num2;
          if (num2 >= num1)
            break;
        }
      }
    }
    EELog.Log($"清理了 {num2} 个未使用的表格缓存");
  }

  private void RemoveCacheForType(System.Type type)
  {
    this.typedCache.Remove(type);
    this.cache.Remove(type);
    this.cacheInitialized.Remove(type);
    this.dataCollectionDictInt.Remove(type);
    this.dataCollectionDictStr.Remove(type);
    this.lastAccessTime.Remove(type);
    this.accessCount.Remove(type);
    System.Type type1;
    if (!this.allTypes.TryGetValue(type, out type1))
      return;
    this.loadedCollectionTypes.Remove(type1);
  }

  private string GetExcelFileNameFromCollectionType(System.Type dataCollectionType)
  {
    return dataCollectionType.Name;
  }

  private void LoadDataCollection(Assembly assembly, System.Type dataCollectionType)
  {
    if (this.loadedCollectionTypes.Contains(dataCollectionType))
      return;
    try
    {
      this.ParseOneDataCollection(assembly, dataCollectionType);
      this.loadedCollectionTypes.Add(dataCollectionType);
    }
    catch (Exception ex)
    {
      EELog.LogError($"加载数据集合失败: {dataCollectionType.Name}, 错误: {ex}");
    }
  }

  public void ClearCache()
  {
    this.dataCollectionDictInt.Clear();
    this.dataCollectionDictStr.Clear();
    this.loadedCollectionTypes.Clear();
    this.cache.Clear();
    this.typedCache.Clear();
    this.cacheInitialized.Clear();
    this.lastAccessTime.Clear();
    this.accessCount.Clear();
    this.lastCleanupTime = Time.realtimeSinceStartup;
  }

  public void Load()
  {
    this.ClearCache();
    Assembly sourceAssembly = EEUtility.GetSourceAssembly();
    foreach (System.Type dataCollectionType in ((IEnumerable<System.Type>) sourceAssembly.GetTypes()).Where<System.Type>((Func<System.Type, bool>) (t => t.IsSubclassOf(typeof (EERowDataCollection)))))
      this.ParseOneDataCollection(sourceAssembly, dataCollectionType);
    EELog.Log($"{this.dataCollectionDictInt.Count + this.dataCollectionDictStr.Count} tables loaded.");
  }

  private void ParseOneDataCollection(Assembly assembly, System.Type dataCollectionType)
  {
    try
    {
      string name = dataCollectionType.Name;
      EERowDataCollection collection = this.dataLoader.Load(name);
      if ((UnityEngine.Object) collection == (UnityEngine.Object) null)
      {
        EELog.LogError("EEDataManager: Load asset error, sheet name " + name);
      }
      else
      {
        collection.OnAfterSerialized();
        this.InternStringFields(collection);
        System.Type rowDataClassType = EEDataManager.GetRowDataClassType(assembly, collection.ExcelFileName, dataCollectionType);
        FieldInfo rowDataKeyField = EEUtility.GetRowDataKeyField(rowDataClassType);
        if (rowDataKeyField == (FieldInfo) null)
        {
          EELog.LogError("EEDataManager: Cannot find Key field in sheet " + name);
        }
        else
        {
          System.Type fieldType = rowDataKeyField.FieldType;
          if (fieldType == typeof (int))
          {
            Dictionary<int, EERowData> dictionary = new Dictionary<int, EERowData>();
            for (int index = 0; index < collection.GetDataCount(); ++index)
            {
              EERowData data = collection.GetData(index);
              int key = (int) rowDataKeyField.GetValue((object) data);
              dictionary.Add(key, data);
            }
            this.dataCollectionDictInt[rowDataClassType] = dictionary;
            this.loadedCollectionTypes.Add(dataCollectionType);
          }
          else if (fieldType == typeof (string))
          {
            Dictionary<string, EERowData> dictionary = new Dictionary<string, EERowData>();
            for (int index = 0; index < collection.GetDataCount(); ++index)
            {
              EERowData data = collection.GetData(index);
              string key = (string) rowDataKeyField.GetValue((object) data);
              dictionary.Add(key, data);
            }
            this.dataCollectionDictStr[rowDataClassType] = dictionary;
            this.loadedCollectionTypes.Add(dataCollectionType);
          }
          else
            EELog.LogError($"Load {dataCollectionType.Name} failed. There is no valid Key field in ");
          this.dataLoader.Release(collection);
        }
      }
    }
    catch (Exception ex)
    {
      EELog.LogError($"{dataCollectionType.Name}出错 {ex.ToString()}");
    }
  }

  private static System.Type GetRowDataClassType(
    Assembly assembly,
    string excelFileName,
    System.Type sheetClassType)
  {
    string withoutExtension = Path.GetFileNameWithoutExtension(excelFileName);
    string sheetName = EEDataManager.GetSheetName(sheetClassType);
    return assembly.GetType(EESettings.Current.GetRowDataClassName(withoutExtension, sheetName, true));
  }

  private static string GetSheetName(System.Type sheetClassType)
  {
    return EESettings.Current.GetSheetName(sheetClassType);
  }

  private void InternStringFields(EERowDataCollection collection)
  {
  }

  private void InternStringField(
    EERowData rowData,
    FieldInfo field,
    Dictionary<string, string> stringCache)
  {
    string str1 = field.GetValue((object) rowData) as string;
    if (string.IsNullOrEmpty(str1))
      return;
    string str2;
    if (!stringCache.TryGetValue(str1, out str2))
    {
      str2 = string.Intern(str1);
      stringCache[str1] = str2;
    }
    field.SetValue((object) rowData, (object) str2);
  }

  private void InternStringArray(
    EERowData rowData,
    FieldInfo field,
    Dictionary<string, string> stringCache)
  {
    if (!(field.GetValue((object) rowData) is string[] strArray))
      return;
    for (int index = 0; index < strArray.Length; ++index)
    {
      if (!string.IsNullOrEmpty(strArray[index]))
      {
        string str;
        if (!stringCache.TryGetValue(strArray[index], out str))
        {
          str = string.Intern(strArray[index]);
          stringCache[strArray[index]] = str;
        }
        strArray[index] = str;
      }
    }
  }

  private void InternStringList(
    EERowData rowData,
    FieldInfo field,
    Dictionary<string, string> stringCache)
  {
    if (!(field.GetValue((object) rowData) is List<string> stringList))
      return;
    for (int index = 0; index < stringList.Count; ++index)
    {
      if (!string.IsNullOrEmpty(stringList[index]))
      {
        string str;
        if (!stringCache.TryGetValue(stringList[index], out str))
        {
          str = string.Intern(stringList[index]);
          stringCache[stringList[index]] = str;
        }
        stringList[index] = str;
      }
    }
  }
}
