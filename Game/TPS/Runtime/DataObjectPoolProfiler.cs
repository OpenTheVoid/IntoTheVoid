// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataObjectPoolProfiler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Profiling;

#nullable disable
namespace TPS.RunTime;

public static class DataObjectPoolProfiler
{
  private static readonly Dictionary<string, DataObjectPoolProfiler.PoolStatistics> s_PoolStats = new Dictionary<string, DataObjectPoolProfiler.PoolStatistics>();
  private static readonly ProfilerMarker s_UpdateStatsPerfMarker = new ProfilerMarker("DataObjectPoolProfiler.UpdateStats");
  private static bool s_IsEnabled = false;

  public static bool IsEnabled
  {
    get => DataObjectPoolProfiler.s_IsEnabled;
    set => DataObjectPoolProfiler.s_IsEnabled = value;
  }

  public static void RegisterPool<T>(string poolName, IDataObjectPool<T> pool) where T : class
  {
    if (!DataObjectPoolProfiler.s_IsEnabled)
      return;
    DataObjectPoolProfiler.PoolStatistics poolStatistics;
    if (!DataObjectPoolProfiler.s_PoolStats.TryGetValue(poolName, out poolStatistics))
    {
      poolStatistics = new DataObjectPoolProfiler.PoolStatistics(poolName, typeof (T));
      DataObjectPoolProfiler.s_PoolStats[poolName] = poolStatistics;
    }
    DataObjectPoolProfiler.UpdatePoolStats<T>(poolName, pool);
  }

  public static void RecordObjectCreated<T>(string poolName) where T : class
  {
    DataObjectPoolProfiler.PoolStatistics stats;
    if (!DataObjectPoolProfiler.s_IsEnabled || !DataObjectPoolProfiler.s_PoolStats.TryGetValue(poolName, out stats))
      return;
    ++stats.TotalCreated;
    DataObjectPoolProfiler.UpdateEstimatedMemoryUsage(stats);
  }

  public static void RecordObjectReleased<T>(string poolName) where T : class
  {
    DataObjectPoolProfiler.PoolStatistics poolStatistics;
    if (!DataObjectPoolProfiler.s_IsEnabled || !DataObjectPoolProfiler.s_PoolStats.TryGetValue(poolName, out poolStatistics))
      return;
    ++poolStatistics.TotalReleased;
  }

  public static void UpdatePoolStats<T>(string poolName, IDataObjectPool<T> pool) where T : class
  {
    if (!DataObjectPoolProfiler.s_IsEnabled)
      return;
    using (DataObjectPoolProfiler.s_UpdateStatsPerfMarker.Auto())
    {
      DataObjectPoolProfiler.PoolStatistics stats;
      if (!DataObjectPoolProfiler.s_PoolStats.TryGetValue(poolName, out stats))
        return;
      stats.CurrentCount = pool.Count;
      stats.ActiveCount = pool.CountActive;
      stats.PeakCount = Math.Max(stats.PeakCount, pool.Count);
      stats.PeakActiveCount = Math.Max(stats.PeakActiveCount, pool.CountActive);
      stats.LastUpdated = DateTime.Now;
      DataObjectPoolProfiler.UpdateEstimatedMemoryUsage(stats);
    }
  }

  private static void UpdateEstimatedMemoryUsage(DataObjectPoolProfiler.PoolStatistics stats)
  {
    int num = !(stats.ObjectType == typeof (ConditionsChecker)) ? (!(stats.ObjectType == typeof (CondAndComp)) ? (!(stats.ObjectType == typeof (BuffEventTriggerBase)) ? (!(stats.ObjectType == typeof (EntityEventTriggerBase)) ? (!(stats.ObjectType == typeof (SkillEventTriggerBase)) ? 64 /*0x40*/ : 512 /*0x0200*/) : 512 /*0x0200*/) : 512 /*0x0200*/) : 256 /*0x0100*/) : 128 /*0x80*/;
    stats.EstimatedMemoryUsage = (long) ((stats.CurrentCount + stats.ActiveCount) * num);
  }

  public static List<DataObjectPoolProfiler.PoolStatistics> GetAllPoolStats()
  {
    return DataObjectPoolProfiler.s_PoolStats.Values.ToList<DataObjectPoolProfiler.PoolStatistics>();
  }

  public static DataObjectPoolProfiler.PoolStatistics GetPoolStats(string poolName)
  {
    DataObjectPoolProfiler.PoolStatistics poolStats;
    DataObjectPoolProfiler.s_PoolStats.TryGetValue(poolName, out poolStats);
    return poolStats;
  }

  public static void ResetAllStats() => DataObjectPoolProfiler.s_PoolStats.Clear();

