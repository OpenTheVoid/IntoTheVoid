// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackMoveBeta
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TrackMoveBeta : TrackMoveBase
{
  public SharedPFloat Speed;
  public SharedPInt RotateSpeed;
  public SharedPInt SearchRange;
  public MyLayerMask m_LayerMask;
  [Tooltip("Increase the intensity depending on the ditance.")]
  public AnimationCurve DistanceInfluence = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  public SharedPBool Slider;
  private CoroutineHandle _handle;
  private float m_searchRange = 10f;
  private Vector3 speed = new Vector3(2f, 2f, 5f);
  private int rotateSpeed = 90;
  private float _maxDistance;
  private float _targetDistance;
  private float _distance;
  private bool slider;
  private BeUnit targetBeUnit;
  private Vector3 targetPos = Vector3.zero;

  public override bool OnEnter()
  {
    this.speed = this.Speed == null ? new Vector3(2f, 2f, 2f) : new Vector3(this.Speed.Value, this.Speed.Value, this.Speed.Value);
    SharedPInt rotateSpeed = this.RotateSpeed;
    this.rotateSpeed = rotateSpeed != null ? rotateSpeed.Value : 90;
    SharedPInt searchRange = this.SearchRange;
    this.m_searchRange = searchRange != null ? (float) searchRange.Value : 10f;
    BeUnit beUnit = (BeUnit) null;
    Vector3 zero = Vector3.zero;
    this.SelectTargetPos(ref beUnit, ref zero);
    SharedPBool slider = this.Slider;
    this.slider = slider != null && slider.Value;
    this._maxDistance = Vector3.Distance(zero, this.m_EntityObj.transform.position);
    this._targetDistance = this.Weight != null ? this._maxDistance * this.Weight.Value : this._maxDistance;
    this._distance = this._maxDistance;
    this.speed = this.m_EntityObj.transform.TransformDirection(this.speed);
    Singleton<SplineManager>.instance.CreateTrackSpline(new TrackSplineCreateData()
    {
      uid = this.m_Entity.UID,
      offsetDistance = this._maxDistance - this._targetDistance,
      targetPosition = zero,
      rotateSpeed = this.rotateSpeed,
      speed = this.speed,
      sliding = this.slider ? (byte) 1 : (byte) 0,
      reachTarget = (byte) 0,
      searchRange = this.m_searchRange,
      forwardNormal = this.m_EntityObj.transform.forward,
      impactLayers = (LayerMask) this.m_LayerMask.value
    }, this.m_EntityObj.transform, this.DistanceInfluence);
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnUpdate), MEC.Segment.Update);
    return true;
  }

  private void OnUpdate()
  {
    this.SelectTargetPos(ref this.targetBeUnit, ref this.targetPos);
    if (this.targetPos.IsNaN())
      return;
    Singleton<SplineManager>.instance.RefreshTrackTargetPos(this.m_Entity.UID, this.targetPos);
  }

  public override bool IsMoveNext()
  {
    return !this.slider && (double) this._distance <= (double) this._maxDistance - (double) this._targetDistance;
  }

  public override bool OnExit()
  {
    this.m_searchRange = 0.0f;
    this.speed = Vector3.zero;
    this.rotateSpeed = 0;
    this._maxDistance = 0.0f;
    this._targetDistance = 0.0f;
    this._distance = 0.0f;
    Singleton<SplineManager>.instance.CloseTrackSplineImmediate(this.m_Entity.UID);
    Timing.KillCoroutines(this._handle);
    return true;
  }

  public override ITrackMoveInterface Copy()
  {
    TrackMoveBeta trackMoveBeta = ReferencePool.Acquire<TrackMoveBeta>();
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    trackMoveBeta.SelectFirstTargetFunc = selectFirstTargetFunc != null ? selectFirstTargetFunc.Copy() : (ITarget[]) null;
    trackMoveBeta.Speed = this.Speed?.Copy();
    trackMoveBeta.Weight = this.Weight?.Copy();
    trackMoveBeta.R_BeUnit = this.R_BeUnit?.Copy();
    trackMoveBeta.RotateSpeed = this.RotateSpeed?.Copy();
    trackMoveBeta.SearchRange = this.SearchRange?.Copy();
    trackMoveBeta.DistanceInfluence = this.DistanceInfluence;
    trackMoveBeta.Slider = this.Slider?.Copy();
    trackMoveBeta.m_LayerMask = this.m_LayerMask;
    return (ITrackMoveInterface) trackMoveBeta;
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.RotateSpeed?.SafeSetReferenceID(uid);
    this.SearchRange?.SafeSetReferenceID(uid);
    this.Slider?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPInt rotateSpeed = this.RotateSpeed;
    if (rotateSpeed != null)
      ((IReference) rotateSpeed).Release();
    SharedPInt searchRange = this.SearchRange;
    if (searchRange != null)
      ((IReference) searchRange).Release();
    SharedPBool slider = this.Slider;
    if (slider == null)
      return;
    ((IReference) slider).Release();
  }
}
