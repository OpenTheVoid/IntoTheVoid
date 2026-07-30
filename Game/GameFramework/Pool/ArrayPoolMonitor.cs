// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.ArrayPoolMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace GameFramework.Pool;

public static class ArrayPoolMonitor
{
  private static readonly ConcurrentDictionary<Type, ArrayPoolStats> _poolStats = new ConcurrentDictionary<Type, ArrayPoolStats>();
  private static readonly ConcurrentDictionary<int, ArrayAllocationInfo> _activeArrays = new ConcurrentDictionary<int, ArrayAllocationInfo>();

  public static bool EnableMonitoring { get; set; } = false;

  public static bool EnableStackTrace { get; set; } = false;

  public static IReadOnlyDictionary<Type, ArrayPoolStats> PoolStats
  {
    get => (IReadOnlyDictionary<Type, ArrayPoolStats>) ArrayPoolMonitor._poolStats;
  }

  public static IReadOnlyDictionary<int, ArrayAllocationInfo> ActiveArrays
  {
    get => (IReadOnlyDictionary<int, ArrayAllocationInfo>) ArrayPoolMonitor._activeArrays;
  }

  public static void RecordRent<T>(T[] array, int requestedLength, int bucketIndex = -1)
  {
    if (!ArrayPoolMonitor.EnableMonitoring)
      return;
    Type type = typeof (T);
    ArrayPoolStats orAdd = ArrayPoolMonitor._poolStats.GetOrAdd(type, (Func<Type, ArrayPoolStats>) (_ => new ArrayPoolStats()
    {
      typeName = type.Name
    }));
    lock (orAdd)
    {
      ++orAdd.totalRented;
      ++orAdd.currentRented;
      if (bucketIndex >= 0)
      {
        if (!orAdd.bucketStats.ContainsKey(bucketIndex))
          orAdd.bucketStats[bucketIndex] = new BucketStats()
          {
            bufferLength = array.Length
          };
        ++orAdd.bucketStats[bucketIndex].totalRented;
      }
    }
    ArrayAllocationInfo arrayAllocationInfo = new ArrayAllocationInfo()
    {
      arrayHashCode = array.GetHashCode(),
      length = array.Length,
      rentTime = DateTime.Now,
      stackTrace = ArrayPoolMonitor.EnableStackTrace ? Environment.StackTrace : (string) null,
      isReturned = false
    };
    ArrayPoolMonitor._activeArrays[array.GetHashCode()] = arrayAllocationInfo;
    lock (orAdd)
      orAdd.activeAllocations.Add(arrayAllocationInfo);
  }

  public static void RecordReturn<T>(T[] array, int bucketIndex = -1)
  {
    if (!ArrayPoolMonitor.EnableMonitoring)
      return;
    Type type = typeof (T);
    ArrayPoolStats orAdd = ArrayPoolMonitor._poolStats.GetOrAdd(type, (Func<Type, ArrayPoolStats>) (_ => new ArrayPoolStats()
    {
      typeName = type.Name
    }));
    lock (orAdd)
    {
      ++orAdd.totalReturned;
      --orAdd.currentRented;
      if (bucketIndex >= 0)
      {
        if (orAdd.bucketStats.ContainsKey(bucketIndex))
          ++orAdd.bucketStats[bucketIndex].totalReturned;
      }
    }
    int hashCode = array.GetHashCode();
    ArrayAllocationInfo arrayAllocationInfo;
    if (!ArrayPoolMonitor._activeArrays.TryRemove(hashCode, out arrayAllocationInfo))
      return;
    arrayAllocationInfo.isReturned = true;
    lock (orAdd)
      orAdd.activeAllocations.RemoveAll((Predicate<ArrayAllocationInfo>) (a => a.arrayHashCode == hashCode));
  }

  public static void RecordAllocation<T>(T[] array, int bucketIndex = -1)
  {
    if (!ArrayPoolMonitor.EnableMonitoring)
      return;
    Type type = typeof (T);
    ArrayPoolStats orAdd = ArrayPoolMonitor._poolStats.GetOrAdd(type, (Func<Type, ArrayPoolStats>) (_ => new ArrayPoolStats()
    {
      typeName = type.Name
    }));
    lock (orAdd)
    {
      ++orAdd.totalAllocated;
      if (bucketIndex < 0 || !orAdd.bucketStats.ContainsKey(bucketIndex))
        return;
      ++orAdd.bucketStats[bucketIndex].totalAllocated;
    }
  }

  public static void UpdateBucketInfo<T>(
    int bucketIndex,
    int bufferLength,
    int currentCount,
    int maxCapacity)
  {
    if (!ArrayPoolMonitor.EnableMonitoring)
      return;
    Type type = typeof (T);
    ArrayPoolStats orAdd = ArrayPoolMonitor._poolStats.GetOrAdd(type, (Func<Type, ArrayPoolStats>) (_ => new ArrayPoolStats()
    {
      typeName = type.Name
    }));
    lock (orAdd)
    {
      if (!orAdd.bucketStats.ContainsKey(bucketIndex))
        orAdd.bucketStats[bucketIndex] = new BucketStats();
      BucketStats bucketStat = orAdd.bucketStats[bucketIndex];
      bucketStat.bufferLength = bufferLength;
      bucketStat.currentCount = currentCount;
      bucketStat.maxCapacity = maxCapacity;
    }
  }

  public static void Reset()
  {
    ArrayPoolMonitor._poolStats.Clear();
    ArrayPoolMonitor._activeArrays.Clear();
  }

  public static List<ArrayAllocationInfo> GetLeakedArrays(TimeSpan olderThan)
  {
    List<ArrayAllocationInfo> leakedArrays = new List<ArrayAllocationInfo>();
    DateTime dateTime = DateTime.Now - olderThan;
    foreach (ArrayAllocationInfo arrayAllocationInfo in (IEnumerable<ArrayAllocationInfo>) ArrayPoolMonitor._activeArrays.Values)
    {
      if (arrayAllocationInfo.rentTime < dateTime && !arrayAllocationInfo.isReturned)
        leakedArrays.Add(arrayAllocationInfo);
    }
    return leakedArrays;
  }
}
