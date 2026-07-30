// Decompiled with JetBrains decompiler
// Type: EntitySinMovementComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EntitySinMovementComponent : EntityComponentBase
{
  public SharedPVector3 m_Dir;
  public SharedPFloat m_Speed;
  public SharedPFloat m_Accelarate;
  public SharedPFloat m_Amplitude;
  public SharedPFloat m_WaveLength;
  public SharedPFloat m_RotateAngleOnZAxis;
  public SharedPFloat PositionSmoothing;
  public SharedPFloat m_duration;
  private Vector3 _startPos;
  private Vector2 _deltaPos;
  private CoroutineHandle _timer;
  private float _realSpeed;
  private Vector3 _forwardDir;
  private Vector3 _rightDir;
  private Vector3 _upDir;
  private float _positionSmoothing;
  private float _duration;

  public override void EditorInit()
  {
    this.m_Dir = SharedPVector3.Acquire();
    this.m_Speed = SharedPFloat.Acquire();
    this.m_Accelarate = SharedPFloat.Acquire();
    this.m_Amplitude = SharedPFloat.Acquire();
    this.m_WaveLength = SharedPFloat.Acquire();
    this.m_RotateAngleOnZAxis = SharedPFloat.Acquire();
    this.PositionSmoothing = SharedPFloat.Acquire();
    this.m_duration = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_Dir?.SafeSetReferenceID(uid);
    this.m_Speed?.SafeSetReferenceID(uid);
    this.m_Accelarate?.SafeSetReferenceID(uid);
    this.m_Amplitude?.SafeSetReferenceID(uid);
    this.m_WaveLength?.SafeSetReferenceID(uid);
    this.m_RotateAngleOnZAxis?.SafeSetReferenceID(uid);
    this.PositionSmoothing?.SafeSetReferenceID(uid);
    this.m_duration?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntitySinMovementComponent movementComponent = ReferencePool.Acquire<EntitySinMovementComponent>();
    movementComponent.m_Dir = this.m_Dir?.Copy();
    movementComponent.m_Speed = this.m_Speed?.Copy();
    movementComponent.m_Accelarate = this.m_Accelarate?.Copy();
    movementComponent.m_Amplitude = this.m_Amplitude?.Copy();
    movementComponent.m_WaveLength = this.m_WaveLength?.Copy();
    movementComponent.m_RotateAngleOnZAxis = this.m_RotateAngleOnZAxis?.Copy();
    movementComponent.PositionSmoothing = this.PositionSmoothing?.Copy();
    movementComponent.m_duration = this.m_duration?.Copy();
    return (IComponent) movementComponent;
  }

  public override void Clear()
  {
    SharedPVector3 dir = this.m_Dir;
    if (dir != null)
      ((IReference) dir).Release();
    SharedPFloat speed = this.m_Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat accelarate = this.m_Accelarate;
    if (accelarate != null)
      ((IReference) accelarate).Release();
    SharedPFloat amplitude = this.m_Amplitude;
    if (amplitude != null)
      ((IReference) amplitude).Release();
    SharedPFloat waveLength = this.m_WaveLength;
    if (waveLength != null)
      ((IReference) waveLength).Release();
    SharedPFloat rotateAngleOnZaxis = this.m_RotateAngleOnZAxis;
    if (rotateAngleOnZaxis != null)
      ((IReference) rotateAngleOnZaxis).Release();
    SharedPFloat positionSmoothing = this.PositionSmoothing;
    if (positionSmoothing != null)
      ((IReference) positionSmoothing).Release();
    SharedPFloat duration = this.m_duration;
    if (duration == null)
      return;
    ((IReference) duration).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat duration = this.m_duration;
    this._duration = duration != null ? duration.Value : float.MaxValue;
    if ((double) this._duration == 0.0)
    {
      Timing.KillCoroutines(this._timer);
      return true;
    }
    this._startPos = this.m_EntityObj.transform.position;
    this._deltaPos = Vector2.zero;
    this._realSpeed = this.m_Speed.Value;
    SharedPFloat positionSmoothing = this.PositionSmoothing;
    this._positionSmoothing = positionSmoothing != null ? positionSmoothing.Value : 1f;
    this.CalCoordinate();
    this._timer = Timing.CallContinuously(this._duration, new Action(this.OnUpdate), MEC.Segment.FixedUpdate);
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return true;
  }

  private void CalCoordinate()
  {
    this._forwardDir = this.m_Dir.Value.normalized;
    if (!(this._forwardDir != Vector3.up))
      return;
    this._rightDir = Vector3.Cross(this._forwardDir, Vector3.up);
    this._upDir = Vector3.Cross(this._rightDir, this._forwardDir);
  }

  private void OnUpdate()
  {
    if ((UnityEngine.Object) this.m_EntityObj == (UnityEngine.Object) null)
      return;
    double realSpeed = (double) this._realSpeed;
    SharedPFloat accelarate = this.m_Accelarate;
    double num = accelarate != null ? (double) accelarate.Value : 0.0 * (double) this.DeltaTime;
    this._realSpeed = (float) (realSpeed + num);
    this._deltaPos.x += this._realSpeed * this.DeltaTime;
    this._deltaPos.y = this.m_Amplitude.Value * Mathf.Sin(6.28318548f / this.m_WaveLength.Value * this._deltaPos.x);
    float f = this.m_RotateAngleOnZAxis.Value * ((float) Math.PI / 180f);
    this.m_EntityObj.transform.position = Vector3.Lerp(this.m_EntityObj.transform.position, this._startPos + (this._rightDir * (-this._deltaPos.y * Mathf.Sin(f)) + this._upDir * (this._deltaPos.y * Mathf.Cos(f)) + this._forwardDir * this._deltaPos.x), this.DeltaTime * this._positionSmoothing);
  }
}
