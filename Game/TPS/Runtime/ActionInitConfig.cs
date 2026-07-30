// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ActionInitConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class ActionInitConfig
{
  public ActionInitType initType;
  public string animStateName;

  public void Execute(GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    switch (this.initType)
    {
      case ActionInitType.ResetPathFinding:
        this.ExecuteResetPathFinding(gameObject);
        break;
      case ActionInitType.SetAnimState:
        this.ExecuteSetAnimState(gameObject);
        break;
    }
  }

  private void ExecuteResetPathFinding(GameObject gameObject)
  {
    BeAIObject component = gameObject.GetComponent<BeAIObject>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !((UnityEngine.Object) component.AI != (UnityEngine.Object) null))
      return;
    component.AI.isStopped = false;
    component.AI.canSearch = true;
    component.AI.canMove = true;
  }

  private void ExecuteSetAnimState(GameObject gameObject)
  {
    if (string.IsNullOrEmpty(this.animStateName))
      return;
    BeAIObject component = gameObject.GetComponent<BeAIObject>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    BeAIUnit beUnit = component.beUnit;
  }
}
