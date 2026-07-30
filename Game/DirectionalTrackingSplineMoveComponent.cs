// Decompiled with JetBrains decompiler
// Type: DirectionalTrackingSplineMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.ISelectGameObjectFunc;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class DirectionalTrackingSplineMoveComponent : EntityComponentBase
{
  public SharedPFloat MoveSpeed;
  public SharedPFloat TrackingAngularSpeed;
  public ITargetObject[] TrackingTarget;
  public MyLayerMask LayerMask;
  public ITrackSearchCondition[] ExitTrackCond;
  private SplineCreateData createData;

  public override void EditorInit()
  {
    this.MoveSpeed = SharedPFloat.Acquire(5f);
    this.TrackingAngularSpeed = SharedPFloat.Acquire(90f);
    this.TrackingTarget = new ITargetObject[1];
    this.TrackingTarget[0] = (ITargetObject) new TPS.RunTime.ISelectGameObjectFunc.DynamicBeUnit();
  }

  public override void OnAwake(int uid)
  {
    this.MoveSpeed?.SafeSetReferenceID(uid);
    this.TrackingAngularSpeed?.SafeSetReferenceID(uid);
    ITargetObject[] trackingTarget = this.TrackingTarget;
    if (trackingTarget != null)
      trackingTarget.SafeSetReferenceID(uid);
    ITrackSearchCondition[] exitTrackCond = this.ExitTrackCond;
    if (exitTrackCond == null)
      return;
    exitTrackCond.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DirectionalTrackingSplineMoveComponent splineMoveComponent = ReferencePool.Acquire<DirectionalTrackingSplineMoveComponent>();
    splineMoveComponent.MoveSpeed = this.MoveSpeed?.Copy();
    splineMoveComponent.TrackingAngularSpeed = this.TrackingAngularSpeed?.Copy();
    ITargetObject[] trackingTarget = this.TrackingTarget;
    splineMoveComponent.TrackingTarget = trackingTarget != null ? trackingTarget.Copy() : (ITargetObject[]) null;
    splineMoveComponent.LayerMask = this.LayerMask;
    ITrackSearchCondition[] exitTrackCond = this.ExitTrackCond;
    splineMoveComponent.ExitTrackCond = exitTrackCond != null ? exitTrackCond.Copy() : (ITrackSearchCondition[]) null;
    return (IComponent) splineMoveComponent;
  }

  public override void Clear()
  {
    SharedPFloat moveSpeed = this.MoveSpeed;
    if (moveSpeed != null)
      ((IReference) moveSpeed).Release();
    SharedPFloat trackingAngularSpeed = this.TrackingAngularSpeed;
    if (trackingAngularSpeed != null)
      ((IReference) trackingAngularSpeed).Release();
    ITargetObject[] trackingTarget = this.TrackingTarget;
    if (trackingTarget != null)
      trackingTarget.Release();
    ITrackSearchCondition[] exitTrackCond = this.ExitTrackCond;
    if (exitTrackCond == null)
      return;
    exitTrackCond.Release();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj == (Object) null || this.TrackingTarget == null || this.TrackingTarget.Length == 0)
      return false;
    Vector3 targetPos = this.m_EntityObj.transform.position;
    for (int index = 0; index < this.TrackingTarget.Length; ++index)
    {
      ITargetObject targetObject = this.TrackingTarget[index];
      if (targetObject != null && targetObject.TryGetTargetPosition(this.m_Entity, out targetPos))
        break;
    }
    SplineCreateData splineCreateData = new SplineCreateData();
    splineCreateData.uid = this.UID;
    splineCreateData.splineID = 86877;
    splineCreateData.splineLevelIndex = 100;
    splineCreateData.targetPosition = targetPos;
    splineCreateData.targetAnchorRatio = 1f;
    splineCreateData.LayerMask = (UnityEngine.LayerMask) this.LayerMask.value;
    splineCreateData.finishTime = 0.0f;
    ref SplineCreateData local1 = ref splineCreateData;
    SharedPFloat moveSpeed = this.MoveSpeed;
    double num1 = moveSpeed != null ? (double) moveSpeed.GetValue() : 5.0;
    local1.moveSpeed = (float) num1;
    splineCreateData.moveMode = SplineMoveMode.BySpeed;
    splineCreateData.followRotation = (byte) 1;
    splineCreateData.splineClosed = (byte) 0;
    splineCreateData.sliding = (byte) 1;
    splineCreateData.forwardSliding = (byte) 0;
    splineCreateData.TrackMoveOnSlider = (byte) 1;
    splineCreateData.TrackMoveOnSplineMove = (byte) 1;
    splineCreateData.StopTrackMove = (byte) 1;
    splineCreateData.TrackDelay = 0.0f;
    ref SplineCreateData local2 = ref splineCreateData;
    SharedPFloat trackingAngularSpeed = this.TrackingAngularSpeed;
    double num2 = trackingAngularSpeed != null ? (double) trackingAngularSpeed.GetValue() : 90.0;
    local2.RotationSpeed = (float) num2;
    splineCreateData.ignoreHitPos = (byte) 0;
    splineCreateData.timeScaleByGlobal = (byte) 1;
    splineCreateData.exitForever = (byte) 1;
    this.createData = splineCreateData;
    AnimationCurve easeCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 0.0f);
    Singleton<SplineManager>.GetInstance().CreateSpline(this.createData, this.m_EntityObj.transform, easeCurve, this.TrackingTarget, exitCond: this.ExitTrackCond);
    return true;
  }

  public override bool OnExit()
  {
    Singleton<SplineManager>.GetInstance().CloseSplineImmediate(this.createData.uid);
    return true;
  }
}
