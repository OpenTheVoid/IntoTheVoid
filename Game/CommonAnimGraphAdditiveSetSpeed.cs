// Decompiled with JetBrains decompiler
// Type: CommonAnimGraphAdditiveSetSpeed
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
public class CommonAnimGraphAdditiveSetSpeed : CommonComponentBase
{
  public AnimGraph_AdditiveAnims.AdditiveAnimState State;
  public SharedPFloat Speed;
  [Tooltip("使用时Curve不能为null")]
  public SharedPFloat Duration;
  public AnimationCurve AnimationCurve;
  private CoroutineHandle handler;
  private float timer;
  private float speed;

  public override void OnAwake(int uid)
  {
    this.Speed?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAnimGraphAdditiveSetSpeed additiveSetSpeed = ReferencePool.Acquire<CommonAnimGraphAdditiveSetSpeed>();
    additiveSetSpeed.State = this.State;
    additiveSetSpeed.Speed = this.Speed?.Copy();
    additiveSetSpeed.AnimationCurve = this.AnimationCurve;
    additiveSetSpeed.Duration = this.Duration?.Copy();
    return (IComponent) additiveSetSpeed;
  }

  public override void Clear()
  {
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat duration = this.Duration;
    if (duration == null)
      return;
    ((IReference) duration).Release();
  }

  public override bool OnEnter()
  {
    if (this.Speed == null)
    {
      LogManager.LogError("【修改叠加动画速度】 speed == null!");
      return false;
    }
    this.speed = this.Speed.Value;
    if (this.AnimationCurve != null && this.Duration != null)
    {
      this.timer = 0.0f;
      Timing.KillCoroutines(this.handler);
      this.handler = Timing.CallPeriodically(this.Duration.Value / 1000f, 0.0f, new Action(this.Update));
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<AnimGraph_AdditiveAnims.AdditiveAnimState, float>((object) this.Owner, "AnimGraphAdditiveSetSpeed", this.State, this.speed);
    return true;
  }

  private void Update()
  {
    this.timer += Time.deltaTime;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AnimGraph_AdditiveAnims.AdditiveAnimState, float>((object) this.Owner, "AnimGraphAdditiveSetSpeed", this.State, this.AnimationCurve.Evaluate(this.timer) * this.speed);
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this.handler);
    return true;
  }
}
