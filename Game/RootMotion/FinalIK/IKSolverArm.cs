// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.IKSolverArm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverArm : IKSolver
{
  [Range(0.0f, 1f)]
  public float IKRotationWeight = 1f;
  public Quaternion IKRotation = Quaternion.identity;
  public IKSolver.Point chest = new IKSolver.Point();
  public IKSolver.Point shoulder = new IKSolver.Point();
  public IKSolver.Point upperArm = new IKSolver.Point();
  public IKSolver.Point forearm = new IKSolver.Point();
  public IKSolver.Point hand = new IKSolver.Point();
  public bool isLeft;
  public IKSolverVR.Arm arm = new IKSolverVR.Arm();
  private Vector3[] positions = new Vector3[6];
  private Quaternion[] rotations = new Quaternion[6];

  public override bool IsValid(ref string message)
  {
    if ((UnityEngine.Object) this.chest.transform == (UnityEngine.Object) null || (UnityEngine.Object) this.shoulder.transform == (UnityEngine.Object) null || (UnityEngine.Object) this.upperArm.transform == (UnityEngine.Object) null || (UnityEngine.Object) this.forearm.transform == (UnityEngine.Object) null || (UnityEngine.Object) this.hand.transform == (UnityEngine.Object) null)
    {
      message = "Please assign all bone slots of the Arm IK solver.";
      return false;
    }
    Transform transform = (Transform) Hierarchy.ContainsDuplicate((UnityEngine.Object[]) new Transform[5]
    {
      this.chest.transform,
      this.shoulder.transform,
      this.upperArm.transform,
      this.forearm.transform,
      this.hand.transform
    });
    if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
      return true;
    message = transform.name + " is represented multiple times in the ArmIK.";
    return false;
  }

  public bool SetChain(
    Transform chest,
    Transform shoulder,
    Transform upperArm,
    Transform forearm,
    Transform hand,
    Transform root)
  {
    this.chest.transform = chest;
    this.shoulder.transform = shoulder;
    this.upperArm.transform = upperArm;
    this.forearm.transform = forearm;
    this.hand.transform = hand;
    this.Initiate(root);
    return this.initiated;
  }

  public override IKSolver.Point[] GetPoints()
  {
    return new IKSolver.Point[5]
    {
      this.chest,
      this.shoulder,
      this.upperArm,
      this.forearm,
      this.hand
    };
  }

  public override IKSolver.Point GetPoint(Transform transform)
  {
    if ((UnityEngine.Object) this.chest.transform == (UnityEngine.Object) transform)
      return this.chest;
    if ((UnityEngine.Object) this.shoulder.transform == (UnityEngine.Object) transform)
      return this.shoulder;
    if ((UnityEngine.Object) this.upperArm.transform == (UnityEngine.Object) transform)
      return this.upperArm;
    if ((UnityEngine.Object) this.forearm.transform == (UnityEngine.Object) transform)
      return this.forearm;
    return (UnityEngine.Object) this.hand.transform == (UnityEngine.Object) transform ? this.hand : (IKSolver.Point) null;
  }

  public override void StoreDefaultLocalState()
  {
    this.shoulder.StoreDefaultLocalState();
    this.upperArm.StoreDefaultLocalState();
    this.forearm.StoreDefaultLocalState();
    this.hand.StoreDefaultLocalState();
  }

  public override void FixTransforms()
  {
    if (!this.initiated)
      return;
    this.shoulder.FixTransform();
    this.upperArm.FixTransform();
    this.forearm.FixTransform();
    this.hand.FixTransform();
  }

  protected override void OnInitiate()
  {
    this.IKPosition = this.hand.transform.position;
    this.IKRotation = this.hand.transform.rotation;
    this.Read();
  }

  protected override void OnUpdate()
  {
    this.Read();
    this.Solve();
    this.Write();
  }

  private void Solve()
  {
    this.arm.PreSolve();
    this.arm.ApplyOffsets();
    this.arm.Solve(this.isLeft);
    this.arm.ResetOffsets();
  }

  private void Read()
  {
    this.arm.IKPosition = this.IKPosition;
    this.arm.positionWeight = this.IKPositionWeight;
    this.arm.IKRotation = this.IKRotation;
    this.arm.rotationWeight = this.IKRotationWeight;
    this.positions[0] = this.root.position;
    this.positions[1] = this.chest.transform.position;
    this.positions[2] = this.shoulder.transform.position;
    this.positions[3] = this.upperArm.transform.position;
    this.positions[4] = this.forearm.transform.position;
    this.positions[5] = this.hand.transform.position;
    this.rotations[0] = this.root.rotation;
    this.rotations[1] = this.chest.transform.rotation;
    this.rotations[2] = this.shoulder.transform.rotation;
    this.rotations[3] = this.upperArm.transform.rotation;
    this.rotations[4] = this.forearm.transform.rotation;
    this.rotations[5] = this.hand.transform.rotation;
    this.arm.Read(this.positions, this.rotations, false, false, true, false, false, 1, 2);
  }

  private void Write()
  {
    this.arm.Write(ref this.positions, ref this.rotations);
    this.shoulder.transform.rotation = this.rotations[2];
    this.upperArm.transform.rotation = this.rotations[3];
    this.forearm.transform.rotation = this.rotations[4];
    this.hand.transform.rotation = this.rotations[5];
    this.forearm.transform.position = this.positions[4];
    this.hand.transform.position = this.positions[5];
  }
}
