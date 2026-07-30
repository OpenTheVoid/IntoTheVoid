// Decompiled with JetBrains decompiler
// Type: FSM.StateMachine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace FSM;

public class StateMachine : StateBase
{
  private string startState;
  private string pendingState;
  public StateBase activeState;
  private TransitionBase[] activeTransitions;
  private Dictionary<string, StateBase> states = new Dictionary<string, StateBase>();
  private Dictionary<string, List<TransitionBase>> transitions = new Dictionary<string, List<TransitionBase>>();

  public StateMachine(BeUnit beUnit, bool needsExitTime = true)
    : base(needsExitTime)
  {
    this.beUnit = beUnit;
  }

  public void StateCanExit()
  {
    if (this.pendingState != null)
    {
      this.ChangeState(this.pendingState);
      this.pendingState = (string) null;
    }
    if (this.fsm == null)
      return;
    this.fsm.StateCanExit();
  }

  public override void RequestExit() => this.activeState.RequestExit();

  public void RequestStateChange(string name, bool forceInstantly = false)
  {
    if (!this.activeState.needsExitTime | forceInstantly)
    {
      this.ChangeState(name);
    }
    else
    {
      this.pendingState = name;
      this.activeState.RequestExit();
    }
  }

  private void ChangeState(string name)
  {
    if (!this.states.ContainsKey(name))
    {
      Exception exception = new Exception($"The state '{name}' has not been defined yet / doesn't exist");
    }
    if (this.activeState != null && name == this.activeState.name)
      return;
    if (this.activeState != null)
      this.activeState.OnExit();
    StateBase stateBase;
    if (!this.states.TryGetValue(name, out stateBase))
    {
      Debug.LogError((object) $"The state '{name}' has not been defined yet / doesn't exist");
    }
    else
    {
      this.activeState = stateBase;
      this.activeState.OnEnter();
      List<TransitionBase> transitionBaseList;
      if (this.transitions.TryGetValue(name, out transitionBaseList))
      {
        this.activeTransitions = transitionBaseList.ToArray();
        for (int index = 0; index < this.activeTransitions.Length; ++index)
          this.activeTransitions[index].OnEnter();
      }
      else
        this.activeTransitions = (TransitionBase[]) new Transition[0];
    }
  }

  public override void OnEnter() => this.ChangeState(this.startState);

  public override void OnLogic()
  {
    if (this.activeState == null)
      throw new Exception("The FSM has not been initialised yet! Call fsm.SetStartState(...) and fsm.OnEnter() to initialise");
    foreach (TransitionBase activeTransition in this.activeTransitions)
    {
      if (activeTransition.ShouldTransition())
      {
        if (!this.activeState.needsExitTime || activeTransition.forceInstantly)
        {
          this.ChangeState(activeTransition.to);
          break;
        }
        this.RequestStateChange(activeTransition.to);
        break;
      }
    }
    this.activeState.OnLogic();
  }

  public void AddState(string name, StateBase state)
  {
    state.fsm = this;
    state.name = name;
    state.beUnit = this.beUnit;
    this.states[name] = state;
    if (this.states.Count != 1 || this.startState != null)
      return;
    this.SetStartState(name);
  }

  public void SetStartState(string name) => this.startState = name;

  public void AddTransition(TransitionBase transition)
  {
    if (!this.transitions.ContainsKey(transition.from))
      this.transitions[transition.from] = new List<TransitionBase>();
    transition.fsm = this;
    transition.beUnit = this.beUnit;
    this.transitions[transition.from].Add(transition);
  }

  public StateMachine this[string name]
  {
    get
    {
      if (!this.states.ContainsKey(name))
      {
        Exception exception1 = new Exception($"The state '{name}' has not been defined yet / doesn't exist");
      }
      StateBase state = this.states[name];
      if (!(state is StateMachine))
      {
        Exception exception2 = new Exception($"The state '{name}' is not a StateMachine");
      }
      return (StateMachine) state;
    }
  }
}
