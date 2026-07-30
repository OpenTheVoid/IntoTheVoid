// Decompiled with JetBrains decompiler
// Type: TrajectoryTrackingComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TrajectoryTrackingComponent : EntityComponentBase
{
  public SharedPBeUnit TargetUnit;
  public TPSData.PointType pointType = TPSData.PointType.chest;
  public SharedPGameObject TargetGameObject;
  public SharedPFloat MaximumRotationSpeed;
  public SharedPVector3 Speed;
  public SharedPFloat MaximumVelocity;
  public SharedPVector3 AcceleratedVeocity;
  public SharedPBool CatchUpStop;
  private CoroutineHandle _timerHandle;
  private Vector3 _targetPos;
  private Vector3 _speed = new Vector3(0.0f, 0.0f, 5f);
  private Vector3 _lastSpeed;
  private float _maximumRotationSpeed = 90f;
  private Vector3 _finalForward;
  private float _angleOffset;
  private float _maximumVelocity;
  private Vector3 _acceleratedVeocity;
  private TPSData.PointType _pointType;
  private bool stopUpdate;

  public override void EditorInit()
  {
    this.TargetUnit = SharedPBeUnit.Acquire();
    this.MaximumRotationSpeed = SharedPFloat.Acquire();
    this.Speed = SharedPVector3.Acquire();
    this.MaximumVelocity = SharedPFloat.Acquire();
    this.AcceleratedVeocity = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.MaximumRotationSpeed?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.MaximumVelocity?.SafeSetReferenceID(uid);
    this.AcceleratedVeocity?.SafeSetReferenceID(uid);
    this.CatchUpStop?.SafeSetReferenceID(uid);
    this.TargetGameObject?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    TrajectoryTrackingComponent trackingComponent = ReferencePool.Acquire<TrajectoryTrackingComponent>();
    trackingComponent.TargetUnit = this.TargetUnit?.Copy();
    trackingComponent.MaximumRotationSpeed = this.MaximumRotationSpeed?.Copy();
    trackingComponent.Speed = this.Speed?.Copy();
    trackingComponent.MaximumVelocity = this.MaximumVelocity?.Copy();
    trackingComponent.AcceleratedVeocity = this.AcceleratedVeocity?.Copy();
    trackingComponent.pointType = this.pointType;
    trackingComponent.CatchUpStop = this.CatchUpStop?.Copy();
    trackingComponent.TargetGameObject = this.TargetGameObject?.Copy();
    return (IComponent) trackingComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPFloat maximumRotationSpeed = this.MaximumRotationSpeed;
    if (maximumRotationSpeed != null)
      ((IReference) maximumRotationSpeed).Release();
    SharedPVector3 speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat maximumVelocity = this.MaximumVelocity;
    if (maximumVelocity != null)
      ((IReference) maximumVelocity).Release();
    SharedPVector3 acceleratedVeocity = this.AcceleratedVeocity;
    if (acceleratedVeocity != null)
      ((IReference) acceleratedVeocity).Release();
    SharedPBool catchUpStop = this.CatchUpStop;
    if (catchUpStop != null)
      ((IReference) catchUpStop).Release();
    SharedPGameObject targetGameObject = this.TargetGameObject;
    if (targetGameObject == null)
      return;
    ((IReference) targetGameObject).Release();
  }

  public override bool OnEnter()
  {
    Timing.KillCoroutines(this._timerHandle);
    if (this.TargetUnit == null)
      return true;
    SharedPVector3 speed = this.Speed;
    this._speed = speed != null ? speed.Value : Vector3.zero;
    SharedPFloat maximumRotationSpeed = this.MaximumRotationSpeed;
    this._maximumRotationSpeed = maximumRotationSpeed != null ? maximumRotationSpeed.Value : 90f;
    this._lastSpeed = Vector3.zero;
    SharedPVector3 acceleratedVeocity = this.AcceleratedVeocity;
    this._acceleratedVeocity = acceleratedVeocity != null ? acceleratedVeocity.Value : Vector3.zero;
    SharedPFloat maximumVelocity = this.MaximumVelocity;
    this._maximumVelocity = maximumVelocity != null ? maximumVelocity.Value : 30f;
    this.stopUpdate = false;
    this._pointType = this.pointType;
    if (this._pointType == TPSData.PointType.Null)
      this._pointType = TPSData.PointType.chest;
    this.FUpdate();
    this._timerHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.FUpdate));
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timerHandle);
    return true;
  }

  private void FUpdate()
  {
    if (this.Invalid)
      Timing.KillCoroutines(this._timerHandle);
    else if ((UnityEngine.Object) this.m_EntityObj == (UnityEngine.Object) null)
    {
      Timing.KillCoroutines(this._timerHandle);
    }
    else
    {
      if (this.TargetGameObject == null)
      {
        if (this.TargetUnit.Value == null)
        {
          Timing.KillCoroutines(this._timerHandle);
          return;
        }
        if ((UnityEngine.Object) this.TargetUnit.Value.beObject == (UnityEngine.Object) null)
        {
          this.m_EntityObj.transform.position += this._speed * this.DeltaTime;
          return;
        }
        this._targetPos = this.TargetUnit.Value.beObject.GetPointPos(this._pointType);
      }
      else
      {
        if ((UnityEngine.Object) this.TargetGameObject.Value == (UnityEngine.Object) null)
        {
          Timing.KillCoroutines(this._timerHandle);
          return;
        }
        this._targetPos = this.TargetGameObject.Value.transform.position;
      }
      Transform transform = this.m_EntityObj.transform;
      Vector3 a = transform.position + this._speed * this.DeltaTime;
      float num1 = Vector3.Distance(transform.position, this._targetPos);
      transform.position = (double) Vector3.Distance(a, this._targetPos) <= (double) num1 || (double) num1 >= (double) this._speed.magnitude * (double) this.DeltaTime * 1.5 ? a : Vector3.MoveTowards(transform.position, this._targetPos, num1 * 0.9f);
      float num2 = Mathf.Max(1f, this._speed.magnitude * this.DeltaTime);
      if ((double) Vector3.Distance(transform.position, this._targetPos) < (double) num2)
      {
        if (this.stopUpdate)
          return;
        this.stopUpdate = true;
        SharedPBool catchUpStop = this.CatchUpStop;
        if ((catchUpStop != null ? (catchUpStop.Value ? 1 : 0) : 1) != 0)
          Timing.KillCoroutines(this._timerHandle);
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity, "OnCatchUpWithUnit");
      }
      this._lastSpeed = transform.InverseTransformDirection(this._speed);
      this._finalForward = (this._targetPos - transform.position).normalized;
      if (this._finalForward != transform.forward)
      {
        this._angleOffset = Vector3.Angle(transform.forward, this._finalForward);
        float num3 = this._maximumRotationSpeed * this.DeltaTime;
        if ((double) this._angleOffset > (double) num3)
          this._angleOffset = num3;
        float t = Mathf.Clamp01(this._speed.magnitude / (this._angleOffset + 1f / 1000f));
        transform.forward = Vector3.Slerp(transform.forward, this._finalForward, t);
      }
      if ((double) this._lastSpeed.magnitude < (double) this._maximumVelocity)
        this._lastSpeed += this.DeltaTime * this._acceleratedVeocity;
      this._speed = transform.TransformDirection(this._lastSpeed);
    }
  }
}
