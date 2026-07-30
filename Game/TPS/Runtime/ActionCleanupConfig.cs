// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ActionCleanupConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class ActionCleanupConfig
{
  public ActionCleanupType cleanupType;

  public void Execute(GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    switch (this.cleanupType)
    {
      case ActionCleanupType.ClearSpeed:
        this.ExecuteClearSpeed(gameObject);
        break;
      case ActionCleanupType.SetIdleAnim:
        this.ExecuteSetIdleAnim(gameObject);
        break;
    }
  }

  private void ExecuteClearSpeed(GameObject gameObject)
  {
    BeAIObject component = gameObject.GetComponent<BeAIObject>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !((UnityEngine.Object) component.AI != (UnityEngine.Object) null))
      return;
    component.AI.isStopped = true;
    component.AI.destination = component.transform.position;
  }

  private void ExecuteSetIdleAnim(GameObject gameObject)
  {
    BeAIObject component1 = gameObject.GetComponent<BeAIObject>();
    if ((UnityEngine.Object) component1 == (UnityEngine.Object) null || component1.beUnit == null)
      return;
    component1.beUnit.SetStateMachine("STATE_IDLE");
    AnimatorMonitor component2 = gameObject.GetComponent<AnimatorMonitor>();
    if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
      return;
    component2.SetHorizontalMovementParameter(0.0f);
    component2.SetForwardMovementParameter(0.0f);
  }
}
