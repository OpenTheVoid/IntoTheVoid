// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Editor.ResourceLoadMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Entity;
using GameFramework.ObjectPool;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TPS.RunTime;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace UnityGameFramework.Editor;

public static class ResourceLoadMonitor
{
  private static List<ResourceLoadInfo> s_LoadInfos = new List<ResourceLoadInfo>();
  private static Dictionary<string, AssetBundleInfo> s_BundleInfos = new Dictionary<string, AssetBundleInfo>();
  private static bool s_IsEnabled = false;
  private static int s_MaxRecords = 1000;
  private static Dictionary<int, ResourceLoadInfo> s_InstantiateMap = new Dictionary<int, ResourceLoadInfo>();
  private static int s_CurrentCycleId = 0;
  private static CycleSummary s_CurrentCycle;
  private static readonly List<CycleSummary> s_Cycles = new List<CycleSummary>();

  public static event Action<ResourceLoadInfo> OnResourceLoadStart;

  public static event Action<ResourceLoadInfo> OnResourceLoadComplete;

  public static bool IsEnabled
  {
    get => ResourceLoadMonitor.s_IsEnabled;
    set => ResourceLoadMonitor.s_IsEnabled = value;
  }

  public static int MaxRecords
  {
    get => ResourceLoadMonitor.s_MaxRecords;
    set => ResourceLoadMonitor.s_MaxRecords = Mathf.Max(100, value);
  }

  public static List<ResourceLoadInfo> GetAllLoadInfos()
  {
    return ResourceLoadMonitor.s_LoadInfos.ToList<ResourceLoadInfo>();
  }

  public static List<AssetBundleInfo> GetAllBundleInfos()
  {
    return ResourceLoadMonitor.s_BundleInfos.Values.ToList<AssetBundleInfo>();
  }

  public static ResourceLoadInfo RecordLoadStart(
    string assetName,
    System.Type assetType,
    LoadType loadType,
    LoadMode loadMode)
  {
    if (!ResourceLoadMonitor.s_IsEnabled)
      return (ResourceLoadInfo) null;
    ResourceLoadInfo resourceLoadInfo = new ResourceLoadInfo(assetName, assetType?.Name ?? "Unknown", loadType, loadMode);
    resourceLoadInfo.CycleId = ResourceLoadMonitor.s_CurrentCycle != null ? ResourceLoadMonitor.s_CurrentCycle.CycleId : 0;
    ResourceLoadMonitor.s_LoadInfos.Add(resourceLoadInfo);
    if (ResourceLoadMonitor.s_LoadInfos.Count > ResourceLoadMonitor.s_MaxRecords)
      ResourceLoadMonitor.s_LoadInfos.RemoveAt(0);
    Action<ResourceLoadInfo> resourceLoadStart = ResourceLoadMonitor.OnResourceLoadStart;
    if (resourceLoadStart != null)
      resourceLoadStart(resourceLoadInfo);
    return resourceLoadInfo;
  }

  public static void RecordLoadComplete(
    ResourceLoadInfo loadInfo,
    bool success,
    string errorMessage = null)
  {
    if (!ResourceLoadMonitor.s_IsEnabled || loadInfo == null)
      return;
    loadInfo.EndTime = new DateTime?(DateTime.Now);
    loadInfo.Status = success ? LoadStatus.Success : LoadStatus.Failed;
    loadInfo.ErrorMessage = errorMessage;
    if (!string.IsNullOrEmpty(loadInfo.BundleName) && ResourceLoadMonitor.s_BundleInfos.ContainsKey(loadInfo.BundleName))
    {
      if (success)
        ++ResourceLoadMonitor.s_BundleInfos[loadInfo.BundleName].RefCount;
      loadInfo.BundleRefCount = ResourceLoadMonitor.s_BundleInfos[loadInfo.BundleName].RefCount;
    }
    Action<ResourceLoadInfo> resourceLoadComplete = ResourceLoadMonitor.OnResourceLoadComplete;
    if (resourceLoadComplete == null)
      return;
    resourceLoadComplete(loadInfo);
  }

  private static void UpdateBundleInfo(string bundleName)
  {
    if (string.IsNullOrEmpty(bundleName) || ResourceLoadMonitor.s_BundleInfos.ContainsKey(bundleName))
      return;
    ResourceLoadMonitor.s_BundleInfos[bundleName] = new AssetBundleInfo()
    {
      BundleName = bundleName,
      LoadTime = DateTime.Now,
      RefCount = 0
    };
  }

  public static void Clear()
  {
    ResourceLoadMonitor.s_LoadInfos.Clear();
    ResourceLoadMonitor.s_BundleInfos.Clear();
    ResourceLoadMonitor.s_InstantiateMap.Clear();
    ResourceLoadMonitor.s_Cycles.Clear();
    ResourceLoadMonitor.s_CurrentCycle = (CycleSummary) null;
    ResourceLoadMonitor.s_CurrentCycleId = 0;
  }

