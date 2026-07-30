// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SplineMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SplineMove : TrackMoveBase
{
  public SharedPFloat mTargetAnchor;
  public SharedPFloat mRotZ;
  public SharedPBool mRotateAlongCurve;
  public SharedPFloat mXYScale;
  public ProjectileNoPhysicsComponent.MoveBy mMoveBy;
  public SharedPFloat mSpeed;
  public SharedPFloat mTime;
  public int mSplineID;
  public AnimationCurve mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public SplineMoveComponent.IGetSpeedMult GetSpeedMult;
  public SharedPFloat R_Duration;
  public SharedPBool StopMoveWhenReach;
  public SharedPBool ForwardSlider;
  public SharedPBool InfiniteTime;
  public MyLayerMask m_LayerMask;
  private float curTimer;

  public override ITrackMoveInterface Copy()
  {
    SplineMove splineMove = ReferencePool.Acquire<SplineMove>();
    splineMove.Weight = this.Weight?.Copy();
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    splineMove.SelectFirstTargetFunc = selectFirstTargetFunc != null ? selectFirstTargetFunc.Copy() : (ITarget[]) null;
    splineMove.R_BeUnit = this.R_BeUnit?.Copy();
    splineMove.mTargetAnchor = this.mTargetAnchor?.Copy();
    splineMove.mRotZ = this.mRotZ?.Copy();
    splineMove.mMoveBy = this.mMoveBy;
    splineMove.mSpeed = this.mSpeed?.Copy();
    splineMove.GetSpeedMult = this.GetSpeedMult?.Copy();
    splineMove.mTime = this.mTime?.Copy();
    splineMove.mRotateAlongCurve = this.mRotateAlongCurve?.Copy();
    splineMove.mXYScale = this.mXYScale?.Copy();
    splineMove.mControlCurve = this.mControlCurve;
    splineMove.mSplineID = this.mSplineID;
    splineMove.R_Duration = this.R_Duration?.Copy();
    splineMove.StopMoveWhenReach = this.StopMoveWhenReach?.Copy();
    splineMove.InfiniteTime = this.InfiniteTime?.Copy();
    splineMove.m_LayerMask = this.m_LayerMask;
    splineMove.ForwardSlider = this.ForwardSlider?.Copy();
    return (ITrackMoveInterface) splineMove;
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.mXYScale?.SafeSetReferenceID(uid);
    this.mTargetAnchor?.SafeSetReferenceID(uid);
    this.mRotZ?.SafeSetReferenceID(uid);
    this.mSpeed?.SafeSetReferenceID(uid);
    this.GetSpeedMult?.SafeSetReferenceID(uid);
    this.mTime?.SafeSetReferenceID(uid);
    this.mRotateAlongCurve?.SafeSetReferenceID(uid);
    this.R_Duration?.SafeSetReferenceID(uid);
    this.StopMoveWhenReach?.SafeSetReferenceID(uid);
    this.InfiniteTime?.SafeSetReferenceID(uid);
    this.ForwardSlider?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat mXyScale = this.mXYScale;
    if (mXyScale != null)
      ((IReference) mXyScale).Release();
    SharedPFloat mTargetAnchor = this.mTargetAnchor;
    if (mTargetAnchor != null)
      ((IReference) mTargetAnchor).Release();
    SharedPFloat mRotZ = this.mRotZ;
    if (mRotZ != null)
      ((IReference) mRotZ).Release();
    SharedPFloat mSpeed = this.mSpeed;
    if (mSpeed != null)
      ((IReference) mSpeed).Release();
    SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
    if (getSpeedMult != null)
      ((IReference) getSpeedMult).Release();
    SharedPFloat mTime = this.mTime;
    if (mTime != null)
      ((IReference) mTime).Release();
    SharedPBool rotateAlongCurve = this.mRotateAlongCurve;
    if (rotateAlongCurve != null)
      ((IReference) rotateAlongCurve).Release();
    SharedPFloat rDuration = this.R_Duration;
    if (rDuration != null)
      ((IReference) rDuration).Release();
    SharedPBool stopMoveWhenReach = this.StopMoveWhenReach;
    if (stopMoveWhenReach != null)
      ((IReference) stopMoveWhenReach).Release();
    SharedPBool infiniteTime = this.InfiniteTime;
    if (infiniteTime != null)
      ((IReference) infiniteTime).Release();
    SharedPBool forwardSlider = this.ForwardSlider;
    if (forwardSlider == null)
      return;
    ((IReference) forwardSlider).Release();
  }

  public float CalDuration(Vector3 targetPos)
  {
    float num1;
    if (this.m_Entity?.OriginalCreator == null)
    {
      num1 = 1f;
    }
    else
    {
      SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
      num1 = getSpeedMult != null ? getSpeedMult.GetSpeed(this.m_Entity.OriginalCreator) : 1f;
    }
    if (this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度)
    {
      float num2 = (float) ((double) Vector3.Distance(targetPos, this.m_EntityObj.transform.position) / ((double) this.mSpeed.Value * (double) num1) * 1000.0);
      this.R_Duration?.SetValue(num2);
      return num2;
    }
    this.R_Duration?.SetValue(this.mTime.Value / num1);
    return this.mTime.Value / num1;
  }

  public override bool IsMoveNext()
  {
    this.curTimer -= Time.deltaTime * 1000f;
    return (double) this.curTimer <= 0.0;
  }

  public void Move()
  {
    BeUnit beUnit = (BeUnit) null;
    Vector3 zero = Vector3.zero;
    this.SelectTargetPos(ref beUnit, ref zero);
    float num1 = this.CalDuration(zero);
    this.curTimer = this.Weight == null ? num1 : this.Weight.Value * num1;
    byte num2 = 1;
    if (this.StopMoveWhenReach != null && this.StopMoveWhenReach.Value)
      num2 = (byte) 0;
    byte num3 = 0;
    if (this.ForwardSlider != null && this.ForwardSlider.Value)
      num3 = (byte) 1;
    if (this.InfiniteTime != null && this.InfiniteTime.Value)
      this.curTimer = (float) int.MaxValue;
    SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
    float num4 = getSpeedMult != null ? getSpeedMult.GetSpeed(this.m_Entity.OriginalCreator) : 1f;
    Singleton<SplineManager>.GetInstance().CloseSplineImmediate(this.UID);
    SplineManager instance = Singleton<SplineManager>.GetInstance();
    SplineCreateData splineCreateData = new SplineCreateData();
    splineCreateData.uid = this.UID;
    splineCreateData.splineID = this.mSplineID;
    splineCreateData.targetPosition = zero;
    splineCreateData.rotationZAxis = this.mRotZ.Value;
    splineCreateData.targetAnchorRatio = this.mTargetAnchor.Value;
    splineCreateData.splineLevelIndex = Mathf.RoundToInt(this.mXYScale.Value * 100f);
    splineCreateData.moveMode = this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度 ? SplineMoveMode.BySpeed : SplineMoveMode.ByTime;
    splineCreateData.moveSpeed = this.mSpeed.Value * num4;
    splineCreateData.finishTime = this.mTime.Value / 1000f / num4;
    ref SplineCreateData local = ref splineCreateData;
    SharedPBool rotateAlongCurve = this.mRotateAlongCurve;
    int num5 = (rotateAlongCurve != null ? (rotateAlongCurve.Value ? 1 : 0) : 0) != 0 ? 1 : 0;
    local.followRotation = (byte) num5;
    splineCreateData.splineClosed = (byte) 0;
    splineCreateData.sliding = num2;
    splineCreateData.forwardSliding = num3;
    splineCreateData.ignoreHitPos = (byte) 1;
    SplineCreateData createData = splineCreateData;
    Transform transform = this.m_EntityObj.transform;
    AnimationCurve mControlCurve = this.mControlCurve;
    instance.CreateSpline(createData, transform, mControlCurve);
  }

  public override bool OnEnter()
  {
    this.Move();
    return true;
  }

  public override bool OnExit()
  {
    Singleton<SplineManager>.GetInstance().CloseSpline(this.UID);
    return true;
  }
}
