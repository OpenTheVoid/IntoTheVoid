// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.InvokeActionHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public class InvokeActionHandle
{
  private List<ActionConditionParams> asyncActionList;

  public void Invoke(InvokeActionParams param)
  {
    try
    {
      switch (param.actionConfig.ExecuteType)
      {
        case ActionExecuteType.Immediate:
          InvokeActionHandle.OnInvoke(param);
          break;
        case ActionExecuteType.WaitForLoad:
          if (!AsyncActionManager.CheckCondition(param.actionConfig.Handler, param.valuePars))
          {
            if (this.asyncActionList == null)
              this.asyncActionList = new List<ActionConditionParams>();
            ActionConditionParams actionConditionParams = AsyncActionManager.Add(param.actionConfig.Handler, param.valuePars);
            this.asyncActionList.Add(actionConditionParams);
            actionConditionParams.param = param;
            actionConditionParams.callback = (Action) (() =>
            {
              AsyncActionManager.Remove(actionConditionParams);
              this.asyncActionList.Remove(actionConditionParams);
              InvokeActionHandle.OnInvoke(actionConditionParams.param);
            });
            break;
          }
          InvokeActionHandle.OnInvoke(param);
          break;
      }
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }

  private static void OnInvoke(InvokeActionParams param)
  {
    QuestActionResult questActionResult = param.actionConfig.Execute(param.valuePars);
    if (questActionResult.Result != ActionResult.Failure)
      return;
    LogManager.LogError($"[任务系统] InvokeAction失败, ActionID:{param.actionID}, StepID:{param.stepID}, QuestID:{param.questID}, tag:{param.tag}, questTagID:{param.questTagID}; 详情msg:{questActionResult.ErrorMessage}");
  }

  public void Clear()
  {
    if (this.asyncActionList == null)
      return;
    foreach (ActionConditionParams asyncAction in this.asyncActionList)
      AsyncActionManager.Remove(asyncAction);
    this.asyncActionList = (List<ActionConditionParams>) null;
  }
}
