// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.AlliedCreateActionModule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Quest;

public class AlliedCreateActionModule : SpecialActionModuleBase
{
  private readonly Dictionary<int, List<ActionConditionParams>> taskMap;

  public AlliedCreateActionModule()
  {
    this.taskMap = new Dictionary<int, List<ActionConditionParams>>();
    this.Register();
  }

  ~AlliedCreateActionModule() => this.UnRegister();

  private void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<AlliedUnit>("OnAlliedUnitCreate", new Action<AlliedUnit>(this.CreateNewEntityEvent));
  }

  private void UnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AlliedUnit>("OnAlliedUnitCreate", new Action<AlliedUnit>(this.CreateNewEntityEvent));
  }

  public override bool CheckCondition(ValuePars pars)
  {
    if (pars.val2 == 1)
      return true;
    int val1 = pars.val1;
    List<AlliedUnit> unitListByExcelId = Singleton<AlliedManager>.GetInstance().GetUnitListByExcelID(val1);
    if (LinqExtensions.IsNullOrEmpty<AlliedUnit>((IList<AlliedUnit>) unitListByExcelId))
      return false;
    foreach (AlliedUnit alliedUnit in unitListByExcelId)
    {
      if ((UnityEngine.Object) alliedUnit.beObject != (UnityEngine.Object) null && alliedUnit.isReadyInit)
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

  private void CreateNewEntityEvent(AlliedUnit unit)
  {
    List<ActionConditionParams> actionConditionParamsList;
    if (!this.taskMap.TryGetValue(unit.ExcelID, out actionConditionParamsList) || LinqExtensions.IsNullOrEmpty<ActionConditionParams>((IList<ActionConditionParams>) actionConditionParamsList) || actionConditionParamsList.Count == 0)
      return;
    for (int index = actionConditionParamsList.Count - 1; index >= 0; --index)
      actionConditionParamsList[index].callback();
  }
}
