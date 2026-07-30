// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.AnimatorController3rdPersonIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (RootMotion.FinalIK.AimIK))]
[RequireComponent(typeof (FullBodyBipedIK))]
public class AnimatorController3rdPersonIK : AnimatorController3rdPerson
{
  [Range(0.0f, 1f)]
  public float headLookWeight = 1f;
  public Vector3 gunHoldOffset;
  public Vector3 leftHandOffset;
  public Recoil recoil;
  private RootMotion.FinalIK.AimIK aim;
  private FullBodyBipedIK ik;
  private Vector3 headLookAxis;
  private Vector3 leftHandPosRelToRightHand;
  private Quaternion leftHandRotRelToRightHand;
  private Vector3 aimTarget;
  private Quaternion rightHandRotation;

  protected override void Start()
  {
    base.Start();
    this.aim = this.GetComponent<RootMotion.FinalIK.AimIK>();
    this.ik = this.GetComponent<FullBodyBipedIK>();
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPreRead = solver.OnPreRead + new IKSolver.UpdateDelegate(this.OnPreRead);
    this.aim.enabled = false;
    this.ik.enabled = false;
    this.headLookAxis = this.ik.references.head.InverseTransformVector(this.ik.references.root.forward);
    this.animator.SetLayerWeight(1, 1f);
  }

  public override void Move(
    Vector3 moveInput,
    bool isMoving,
    Vector3 faceDirection,
    Vector3 aimTarget)
  {
    base.Move(moveInput, isMoving, faceDirection, aimTarget);
    this.aimTarget = aimTarget;
    this.Read();
    this.AimIK();
    this.FBBIK();
    this.AimIK();
    this.HeadLookAt(aimTarget);
  }

  private void Read()
  {
    this.leftHandPosRelToRightHand = this.ik.references.rightHand.InverseTransformPoint(this.ik.references.leftHand.position);
    this.leftHandRotRelToRightHand = Quaternion.Inverse(this.ik.references.rightHand.rotation) * this.ik.references.leftHand.rotation;
  }

  private void AimIK()
  {
    this.aim.solver.IKPosition = this.aimTarget;
    this.aim.solver.Update();
  }

  private void FBBIK()
  {
    this.rightHandRotation = this.ik.references.rightHand.rotation;
    this.ik.solver.rightHandEffector.positionOffset += this.ik.references.rightHand.rotation * this.gunHoldOffset;
    if ((Object) this.recoil != (Object) null)
      this.recoil.SetHandRotations(this.rightHandRotation * this.leftHandRotRelToRightHand, this.rightHandRotation);
    this.ik.solver.Update();
    if ((Object) this.recoil != (Object) null)
    {
      this.ik.references.rightHand.rotation = this.recoil.rotationOffset * this.rightHandRotation;
      this.ik.references.leftHand.rotation = this.recoil.rotationOffset * this.rightHandRotation * this.leftHandRotRelToRightHand;
    }
    else
    {
      this.ik.references.rightHand.rotation = this.rightHandRotation;
      this.ik.references.leftHand.rotation = this.rightHandRotation * this.leftHandRotRelToRightHand;
    }
  }

  private void OnPreRead()
  {
    Quaternion quaternion = (Object) this.recoil != (Object) null ? this.recoil.rotationOffset * this.rightHandRotation : this.rightHandRotation;
    this.ik.solver.leftHandEffector.positionOffset += this.ik.references.rightHand.position + this.ik.solver.rightHandEffector.positionOffset + quaternion * this.leftHandPosRelToRightHand - this.ik.references.leftHand.position - this.ik.solver.leftHandEffector.positionOffset + quaternion * this.leftHandOffset;
  }

  private void HeadLookAt(Vector3 lookAtTarget)
  {
    this.ik.references.head.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(this.ik.references.head.rotation * this.headLookAxis, lookAtTarget - this.ik.references.head.position), this.headLookWeight) * this.ik.references.head.rotation;
  }

  private void OnDestroy()
  {
    if (!((Object) this.ik != (Object) null))
      return;
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPreRead = solver.OnPreRead - new IKSolver.UpdateDelegate(this.OnPreRead);
  }
}
