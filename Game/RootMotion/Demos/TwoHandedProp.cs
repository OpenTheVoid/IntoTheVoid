// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.TwoHandedProp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class TwoHandedProp : MonoBehaviour
{
  [Tooltip("The left hand target parented to the right hand.")]
  public Transform leftHandTarget;
  private FullBodyBipedIK ik;
  private Vector3 targetPosRelativeToRight;
  private Quaternion targetRotRelativeToRight;

  private void Start()
  {
    this.ik = this.GetComponent<FullBodyBipedIK>();
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPostUpdate = solver.OnPostUpdate + new IKSolver.UpdateDelegate(this.AfterFBBIK);
    this.ik.solver.leftHandEffector.positionWeight = 1f;
    this.ik.solver.rightHandEffector.positionWeight = 1f;
    if (!((Object) this.ik.solver.rightHandEffector.target == (Object) null))
      return;
    Debug.LogError((object) "Right Hand Effector needs a Target in this demo.");
  }

  private void LateUpdate()
  {
    this.targetPosRelativeToRight = this.ik.references.rightHand.InverseTransformPoint(this.leftHandTarget.position);
    this.targetRotRelativeToRight = Quaternion.Inverse(this.ik.references.rightHand.rotation) * this.leftHandTarget.rotation;
    this.ik.solver.leftHandEffector.position = this.ik.solver.rightHandEffector.target.position + this.ik.solver.rightHandEffector.target.rotation * this.targetPosRelativeToRight;
    this.ik.solver.leftHandEffector.rotation = this.ik.solver.rightHandEffector.target.rotation * this.targetRotRelativeToRight;
  }

  private void AfterFBBIK()
  {
    this.ik.solver.leftHandEffector.bone.rotation = this.ik.solver.leftHandEffector.rotation;
    this.ik.solver.rightHandEffector.bone.rotation = this.ik.solver.rightHandEffector.rotation;
  }

  private void OnDestroy()
  {
    if (!((Object) this.ik != (Object) null))
      return;
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPostUpdate = solver.OnPostUpdate - new IKSolver.UpdateDelegate(this.AfterFBBIK);
  }
}
