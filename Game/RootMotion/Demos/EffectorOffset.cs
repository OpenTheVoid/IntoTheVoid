// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.EffectorOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class EffectorOffset : OffsetModifier
{
  [Range(0.0f, 1f)]
  public float handsMaintainRelativePositionWeight;
  public Vector3 bodyOffset;
  public Vector3 leftShoulderOffset;
  public Vector3 rightShoulderOffset;
  public Vector3 leftThighOffset;
  public Vector3 rightThighOffset;
  public Vector3 leftHandOffset;
  public Vector3 rightHandOffset;
  public Vector3 leftFootOffset;
  public Vector3 rightFootOffset;

  protected override void OnModifyOffset()
  {
    this.ik.solver.leftHandEffector.maintainRelativePositionWeight = this.handsMaintainRelativePositionWeight;
    this.ik.solver.rightHandEffector.maintainRelativePositionWeight = this.handsMaintainRelativePositionWeight;
    this.ik.solver.bodyEffector.positionOffset += this.transform.rotation * this.bodyOffset * this.weight;
    this.ik.solver.leftShoulderEffector.positionOffset += this.transform.rotation * this.leftShoulderOffset * this.weight;
    this.ik.solver.rightShoulderEffector.positionOffset += this.transform.rotation * this.rightShoulderOffset * this.weight;
    this.ik.solver.leftThighEffector.positionOffset += this.transform.rotation * this.leftThighOffset * this.weight;
    this.ik.solver.rightThighEffector.positionOffset += this.transform.rotation * this.rightThighOffset * this.weight;
    this.ik.solver.leftHandEffector.positionOffset += this.transform.rotation * this.leftHandOffset * this.weight;
    this.ik.solver.rightHandEffector.positionOffset += this.transform.rotation * this.rightHandOffset * this.weight;
    this.ik.solver.leftFootEffector.positionOffset += this.transform.rotation * this.leftFootOffset * this.weight;
    this.ik.solver.rightFootEffector.positionOffset += this.transform.rotation * this.rightFootOffset * this.weight;
  }
}