  public static ResourceLoadStatistics GetStatistics()
  {
    ResourceLoadStatistics statistics = new ResourceLoadStatistics();
    foreach (ResourceLoadInfo loadInfo in ResourceLoadMonitor.s_LoadInfos)
    {
      ++statistics.TotalCount;
      if (loadInfo.Status == LoadStatus.Success)
        ++statistics.SuccessCount;
      else if (loadInfo.Status == LoadStatus.Failed)
        ++statistics.FailedCount;
      else
        ++statistics.LoadingCount;
      if (loadInfo.LoadMode == LoadMode.Async)
        ++statistics.AsyncCount;
      else
        ++statistics.SyncCount;
      if (loadInfo.LoadType == LoadType.Instantiate)
        ++statistics.InstantiateCount;
      else
        ++statistics.LoadCount;
      statistics.TotalDuration += loadInfo.Duration;
      if ((double) loadInfo.Duration > (double) statistics.MaxDuration)
      {
        statistics.MaxDuration = loadInfo.Duration;
        statistics.SlowestAsset = loadInfo.AssetName;
      }
    }
    statistics.AverageDuration = statistics.TotalCount > 0 ? statistics.TotalDuration / (float) statistics.TotalCount : 0.0f;
    statistics.BundleCount = ResourceLoadMonitor.s_BundleInfos.Count;
    return statistics;
  }

  public static void BeginCycle(string scopeKey)
  {
    ++ResourceLoadMonitor.s_CurrentCycleId;
    ResourceLoadMonitor.s_CurrentCycle = new CycleSummary()
    {
      CycleId = ResourceLoadMonitor.s_CurrentCycleId,
      ScopeKey = scopeKey,
      Start = DateTime.Now,
      StartEntityGroups = ResourceLoadMonitor.CaptureEntityGroupCounts(),
      StartPoolNames = ResourceLoadMonitor.CapturePoolNames(),
      StartPoolDetail = ResourceLoadMonitor.CapturePoolDetails()
    };
  }

  public static void EndCycle()
  {
    if (ResourceLoadMonitor.s_CurrentCycle == null)
      return;
    ResourceLoadMonitor.s_CurrentCycle.End = DateTime.Now;
    ResourceLoadMonitor.s_CurrentCycle.EndEntityGroups = ResourceLoadMonitor.CaptureEntityGroupCounts();
    ResourceLoadMonitor.s_CurrentCycle.EndPoolNames = ResourceLoadMonitor.CapturePoolNames();
    ResourceLoadMonitor.s_CurrentCycle.EndPoolDetail = ResourceLoadMonitor.CapturePoolDetails();
    ResourceLoadMonitor.s_CurrentCycle.LoadInfos = ResourceLoadMonitor.s_LoadInfos.Where<ResourceLoadInfo>((Func<ResourceLoadInfo, bool>) (li => li.CycleId == ResourceLoadMonitor.s_CurrentCycle.CycleId)).ToList<ResourceLoadInfo>();
    Dictionary<PreloadResourceType, HashSet<int>> lastRetainIds = PreloadCoordinator.Instance.GetLastRetainIds();
    Dictionary<PreloadResourceType, HashSet<int>> lastReleaseIds = PreloadCoordinator.Instance.GetLastReleaseIds();
    ResourceLoadMonitor.s_CurrentCycle.RetainIds = ResourceLoadMonitor.ConvertIds(lastRetainIds);
    ResourceLoadMonitor.s_CurrentCycle.ReleaseIds = ResourceLoadMonitor.ConvertIds(lastReleaseIds);
    ResourceLoadMonitor.s_Cycles.Add(ResourceLoadMonitor.s_CurrentCycle);
    ResourceLoadMonitor.s_CurrentCycle = (CycleSummary) null;
  }

  public static List<CycleSummary> GetAllCycles()
  {
    return ResourceLoadMonitor.s_Cycles.ToList<CycleSummary>();
  }

  private static Dictionary<string, int> CaptureEntityGroupCounts()
  {
    Dictionary<string, int> dictionary = new Dictionary<string, int>();
    EntityComponent entity = GameEntry.Entity;
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return dictionary;
    IEntityGroup[] allEntityGroups = entity.GetAllEntityGroups();
    if (allEntityGroups == null)
      return dictionary;
    for (int index = 0; index < allEntityGroups.Length; ++index)
    {
      IEntityGroup ientityGroup = allEntityGroups[index];
      dictionary[ientityGroup.Name] = ientityGroup.EntityCount;
    }
    return dictionary;
  }

  public static List<PoolGroupStat> CapturePoolDetails()
  {
    List<PoolGroupStat> poolGroupStatList = new List<PoolGroupStat>();
    EntityComponent entity = GameEntry.Entity;
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return poolGroupStatList;
    IEntityGroup[] allEntityGroups = entity.GetAllEntityGroups();
    if (allEntityGroups == null)
      return poolGroupStatList;
    for (int index = 0; index < allEntityGroups.Length; ++index)
    {
      IEntityGroup ientityGroup = allEntityGroups[index];
      poolGroupStatList.Add(new PoolGroupStat()
      {
        GroupName = ientityGroup.Name,
        EntityCount = ientityGroup.EntityCount
      });
    }
    return poolGroupStatList;
  }