  public static string GenerateReport(bool detailed = false)
  {
    if (!DataObjectPoolProfiler.s_IsEnabled)
      return "DataObjectPoolProfiler is disabled.";
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine("=== DataObjectPool Memory Report ===");
    stringBuilder.AppendLine($"Time: {DateTime.Now}");
    stringBuilder.AppendLine($"Total Pools: {DataObjectPoolProfiler.s_PoolStats.Count}");
    long bytes = 0;
    int num1 = 0;
    int num2 = 0;
    foreach (DataObjectPoolProfiler.PoolStatistics poolStatistics in DataObjectPoolProfiler.s_PoolStats.Values)
    {
      bytes += poolStatistics.EstimatedMemoryUsage;
      num1 += poolStatistics.CurrentCount;
      num2 += poolStatistics.ActiveCount;
    }
    stringBuilder.AppendLine("Total Memory Usage: " + DataObjectPoolProfiler.FormatMemorySize(bytes));
    stringBuilder.AppendLine($"Total Objects: {num1} (Active: {num2})");
    stringBuilder.AppendLine();
    if (detailed)
    {
      stringBuilder.AppendLine("=== Detailed Pool Statistics ===");
      foreach (DataObjectPoolProfiler.PoolStatistics poolStatistics in (IEnumerable<DataObjectPoolProfiler.PoolStatistics>) DataObjectPoolProfiler.s_PoolStats.Values.OrderByDescending<DataObjectPoolProfiler.PoolStatistics, long>((Func<DataObjectPoolProfiler.PoolStatistics, long>) (s => s.EstimatedMemoryUsage)))
      {
        stringBuilder.AppendLine($"Pool: {poolStatistics.PoolName} ({poolStatistics.ObjectType.Name})");
        stringBuilder.AppendLine($"  Current Count: {poolStatistics.CurrentCount}");
        stringBuilder.AppendLine($"  Active Count: {poolStatistics.ActiveCount}");
        stringBuilder.AppendLine($"  Peak Count: {poolStatistics.PeakCount}");
        stringBuilder.AppendLine($"  Peak Active Count: {poolStatistics.PeakActiveCount}");
        stringBuilder.AppendLine($"  Total Created: {poolStatistics.TotalCreated}");
        stringBuilder.AppendLine($"  Total Released: {poolStatistics.TotalReleased}");
        stringBuilder.AppendLine("  Memory Usage: " + DataObjectPoolProfiler.FormatMemorySize(poolStatistics.EstimatedMemoryUsage));
        stringBuilder.AppendLine($"  Last Updated: {poolStatistics.LastUpdated}");
        stringBuilder.AppendLine();
      }
    }
    else
    {
      stringBuilder.AppendLine("=== Pool Summary ===");
      stringBuilder.AppendLine("Pool Name                  | Type                | Count | Active | Memory Usage");
      stringBuilder.AppendLine("---------------------------|---------------------|-------|--------|-------------");
      foreach (DataObjectPoolProfiler.PoolStatistics poolStatistics in (IEnumerable<DataObjectPoolProfiler.PoolStatistics>) DataObjectPoolProfiler.s_PoolStats.Values.OrderByDescending<DataObjectPoolProfiler.PoolStatistics, long>((Func<DataObjectPoolProfiler.PoolStatistics, long>) (s => s.EstimatedMemoryUsage)))
        stringBuilder.AppendLine($"{poolStatistics.PoolName.PadRight(27)} | {poolStatistics.ObjectType.Name.PadRight(21)} | {poolStatistics.CurrentCount.ToString().PadRight(5)} | {poolStatistics.ActiveCount.ToString().PadRight(6)} | {DataObjectPoolProfiler.FormatMemorySize(poolStatistics.EstimatedMemoryUsage)}");
    }
    return stringBuilder.ToString();
  }

  private static string FormatMemorySize(long bytes)
  {
    string[] strArray = new string[4]
    {
      "B",
      "KB",
      "MB",
      "GB"
    };
    int index = 0;
    double num;
    for (num = (double) bytes; num >= 1024.0 && index < strArray.Length - 1; ++index)
      num /= 1024.0;
    return $"{num:F2} {strArray[index]}";
  }

  public static List<string> DetectPotentialLeaks()
  {
    List<string> stringList = new List<string>();
    foreach (DataObjectPoolProfiler.PoolStatistics poolStatistics in DataObjectPoolProfiler.s_PoolStats.Values)
    {
      if (poolStatistics.TotalCreated - poolStatistics.TotalReleased > 100)
        stringList.Add($"Potential leak in {poolStatistics.PoolName}: Created {poolStatistics.TotalCreated}, Released {poolStatistics.TotalReleased}");
      if (poolStatistics.ActiveCount > 1000)
        stringList.Add($"High active count in {poolStatistics.PoolName}: {poolStatistics.ActiveCount} active objects");
    }
    return stringList;
  }

  public class PoolStatistics
  {
    public string PoolName;
    public Type ObjectType;
    public int CurrentCount;
    public int ActiveCount;
    public int PeakCount;
    public int PeakActiveCount;
    public int TotalCreated;
    public int TotalReleased;
    public long EstimatedMemoryUsage;
    public DateTime LastUpdated;

    public PoolStatistics(string poolName, Type objectType)
    {
      this.PoolName = poolName;
      this.ObjectType = objectType;
      this.LastUpdated = DateTime.Now;
    }
  }
}
