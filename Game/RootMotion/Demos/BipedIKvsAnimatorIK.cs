// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.BipedIKvsAnimatorIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class BipedIKvsAnimatorIK : MonoBehaviour
{
  [LargeHeader("References")]
  public Animator animator;
  public BipedIK bipedIK;
  [LargeHeader("Look At")]
  public Transform lookAtTargetBiped;
  public Transform lookAtTargetAnimator;
  [Range(0.0f, 1f)]
  public float lookAtWeight = 1f;
  [Range(0.0f, 1f)]
  public float lookAtBodyWeight = 1f;
  [Range(0.0f, 1f)]
  public float lookAtHeadWeight = 1f;
  [Range(0.0f, 1f)]
  public float lookAtEyesWeight = 1f;
  [Range(0.0f, 1f)]
  public float lookAtClampWeight = 0.5f;
  [Range(0.0f, 1f)]
  public float lookAtClampWeightHead = 0.5f;
  [Range(0.0f, 1f)]
  public float lookAtClampWeightEyes = 0.5f;
  [LargeHeader("Foot")]
  public Transform footTargetBiped;
  public Transform footTargetAnimator;
  [Range(0.0f, 1f)]
  public float footPositionWeight;
  [Range(0.0f, 1f)]
  public float footRotationWeight;
  [LargeHeader("Hand")]
  public Transform handTargetBiped;
  public Transform handTargetAnimator;
  [Range(0.0f, 1f)]
  public float handPositionWeight;
  [Range(0.0f, 1f)]
  public float handRotationWeight;

  private void OnAnimatorIK(int layer)
  {
    this.animator.transform.rotation = this.bipedIK.transform.rotation;
    Vector3 vector3 = this.animator.transform.position - this.bipedIK.transform.position;
    this.lookAtTargetAnimator.position = this.lookAtTargetBiped.position + vector3;
    this.bipedIK.SetLookAtPosition(this.lookAtTargetBiped.position);
    this.bipedIK.SetLookAtWeight(this.lookAtWeight, this.lookAtBodyWeight, this.lookAtHeadWeight, this.lookAtEyesWeight, this.lookAtClampWeight, this.lookAtClampWeightHead, this.lookAtClampWeightEyes);
    this.animator.SetLookAtPosition(this.lookAtTargetAnimator.position);
    this.animator.SetLookAtWeight(this.lookAtWeight, this.lookAtBodyWeight, this.lookAtHeadWeight, this.lookAtEyesWeight, this.lookAtClampWeight);
    this.footTargetAnimator.position = this.footTargetBiped.position + vector3;
    this.footTargetAnimator.rotation = this.footTargetBiped.rotation;
    this.bipedIK.SetIKPosition(AvatarIKGoal.LeftFoot, this.footTargetBiped.position);
    this.bipedIK.SetIKRotation(AvatarIKGoal.LeftFoot, this.footTargetBiped.rotation);
    this.bipedIK.SetIKPositionWeight(AvatarIKGoal.LeftFoot, this.footPositionWeight);
    this.bipedIK.SetIKRotationWeight(AvatarIKGoal.LeftFoot, this.footRotationWeight);
    this.animator.SetIKPosition(AvatarIKGoal.LeftFoot, this.footTargetAnimator.position);
    this.animator.SetIKRotation(AvatarIKGoal.LeftFoot, this.footTargetAnimator.rotation);
    this.animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, this.footPositionWeight);
    this.animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, this.footRotationWeight);
    this.handTargetAnimator.position = this.handTargetBiped.position + vector3;
    this.handTargetAnimator.rotation = this.handTargetBiped.rotation;
    this.bipedIK.SetIKPosition(AvatarIKGoal.LeftHand, this.handTargetBiped.position);
    this.bipedIK.SetIKRotation(AvatarIKGoal.LeftHand, this.handTargetBiped.rotation);
    this.bipedIK.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.handPositionWeight);
    this.bipedIK.SetIKRotationWeight(AvatarIKGoal.LeftHand, this.handRotationWeight);
    this.animator.SetIKPosition(AvatarIKGoal.LeftHand, this.handTargetAnimator.position);
    this.animator.SetIKRotation(AvatarIKGoal.LeftHand, this.handTargetAnimator.rotation);
    this.animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.handPositionWeight);
    this.animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, this.handRotationWeight);
  }
}
