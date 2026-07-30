// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Adventure
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class Adventure : MovementType
{
  private bool m_AimActive;
  private int m_FaceUseTargetCount;

  public override bool FirstPersonPerspective => false;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAimStart));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", new Action<bool, Use>(this.OnUseStart));
  }

  public void SetAim(bool aiming) => this.m_AimActive = aiming;

  private void OnAimStart(bool start, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_AimActive = start;
  }

  private void OnUseStart(bool start, Use useAbility)
  {
    if (!((UnityEngine.Object) useAbility.FaceTargetItem != (UnityEngine.Object) null))
      return;
    this.m_FaceUseTargetCount += start ? 1 : -1;
  }

  public override float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement)
  {
    if (this.m_CharacterLocomotion.LeftRightSwitchMode)
    {
      if ((double) characterHorizontalMovement != 0.0 || (double) characterForwardMovement != 0.0)
      {
        float deltaYawRotation = MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(this.m_LookSource.Transform.rotation * new Vector3(characterHorizontalMovement, 0.0f, characterForwardMovement).normalized, this.m_CharacterLocomotion.Up)).eulerAngles.y);
        float f1 = MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_LookSource.Transform.rotation.normalized, this.m_Transform.rotation).eulerAngles.y);
        float f2 = MathUtility.ClampInnerAngle(f1 + deltaYawRotation);
        float backMargin = (float) this.m_CharacterLocomotion.BackMargin;
        if ((double) f1 < 180.0 - (double) backMargin && (double) f1 >= 0.0)
          this.m_CharacterLocomotion.CurrentFaceDirection = 2;
        else if ((double) f1 > (double) backMargin - 180.0 && (double) f1 <= 0.0)
          this.m_CharacterLocomotion.CurrentFaceDirection = 1;
        int num = (double) f2 >= 180.0 - (double) backMargin || (double) f2 < 0.0 ? ((double) f2 <= (double) backMargin - 180.0 || (double) f2 > 0.0 ? this.m_CharacterLocomotion.CurrentFaceDirection : 1) : 2;
        if (((double) Mathf.Abs(f1) >= 90.0 ? 0 : ((double) Mathf.Abs(f2) < 90.0 ? 1 : 0)) == 0)
        {
          if (this.m_CharacterLocomotion.CurrentFaceDirection == 1 && num == 2)
            deltaYawRotation = (float) (360.0 - ((double) f1 + (double) Mathf.Abs(f2)));
          if (this.m_CharacterLocomotion.CurrentFaceDirection == 2 && num == 1)
            deltaYawRotation = (float) (-360.0 - ((double) f1 - (double) Mathf.Abs(f2)));
        }
        return deltaYawRotation;
      }
      this.m_CharacterLocomotion.CurrentFaceDirection = 0;
      return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, this.m_LookSource.Transform.rotation).eulerAngles.y);
    }
    return (double) characterHorizontalMovement != 0.0 || (double) characterForwardMovement != 0.0 ? MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(this.m_LookSource.Transform.rotation * new Vector3(characterHorizontalMovement, 0.0f, characterForwardMovement).normalized, this.m_CharacterLocomotion.Up)).eulerAngles.y) : 0.0f;
  }

  public override Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor monitor)
  {
    Quaternion rotation = this.m_Transform.rotation;
    if (this.m_LookSource != null)
    {
      Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_LookSource.Transform.rotation, Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up)).eulerAngles;
      eulerAngles.x = eulerAngles.z = 0.0f;
      rotation *= MathUtility.TransformQuaternion(Quaternion.Euler(eulerAngles), Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up));
    }
    Vector3 zero = Vector3.zero;
    zero.Set(inputVector.x, 0.0f, inputVector.y);
    Vector3 vector3 = Quaternion.Inverse(rotation) * zero;
    float num = Mathf.Max(Mathf.Abs(inputVector.x), Mathf.Abs(inputVector.y));
    inputVector.x = vector3.x;
    inputVector.y = vector3.z;
    if (monitor.GetRotationType() != AnimatorMonitor.MonitorRotationType.Aim)
      inputVector = inputVector.normalized * num;
    return inputVector;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAimStart));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", new Action<bool, Use>(this.OnUseStart));
  }
}
