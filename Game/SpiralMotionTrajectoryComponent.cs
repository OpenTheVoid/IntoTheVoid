// Decompiled with JetBrains decompiler
// Type: SpiralMotionTrajectoryComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SpiralMotionTrajectoryComponent : EntityComponentBase
{
  public SharedPFloat Distance;
  public SharedPFloat Speed;
  public SharedPFloat Angle;
  public SharedPFloat EndDistance;
  public SharedPVector3 TargetPos;
  public SharedPBool Lock;
  public UnityEngine.Animations.Axis lookatAxis;
  private CoroutineHandle _timer;
  private float _distance = 10f;
  private float _speed = 10f;
  private float _angle = 2f;
  private bool _addRadius;
  private Vector3 _targetPos;
  private Transform _surround;
  private float _radius;
  private float _endDistance = 10f;
  private bool _lockY;

  public override void EditorInit()
  {
    this.Distance = SharedPFloat.Acquire();
    this.Speed = SharedPFloat.Acquire();
    this.Angle = SharedPFloat.Acquire();
    this.EndDistance = SharedPFloat.Acquire();
    this.TargetPos = SharedPVector3.Acquire();
    this.Lock = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Distance?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.Angle?.SafeSetReferenceID(uid);
    this.TargetPos?.SafeSetReferenceID(uid);
    this.EndDistance?.SafeSetReferenceID(uid);
    this.Lock?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SpiralMotionTrajectoryComponent trajectoryComponent = ReferencePool.Acquire<SpiralMotionTrajectoryComponent>();
    trajectoryComponent.Distance = this.Distance?.Copy();
    trajectoryComponent.Speed = this.Speed?.Copy();
    trajectoryComponent.Angle = this.Angle?.Copy();
    trajectoryComponent.TargetPos = this.TargetPos?.Copy();
    trajectoryComponent.EndDistance = this.EndDistance?.Copy();
    trajectoryComponent.Lock = this.Lock?.Copy();
    trajectoryComponent.lookatAxis = this.lookatAxis;
    return (IComponent) trajectoryComponent;
  }

  public override void Clear()
  {
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat angle = this.Angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPVector3 targetPos = this.TargetPos;
    if (targetPos != null)
      ((IReference) targetPos).Release();
    SharedPFloat endDistance = this.EndDistance;
    if (endDistance != null)
      ((IReference) endDistance).Release();
    SharedPBool reference = this.Lock;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat distance = this.Distance;
    this._distance = distance != null ? distance.Value : 10f;
    SharedPFloat endDistance = this.EndDistance;
    this._endDistance = endDistance != null ? endDistance.Value : 0.0f;
    SharedPFloat speed = this.Speed;
    this._speed = speed != null ? speed.Value : 10f;
    SharedPFloat angle = this.Angle;
    this._angle = angle != null ? angle.Value : 2f;
    this._addRadius = (double) this._endDistance > (double) this._distance;
    this._surround = this.m_EntityObj.transform;
    SharedPVector3 targetPos = this.TargetPos;
    this._targetPos = targetPos != null ? targetPos.Value : Vector3.zero;
    this._timer = Timing.CallContinuously((float) int.MaxValue, new Action(this.FUpdate));
    SharedPBool sharedPbool = this.Lock;
    this._lockY = sharedPbool != null && sharedPbool.Value;
    return true;
  }

  public override bool OnExit()
  {
    this._surround = (Transform) null;
    Timing.KillCoroutines(this._timer);
    return true;
  }

  private void FUpdate()
  {
    if ((UnityEngine.Object) this._surround == (UnityEngine.Object) null)
      return;
    this._radius += (float) ((double) this._speed * (double) this.DeltaTime * 0.0099999997764825821);
    float num = Mathf.Lerp(this._distance, this._endDistance, this._radius);
    Vector3 vector3 = Quaternion.AngleAxis(this._angle, Vector3.up) * Vector3.Normalize(this._surround.position - this._targetPos) * num + this._targetPos;
    if (this.lookatAxis != UnityEngine.Animations.Axis.None)
    {
      Vector3 position = this._surround.position;
      if ((this.lookatAxis & UnityEngine.Animations.Axis.X) != UnityEngine.Animations.Axis.None)
        position.x = vector3.x;
      if ((this.lookatAxis & UnityEngine.Animations.Axis.Y) != UnityEngine.Animations.Axis.None)
        position.y = vector3.y;
      if ((this.lookatAxis & UnityEngine.Animations.Axis.Z) != UnityEngine.Animations.Axis.None)
        position.z = vector3.z;
      this._surround.LookAt(position, Vector3.up);
    }
    this._surround.position = this._lockY ? new Vector3(vector3.x, this._surround.position.y, vector3.z) : vector3;
  }
}
