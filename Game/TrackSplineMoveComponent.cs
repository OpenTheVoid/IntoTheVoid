// Decompiled with JetBrains decompiler
// Type: TrackSplineMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.ISelectGameObjectFunc;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class TrackSplineMoveComponent : SplineMoveComponent
{
  public SharedPBool ForceTrackOnSplineMove;
  public SharedPBool ForceTrackOnSlider;
  public SharedPBool ForceExitTrack;
  public ITargetObject[] TrackTarget;
  public SharedPFloat TrackDelay;
  public SharedPFloat TrackRotationSpeed;
  public ITrackSearchCondition[] SearchCondition;
  public ITrackSearchCondition[] ExitTrackState;

  public override void OnAwake(int uid)
  {
    this.ForceTrackOnSplineMove?.SafeSetReferenceID(uid);
    this.ForceTrackOnSlider?.SafeSetReferenceID(uid);
    this.ForceExitTrack?.SafeSetReferenceID(uid);
    ITargetObject[] trackTarget = this.TrackTarget;
    if (trackTarget != null)
      trackTarget.SafeSetReferenceID(uid);
    this.TrackDelay?.SafeSetReferenceID(uid);
    this.TrackRotationSpeed?.SafeSetReferenceID(uid);
    ITrackSearchCondition[] searchCondition = this.SearchCondition;
    if (searchCondition != null)
      searchCondition.SafeSetReferenceID(uid);
    ITrackSearchCondition[] exitTrackState = this.ExitTrackState;
    if (exitTrackState != null)
      exitTrackState.SafeSetReferenceID(uid);
    base.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    TrackSplineMoveComponent com = ReferencePool.Acquire<TrackSplineMoveComponent>();
    com.ForceTrackOnSlider = this.ForceTrackOnSlider?.Copy();
    com.ForceTrackOnSplineMove = this.ForceTrackOnSplineMove?.Copy();
    com.ForceExitTrack = this.ForceExitTrack?.Copy();
    TrackSplineMoveComponent splineMoveComponent1 = com;
    ITargetObject[] trackTarget = this.TrackTarget;
    ITargetObject[] targetObjectArray = trackTarget != null ? trackTarget.Copy() : (ITargetObject[]) null;
    splineMoveComponent1.TrackTarget = targetObjectArray;
    com.TrackDelay = this.TrackDelay?.Copy();
    com.TrackRotationSpeed = this.TrackRotationSpeed?.Copy();
    TrackSplineMoveComponent splineMoveComponent2 = com;
    ITrackSearchCondition[] searchCondition = this.SearchCondition;
    ITrackSearchCondition[] trackSearchConditionArray1 = searchCondition != null ? searchCondition.Copy() : (ITrackSearchCondition[]) null;
    splineMoveComponent2.SearchCondition = trackSearchConditionArray1;
    TrackSplineMoveComponent splineMoveComponent3 = com;
    ITrackSearchCondition[] exitTrackState = this.ExitTrackState;
    ITrackSearchCondition[] trackSearchConditionArray2 = exitTrackState != null ? exitTrackState.Copy() : (ITrackSearchCondition[]) null;
    splineMoveComponent3.ExitTrackState = trackSearchConditionArray2;
    this.CopySelf((SplineMoveComponent) com);
    return (IComponent) com;
  }

  public override void Clear()
  {
    SharedPBool forceTrackOnSlider = this.ForceTrackOnSlider;
    if (forceTrackOnSlider != null)
      ((IReference) forceTrackOnSlider).Release();
    SharedPBool trackOnSplineMove = this.ForceTrackOnSplineMove;
    if (trackOnSplineMove != null)
      ((IReference) trackOnSplineMove).Release();
    SharedPBool forceExitTrack = this.ForceExitTrack;
    if (forceExitTrack != null)
      ((IReference) forceExitTrack).Release();
    SharedPFloat trackDelay = this.TrackDelay;
    if (trackDelay != null)
      ((IReference) trackDelay).Release();
    SharedPFloat trackRotationSpeed = this.TrackRotationSpeed;
    if (trackRotationSpeed != null)
      ((IReference) trackRotationSpeed).Release();
    ITargetObject[] trackTarget = this.TrackTarget;
    if (trackTarget != null)
      trackTarget.Release();
    ITrackSearchCondition[] searchCondition = this.SearchCondition;
    if (searchCondition != null)
      searchCondition.Release();
    ITrackSearchCondition[] exitTrackState = this.ExitTrackState;
    if (exitTrackState != null)
      exitTrackState.Release();
    base.Clear();
  }

  public override bool OnEnter()
  {
    this.Move();
    return true;
  }

  public override bool OnExit()
  {
    Singleton<SplineManager>.GetInstance().CloseSplineImmediate(this.UID);
    return true;
  }

  public override void Move()
  {
    double num1 = (double) this.CalDuration();
    byte num2 = 1;
    if (this.StopMoveWhenReach != null && this.StopMoveWhenReach.Value)
      num2 = (byte) 0;
    byte num3 = 0;
    if (this.ForwardSlider != null && this.ForwardSlider.Value)
      num3 = (byte) 1;
    SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
    float num4 = getSpeedMult != null ? getSpeedMult.GetSpeed(this.m_Entity.OriginalCreator) : 1f;
    Singleton<SplineManager>.GetInstance().CloseSplineImmediate(this.UID);
    if (this.mTarget == null || (Object) this.m_EntityObj == (Object) null)
      return;
    SharedPFloat mSpeed = this.mSpeed;
    float num5 = mSpeed != null ? mSpeed.Value * num4 : 0.0f;
    SharedPFloat mTime = this.mTime;
    float num6 = mTime != null ? mTime.Value / 1000f / num4 : 0.0f;
    SharedPBool rotateAlongCurve = this.mRotateAlongCurve;
    byte num7 = (rotateAlongCurve != null ? (rotateAlongCurve.Value ? 1 : 0) : 0) != 0 ? (byte) 1 : (byte) 0;
    SplineManager instance = Singleton<SplineManager>.GetInstance();
    SplineCreateData splineCreateData = new SplineCreateData();
    splineCreateData.uid = this.UID;
    splineCreateData.splineID = this.mSplineID;
    splineCreateData.splineLevelIndex = Mathf.RoundToInt(this.mXYScale.Value * 100f);
    splineCreateData.targetPosition = this.mTarget.Value;
    splineCreateData.rotationZAxis = this.mRotZ.Value;
    splineCreateData.targetAnchorRatio = this.mTargetAnchor.Value;
    splineCreateData.moveMode = this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度 ? SplineMoveMode.BySpeed : SplineMoveMode.ByTime;
    splineCreateData.moveSpeed = num5;
    splineCreateData.finishTime = num6;
    splineCreateData.followRotation = num7;
    splineCreateData.splineClosed = (byte) 0;
    splineCreateData.sliding = num2;
    splineCreateData.forwardSliding = num3;
    ref SplineCreateData local1 = ref splineCreateData;
    SharedPBool forceTrackOnSlider = this.ForceTrackOnSlider;
    int num8 = (forceTrackOnSlider != null ? (forceTrackOnSlider.Value ? 1 : 0) : 0) != 0 ? 1 : 0;
    local1.TrackMoveOnSlider = (byte) num8;
    ref SplineCreateData local2 = ref splineCreateData;
    SharedPBool trackOnSplineMove = this.ForceTrackOnSplineMove;
    int num9 = (trackOnSplineMove != null ? (trackOnSplineMove.Value ? 1 : 0) : 0) != 0 ? 1 : 0;
    local2.TrackMoveOnSplineMove = (byte) num9;
    ref SplineCreateData local3 = ref splineCreateData;
    SharedPBool forceExitTrack = this.ForceExitTrack;
    int num10 = (forceExitTrack != null ? (forceExitTrack.Value ? 1 : 0) : 0) != 0 ? 1 : 0;
    local3.StopTrackMove = (byte) num10;
    ref SplineCreateData local4 = ref splineCreateData;
    SharedPFloat trackDelay = this.TrackDelay;
    double num11 = trackDelay != null ? (double) trackDelay.Value : 0.0;
    local4.TrackDelay = (float) num11;
    ref SplineCreateData local5 = ref splineCreateData;
    SharedPFloat trackRotationSpeed = this.TrackRotationSpeed;
    double num12 = trackRotationSpeed != null ? (double) trackRotationSpeed.Value : 0.0;
    local5.RotationSpeed = (float) num12;
    splineCreateData.LayerMask = (LayerMask) this.m_LayerMask.value;
    SplineCreateData createData = splineCreateData;
    Transform transform = this.m_EntityObj.transform;
    AnimationCurve mControlCurve = this.mControlCurve;
    ITargetObject[] trackTarget = this.TrackTarget;
    ITrackSearchCondition[] searchCondition = this.SearchCondition;
    ITrackSearchCondition[] exitTrackState = this.ExitTrackState;
    instance.CreateSpline(createData, transform, mControlCurve, trackTarget, searchCondition, exitTrackState);
  }
}
