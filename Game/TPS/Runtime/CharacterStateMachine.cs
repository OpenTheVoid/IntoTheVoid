// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterStateMachine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FSM;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;

using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;

#nullable disable
namespace TPS.RunTime;

public class CharacterStateMachine(BeUnit beUnit) : StateMachineBase(beUnit)
{
  private float _aAimSwitchMoveTime;
  private SpeedChange _speedChangeAbility;
  private UltimateCharacterLocomotionHandler _handler;
  private UltimateCharacterLocomotion characterLocomotion;
  private CharacterObject _characterObject;
  private DashEx _dashExAbility;
  private FocusState _FocusStateAbility;
  private bool oldFocus;
  private bool focusExit;

  public void SetAimSwitchTime(float time) => this._aAimSwitchMoveTime = time / 1000f;

  private SkillAbility[] _abilities
  {
    get
    {
      return (UnityEngine.Object) this._characterObject != (UnityEngine.Object) null ? this._characterObject.beUnit.GetSkillAbilities() : (SkillAbility[]) null;
    }
  }

  private SpeedChange SpeedChangeAbility
  {
    get
    {
      if (this._speedChangeAbility == null)
        this._speedChangeAbility = this.characterLocomotion.GetAbility<SpeedChange>();
      return this._speedChangeAbility;
    }
  }

  private DashEx DashExAbility
  {
    get
    {
      if (this._dashExAbility == null)
        this._dashExAbility = this.characterLocomotion.GetAbility<DashEx>();
      return this._dashExAbility;
    }
  }

  private FocusState FocusStateAbility
  {
    get
    {
      if (this._FocusStateAbility == null)
        this._FocusStateAbility = this.characterLocomotion.GetAbility<FocusState>();
      return this._FocusStateAbility;
    }
  }

  public override void Init()
  {
    this._characterObject = this._beObject as CharacterObject;
    if ((UnityEngine.Object) this._characterObject != (UnityEngine.Object) null)
    {
      this.characterLocomotion = this._characterObject.CharacterLocomotion;
      this._handler = this._characterObject.CharacterLocomotionHandler;
    }
    this._aAimSwitchMoveTime = 0.2f;
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.fsm = new StateMachine(this._beUnit);
    this.SpawnState();
    this.FreeRunState();
    this.Aim8DirState();
    this.fsm.SetStartState("STATE_SPAWNING");
    this.fsm.OnEnter();
  }

  private void FreeRunState()
  {
    // ISSUE: method pointer
    // ISSUE: method pointer
    //this.fsm.AddState("STATE_FREERUN", (StateBase) new FSM.State((\u003CFreeRunState\u003Eg__onEnter\u007C18_0), (\u003CFreeRunState\u003Eg__onLogic\u007C18_1), new Action<FSM.State>(onExit)));
    this.fsm.AddState("STATE_FREERUN", (StateBase) new FSM.State(((FSM.State state) =>
    {
      ((Adventure) this.characterLocomotion.ActiveMovementType).SetAim(false);
      this.m_AnimatorMonitor?.SetLeftRightSwitchMode(false);
      this.m_AnimatorMonitor?.SetInAim(true);
      this.m_AnimatorMonitor?.SetFly(false);
      this.m_AnimatorMonitor?.SetInCombat(false, 0.1f);
      this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Free);
      if (!(this._characterObject is SelfObject characterObject))
        return;
      characterObject.UpdateCameraRunOrWalk();
    }), ((FSM.State state) =>
    {
      if (LevelManager.InCity)
        this.m_AnimatorMonitor?.SetMovingParameter(this.characterLocomotion.Moving && ((double) this._handler.RawHorizontalMovement != 0.0 || (double) this._handler.RawForwardMovement != 0.0));
      else
        this.m_AnimatorMonitor?.SetMovingParameter(this.characterLocomotion.Moving);
    }), new Action<FSM.State>(onExit)));

    static void onExit(FSM.State state)
    {
    }
  }

  private void Aim8DirState()
  {
    // ISSUE: method pointer
    // ISSUE: method pointer
    // ISSUE: method pointer
    // this.fsm.AddState("STATE_AIM8DIR", (StateBase) new FSM.State((\u003CAim8DirState\u003Eg__onEnter\u007C21_0), (\u003CAim8DirState\u003Eg__onLogic\u007C21_1), (\u003CAim8DirState\u003Eg__onExit\u007C21_2)));
    this.fsm.AddState("STATE_AIM8DIR", (StateBase) new FSM.State(((FSM.State state) =>
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._beUnit, "EnterAim");
      ((Adventure) this.characterLocomotion.ActiveMovementType).SetAim(true);
      this.m_AnimatorMonitor?.SetInCombat(true, 0.1f);
      this.m_AnimatorMonitor?.SetInAim(true);
      this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Aim);
    }), ((FSM.State state) =>
    {
      if (((UnityEngine.Object) this.characterLocomotion == (UnityEngine.Object) null))
        return;
      bool moving = this.characterLocomotion.Moving;
      bool flag1 = false;
      bool flag2 = false;
      bool flag3 = false;
      if (this.DashExAbility != null)
        flag1 = this.DashExAbility.IsActive;
      if (this.FocusStateAbility != null)
      {
        bool isActive = this.FocusStateAbility.IsActive;
        flag1 |= isActive;
        if (this.oldFocus != isActive)
        {
          this.focusExit = !this.oldFocus;
          this.oldFocus = isActive;
          if (!flag1)
            flag2 = true;
        }
      }
      foreach (Ability ability in this._abilities)
      {
        if (ability.IsActive)
        {
          flag3 = true;
          flag2 = false;
          break;
        }
      }
      if (!flag3 && this.oldFocus)
        this._characterObject.ResetFocusIK();
      if (!(flag1 | flag3))
      {
        if (this.focusExit)
          ((Adventure) this.characterLocomotion.ActiveMovementType).SetAim(false);
        if (flag2)
        {
          state.timer2.Reset();
          state.fsm.RequestStateChange("STATE_FREERUN", false);
        }
        else if ((state.timer2 > this._aAimSwitchMoveTime))
        {
          state.fsm.RequestStateChange("STATE_FREERUN", false);
          return;
        }
      }
      else
        state.timer2.Reset();
      this.m_AnimatorMonitor?.SetMovingParameter(moving);
    }), ((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetInAim(true);
      this.m_AnimatorMonitor?.SetInCombat(false, 0.1f);
      this.m_AnimatorMonitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Free);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._beUnit, "Exit");
      ((Adventure) this.characterLocomotion.ActiveMovementType).SetAim(false);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("FireAbility", false);
    })));
  }

  private void SpawnState()
  {
    // ISSUE: method pointer
    // ISSUE: method pointer
    // this.fsm.AddState("STATE_SPAWNING", (StateBase) new FSM.State((\u003CSpawnState\u003Eg___SpawnEnter\u007C22_0), (\u003CSpawnState\u003Eg___SpawnExit\u007C22_2)));
    this.fsm.AddState("STATE_SPAWNING", (StateBase) new FSM.State(((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetSpawning(true);
      this.characterLocomotion.TryStartAbility((Ability) this.SpeedChangeAbility);
    }), ((FSM.State state) =>
    {
      this.m_AnimatorMonitor?.SetSpawning(false);
    })));

    static void _SpawnLogic(FSM.State state)
    {
      if (!(state.timer > 0.1f))
        return;
      state.fsm.RequestStateChange("STATE_FREERUN");
    }
  }
}
