// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyStateMachine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FSM;
using System;

#nullable disable
namespace TPS.RunTime;

public class EnemyStateMachine(BeUnit beUnit) : StateMachineBase(beUnit)
{
  public override void Init()
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.fsm = new StateMachine(this._beUnit);
    this.SpawnBeforeState();
    this.SpawnState();
    this.IdleState();
    this.MoveState();
    this.AimState();
    this.HitState();
    this.fsm.SetStartState("STATE_SPAWNINGBEFORE");
    this.fsm.OnEnter();
  }

  private void SpawnBeforeState()
  {
    this.fsm.AddState("STATE_SPAWNINGBEFORE", (StateBase) new FSM.State(new Action<FSM.State>(_SpawnEnter), new Action<FSM.State>(_SpawnLogic), new Action<FSM.State>(_SpawnExit)));

    static void _SpawnEnter(FSM.State state)
    {
    }

    static void _SpawnLogic(FSM.State state)
    {
    }

    static void _SpawnExit(FSM.State state)
    {
    }
  }

  private void SpawnState()
  {
    // ISSUE: method pointer
    // ISSUE: method pointer
    this.fsm.AddState("STATE_SPAWNING", (StateBase) new FSM.State(((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetAnimatorIdle();
      this.m_AnimatorMonitor?.SetDead(false);
      this.m_AnimatorMonitor?.SetSpawning(true);
    }), ((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetSpawning(false);
    })));

    static void _SpawnLogic(FSM.State state)
    {
      if (!(state.timer > 9999f))
        return;
      state.fsm.RequestStateChange("STATE_IDLE");
    }
  }

  private void IdleState()
  {
    this.fsm.AddState("STATE_IDLE", (StateBase) new FSM.State((Action<FSM.State>) (state => _IdleEnter()), onExit: (Action<FSM.State>) (state => _IdleExit())));

    void _IdleEnter() => this.m_AnimatorMonitor?.SetMovingParameter(false);

    static void _IdleExit()
    {
    }
  }

  private void HitState()
  {
    // ISSUE: method pointer
    // ISSUE: method pointer
    this.fsm.AddState("STATE_HIT", (StateBase) new FSM.State(((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetHitRecover(true);
    }), ((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetHitRecover(false);
    })));

    static void _HitLogic(FSM.State state)
    {
      if (!(state.timer > 0.5f))
        return;
      state.fsm.RequestStateChange("STATE_IDLE");
    }
  }

  private void AimState()
  {
    this.fsm.AddState("STATE_AIM8DIR", (StateBase) new FSM.State((Action<FSM.State>) (state => _FightEnter()), onExit: (Action<FSM.State>) (state => _FightExit())));

    void _FightEnter() => this.m_AnimatorMonitor?.SetInAim(true);

    static void _FightExit()
    {
    }
  }

  private void MoveState()
  {
    this.fsm.AddState("STATE_MOVE", (StateBase) new FSM.State((Action<FSM.State>) (state => _MoveEnter()), onExit: (Action<FSM.State>) (state => _MoveExit())));

    void _MoveEnter() => this.m_AnimatorMonitor?.SetMovingParameter(true);

    void _MoveExit() => this.m_AnimatorMonitor?.SetMovingParameter(false);
  }
}
