// Decompiled with JetBrains decompiler
// Type: SplineMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Spline;
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class SplineMoveComponent : EntityComponentBase
{
  public SharedPFloat mTargetAnchor;
  public SharedPFloat mRotZ;
  public SharedPBool mRotateAlongCurve;
  public SharedPFloat mXYScale;
  public SharedPVector3 mTarget;
  public ProjectileNoPhysicsComponent.MoveBy mMoveBy;
  public SharedPFloat mSpeed;
  public SharedPFloat mTime;
  public int mSplineID;
  public AnimationCurve mControlCurve;
  public SplineMoveComponent.IGetSpeedMult GetSpeedMult;
  public SharedPFloat R_Duration;
  public SharedPBool StopMoveWhenReach;
  public SharedPBool ForwardSlider;
  public MyLayerMask m_LayerMask;
  public SharedPBool IgnoreHitPos;
  public SharedPBool TimeScaleByGlobal;
  public SharedPBool IgnoreTimeScaleByGlobal;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (SplineMoveComponent));
  private GameObject targetSphere;

  public override void EditorInit()
  {
    this.mSpeed = SharedPFloat.Acquire();
    this.mTime = SharedPFloat.Acquire();
    this.mTargetAnchor = SharedPFloat.Acquire();
    this.mTargetAnchor.Value = 1f;
    this.mRotZ = SharedPFloat.Acquire();
    this.mXYScale = SharedPFloat.Acquire();
    this.mXYScale.Value = 1f;
    this.mTarget = SharedPVector3.Acquire();
    this.mRotateAlongCurve = SharedPBool.Acquire();
    this.mRotateAlongCurve.Value = true;
    this.mMoveBy = ProjectileNoPhysicsComponent.MoveBy.指定速度;
    this.GetSpeedMult = (SplineMoveComponent.IGetSpeedMult) new SplineMoveComponent.DynamicSpeed();
    this.GetSpeedMult.EditorInit();
    this.R_Duration = SharedPFloat.Acquire();
    this.StopMoveWhenReach = SharedPBool.Acquire();
    this.ForwardSlider = SharedPBool.Acquire();
    this.IgnoreHitPos = SharedPBool.Acquire();
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.mXYScale?.SafeSetReferenceID(uid);
    this.mTargetAnchor?.SafeSetReferenceID(uid);
    this.mRotZ?.SafeSetReferenceID(uid);
    this.mTarget?.SafeSetReferenceID(uid);
    this.mSpeed?.SafeSetReferenceID(uid);
    this.GetSpeedMult?.SafeSetReferenceID(uid);
    this.mTime?.SafeSetReferenceID(uid);
    this.mRotateAlongCurve?.SafeSetReferenceID(uid);
    this.R_Duration?.SafeSetReferenceID(uid);
    this.StopMoveWhenReach?.SafeSetReferenceID(uid);
    this.ForwardSlider?.SafeSetReferenceID(uid);
    this.IgnoreHitPos?.SafeSetReferenceID(uid);
    this.TimeScaleByGlobal?.SafeSetReferenceID(uid);
    this.IgnoreTimeScaleByGlobal?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SplineMoveComponent com = ReferencePool.Acquire<SplineMoveComponent>();
    this.CopySelf(com);
    return (IComponent) com;
  }

  protected void CopySelf(SplineMoveComponent com)
  {
    com.mTargetAnchor = this.mTargetAnchor?.Copy();
    com.mRotZ = this.mRotZ?.Copy();
    com.mTarget = this.mTarget?.Copy();
    com.mMoveBy = this.mMoveBy;
    com.mSpeed = this.mSpeed?.Copy();
    com.GetSpeedMult = this.GetSpeedMult?.Copy();
    com.mTime = this.mTime?.Copy();
    com.mRotateAlongCurve = this.mRotateAlongCurve?.Copy();
    com.mXYScale = this.mXYScale?.Copy();
    com.mControlCurve = this.mControlCurve;
    com.mSplineID = this.mSplineID;
    com.R_Duration = this.R_Duration?.Copy();
    com.StopMoveWhenReach = this.StopMoveWhenReach?.Copy();
    com.m_LayerMask = this.m_LayerMask;
    com.ForwardSlider = this.ForwardSlider?.Copy();
    com.IgnoreHitPos = this.IgnoreHitPos?.Copy();
    com.TimeScaleByGlobal = this.TimeScaleByGlobal?.Copy();
    com.IgnoreTimeScaleByGlobal = this.IgnoreTimeScaleByGlobal?.Copy();
  }

  public override void Clear()
  {
    SharedPFloat mXyScale = this.mXYScale;
    if (mXyScale != null)
      ((IReference) mXyScale).Release();
    SharedPFloat mTargetAnchor = this.mTargetAnchor;
    if (mTargetAnchor != null)
      ((IReference) mTargetAnchor).Release();
    SharedPFloat mRotZ = this.mRotZ;
    if (mRotZ != null)
      ((IReference) mRotZ).Release();
    SharedPVector3 mTarget = this.mTarget;
    if (mTarget != null)
      ((IReference) mTarget).Release();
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
    SharedPBool forwardSlider = this.ForwardSlider;
    if (forwardSlider != null)
      ((IReference) forwardSlider).Release();
    SharedPBool ignoreHitPos = this.IgnoreHitPos;
    if (ignoreHitPos != null)
      ((IReference) ignoreHitPos).Release();
    SharedPBool timeScaleByGlobal1 = this.TimeScaleByGlobal;
    if (timeScaleByGlobal1 != null)
      ((IReference) timeScaleByGlobal1).Release();
    SharedPBool timeScaleByGlobal2 = this.IgnoreTimeScaleByGlobal;
    if (timeScaleByGlobal2 == null)
      return;
    ((IReference) timeScaleByGlobal2).Release();
  }

  public float CalDuration()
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
      if (this.mTarget == null || (Object) this.m_EntityObj == (Object) null)
        return 0.0f;
      float num2 = (float) ((double) Vector3.Distance(this.mTarget.Value, this.m_EntityObj.transform.position) / ((double) this.mSpeed.Value * (double) num1) * 1000.0);
      this.R_Duration?.SetValue(num2);
      return num2;
    }
    this.R_Duration?.SetValue(this.mTime.Value / num1);
    return this.mTime.Value / num1;
  }

  public virtual void Move()
  {
    double num1 = (double) this.CalDuration();
    byte num2 = 1;
    if (this.StopMoveWhenReach != null && this.StopMoveWhenReach.Value)
      num2 = (byte) 0;
    byte num3 = 0;
    SharedPBool forwardSlider = this.ForwardSlider;
    if (forwardSlider != null && forwardSlider.Value)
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
    SharedPBool ignoreHitPos = this.IgnoreHitPos;
    byte num8 = (ignoreHitPos != null ? (ignoreHitPos.Value ? 1 : 0) : 0) != 0 ? (byte) 1 : (byte) 0;
    SharedPBool timeScaleByGlobal = this.IgnoreTimeScaleByGlobal;
    byte num9 = (timeScaleByGlobal != null ? (timeScaleByGlobal.Value ? 1 : 0) : 0) != 0 ? (byte) 1 : (byte) 0;
    if (this.TimeScaleByGlobal != null)
      num9 = this.TimeScaleByGlobal.Value ? (byte) 1 : (byte) 0;
    Singleton<SplineManager>.GetInstance().CreateSpline(new SplineCreateData()
    {
      uid = this.UID,
      splineID = this.mSplineID,
      splineLevelIndex = Mathf.RoundToInt(this.mXYScale.Value * 100f),
      targetPosition = this.mTarget.Value,
      rotationZAxis = this.mRotZ.Value,
      targetAnchorRatio = this.mTargetAnchor.Value,
      moveMode = this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度 ? SplineMoveMode.BySpeed : SplineMoveMode.ByTime,
      moveSpeed = num5,
      finishTime = num6,
      followRotation = num7,
      splineClosed = (byte) 0,
      sliding = num2,
      forwardSliding = num3,
      TrackMoveOnSlider = (byte) 0,
      TrackMoveOnSplineMove = (byte) 0,
      StopTrackMove = (byte) 0,
      TrackDelay = 0.0f,
      RotationSpeed = 0.0f,
      LayerMask = (LayerMask) this.m_LayerMask.value,
      ignoreHitPos = num8,
      timeScaleByGlobal = num9
    }, this.m_EntityObj.transform, this.mControlCurve);
  }

  public override bool OnEnter()
  {
    using (SplineMoveComponent.s_PreparePerfMarker.Auto())
      this.Move();
    return true;
  }

  public override bool OnExit()
  {
    Singleton<SplineManager>.GetInstance().CloseSpline(this.UID);
    return true;
  }

  public interface IGetSpeedMult : 
    IDynamicReference,
    IDynamicCopy<SplineMoveComponent.IGetSpeedMult>,
    IReference,
    IDynamicEditorInit
  {
    float GetSpeed(BeUnit originalCreator);
  }

  public class DynamicSpeed : 
    SplineMoveComponent.IGetSpeedMult,
    IDynamicReference,
    IDynamicCopy<SplineMoveComponent.IGetSpeedMult>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPFloat mSpeedMult;

    public void EditorInit()
    {
      this.mSpeedMult = SharedPFloat.Acquire();
      this.mSpeedMult.Value = 1f;
    }

    public void SafeSetReferenceID(int id) => this.mSpeedMult?.SafeSetReferenceID(id);

    public SplineMoveComponent.IGetSpeedMult Copy()
    {
      SplineMoveComponent.DynamicSpeed dynamicSpeed = ReferencePool.Acquire<SplineMoveComponent.DynamicSpeed>();
      dynamicSpeed.mSpeedMult = this.mSpeedMult?.Copy();
      return (SplineMoveComponent.IGetSpeedMult) dynamicSpeed;
    }

    public float GetSpeed(BeUnit originalCreator)
    {
      SharedPFloat mSpeedMult = this.mSpeedMult;
      return mSpeedMult == null ? 0.0f : mSpeedMult.Value;
    }

    public void Clear()
    {
      SharedPFloat mSpeedMult = this.mSpeedMult;
      if (mSpeedMult == null)
        return;
      ((IReference) mSpeedMult).Release();
    }
  }

  public class SpeedComeFromOriginCreator : 
    SplineMoveComponent.IGetSpeedMult,
    IDynamicReference,
    IDynamicCopy<SplineMoveComponent.IGetSpeedMult>,
    IReference,
    IDynamicEditorInit
  {
    public void SafeSetReferenceID(int id)
    {
    }

    public SplineMoveComponent.IGetSpeedMult Copy()
    {
      return (SplineMoveComponent.IGetSpeedMult) ReferencePool.Acquire<SplineMoveComponent.SpeedComeFromOriginCreator>();
    }

    public float GetSpeed(BeUnit originalCreator)
    {
      return originalCreator.GetAttrValue(AttributeType.ProjectileSpd, AttributeStateType.Final, false);
    }

    public void Clear()
    {
    }

    public void EditorInit()
    {
    }
  }
}
