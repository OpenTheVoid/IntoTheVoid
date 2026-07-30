// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ForwardMaxInputComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ForwardMaxInputComponent : SkillControlComponent
{
  private static readonly HashSet<SkillUnitBase> s_RegisteredUnits = new HashSet<SkillUnitBase>();
  private static readonly HashSet<SkillUnitBase> s_InterruptedUnits = new HashSet<SkillUnitBase>();
  public string forwardInputName = "Vertical";
  public bool interruptOnInput;

  private UltimateCharacterLocomotion GetLocomotion(SkillUnitBase skillUnit)
  {
    return skillUnit == null || skillUnit.OriginalCreator == null || (UnityEngine.Object) skillUnit.OriginalCreator.beObject == (UnityEngine.Object) null ? (UltimateCharacterLocomotion) null : skillUnit.OriginalCreator.beObject.GetComponent<UltimateCharacterLocomotion>();
  }

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter)
  {
    UltimateCharacterLocomotion locomotion = this.GetLocomotion(skillUnit);
    if ((UnityEngine.Object) locomotion == (UnityEngine.Object) null || !this.CanTrigger(skillUnit, curFrame, snapshot, reEnter))
      return;
    if (this.IsEndFrame(curFrame))
    {
      this.Unlock(skillUnit, locomotion);
    }
    else
    {
      if ((!this.interruptOnInput ? 0 : (this.CheckInput(skillUnit) ? 1 : 0)) != 0)
      {
        if (!ForwardMaxInputComponent.s_InterruptedUnits.Contains(skillUnit))
        {
          ForwardMaxInputComponent.s_InterruptedUnits.Add(skillUnit);
          this.ResetMovement(locomotion);
        }
      }
      else
      {
        if (ForwardMaxInputComponent.s_InterruptedUnits.Contains(skillUnit))
          ForwardMaxInputComponent.s_InterruptedUnits.Remove(skillUnit);
        float moveSpd = this.GetMoveSpd(skillUnit, locomotion);
        this.LockMovement(locomotion, moveSpd);
      }
      if (ForwardMaxInputComponent.s_RegisteredUnits.Contains(skillUnit))
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillComplete));
      ForwardMaxInputComponent.s_RegisteredUnits.Add(skillUnit);
    }
  }

  private bool CheckInput(SkillUnitBase skillUnit)
  {
    UltimateCharacterLocomotionHandler component = skillUnit.OriginalCreator.beObject.GetComponent<UltimateCharacterLocomotionHandler>();
    return !((UnityEngine.Object) component == (UnityEngine.Object) null) && !((UnityEngine.Object) component.PlayerInput == (UnityEngine.Object) null) && (double) new Vector2(component.PlayerInput.GetAxis(component.HorizontalInputName), component.PlayerInput.GetAxis(component.ForwardInputName)).sqrMagnitude > 0.0099999997764825821;
  }

  private float GetMoveSpd(SkillUnitBase skillUnit, UltimateCharacterLocomotion locomotion)
  {
    BeUnit originalCreator = skillUnit.OriginalCreator;
    if (originalCreator == null)
      return 1f;
    float attrValue = originalCreator.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
    if (LevelManager.InCity)
    {
      attrValue = originalCreator.GetAttrValue(AttributeType.OutsideMoveSpd, AttributeStateType.Final, false);
    }
    else
    {
      AnimatorMonitor component = locomotion.GetComponent<AnimatorMonitor>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        if (component.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
          attrValue *= 1f + originalCreator.GetAttrValue(AttributeType.FocusSpdChange, AttributeStateType.Final, false);
        if (component.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
          attrValue *= 1f + originalCreator.GetAttrValue(AttributeType.MoveSpdChange, AttributeStateType.Final, false);
        else
          attrValue *= 1f + originalCreator.GetAttrValue(AttributeType.RunSpdChange, AttributeStateType.Final, false);
      }
    }
    return attrValue;
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    base.Stop(skillUnit, curFrame);
    UltimateCharacterLocomotion locomotion = this.GetLocomotion(skillUnit);
    this.Unlock(skillUnit, locomotion);
  }

  private void LockMovement(UltimateCharacterLocomotion locomotion, float speed)
  {
    locomotion.LockedMovement = true;
    float num1 = 0.0f;
    float num2 = speed;
    ILookSource lookSource = locomotion.LookSource;
    if (lookSource != null && (UnityEngine.Object) lookSource.Transform != (UnityEngine.Object) null)
    {
      Vector3 forward1 = lookSource.Transform.forward with
      {
        y = 0.0f
      };
      forward1.Normalize();
      if ((double) forward1.sqrMagnitude > 1.0 / 1000.0)
      {
        Vector3 forward2 = locomotion.transform.forward with
        {
          y = 0.0f
        };
        forward2.Normalize();
        Vector3 lhs = Vector3.RotateTowards(forward2, forward1, 1.04719758f, 0.0f);
        lhs.Normalize();
        Vector3 rhs = Vector3.Cross(Vector3.up, forward1);
        float num3 = 1f;
        num2 = Vector3.Dot(lhs, forward1) * num3;
        num1 = Vector3.Dot(lhs, rhs) * num3;
      }
    }
    locomotion.LockForwardMovement = num2;
    locomotion.LockHorizontalMovement = num1;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<FreeRunInputComponent.InputState>("RunInputStateChange", FreeRunInputComponent.InputState.CtrlRun);
  }

  private void OnSkillComplete(SkillUnitBase skillUnit)
  {
    UltimateCharacterLocomotion locomotion = this.GetLocomotion(skillUnit);
    this.Unlock(skillUnit, locomotion);
  }

  private void ResetMovement(UltimateCharacterLocomotion locomotion)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<FreeRunInputComponent.InputState>("RunInputStateChange", FreeRunInputComponent.InputState.Normal);
    if (!((UnityEngine.Object) locomotion != (UnityEngine.Object) null))
      return;
    locomotion.LockedMovement = false;
    locomotion.LockForwardMovement = 0.0f;
    locomotion.LockHorizontalMovement = 0.0f;
  }

  private void Unlock(SkillUnitBase skillUnit, UltimateCharacterLocomotion locomotion)
  {
    this.ResetMovement(locomotion);
    if (ForwardMaxInputComponent.s_RegisteredUnits.Contains(skillUnit))
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) skillUnit.OriginalCreator, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillComplete));
      ForwardMaxInputComponent.s_RegisteredUnits.Remove(skillUnit);
    }
    ForwardMaxInputComponent.s_InterruptedUnits.Remove(skillUnit);
  }
}
