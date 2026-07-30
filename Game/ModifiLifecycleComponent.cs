// Decompiled with JetBrains decompiler
// Type: ModifiLifecycleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class ModifiLifecycleComponent : EntityComponentBase
{
  public SharedPFloat delayDeadTimer;
  public SharedPFloat m_AppendDelayDead;
  public SharedPInt reallyDestroyTimer;
  public SharedPFloat intervalTimer;
  public SharedPBool pauseDeadTimer;
  public SharedPBool Invoke;
  public SharedPBool updatePauseDeadTimer;
  public SharedPBool ResetDuration;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (ModifiLifecycleComponent));
  private CoroutineHandle timer;

  public override void EditorInit()
  {
    this.delayDeadTimer = SharedPFloat.Acquire();
    this.intervalTimer = SharedPFloat.Acquire();
    this.pauseDeadTimer = SharedPBool.Acquire();
    this.ResetDuration = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.delayDeadTimer?.SafeSetReferenceID(uid);
    this.m_AppendDelayDead?.SafeSetReferenceID(uid);
    this.intervalTimer?.SafeSetReferenceID(uid);
    this.reallyDestroyTimer?.SafeSetReferenceID(uid);
    this.pauseDeadTimer?.SafeSetReferenceID(uid);
    this.updatePauseDeadTimer?.SafeSetReferenceID(uid);
    this.Invoke?.SafeSetReferenceID(uid);
    this.ResetDuration?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifiLifecycleComponent lifecycleComponent = ReferencePool.Acquire<ModifiLifecycleComponent>();
    lifecycleComponent.delayDeadTimer = this.delayDeadTimer?.Copy();
    lifecycleComponent.m_AppendDelayDead = this.m_AppendDelayDead?.Copy();
    lifecycleComponent.intervalTimer = this.intervalTimer?.Copy();
    lifecycleComponent.reallyDestroyTimer = this.reallyDestroyTimer?.Copy();
    lifecycleComponent.pauseDeadTimer = this.pauseDeadTimer?.Copy();
    lifecycleComponent.updatePauseDeadTimer = this.updatePauseDeadTimer?.Copy();
    lifecycleComponent.Invoke = this.Invoke?.Copy();
    lifecycleComponent.ResetDuration = this.ResetDuration?.Copy();
    return (IComponent) lifecycleComponent;
  }

  public override void Clear()
  {
    SharedPFloat delayDeadTimer = this.delayDeadTimer;
    if (delayDeadTimer != null)
      ((IReference) delayDeadTimer).Release();
    SharedPFloat appendDelayDead = this.m_AppendDelayDead;
    if (appendDelayDead != null)
      ((IReference) appendDelayDead).Release();
    SharedPFloat intervalTimer = this.intervalTimer;
    if (intervalTimer != null)
      ((IReference) intervalTimer).Release();
    SharedPInt reallyDestroyTimer = this.reallyDestroyTimer;
    if (reallyDestroyTimer != null)
      ((IReference) reallyDestroyTimer).Release();
    SharedPBool pauseDeadTimer = this.pauseDeadTimer;
    if (pauseDeadTimer != null)
      ((IReference) pauseDeadTimer).Release();
    SharedPBool updatePauseDeadTimer = this.updatePauseDeadTimer;
    if (updatePauseDeadTimer != null)
      ((IReference) updatePauseDeadTimer).Release();
    SharedPBool invoke = this.Invoke;
    if (invoke != null)
      ((IReference) invoke).Release();
    SharedPBool resetDuration = this.ResetDuration;
    if (resetDuration == null)
      return;
    ((IReference) resetDuration).Release();
  }

  public override bool OnEnter()
  {
    using (ModifiLifecycleComponent.s_PreparePerfMarker.Auto())
    {
      if (this.m_Entity == null)
        return true;
      SharedPInt reallyDestroyTimer = this.reallyDestroyTimer;
      if ((reallyDestroyTimer != null ? (reallyDestroyTimer.Value > 0 ? 1 : 0) : 0) != 0)
        this.m_Entity.beObject.delayDestroyTime = (float) this.reallyDestroyTimer.Value / 1000f;
      if (this.delayDeadTimer != null)
      {
        int num = (int) this.delayDeadTimer.Value;
        if (GameEntry.Base.FrameRate <= -1)
        {
          if (num != -1 && (double) num < (double) Time.deltaTime)
            num = (int) ((double) Time.deltaTime * 1000.0) + 1;
        }
        else if (num != -1 && (double) num < 1.0 / (double) GameEntry.Base.FrameRate)
          num = (int) (1.0 / (double) GameEntry.Base.FrameRate * 1000.0) + 1;
        this.m_Entity.TotalDurationTime = num;
      }
      if (this.m_AppendDelayDead != null)
        this.m_Entity.TotalDurationTime += (int) this.m_AppendDelayDead.Value;
      if (this.intervalTimer != null)
        this.m_Entity.UpdateInterval = (int) this.intervalTimer.Value;
      SharedPBool invoke = this.Invoke;
      if ((invoke != null ? (invoke.Value ? 1 : 0) : 0) != 0)
        this.Tick();
      SharedPBool updatePauseDeadTimer = this.updatePauseDeadTimer;
      if ((updatePauseDeadTimer != null ? (updatePauseDeadTimer.Value ? 1 : 0) : 0) != 0)
      {
        Timing.KillCoroutines(this.timer);
        this.timer = Timing.CallPeriodicallyAwake((float) int.MaxValue, 100f, new Action(this.Tick), segmen: MEC.Segment.LateUpdate);
      }
      if (this.ResetDuration != null)
      {
        if (this.ResetDuration.Value)
          this.m_Entity.ResetDeadTimer();
      }
    }
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this.timer);
    return true;
  }

  private void Tick()
  {
    if (this.m_Entity == null || this.pauseDeadTimer == null)
      return;
    this.m_Entity.PauseDurationTimer = this.pauseDeadTimer.Value;
  }
}
