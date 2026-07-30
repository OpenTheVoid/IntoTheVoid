// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ControlUnitIKState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Control unit AimIK weight and config (blending supported)")]
[TaskCategory("RORCustom/Unit IK Control")]
public class ControlUnitIKState : Action
{
  [Header("IK索引 (针对多AimIK的第几个)")]
  public SharedInt ikIndex = (SharedInt) 0;
  [Header("最大角速度 (°/s，-1表示不限制)")]
  public SharedFloat maxAngleSpeed = -1f;
  [Header("是否开启IK (true→权重1, false→权重0)")]
  public SharedBool enableIK = (SharedBool) true;
  [Header("融合时间(ms)")]
  public SharedInt blendTimeMs = (SharedInt) 300;
  [Header("目标对象 (GameObject)")]
  public SharedGameObject targetObject;
  [Header("挂点名称 (子节点或Socket)")]
  public TPSData.PointType Point;
  [Header("固定位置 (Vector3，可选)")]
  public SharedVector3 targetPos;
  [Header("技能ExcelID (可选)")]
  public SharedInt ownerExcelID = (SharedInt) 0;
  private AnimStateController animStateCtrl;
  private AnimatorMonitor monitor;
  private float elapsed;
  private float duration;
  private float startWeight;
  private float targetWeight;
  private bool initialized;

  public override void OnStart()
  {
    this.animStateCtrl = this.gameObject.GetComponent<AnimStateController>();
    this.monitor = this.gameObject.GetComponent<AnimatorMonitor>();
    if ((UnityEngine.Object) this.animStateCtrl == (UnityEngine.Object) null || (UnityEngine.Object) this.monitor == (UnityEngine.Object) null)
    {
      this.initialized = false;
    }
    else
    {
      this.initialized = true;
      SharedInt blendTimeMs = this.blendTimeMs;
      this.duration = Mathf.Max(0.0f, (float) ((blendTimeMs != null ? (double) blendTimeMs.Value : 0.0) / 1000.0));
      SharedBool enableIk1 = this.enableIK;
      this.targetWeight = (enableIk1 != null ? (enableIk1.Value ? 1 : 0) : 1) != 0 ? 1f : 0.0f;
      this.startWeight = this.animStateCtrl.overrideIKValue;
      if (!Mathf.Approximately(this.startWeight, 0.0f) && !Mathf.Approximately(this.startWeight, 1f))
      {
        SharedBool enableIk2 = this.enableIK;
        this.startWeight = (enableIk2 != null ? (enableIk2.Value ? 1 : 0) : 1) != 0 ? 0.0f : 1f;
      }
      this.animStateCtrl.overrideIKValue = this.startWeight;
      this.animStateCtrl.needIk = true;
      this.monitor.VfxIKValid = true;
      this.monitor.inSkillLogicIkTrack = true;
      SharedInt ikIndex = this.ikIndex;
      int index1 = ikIndex != null ? ikIndex.Value : 0;
      SharedInt ownerExcelId = this.ownerExcelID;
      int skillID = ownerExcelId != null ? ownerExcelId.Value : 0;
      AnimatorMonitor.IKTargetType ikTargetType = AnimatorMonitor.IKTargetType.None;
      SharedBool enableIk3 = this.enableIK;
      if ((enableIk3 != null ? (enableIk3.Value ? 1 : 0) : 1) != 0)
      {
        GameObject go = this.targetObject?.Value;
        if ((UnityEngine.Object) go != (UnityEngine.Object) null)
        {
          BeUnit beUnit = go.TryGetBeUnit();
          if (beUnit != null)
          {
            this.animStateCtrl.SetIKAimTargetUnit(beUnit, this.Point, index: index1);
            ikTargetType = AnimatorMonitor.IKTargetType.LockTarget;
          }
        }
        else
        {
          this.animStateCtrl.SkillSetIKAimPos(skillID, this.targetPos.Value, index: index1);
          ikTargetType = AnimatorMonitor.IKTargetType.FixedPos;
        }
      }
      else
        ikTargetType = AnimatorMonitor.IKTargetType.None;
      AnimatorMonitor monitor = this.monitor;
      int ikTarget = (int) ikTargetType;
      int index2 = index1;
      SharedFloat maxAngleSpeed = this.maxAngleSpeed;
      double maxAngleSpd = maxAngleSpeed != null ? (double) maxAngleSpeed.Value : -1.0;
      double duration = (double) this.duration;
      ControlUnitIKState.TryInjectEnemyIKConfig(monitor, (AnimatorMonitor.IKTargetType) ikTarget, index2, (float) maxAngleSpd, (float) duration);
      this.elapsed = 0.0f;
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (!this.initialized)
      return TaskStatus.Failure;
    if ((double) this.duration <= 0.0)
    {
      this.animStateCtrl.overrideIKValue = this.targetWeight;
      return TaskStatus.Success;
    }
    this.elapsed += Time.deltaTime;
    this.animStateCtrl.overrideIKValue = Mathf.Lerp(this.startWeight, this.targetWeight, Mathf.Clamp01(this.elapsed / this.duration));
    if ((double) this.elapsed < (double) this.duration)
      return TaskStatus.Running;
    this.animStateCtrl.overrideIKValue = this.targetWeight;
    return TaskStatus.Success;
  }

  private static void TryInjectEnemyIKConfig(
    AnimatorMonitor monitor,
    AnimatorMonitor.IKTargetType ikTarget,
    int index,
    float maxAngleSpd,
    float blendSec)
  {
    try
    {
      monitor.skillLogicIKBlendInTime = blendSec;
      monitor.skillLogicIKBlendOutTime = blendSec;
      monitor.PoleTargetWeight = 1f;
      monitor.IKMaxAngleSpd = maxAngleSpd;
      monitor.VfxIKValid = true;
      monitor.IKTarget = ikTarget;
      monitor.inSkillLogicIkTrack = true;
    }
    catch (Exception ex)
    {
      LogManager.LogError("ControlUnitIKState: Apply IK config failed -> " + ex.Message);
    }
  }

  public override void OnReset()
  {
    base.OnReset();
    this.elapsed = 0.0f;
    this.duration = 0.0f;
    this.startWeight = 0.0f;
    this.targetWeight = 0.0f;
    this.initialized = false;
    this.animStateCtrl = (AnimStateController) null;
    this.monitor = (AnimatorMonitor) null;
  }
}
