// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.SecondHandOnGun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class SecondHandOnGun : MonoBehaviour
{
  public AimIK aim;
  public LimbIK leftArmIK;
  public Transform leftHand;
  public Transform rightHand;
  public Vector3 leftHandPositionOffset;
  public Vector3 leftHandRotationOffset;
  private Vector3 leftHandPosRelToRight;
  private Quaternion leftHandRotRelToRight;

  private void Start()
  {
    this.aim.enabled = false;
    this.leftArmIK.enabled = false;
  }

  private void LateUpdate()
  {
    this.leftHandPosRelToRight = this.rightHand.InverseTransformPoint(this.leftHand.position);
    this.leftHandRotRelToRight = Quaternion.Inverse(this.rightHand.rotation) * this.leftHand.rotation;
    this.aim.solver.Update();
    this.leftArmIK.solver.IKPosition = this.rightHand.TransformPoint(this.leftHandPosRelToRight + this.leftHandPositionOffset);
    this.leftArmIK.solver.IKRotation = this.rightHand.rotation * Quaternion.Euler(this.leftHandRotationOffset) * this.leftHandRotRelToRight;
    this.leftArmIK.solver.Update();
  }
}
