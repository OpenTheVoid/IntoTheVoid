// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitManagerExpand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class BeUnitManagerExpand
{
  public static void ForceClean<T1, T2>(this BeUnitManager<T1, T2> manager, int deadLimit = 2147483647 /*0x7FFFFFFF*/)
    where T1 : BeUnit
    where T2 : class, new()
  {
    List<int> deadUnit = manager.GetDeadUnit();
    IReadOnlyList<T1> allUnit = manager.GetAllUnit();
    int count = ((IReadOnlyCollection<T1>) allUnit).Count;
    List<int> destroyUnit = manager.GetDestroyUnit();
    Dictionary<int, T1> allUnitDic = manager.GetAllUnitDic();
    List<T1> releaseList = manager.GetReleaseList();
    int num1 = 0;
    for (int index = 0; index < count; ++index)
    {
      T1 obj = allUnit[index];
      if ((object) obj != null && obj.IsDead && !obj.IsDemiDead && !deadUnit.Contains(obj.UID))
      {
        ++num1;
        if (num1 <= deadLimit)
        {
          try
          {
            obj.DeadProgress();
            deadUnit.Add(obj.UID);
          }
          catch (Exception ex)
          {
            LogManager.LogError($"执行 DeadProgress 时发生异常，单位ID: {obj.ExcelID}, 异常: {ex.Message}\n{ex.StackTrace}");
            if (!deadUnit.Contains(obj.UID))
              deadUnit.Add(obj.UID);
          }
        }
      }
    }
    for (int index = deadUnit.Count - 1; index >= 0; --index)
    {
      destroyUnit.Add(deadUnit[index]);
      deadUnit.RemoveAt(index);
    }
    if (allUnitDic != null)
    {
      for (int index = 0; index < destroyUnit.Count; ++index)
      {
        int key = destroyUnit[index];
        T1 unit;
        if (allUnitDic.TryGetValue(key, out unit))
        {
          if ((object) unit != null)
          {
            try
            {
              unit.OnDestroy();
            }
            catch (Exception ex)
            {
              LogManager.LogError($"执行 OnDestroy 时发生异常，单位ID: {unit.ExcelID}, 异常: {ex.Message}\n{ex.StackTrace}");
            }
            manager.RemoveUnit(unit);
            releaseList.Add(unit);
          }
        }
      }
    }
    int num2 = 0;
    for (int index = releaseList.Count - 1; index >= 0 && num2 < 3; --index)
    {
      releaseList[index].SelfRelease();
      releaseList.RemoveAt(index);
      ++num2;
    }
    destroyUnit.Clear();
  }

  public static void Clean<T1, T2>(this BeUnitManager<T1, T2> manager, int deadLimit = 2147483647 /*0x7FFFFFFF*/)
    where T1 : BeUnit
    where T2 : class, new()
  {
    List<int> deadUnit = manager.GetDeadUnit();
    IReadOnlyList<T1> allUnit = manager.GetAllUnit();
    int count = ((IReadOnlyCollection<T1>) allUnit).Count;
    List<float> deadUnitTimer = manager.GetDeadUnitTimer();
    List<int> destroyUnit = manager.GetDestroyUnit();
    Dictionary<int, T1> allUnitDic = manager.GetAllUnitDic();
    List<T1> releaseList = manager.GetReleaseList();
    List<float> destroyUnitTimer = manager.GetDestroyUnitTimer();
    int num1 = 0;
    for (int index = 0; index < count; ++index)
    {
      T1 obj = allUnit[index];
      if ((object) obj != null && obj.IsDead && !obj.IsDemiDead && !deadUnit.Contains(obj.UID))
      {
        ++num1;
        if (num1 <= deadLimit)
        {
          try
          {
            obj.DeadProgress();
            deadUnit.Add(obj.UID);
            deadUnitTimer.Add(obj.GetDestroyTimer());
          }
          catch (Exception ex)
          {
            LogManager.LogError($"执行 DeadProgress 时发生异常，单位ID: {obj.ExcelID}, 异常: {ex.Message}\n{ex.StackTrace}");
            if (!deadUnit.Contains(obj.UID))
            {
              deadUnit.Add(obj.UID);
              deadUnitTimer.Add(0.1f);
            }
          }
        }
      }
    }
    float deltaTime = Time.deltaTime;
    for (int index = deadUnitTimer.Count - 1; index >= 0; --index)
    {
      deadUnitTimer[index] -= deltaTime;
      if ((double) deadUnitTimer[index] <= 0.0)
      {
        destroyUnit.Add(deadUnit[index]);
        deadUnitTimer.RemoveAt(index);
        deadUnit.RemoveAt(index);
      }
    }
    if (allUnitDic != null)
    {
      for (int index = 0; index < destroyUnit.Count; ++index)
      {
        int key = destroyUnit[index];
        T1 unit;
        if (allUnitDic.TryGetValue(key, out unit))
        {
          if ((object) unit != null)
          {
            try
            {
              unit.OnDestroy();
            }
            catch (Exception ex)
            {
              LogManager.LogError($"执行 OnDestroy 时发生异常，单位ID: {unit.ExcelID}, 异常: {ex.Message}\n{ex.StackTrace}");
            }
            manager.RemoveUnit(unit);
            destroyUnitTimer.Add(2f);
            releaseList.Add(unit);
          }
        }
      }
    }
    int num2 = 0;
    for (int index = Math.Min(releaseList.Count, destroyUnitTimer.Count) - 1; index >= 0 && num2 < 3; --index)
    {
      float num3 = destroyUnitTimer[index] - deltaTime;
      destroyUnitTimer[index] = num3;
      if ((double) num3 <= 0.0)
      {
        T1 obj = releaseList[index];
        destroyUnitTimer.RemoveAt(index);
        obj.SelfRelease();
        releaseList.RemoveAt(index);
        ++num2;
      }
    }
    destroyUnit.Clear();
  }

  public static void CleanEntity<T1, T2>(this BeUnitManager<T1, T2> manager)
    where T1 : BeUnit
    where T2 : class, new()
  {
    List<int> deadUnit = manager.GetDeadUnit();
    IReadOnlyList<T1> allUnit = manager.GetAllUnit();
    List<float> deadUnitTimer = manager.GetDeadUnitTimer();
    List<int> destroyUnit = manager.GetDestroyUnit();
    Dictionary<int, T1> allUnitDic = manager.GetAllUnitDic();
    List<float> destroyUnitTimer = manager.GetDestroyUnitTimer();
    List<T1> releaseList = manager.GetReleaseList();
    int count = ((IReadOnlyCollection<T1>) allUnit).Count;
    for (int index = 0; index < count; ++index)
    {
      T1 obj = allUnit[index];
      if ((object) obj != null && !destroyUnit.Contains(obj.UID) && obj.needDestroy)
      {
        deadUnit.Add(obj.UID);
        deadUnitTimer.Add(obj.GetDestroyTimer());
      }
    }
    float deltaTime = Time.deltaTime;
    for (int index = deadUnitTimer.Count - 1; index >= 0; --index)
    {
      deadUnitTimer[index] -= deltaTime;
      if ((double) deadUnitTimer[index] <= 0.0)
      {
        destroyUnit.Add(deadUnit[index]);
        deadUnitTimer.RemoveAt(index);
        deadUnit.RemoveAt(index);
      }
    }
    for (int index = 0; index < destroyUnit.Count; ++index)
    {
      int key = destroyUnit[index];
      T1 unit;
      if (allUnitDic != null && allUnitDic.TryGetValue(key, out unit))
      {
        unit.OnDestroy();
        manager.RemoveUnit(unit);
        releaseList.Add(unit);
        destroyUnitTimer.Add(1f);
      }
    }
    destroyUnit.Clear();
    int num1 = 0;
    for (int index = Math.Min(releaseList.Count, destroyUnitTimer.Count) - 1; index >= 0 && num1 < 3; --index)
    {
      float num2 = destroyUnitTimer[index] - deltaTime;
      destroyUnitTimer[index] = num2;
      if ((double) num2 <= 0.0)
      {
        T1 obj = releaseList[index];
        destroyUnitTimer.RemoveAt(index);
        obj.SelfRelease();
        releaseList.RemoveAt(index);
        ++num1;
      }
    }
  }
}
