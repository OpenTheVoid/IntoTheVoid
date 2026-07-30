// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.AsyncActionManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Quest;

public static class AsyncActionManager
{
  private static readonly Dictionary<QuestActionDelegate, Type> actionTypes = new Dictionary<QuestActionDelegate, Type>()
  {
    {
      new QuestActionDelegate(QuestEvent.Show3DUI),
      typeof (EntityCreateActionModule)
    },
    {
      new QuestActionDelegate(QuestEvent.EntityUniversalEvent1),
      typeof (EntityCreateActionModule)
    },
    {
      new QuestActionDelegate(QuestEvent.AlliedUniversalEvent1),
      typeof (AlliedCreateActionModule)
    },
    {
      new QuestActionDelegate(QuestEvent.AlliedUniversalEvent2),
      typeof (AlliedCreateActionModule)
    }
  };
  private static Dictionary<Type, SpecialActionModuleBase> moduleInstances;

  public static bool CheckCondition(QuestActionDelegate type, ValuePars pars)
  {
    SpecialActionModuleBase instance = AsyncActionManager.GetInstance(type);
    return instance == null || instance.CheckCondition(pars);
  }

  public static ActionConditionParams Add(QuestActionDelegate type, ValuePars pars)
  {
    SpecialActionModuleBase instance = AsyncActionManager.GetInstance(type);
    ActionConditionParams actionConditionParams = new ActionConditionParams(instance.GetKey(pars), type);
    instance.Add(actionConditionParams);
    return actionConditionParams;
  }

  public static void Remove(ActionConditionParams actionConditionParams)
  {
    AsyncActionManager.GetInstance(actionConditionParams.type).Remove(actionConditionParams);
  }

  private static SpecialActionModuleBase GetInstance(QuestActionDelegate type)
  {
    if (AsyncActionManager.moduleInstances == null)
      AsyncActionManager.moduleInstances = new Dictionary<Type, SpecialActionModuleBase>();
    Type type1 = AsyncActionManager.RequireModule(type);
    SpecialActionModuleBase instance1;
    if (!AsyncActionManager.moduleInstances.TryGetValue(type1, out instance1))
    {
      if (!(Activator.CreateInstance(type1) is SpecialActionModuleBase instance2))
        return (SpecialActionModuleBase) null;
      instance1 = instance2;
      AsyncActionManager.moduleInstances.Add(type1, instance2);
    }
    return instance1;
  }

  private static Type RequireModule(QuestActionDelegate type)
  {
    Type type1;
    return !AsyncActionManager.actionTypes.TryGetValue(type, out type1) ? typeof (EntityCreateActionModule) : type1;
  }
}
