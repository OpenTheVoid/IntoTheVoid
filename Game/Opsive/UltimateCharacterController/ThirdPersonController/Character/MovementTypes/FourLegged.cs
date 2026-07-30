// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.FourLegged
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

public class FourLegged : MovementType
{
  public override bool FirstPersonPerspective => false;

  public override float GetDeltaYawRotation(
    float characterHorizontalMovement,
    float characterForwardMovement,
    float cameraHorizontalMovement,
    float cameraVerticalMovement)
  {
    Vector3 eulerAngles1 = MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, Quaternion.LookRotation(this.m_Transform.forward, this.m_Transform.up)).eulerAngles;
    eulerAngles1.y += characterHorizontalMovement * ((double) characterForwardMovement < 0.0 ? -1f : 1f);
    if ((double) characterHorizontalMovement == 0.0 && (double) characterForwardMovement != 0.0)
    {
      Vector3 eulerAngles2 = MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, this.m_LookSource.Transform.rotation).eulerAngles;
      eulerAngles1.y += Mathf.Clamp(MathUtility.ClampInnerAngle(eulerAngles2.y), -1f, 1f);
    }
    return eulerAngles1.y;
  }

  public override Vector2 GetInputVector(Vector2 inputVector, AnimatorMonitor monitor)
  {
    return inputVector;
  }
}
