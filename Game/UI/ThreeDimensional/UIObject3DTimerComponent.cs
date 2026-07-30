// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DTimerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObject3DTimerComponent : MonoBehaviour
{
  public List<DelayedAction> delayedActions = new List<DelayedAction>();

  public void DelayedCall(
    float delay,
    Action action,
    MonoBehaviour target,
    bool forceEvenIfTargetIsInactive)
  {
    this.enabled = true;
    this.delayedActions.Add(new DelayedAction()
    {
      timeToExecute = Time.unscaledTime + delay,
      action = action,
      target = target,
      forceEvenIfTargetIsInactive = forceEvenIfTargetIsInactive
    });
  }

  private void Update()
  {
    List<DelayedAction> delayedActionList = (List<DelayedAction>) null;
    foreach (DelayedAction delayedAction in this.delayedActions)
    {
      if ((double) Time.unscaledTime >= (double) delayedAction.timeToExecute)
      {
        if (delayedActionList == null)
          delayedActionList = new List<DelayedAction>();
        delayedActionList.Add(delayedAction);
      }
    }
    if (delayedActionList == null || delayedActionList.Count == 0)
      return;
    foreach (DelayedAction delayedAction in delayedActionList)
    {
      try
      {
        if (!delayedAction.forceEvenIfTargetIsInactive)
        {
          if ((UnityEngine.Object) delayedAction.target != (UnityEngine.Object) null)
          {
            if (!delayedAction.target.gameObject.activeInHierarchy)
              continue;
          }
          else
            continue;
        }
        delayedAction.action();
      }
      finally
      {
        this.delayedActions.Remove(delayedAction);
      }
    }
    if (this.delayedActions.Count != 0)
      return;
    this.enabled = false;
  }

  public void ClearAllActions() => this.delayedActions?.Clear();
}
