// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.EntityCreateActionModule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.Quest;

public class EntityCreateActionModule : SpecialActionModuleBase
{
  private readonly Dictionary<int, List<ActionConditionParams>> taskMap;

  public EntityCreateActionModule()
  {
    this.taskMap = new Dictionary<int, List<ActionConditionParams>>();
    this.Register();
  }

  ~EntityCreateActionModule() => this.UnRegister();

  private void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityObject>("OnEntityShow", new Action<EntityObject>(this.CreateNewEntityEvent));
  }

  private void UnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityObject>("OnEntityShow", new Action<EntityObject>(this.CreateNewEntityEvent));
  }

  public override bool CheckCondition(ValuePars pars)
  {
    if (pars.val2 == 1)
      return true;
    int val1 = pars.val1;
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) unitListByExcelId))
      return false;
    foreach (EntityUnit entityUnit in unitListByExcelId)
    {
      if ((UnityEngine.Object) entityUnit.beObject != (UnityEngine.Object) null && entityUnit.isReadyInit)
        return true;
    }
    return false;
  }

  public override int GetKey(ValuePars data) => data.val1;

  public override void Add(ActionConditionParams actionConditionParams)
  {
    List<ActionConditionParams> actionConditionParamsList;
    if (!this.taskMap.TryGetValue(actionConditionParams.key, out actionConditionParamsList))
    {
      actionConditionParamsList = new List<ActionConditionParams>();
      this.taskMap.Add(actionConditionParams.key, actionConditionParamsList);
    }
    actionConditionParamsList.Add(actionConditionParams);
  }

  public override void Remove(ActionConditionParams actionConditionParams)
  {
    List<ActionConditionParams> actionConditionParamsList;
    if (!this.taskMap.TryGetValue(actionConditionParams.key, out actionConditionParamsList) || LinqExtensions.IsNullOrEmpty<ActionConditionParams>((IList<ActionConditionParams>) actionConditionParamsList) || actionConditionParamsList.Count == 0)
      return;
    actionConditionParamsList.Remove(actionConditionParams);
  }

  private void CreateNewEntityEvent(EntityObject obj)
  {
    List<ActionConditionParams> actionConditionParamsList;
    if (!this.taskMap.TryGetValue(obj.beUnit.ExcelID, out actionConditionParamsList) || LinqExtensions.IsNullOrEmpty<ActionConditionParams>((IList<ActionConditionParams>) actionConditionParamsList) || actionConditionParamsList.Count == 0)
      return;
    for (int index = actionConditionParamsList.Count - 1; index >= 0; --index)
      actionConditionParamsList[index].callback();
  }
}
