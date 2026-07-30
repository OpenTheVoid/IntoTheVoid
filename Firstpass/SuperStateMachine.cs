// Decompiled with JetBrains decompiler
// Type: SuperStateMachine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
public class SuperStateMachine : MonoBehaviour
{
  protected float timeEnteredState;
  public SuperStateMachine.State state = new SuperStateMachine.State();
  [HideInInspector]
  public Enum lastState;
  private Dictionary<Enum, Dictionary<string, Delegate>> _cache = new Dictionary<Enum, Dictionary<string, Delegate>>();

  public Enum currentState
  {
    get => this.state.currentState;
    set
    {
      if (this.state.currentState == value)
        return;
      this.ChangingState();
      this.state.currentState = value;
      this.ConfigureCurrentState();
    }
  }

  private void ChangingState()
  {
    this.lastState = this.state.currentState;
    this.timeEnteredState = Time.time;
  }

  private void ConfigureCurrentState()
  {
    if (this.state.exitState != null)
      this.state.exitState();
    this.state.DoSuperUpdate = this.ConfigureDelegate<Action>("SuperUpdate", new Action(SuperStateMachine.DoNothing));
    this.state.enterState = this.ConfigureDelegate<Action>("EnterState", new Action(SuperStateMachine.DoNothing));
    this.state.exitState = this.ConfigureDelegate<Action>("ExitState", new Action(SuperStateMachine.DoNothing));
    if (this.state.enterState == null)
      return;
    this.state.enterState();
  }

  private T ConfigureDelegate<T>(string methodRoot, T Default) where T : class
  {
    Dictionary<string, Delegate> dictionary;
    if (!this._cache.TryGetValue(this.state.currentState, out dictionary))
      this._cache[this.state.currentState] = dictionary = new Dictionary<string, Delegate>();
    Delegate @delegate;
    if (!dictionary.TryGetValue(methodRoot, out @delegate))
    {
      MethodInfo method = this.GetType().GetMethod($"{this.state.currentState.ToString()}_{methodRoot}", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
      @delegate = !(method != (MethodInfo) null) ? (object) Default as Delegate : Delegate.CreateDelegate(typeof (T), (object) this, method);
      dictionary[methodRoot] = @delegate;
    }
    return @delegate as T;
  }

  private void SuperUpdate()
  {
    this.EarlyGlobalSuperUpdate();
    this.state.DoSuperUpdate();
    this.LateGlobalSuperUpdate();
  }

  protected virtual void EarlyGlobalSuperUpdate()
  {
  }

  protected virtual void LateGlobalSuperUpdate()
  {
  }

  private static void DoNothing()
  {
  }

  public class State
  {
    public Action DoSuperUpdate = new Action(SuperStateMachine.DoNothing);
    public Action enterState = new Action(SuperStateMachine.DoNothing);
    public Action exitState = new Action(SuperStateMachine.DoNothing);
    public Enum currentState;
  }
}
