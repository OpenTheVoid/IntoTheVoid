// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataEventSubscriptionManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class DataEventSubscriptionManager
{
  private static readonly ConcurrentDictionary<int, Dictionary<int, bool>> s_EntityTriggerSubscriptions = new ConcurrentDictionary<int, Dictionary<int, bool>>();
  private static readonly ConcurrentDictionary<int, Dictionary<int, bool>> s_EntitySubTriggerSubscriptions = new ConcurrentDictionary<int, Dictionary<int, bool>>();
  private static readonly ConcurrentDictionary<int, Dictionary<int, bool>> s_BuffTriggerSubscriptions = new ConcurrentDictionary<int, Dictionary<int, bool>>();
  private static readonly ConcurrentDictionary<int, Dictionary<int, bool>> s_BuffSubTriggerSubscriptions = new ConcurrentDictionary<int, Dictionary<int, bool>>();
  private static readonly ConcurrentDictionary<int, Dictionary<int, bool>> s_SkillTriggerSubscriptions = new ConcurrentDictionary<int, Dictionary<int, bool>>();

  public static bool GetEntityTriggerSubscription(int excelID, int triggerType)
  {
    Dictionary<int, bool> dictionary;
    bool flag;
    return DataEventSubscriptionManager.s_EntityTriggerSubscriptions.TryGetValue(excelID, out dictionary) && dictionary.TryGetValue(triggerType, out flag) && flag;
  }

  public static void SetEntityTriggerSubscription(int excelID, int triggerType, bool needEvent)
  {
    DataEventSubscriptionManager.s_EntityTriggerSubscriptions.GetOrAdd(excelID, (Func<int, Dictionary<int, bool>>) (_ => new Dictionary<int, bool>()))[triggerType] = needEvent;
  }

  public static bool GetEntitySubTriggerSubscription(int excelID, int subTriggerType)
  {
    Dictionary<int, bool> dictionary;
    bool flag;
    return DataEventSubscriptionManager.s_EntitySubTriggerSubscriptions.TryGetValue(excelID, out dictionary) && dictionary.TryGetValue(subTriggerType, out flag) && flag;
  }

  public static void SetEntitySubTriggerSubscription(
    int excelID,
    int subTriggerType,
    bool needEvent)
  {
    DataEventSubscriptionManager.s_EntitySubTriggerSubscriptions.GetOrAdd(excelID, (Func<int, Dictionary<int, bool>>) (_ => new Dictionary<int, bool>()))[subTriggerType] = needEvent;
  }

  public static bool GetBuffTriggerSubscription(int excelID, int triggerType)
  {
    Dictionary<int, bool> dictionary;
    bool flag;
    return DataEventSubscriptionManager.s_BuffTriggerSubscriptions.TryGetValue(excelID, out dictionary) && dictionary.TryGetValue(triggerType, out flag) && flag;
  }

  public static void SetBuffTriggerSubscription(int excelID, int triggerType, bool needEvent)
  {
    DataEventSubscriptionManager.s_BuffTriggerSubscriptions.GetOrAdd(excelID, (Func<int, Dictionary<int, bool>>) (_ => new Dictionary<int, bool>()))[triggerType] = needEvent;
  }

  public static bool GetBuffSubTriggerSubscription(int excelID, int subTriggerType)
  {
    Dictionary<int, bool> dictionary;
    bool flag;
    return DataEventSubscriptionManager.s_BuffSubTriggerSubscriptions.TryGetValue(excelID, out dictionary) && dictionary.TryGetValue(subTriggerType, out flag) && flag;
  }

  public static Dictionary<int, bool> GetBuffSubTriggerEvent(int excelID)
  {
    return CollectionExtensions.GetValueOrDefault<int, Dictionary<int, bool>>((IReadOnlyDictionary<int, Dictionary<int, bool>>) DataEventSubscriptionManager.s_BuffSubTriggerSubscriptions, excelID);
  }

  public static void SetBuffSubTriggerSubscription(int excelID, int subTriggerType, bool needEvent)
  {
    DataEventSubscriptionManager.s_BuffSubTriggerSubscriptions.GetOrAdd(excelID, (Func<int, Dictionary<int, bool>>) (_ => new Dictionary<int, bool>()))[subTriggerType] = needEvent;
  }

  public static bool GetSkillTriggerSubscription(int excelID, int frameTagID)
  {
    Dictionary<int, bool> dictionary;
    bool flag;
    return DataEventSubscriptionManager.s_SkillTriggerSubscriptions.TryGetValue(excelID, out dictionary) && dictionary.TryGetValue(frameTagID, out flag) && flag;
  }

  public static void SetSkillTriggerSubscription(int excelID, int frameTagID, bool needEvent)
  {
    DataEventSubscriptionManager.s_SkillTriggerSubscriptions.GetOrAdd(excelID, (Func<int, Dictionary<int, bool>>) (_ => new Dictionary<int, bool>()))[frameTagID] = needEvent;
  }

  public static void ClearSubscriptions(int excelID)
  {
    Dictionary<int, bool> dictionary;
    DataEventSubscriptionManager.s_EntityTriggerSubscriptions.TryRemove(excelID, out dictionary);
    DataEventSubscriptionManager.s_EntitySubTriggerSubscriptions.TryRemove(excelID, out dictionary);
    DataEventSubscriptionManager.s_BuffTriggerSubscriptions.TryRemove(excelID, out dictionary);
    DataEventSubscriptionManager.s_BuffSubTriggerSubscriptions.TryRemove(excelID, out dictionary);
    DataEventSubscriptionManager.s_SkillTriggerSubscriptions.TryRemove(excelID, out dictionary);
  }

  public static void ClearAllSubscriptions()
  {
    DataEventSubscriptionManager.s_EntityTriggerSubscriptions.Clear();
    DataEventSubscriptionManager.s_EntitySubTriggerSubscriptions.Clear();
    DataEventSubscriptionManager.s_BuffTriggerSubscriptions.Clear();
    DataEventSubscriptionManager.s_BuffSubTriggerSubscriptions.Clear();
    DataEventSubscriptionManager.s_SkillTriggerSubscriptions.Clear();
  }
}
