// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Entity;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class DataHelper
{
  private static readonly DataObjectPool<ConditionsChecker> s_ConditionsCheckerPool = new DataObjectPool<ConditionsChecker>(20);
  private static readonly DataObjectPool<CondAndComp> s_CondAndCompPool = new DataObjectPool<CondAndComp>(50);
  private static readonly DataObjectPool<BuffEventTriggerBase> s_BuffEventTriggerPool = new DataObjectPool<BuffEventTriggerBase>();
  private static readonly DataObjectPool<EntityEventTriggerBase> s_EntityEventTriggerPool = new DataObjectPool<EntityEventTriggerBase>();
  private static readonly DataObjectPool<SkillEventTriggerBase> s_SkillEventTriggerPool = new DataObjectPool<SkillEventTriggerBase>();
  private static readonly DataObjectPool<BuffEventArgsHelper> s_BuffEventArgsHelperPool = new DataObjectPool<BuffEventArgsHelper>();
  private static readonly DataObjectPool<EntityEventArgsHelper> s_EntityEventArgsHelperPool = new DataObjectPool<EntityEventArgsHelper>();
  public static Dictionary<int, EventTriggerBase> OriginDataDictionary = new Dictionary<int, EventTriggerBase>();

  public static void InitializeProfiler(bool enableProfiler = false)
  {
    DataObjectPoolProfiler.IsEnabled = enableProfiler;
    if (!enableProfiler)
      return;
    DataObjectPoolProfiler.RegisterPool<ConditionsChecker>("ConditionsCheckerPool", (IDataObjectPool<ConditionsChecker>) DataHelper.s_ConditionsCheckerPool);
    DataObjectPoolProfiler.RegisterPool<CondAndComp>("CondAndCompPool", (IDataObjectPool<CondAndComp>) DataHelper.s_CondAndCompPool);
    DataObjectPoolProfiler.RegisterPool<BuffEventTriggerBase>("BuffEventTriggerPool", (IDataObjectPool<BuffEventTriggerBase>) DataHelper.s_BuffEventTriggerPool);
    DataObjectPoolProfiler.RegisterPool<EntityEventTriggerBase>("EntityEventTriggerPool", (IDataObjectPool<EntityEventTriggerBase>) DataHelper.s_EntityEventTriggerPool);
    DataObjectPoolProfiler.RegisterPool<SkillEventTriggerBase>("SkillEventTriggerPool", (IDataObjectPool<SkillEventTriggerBase>) DataHelper.s_SkillEventTriggerPool);
    DataObjectPoolProfiler.RegisterPool<BuffEventArgsHelper>("BuffEventArgsHelperPool", (IDataObjectPool<BuffEventArgsHelper>) DataHelper.s_BuffEventArgsHelperPool);
    DataObjectPoolProfiler.RegisterPool<EntityEventArgsHelper>("EntityEventArgsHelperPool", (IDataObjectPool<EntityEventArgsHelper>) DataHelper.s_EntityEventArgsHelperPool);
  }

  public static void UpdatePoolStats()
  {
    if (!DataObjectPoolProfiler.IsEnabled)
      return;
    DataObjectPoolProfiler.UpdatePoolStats<ConditionsChecker>("ConditionsCheckerPool", (IDataObjectPool<ConditionsChecker>) DataHelper.s_ConditionsCheckerPool);
    DataObjectPoolProfiler.UpdatePoolStats<CondAndComp>("CondAndCompPool", (IDataObjectPool<CondAndComp>) DataHelper.s_CondAndCompPool);
    DataObjectPoolProfiler.UpdatePoolStats<BuffEventTriggerBase>("BuffEventTriggerPool", (IDataObjectPool<BuffEventTriggerBase>) DataHelper.s_BuffEventTriggerPool);
    DataObjectPoolProfiler.UpdatePoolStats<EntityEventTriggerBase>("EntityEventTriggerPool", (IDataObjectPool<EntityEventTriggerBase>) DataHelper.s_EntityEventTriggerPool);
    DataObjectPoolProfiler.UpdatePoolStats<SkillEventTriggerBase>("SkillEventTriggerPool", (IDataObjectPool<SkillEventTriggerBase>) DataHelper.s_SkillEventTriggerPool);
    DataObjectPoolProfiler.UpdatePoolStats<BuffEventArgsHelper>("BuffEventArgsHelperPool", (IDataObjectPool<BuffEventArgsHelper>) DataHelper.s_BuffEventArgsHelperPool);
    DataObjectPoolProfiler.UpdatePoolStats<EntityEventArgsHelper>("EntityEventArgsHelperPool", (IDataObjectPool<EntityEventArgsHelper>) DataHelper.s_EntityEventArgsHelperPool);
  }

  public static string GeneratePoolMemoryReport(bool detailed = false)
  {
    return DataObjectPoolProfiler.GenerateReport(detailed);
  }

  public static List<string> DetectPoolMemoryLeaks()
  {
    return DataObjectPoolProfiler.DetectPotentialLeaks();
  }

  public static void DestroyAll()
  {
    DataHelper.s_ConditionsCheckerPool.OnDestroy();
    DataHelper.s_CondAndCompPool.OnDestroy();
    DataHelper.s_BuffEventTriggerPool.OnDestroy();
    DataHelper.s_EntityEventTriggerPool.OnDestroy();
    DataHelper.s_SkillEventTriggerPool.OnDestroy();
    DataHelper.s_BuffEventArgsHelperPool.OnDestroy();
    DataHelper.s_EntityEventArgsHelperPool.OnDestroy();
  }

  public static void RemoveFromOriginDataDictionary(int excelID)
  {
    EventTriggerBase eventTriggerBase1;
    if (!DataHelper.OriginDataDictionary.TryGetValue(excelID, out eventTriggerBase1))
      return;
    switch (eventTriggerBase1)
    {
      case BuffEventTriggerBase eventTriggerBase2:
        DataHelper.ReleaseBuffEventTrigger(eventTriggerBase2);
        break;
      case EntityEventTriggerBase eventTriggerBase3:
        DataHelper.ReleaseEntityEventTrigger(eventTriggerBase3);
        break;
      case SkillEventTriggerBase eventTriggerBase4:
        DataHelper.ReleaseSkillEventTrigger(eventTriggerBase4);
        break;
    }
    DataHelper.OriginDataDictionary.Remove(excelID);
  }

  public static ConditionsChecker GetConditionsChecker()
  {
    return DataHelper.s_ConditionsCheckerPool.Get();
  }

  public static CondAndComp GetCondAndComp() => DataHelper.s_CondAndCompPool.Get();

  public static BuffEventTriggerBase GetBuffEventTrigger()
  {
    return DataHelper.s_BuffEventTriggerPool.Get();
  }

  public static EntityEventTriggerBase GetEntityEventTrigger()
  {
    return DataHelper.s_EntityEventTriggerPool.Get();
  }

  public static SkillEventTriggerBase GetSkillEventTrigger()
  {
    return DataHelper.s_SkillEventTriggerPool.Get();
  }

  public static BuffEventArgsHelper GetBuffEventArgsHelper()
  {
    return DataHelper.s_BuffEventArgsHelperPool.Get();
  }

  public static EntityEventArgsHelper GetEntityEventArgsHelper()
  {
    return DataHelper.s_EntityEventArgsHelperPool.Get();
  }

  public static void ReleaseConditionsChecker(ConditionsChecker obj)
  {
    if (obj == null)
      return;
    DataHelper.s_ConditionsCheckerPool.Release(obj);
  }

  public static void ReleaseCondAndComp(CondAndComp obj)
  {
    if (obj == null)
      return;
    DataHelper.s_CondAndCompPool.Release(obj);
  }

  public static void ReleaseBuffEventTrigger(BuffEventTriggerBase obj)
  {
    if (obj == null)
      return;
    DataHelper.s_BuffEventTriggerPool.Release(obj);
  }

  public static void ReleaseEntityEventTrigger(EntityEventTriggerBase obj)
  {
    if (obj == null)
      return;
    DataHelper.s_EntityEventTriggerPool.Release(obj);
  }

  public static void ReleaseSkillEventTrigger(SkillEventTriggerBase obj)
  {
    if (obj == null)
      return;
    DataHelper.s_SkillEventTriggerPool.Release(obj);
  }

  public static void ReleaseBuffEventArgsHelper(BuffEventArgsHelper obj)
  {
    if (obj == null)
      return;
    DataHelper.s_BuffEventArgsHelperPool.Release(obj);
  }

  public static void ReleaseEntityEventArgsHelper(EntityEventArgsHelper obj)
  {
    if (obj == null)
      return;
    DataHelper.s_EntityEventArgsHelperPool.Release(obj);
  }

  private static void SaveTpsData(int excelID) => DataHelper.OriginDataDictionary.Remove(excelID);

  public static void ClearOriginDataDictionary()
  {
    if (DataHelper.OriginDataDictionary == null)
      return;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, EventTriggerBase> originData in DataHelper.OriginDataDictionary)
    {
      if (originData.Value != null)
        intList.Add(originData.Key);
    }
    foreach (int key in intList)
      DataHelper.OriginDataDictionary.Remove(key);
  }

  public static void SaveSkillData(int excelID)
  {
    DataHelper.SaveTpsData(excelID);
    List<SkillUnitBase> unitListByExcelId = Singleton<SkillManager>.GetInstance().GetUnitListByExcelID(excelID);
    if (unitListByExcelId == null)
      return;
    foreach (SkillUnitBase skillUnitBase in unitListByExcelId)
      skillUnitBase.SaveTpsData();
  }

  public static void SaveEntityData(int excelID)
  {
    DataHelper.SaveTpsData(excelID);
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(excelID);
    if (unitListByExcelId == null)
      return;
    foreach (EntityUnit entityUnit in unitListByExcelId)
      entityUnit.SaveTpsData();
  }

  public static void SaveBuffData(int excelID)
  {
    DataHelper.SaveTpsData(excelID);
    List<BuffUnit> unitListByExcelId = Singleton<BuffManager>.GetInstance().GetUnitListByExcelID(excelID);
    if (unitListByExcelId == null)
      return;
    foreach (BuffUnit buffUnit in unitListByExcelId)
      buffUnit.SaveTpsData();
  }

  public static EventTriggerBase GetSkillHelper(int skillID)
  {
    EventTriggerBase skillHelper1;
    if (DataHelper.OriginDataDictionary.TryGetValue(skillID, out skillHelper1))
      return skillHelper1;
    DSkillData data = Singleton<SkillManager>.GetInstance().GetData(skillID);
    if ((Object) data == (Object) null)
    {
      LogManager.LogError($"获取技能配置失败{skillID}, 请记得上传！！！");
      return (EventTriggerBase) null;
    }
    EventTriggerBase skillHelper2 = (EventTriggerBase) SkillEventTriggerBase.Acquire();
    DataHelper.OriginDataDictionary[skillID] = skillHelper2;
    SkillEvent[] skillEventAry = data.skillEventAry;
    if (skillEventAry != null)
    {
      for (int index1 = 0; index1 < skillEventAry.Length; ++index1)
      {
        SkillEvent skillEvent = skillEventAry[index1];
        if (skillEvent != null)
        {
          int frameTagId = skillEvent.frameTagId;
          GroupBase[] groupArray = skillEvent.groupArray;
          if (groupArray != null && groupArray.Length != 0)
          {
            CondAndComp[] condAndCompArray;
            if (!((SkillEventTriggerBase) skillHelper2).m_SkillEventGroup.TryGetValue(frameTagId, out condAndCompArray))
            {
              condAndCompArray = new CondAndComp[groupArray.Length];
              ((SkillEventTriggerBase) skillHelper2).m_SkillEventGroup[frameTagId] = condAndCompArray;
            }
            int index2 = 0;
            for (int index3 = 0; index3 < groupArray.Length; ++index3)
            {
              GroupBase groupBase = groupArray[index3];
              if (groupBase != null)
              {
                CondAndComp condAndComp = CondAndComp.Acquire();
                ConditionsChecker conditionsChecker = ConditionsChecker.Acquire();
                condAndComp.Init(conditionsChecker, groupBase.componentArray.Length);
                DataHelper.ExtraConditionsFunction(groupBase.conditionArray, conditionsChecker);
                DataHelper.ExtraComponentsFunction(groupBase.componentArray, condAndComp, ref index2);
                condAndCompArray[index3] = condAndComp;
              }
            }
          }
        }
      }
    }
    return skillHelper2;
  }

  public static EventTriggerBase GetEntityHelper(int entityID)
  {
    EventTriggerBase entityHelper1;
    if (DataHelper.OriginDataDictionary.TryGetValue(entityID, out entityHelper1))
      return entityHelper1;
    DEntityData data = Singleton<EntityManager>.GetInstance().GetData(entityID);
    if ((Object) data == (Object) null)
    {
      LogManager.LogError($"获取实体配置失败{entityID}, 请记得上传！！！");
      return (EventTriggerBase) null;
    }
    EventTriggerBase entityHelper2 = (EventTriggerBase) EntityEventTriggerBase.Acquire();
    DataHelper.OriginDataDictionary[entityID] = entityHelper2;
    int index = 0;
    foreach (EntityEvents entityEvent in data.entityEventArray)
    {
      if (entityEvent != null)
      {
        int eType = (int) entityEvent.eType;
        int eventType = (int) entityEvent.eventType;
        GroupBase[] groupArray = entityEvent.groupArray;
        if (groupArray != null && groupArray.Length != 0)
        {
          foreach (GroupBase groupBase in groupArray)
          {
            if (groupBase != null)
            {
              CondAndComp condAndComp = CondAndComp.Acquire();
              ConditionsChecker conditionsChecker = ConditionsChecker.Acquire();
              condAndComp.Init(conditionsChecker, groupBase.componentArray.Length);
              DataHelper.ExtraConditionsFunction(groupBase.conditionArray, conditionsChecker);
              DataHelper.ExtraComponentsFunction(groupBase.componentArray, condAndComp, ref index);
              if (eType == 12)
                ((EntityEventTriggerBase) entityHelper2).Sub_AddTriggerEvent(entityID, eventType, condAndComp);
              else
                ((EntityEventTriggerBase) entityHelper2).AddTriggerEvent(entityID, eType, condAndComp);
            }
          }
        }
      }
    }
    return entityHelper2;
  }

  public static EventTriggerBase GetBuffHelper(int buffID)
  {
    EventTriggerBase buffHelper1;
    if (DataHelper.OriginDataDictionary.TryGetValue(buffID, out buffHelper1))
      return buffHelper1;
    DBuffData data = Singleton<BuffManager>.GetInstance().GetData(buffID);
    if ((Object) data == (Object) null)
    {
      LogManager.LogError($"获取配置失败 {buffID}, 请记得上传！！！");
      return (EventTriggerBase) null;
    }
    EventTriggerBase buffHelper2 = (EventTriggerBase) BuffEventTriggerBase.Acquire();
    DataHelper.OriginDataDictionary[buffID] = buffHelper2;
    int index = 0;
    foreach (BuffEvent buffEvent in data.buffEventArray)
    {
      if (buffEvent != null)
      {
        int eType = (int) buffEvent.eType;
        int eventType = (int) buffEvent.eventType;
        foreach (GroupBase group in buffEvent.groupArray)
        {
          if (group != null)
          {
            CondAndComp condAndComp = CondAndComp.Acquire();
            ConditionsChecker conditionsChecker = ConditionsChecker.Acquire();
            condAndComp.Init(conditionsChecker, group.componentArray.Length);
            DataHelper.ExtraConditionsFunction(group.conditionArray, conditionsChecker);
            DataHelper.ExtraComponentsFunction(group.componentArray, condAndComp, ref index);
            if (eType == 128 /*0x80*/)
              ((BuffEventTriggerBase) buffHelper2).Sub_AddTriggerEvent(buffID, eventType, condAndComp);
            else
              ((BuffEventTriggerBase) buffHelper2).AddTriggerEvent(buffID, eType, condAndComp);
          }
        }
      }
    }
    return buffHelper2;
  }

  private static void ExtraConditionsFunction(ConditionBase[] condArray, ConditionsChecker checker)
  {
    if (condArray == null)
      return;
    checker.Init(condArray.Length);
    foreach (ConditionBase cond in condArray)
    {
      if (cond != null)
        checker.Add(cond);
    }
  }

  private static void ExtraComponentsFunction(
    IComponent[] compArray,
    CondAndComp condAndComp,
    ref int index)
  {
    if (compArray == null)
      return;
    for (int index1 = 0; index1 < compArray.Length; ++index1)
    {
      IComponent comp = compArray[index1];
      if (comp != null)
      {
        bool flag = true;
        if (comp is EntityComponentBase entityComponentBase && entityComponentBase.ExecSide == EntityComponentBase.ExecutionSide.ServerOnly)
          flag = false;
        else if (comp is CommonComponentBase commonComponentBase && commonComponentBase.ExecSide == CommonComponentBase.ExecutionSide.ServerOnly)
          flag = false;
        if (flag)
        {
          condAndComp.Add(comp);
          ++index;
        }
      }
    }
  }

  public static void LogComponentEvent(
    string componentType,
    string componentName,
    int componentId,
    string eventType,
    bool conditionPassed,
    List<string> executedFunctions = null,
    string additionalInfo = "",
    bool isShared = false)
  {
  }
}
