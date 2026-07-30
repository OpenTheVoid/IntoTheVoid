// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Combat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class Combat : MovementType
{
  public override bool FirstPersonPerspective => false;

  public override float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement)
  {
    return MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(this.m_LookSource.LookDirection(true), this.m_CharacterLocomotion.Up)).eulerAngles.y);
  }

  public override Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor monitor)
  {
    return inputVector;
  }
}