  private static HashSet<string> CapturePoolNames()
  {
    HashSet<string> stringSet = new HashSet<string>();
    ObjectPoolComponent objectPool = GameEntry.ObjectPool;
    if ((UnityEngine.Object) objectPool == (UnityEngine.Object) null)
      return stringSet;
    ObjectPoolBase[] allObjectPools = objectPool.GetAllObjectPools();
    if (allObjectPools == null)
      return stringSet;
    for (int index = 0; index < allObjectPools.Length; ++index)
      stringSet.Add(allObjectPools[index].ToString());
    return stringSet;
  }

  private static Dictionary<string, HashSet<int>> ConvertIds(
    Dictionary<PreloadResourceType, HashSet<int>> src)
  {
    Dictionary<string, HashSet<int>> dictionary = new Dictionary<string, HashSet<int>>();
    if (src == null)
      return dictionary;
    foreach (KeyValuePair<PreloadResourceType, HashSet<int>> keyValuePair in src)
      dictionary[keyValuePair.Key.ToString()] = new HashSet<int>((IEnumerable<int>) keyValuePair.Value);
    return dictionary;
  }

  public static void ExportCycleToCsv(CycleSummary cycle, string path)
  {
    try
    {
      List<string> contents = new List<string>();
      contents.Add("Scope," + cycle.ScopeKey);
      contents.Add(string.Format("Start,{0:yyyy-MM-dd HH:mm:ss},End,{1:yyyy-MM-dd HH:mm:ss}", (object) cycle.Start, (object) cycle.End));
      contents.Add("Section,Group,StartCount,EndCount,Delta");
      IEnumerable<string> collection = cycle.StartEntityGroups != null ? (IEnumerable<string>) cycle.StartEntityGroups.Keys : (IEnumerable<string>) Array.Empty<string>();
      IEnumerable<string> strings = cycle.EndEntityGroups != null ? (IEnumerable<string>) cycle.EndEntityGroups.Keys : (IEnumerable<string>) Array.Empty<string>();
      HashSet<string> stringSet = new HashSet<string>(collection);
      foreach (string str in strings)
        stringSet.Add(str);
      foreach (string key in stringSet)
      {
        int startEntityGroup = cycle.StartEntityGroups == null || !cycle.StartEntityGroups.ContainsKey(key) ? 0 : cycle.StartEntityGroups[key];
        int endEntityGroup = cycle.EndEntityGroups == null || !cycle.EndEntityGroups.ContainsKey(key) ? 0 : cycle.EndEntityGroups[key];
        contents.Add($"EntityGroup,{key},{startEntityGroup},{endEntityGroup},{endEntityGroup - startEntityGroup}");
      }
      contents.Add("Section,Type,Ids");
      contents.Add("Retain,Effect," + ResourceLoadMonitor.JoinIds(cycle.RetainIds, "Effect"));
      contents.Add("Retain,Entity," + ResourceLoadMonitor.JoinIds(cycle.RetainIds, "Entity"));
      contents.Add("Retain,CommonEntity," + ResourceLoadMonitor.JoinIds(cycle.RetainIds, "CommonEntity"));
      contents.Add("Release,Effect," + ResourceLoadMonitor.JoinIds(cycle.ReleaseIds, "Effect"));
      contents.Add("Release,Entity," + ResourceLoadMonitor.JoinIds(cycle.ReleaseIds, "Entity"));
      contents.Add("Release,CommonEntity," + ResourceLoadMonitor.JoinIds(cycle.ReleaseIds, "CommonEntity"));
      File.WriteAllLines(path, (IEnumerable<string>) contents);
    }
    catch (Exception ex)
    {
    }
  }

  private static string JoinIds(Dictionary<string, HashSet<int>> dict, string key)
  {
    return dict == null || !dict.ContainsKey(key) || dict[key] == null || dict[key].Count == 0 ? "" : string.Join<int>(";", (IEnumerable<int>) dict[key]);
  }

  public static void RegisterInstantiateStart(int serialId, ResourceLoadInfo info)
  {
    if (!ResourceLoadMonitor.s_IsEnabled || info == null)
      return;
    ResourceLoadMonitor.s_InstantiateMap[serialId] = info;
  }

  public static void CompleteInstantiate(int serialId, bool success, string errorMessage = null)
  {
    ResourceLoadInfo loadInfo;
    if (!ResourceLoadMonitor.s_IsEnabled || !ResourceLoadMonitor.s_InstantiateMap.TryGetValue(serialId, out loadInfo))
      return;
    ResourceLoadMonitor.RecordLoadComplete(loadInfo, success, errorMessage);
    ResourceLoadMonitor.s_InstantiateMap.Remove(serialId);
  }
}
