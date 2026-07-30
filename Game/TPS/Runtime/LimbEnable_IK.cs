// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LimbEnable_IK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class LimbEnable_IK : IKSettingBase
{
  public bool EnableToggle = true;
  public string TargetName;
  [Range(0.0f, 1f)]
  public float PositionWeight;
  [Range(0.0f, 1f)]
  public float RotationWeight;
  public Vector3 BendNormal;
  public AvatarIKGoal AvatarIKGoal;
  [Range(0.0f, 1f)]
  public float MaintainRotation;
  public IKSolverLimb.BendModifier BendModifier;
  [Range(0.0f, 1f)]
  public float BendModifierWeight;
  private LimbIK _limbIK;

  public override void Update(AnimatorMonitor monitor)
  {
    this._limbIK = this.TryGetLimbIK(monitor);
    if ((UnityEngine.Object) this._limbIK == (UnityEngine.Object) null)
    {
      LogManager.LogError("@策划 未配置 LimbIK 组件");
    }
    else
    {
      GameObject pointObjByName = monitor.BeUnit.beObject.GetPointObjByName(this.TargetName);
      if ((UnityEngine.Object) pointObjByName == (UnityEngine.Object) null)
        return;
      this._limbIK.enabled = true;
      this._limbIK.solver.target = pointObjByName.transform;
      this._limbIK.solver.IKPositionWeight = this.PositionWeight;
      this._limbIK.solver.IKRotationWeight = this.RotationWeight;
      this._limbIK.solver.bendNormal = this.BendNormal;
      this._limbIK.solver.goal = this.AvatarIKGoal;
      this._limbIK.solver.maintainRotationWeight = this.MaintainRotation;
      this._limbIK.solver.bendModifier = this.BendModifier;
      this._limbIK.solver.bendModifierWeight = this.BendModifierWeight;
    }
  }

  private LimbIK TryGetLimbIK(AnimatorMonitor monitor)
  {
    if ((UnityEngine.Object) this._limbIK == (UnityEngine.Object) null)
      this._limbIK = monitor.gameObject.GetComponent<LimbIK>();
    return this._limbIK;
  }

  protected bool Disable() => !this.EnableToggle;
}
