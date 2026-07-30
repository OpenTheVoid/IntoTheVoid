// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.Adventure
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

[RecommendedMovementType(typeof (Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes.Adventure))]
[RecommendedMovementType(typeof (FourLegged))]
[AddState("Zoom", "da67cc4518129ec40bc4e49daeff5c3a")]
public class Adventure : ThirdPerson
{
  [Tooltip("The minimum yaw angle (in degrees).")]
  [SerializeField]
  protected float m_MinYawLimit = -180f;
  [Tooltip("The maximum yaw angle (in degrees).")]
  [SerializeField]
  protected float m_MaxYawLimit = 180f;
  [Tooltip("The speed in which the camera should rotate towards the yaw limit when out of bounds.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_YawLimitLerpSpeed = 0.7f;

  public float MinYawLimit
  {
    get => this.m_MinYawLimit;
    set => this.m_MinYawLimit = value;
  }

  public float MaxYawLimit
  {
    get => this.m_MaxYawLimit;
    set => this.m_MaxYawLimit = value;
  }

  public float YawLimitLerpSpeed
  {
    get => this.m_YawLimitLerpSpeed;
    set => this.m_YawLimitLerpSpeed = value;
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediatePosition)
  {
    if ((double) Mathf.Abs(this.m_MinYawLimit - this.m_MaxYawLimit) < 360.0)
    {
      Quaternion quaternion1 = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f));
      Quaternion quaternion2 = MathUtility.InverseTransformQuaternion(Quaternion.LookRotation(Vector3.forward, this.m_CharacterLocomotion.Up), quaternion1 * Quaternion.Inverse(this.m_CharacterTransform.rotation));
      float target = MathUtility.ClampAngle(quaternion2.eulerAngles.y, horizontalMovement, this.m_MinYawLimit, this.m_MaxYawLimit);
      this.m_Yaw += Mathf.Lerp(0.0f, Mathf.DeltaAngle(quaternion2.eulerAngles.y, target), this.m_YawLimitLerpSpeed);
    }
    else
      this.m_Yaw += horizontalMovement;
    return base.Rotate(horizontalMovement, verticalMovement, immediatePosition);
  }
}
