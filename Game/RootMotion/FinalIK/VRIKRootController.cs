// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.VRIKRootController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public class VRIKRootController : MonoBehaviour
{
  private Transform pelvisTarget;
  private Transform leftFootTarget;
  private Transform rightFootTarget;
  private VRIK ik;

  public Vector3 pelvisTargetRight { get; private set; }

  private void Awake()
  {
    this.ik = this.GetComponent<VRIK>();
    IKSolverVR solver = this.ik.solver;
    solver.OnPreUpdate = solver.OnPreUpdate + new IKSolver.UpdateDelegate(this.OnPreUpdate);
    this.Calibrate();
  }

  public void Calibrate()
  {
    if ((Object) this.ik == (Object) null)
    {
      Debug.LogError((object) "No VRIK found on VRIKRootController's GameObject.", (Object) this.transform);
    }
    else
    {
      this.pelvisTarget = this.ik.solver.spine.pelvisTarget;
      this.leftFootTarget = this.ik.solver.leftLeg.target;
      this.rightFootTarget = this.ik.solver.rightLeg.target;
      if (!((Object) this.pelvisTarget != (Object) null))
        return;
      this.pelvisTargetRight = Quaternion.Inverse(this.pelvisTarget.rotation) * this.ik.references.root.right;
    }
  }

  public void Calibrate(VRIKCalibrator.CalibrationData data)
  {
    if ((Object) this.ik == (Object) null)
    {
      Debug.LogError((object) "No VRIK found on VRIKRootController's GameObject.", (Object) this.transform);
    }
    else
    {
      this.pelvisTarget = this.ik.solver.spine.pelvisTarget;
      this.leftFootTarget = this.ik.solver.leftLeg.target;
      this.rightFootTarget = this.ik.solver.rightLeg.target;
      if (!((Object) this.pelvisTarget != (Object) null))
        return;
      this.pelvisTargetRight = data.pelvisTargetRight;
    }
  }

  private void OnPreUpdate()
  {
    if (!this.enabled)
      return;
    if ((Object) this.pelvisTarget != (Object) null)
    {
      this.ik.references.root.position = new Vector3(this.pelvisTarget.position.x, this.ik.references.root.position.y, this.pelvisTarget.position.z);
      this.ik.references.root.rotation = Quaternion.LookRotation(Vector3.Cross(this.pelvisTarget.rotation * this.pelvisTargetRight, this.ik.references.root.up) with
      {
        y = 0.0f
      });
      this.ik.references.pelvis.position = Vector3.Lerp(this.ik.references.pelvis.position, this.pelvisTarget.position, this.ik.solver.spine.pelvisPositionWeight);
      this.ik.references.pelvis.rotation = Quaternion.Slerp(this.ik.references.pelvis.rotation, this.pelvisTarget.rotation, this.ik.solver.spine.pelvisRotationWeight);
    }
    else
    {
      if (!((Object) this.leftFootTarget != (Object) null) || !((Object) this.rightFootTarget != (Object) null))
        return;
      this.ik.references.root.position = Vector3.Lerp(this.leftFootTarget.position, this.rightFootTarget.position, 0.5f);
    }
  }

  private void OnDestroy()
  {
    if (!((Object) this.ik != (Object) null))
      return;
    IKSolverVR solver = this.ik.solver;
    solver.OnPreUpdate = solver.OnPreUpdate - new IKSolver.UpdateDelegate(this.OnPreUpdate);
  }
}
