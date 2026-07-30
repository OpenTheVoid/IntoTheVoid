// Decompiled with JetBrains decompiler
// Type: RotateAroundAxisComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RotateAroundAxisComponent : EntityComponentBase
{
  public SharedPVector3 DynamicPos;
  [Tooltip("旋转轴")]
  public SharedPVector3 Axis;
  [Tooltip("旋转速度")]
  public SharedPFloat Speed;
  public SharedPInt Timer;
  private CoroutineHandle _timerHandle;

  public override void OnAwake(int uid)
  {
    this.DynamicPos?.SafeSetReferenceID(uid);
    this.Axis?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.Timer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RotateAroundAxisComponent aroundAxisComponent = ReferencePool.Acquire<RotateAroundAxisComponent>();
    aroundAxisComponent.DynamicPos = this.DynamicPos?.Copy();
    aroundAxisComponent.Axis = this.Axis?.Copy();
    aroundAxisComponent.Speed = this.Speed?.Copy();
    aroundAxisComponent.Timer = this.Timer?.Copy();
    return (IComponent) aroundAxisComponent;
  }

  public override void Clear()
  {
    SharedPVector3 dynamicPos = this.DynamicPos;
    if (dynamicPos != null)
      ((IReference) dynamicPos).Release();
    SharedPVector3 axis = this.Axis;
    if (axis != null)
      ((IReference) axis).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPInt timer = this.Timer;
    if (timer == null)
      return;
    ((IReference) timer).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt timer = this.Timer;
    int num = timer != null ? timer.Value : 0;
    // ISSUE: method pointer
    // ISSUE: method pointer
    this._timerHandle = num == -1 ? Timing.CallContinuously((float) int.MaxValue, new Action(this.\u003COnEnter\u003Eg__RotateAround\u007C8_0), MEC.Segment.LateUpdate) : Timing.CallContinuously((float) num / 1000f, new Action(this.\u003COnEnter\u003Eg__RotateAround\u007C8_0), MEC.Segment.LateUpdate);
    return base.OnEnter();
  }


  [CompilerGenerated]
  private void \u003COnEnter\u003Eg__RotateAround\u007C8_0()
  {
    if (this.m_Entity == null)
      return;
    this.m_EntityObj.transform.RotateAround(this.DynamicPos.Value, this.Axis.Value, this.Speed.Value * UnityEngine.Time.deltaTime);
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timerHandle);
    return base.OnExit();
  }
}
