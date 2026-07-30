// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterAimIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using RootMotion.FinalIK;
using System;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterAimIK : AimIKTranslateBase
{
  private readonly AimIK aimIK;
  private Vector3 ikDampVel = Vector3.zero;
  private AnimatorMonitor.IKPriority ikPriority;
  private ILookSource lookSource;

  public CharacterAimIK(AnimStateController stateCtrl)
    : base(stateCtrl)
  {
    this.ikObj = new GameObject();
    this.animStateCtrl.aimIK.solver.target = this.ikObj.transform;
    this.animStateCtrl.aimIK.solver.IKPositionWeight = 0.0f;
    this.aimIK = this.animStateCtrl.aimIK;
  }

  public GameObject ikObj { private set; get; }

  public Transform AimTarget { get; set; }

  public void SetIKObj(Transform ikTarget, AnimatorMonitor.IKPriority priority)
  {
    if ((UnityEngine.Object) this.AimTarget != (UnityEngine.Object) null && this.ikPriority > priority)
      return;
    this.AimTarget = ikTarget;
    this.ikPriority = priority;
  }

  public void RmvIKByPriority(AnimatorMonitor.IKPriority priority)
  {
    if (this.ikPriority != priority)
      return;
    this.AimTarget = (Transform) null;
    this.ikPriority = AnimatorMonitor.IKPriority.Normal;
  }

  public override bool RefreshIK(BeObject beObject, AnimatorMonitor monitor)
  {
    AnimatorMonitor.IKTargetType ikTargetType = monitor.IKTarget;
    switch (monitor.ikMask)
    {
      case AnimatorMonitor.IKMask.NoAim:
        ikTargetType = AnimatorMonitor.IKTargetType.None;
        break;
      case AnimatorMonitor.IKMask.LockTarget:
        ikTargetType = AnimatorMonitor.IKTargetType.LockTarget;
        break;
      case AnimatorMonitor.IKMask.Crosshair:
        ikTargetType = AnimatorMonitor.IKTargetType.Crosshair;
        break;
      case AnimatorMonitor.IKMask.FixedPos:
        ikTargetType = AnimatorMonitor.IKTargetType.FixedPos;
        break;
    }
    monitor.ikMask = AnimatorMonitor.IKMask.None;
    if (!(bool) (UnityEngine.Object) this.ikObj || !(bool) (UnityEngine.Object) this.aimIK || this.aimIK.solver == null)
      return false;
    this.BlendOutTime = monitor.skillLogicIKBlendOutTime;
    this.BlendInTime = monitor.skillLogicIKBlendInTime;
    if (ikTargetType == AnimatorMonitor.IKTargetType.None)
    {
      this.AimIKBlendZero(monitor, ikTargetType);
      return false;
    }
    this.blendOutTime = 0.0f;
    Vector3 targetPos = this.GetTargetPos(beObject, monitor, ikTargetType);
    float num1 = 10000f;
    Vector3 position = this.ikObj.transform.position;
    if ((double) monitor.IKMaxAngleSpd > 0.0)
    {
      Transform transform = this.aimIK.transform;
      Vector3 vector3_1 = position - transform.position;
      Vector3 vector3_2 = targetPos - transform.position;
      Vector3 normalized = vector3_2.normalized;
      float num2 = Vector3.Angle(vector3_1.normalized, normalized) / monitor.IKMaxAngleSpd;
      if ((double) num2 > 0.0)
      {
        vector3_2 = position - targetPos;
        num1 = vector3_2.magnitude / num2;
      }
    }
    this.ikObj.transform.position = Vector3.MoveTowards(position, targetPos, num1 * GameGlobalManager.GlobalDeltaTime);
    if ((double) Math.Abs(this.aimIK.solver.IKPositionWeight - 1f) > 1.0 / 1000.0)
    {
      if ((double) this.blendInTime < (double) this.BlendInTime)
      {
        this.aimIK.solver.IKPositionWeight = math.lerp(this.aimIK.solver.IKPositionWeight, 1f, this.blendInTime / this.BlendInTime);
        this.blendInTime += Time.deltaTime;
      }
      else
        this.aimIK.solver.IKPositionWeight = 1f;
    }
    else
      this.blendInTime = 0.0f;
    if ((bool) (UnityEngine.Object) this.aimIK.solver.transform)
    {
      this.animStateCtrl.CalculateAnimDirection();
      this.aimIK.solver.axis = Vector3.Lerp(this.aimIK.solver.axis, this.aimIK.solver.transform.InverseTransformVector(this.aimIK.transform.rotation * this.animStateCtrl.AnimatedDirection), 2f);
      this.aimIK.solver.poleAxis = Vector3.Lerp(this.aimIK.solver.poleAxis, this.aimIK.solver.transform.InverseTransformVector(Vector3.up), 2f);
    }
    this.aimIK.solver.poleWeight = monitor.PoleTargetWeight;
    return true;
  }

  public override bool OnDeadIK(AnimatorMonitor monitor)
  {
    monitor.IKTarget = AnimatorMonitor.IKTargetType.None;
    this.AimIKBlendZero(monitor, AnimatorMonitor.IKTargetType.None);
    return true;
  }

  private Vector3 GetTargetPos(
    BeObject beObject,
    AnimatorMonitor monitor,
    AnimatorMonitor.IKTargetType ikTargetType)
  {
    if ((bool) (UnityEngine.Object) this.AimTarget && ikTargetType == AnimatorMonitor.IKTargetType.LockTarget)
    {
      float num = Vector3.Distance(beObject.beUnit.CameraPosition(), this.AimTarget.position);
      if ((double) monitor.IkIgnoreDistance < (double) num)
        return this.AimTarget.transform.position;
    }
    if (beObject is CharacterObject characterObject)
      this.lookSource = characterObject.CharacterLocomotion.LookSource;
    return this.lookSource != null ? this.GetCameraPoint(beObject.beUnit, monitor) : Vector3.zero;
  }

  private void AimIKBlendZero(AnimatorMonitor monitor, AnimatorMonitor.IKTargetType ikTargetType)
  {
    this.blendInTime = 0.0f;
    if ((bool) (UnityEngine.Object) this.aimIK && this.aimIK.solver != null)
    {
      if ((double) this.aimIK.solver.IKPositionWeight != 0.0)
      {
        if ((double) this.blendOutTime < (double) this.BlendOutTime)
        {
          this.aimIK.solver.IKPositionWeight = math.lerp(this.aimIK.solver.IKPositionWeight, 0.0f, this.blendOutTime / this.BlendOutTime);
          this.blendOutTime += Time.deltaTime;
        }
        else
        {
          monitor.iKPriority = AnimatorMonitor.IKPriority.Normal;
          this.aimIK.solver.poleWeight = 0.0f;
          this.aimIK.solver.IKPositionWeight = 0.0f;
        }
      }
      else
      {
        monitor.iKPriority = AnimatorMonitor.IKPriority.Normal;
        this.blendOutTime = 0.0f;
      }
    }
    this.lastIKTargetType = ikTargetType;
  }

  private Vector3 GetCameraPoint(BeUnit mUnit, AnimatorMonitor mMonitor)
  {
    Vector3 pointPos = mUnit.beObject.GetPointPos(TPSData.PointType.attack);
    int num1 = this.lookSource == null ? 0 : ((bool) (UnityEngine.Object) this.lookSource.Transform ? 1 : 0);
    Vector3 vector3_1 = num1 != 0 ? this.lookSource.LookPosition() : mUnit.CameraPosition();
    Vector3 rhs = num1 != 0 ? this.lookSource.LookDirection(true).normalized : mUnit.CrossDirection().normalized;
    Vector3 vector3_2 = vector3_1;
    float num2 = Vector3.Dot(pointPos - vector3_2, rhs);
    return rhs * (num2 + mMonitor.IkIgnoreDistance) + vector3_1 + rhs * 100f;
  }

  public override Transform GetIKObj()
  {
    return (UnityEngine.Object) this.ikObj == (UnityEngine.Object) null ? (Transform) null : this.ikObj.transform;
  }

  public override void OverrideIKWeight(float overrideIKValue)
  {
    if (!((UnityEngine.Object) this.aimIK != (UnityEngine.Object) null) || this.aimIK.solver == null)
      return;
    this.aimIK.solver.IKPositionWeight = overrideIKValue;
    this.aimIK.solver.axis = this.aimIK.solver.transform.InverseTransformVector(this.aimIK.transform.rotation * this.animStateCtrl.AnimatedDirection);
  }

  public override void Dispose()
  {
    if (!(bool) (UnityEngine.Object) this.ikObj)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.ikObj);
    this.ikObj = (GameObject) null;
  }
}
