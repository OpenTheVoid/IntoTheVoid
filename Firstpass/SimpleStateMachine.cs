// Decompiled with JetBrains decompiler
// Type: SimpleStateMachine
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
public class SimpleStateMachine : MonoBehaviour
{
  public bool DebugGui;
  public Vector2 DebugGuiPosition;
  public string DebugGuiTitle = "Simple Machine";
  protected Enum queueCommand;
  protected float timeEnteredState;
  public SimpleStateMachine.State state = new SimpleStateMachine.State();
  [HideInInspector]
  public Enum lastState;
  private Dictionary<Enum, Dictionary<string, Delegate>> _cache = new Dictionary<Enum, Dictionary<string, Delegate>>();

  private void OnGUI()
  {
    if (!this.DebugGui)
      return;
    GUI.Box(new Rect(this.DebugGuiPosition.x, this.DebugGuiPosition.y, 200f, 50f), this.DebugGuiTitle);
    GUI.TextField(new Rect(this.DebugGuiPosition.x + 10f, this.DebugGuiPosition.y + 20f, 180f, 20f), $"State: {this.currentState}");
  }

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
    this.state.DoUpdate = this.ConfigureDelegate<Action>("Update", new Action(SimpleStateMachine.DoNothing));
    this.state.DoFixedUpdate = this.ConfigureDelegate<Action>("FixedUpdate", new Action(SimpleStateMachine.DoNothing));
    this.state.DoLateUpdate = this.ConfigureDelegate<Action>("LateUpdate", new Action(SimpleStateMachine.DoNothing));
    this.state.DoManualUpdate = this.ConfigureDelegate<Action>("ManualUpdate", new Action(SimpleStateMachine.DoNothing));
    this.state.enterState = this.ConfigureDelegate<Action>("EnterState", new Action(SimpleStateMachine.DoNothing));
    this.state.exitState = this.ConfigureDelegate<Action>("ExitState", new Action(SimpleStateMachine.DoNothing));
    this.state.enterState?.Invoke();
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

  private void Update()
  {
    this.EarlyGlobalSuperUpdate();
    this.state.DoUpdate();
    this.LateGlobalSuperUpdate();
  }

  private void FixedUpdate() => this.state.DoFixedUpdate();

  private void LateUpdate() => this.state.DoLateUpdate();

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
    public Action DoUpdate = new Action(SimpleStateMachine.DoNothing);
    public Action DoFixedUpdate = new Action(SimpleStateMachine.DoNothing);
    public Action DoLateUpdate = new Action(SimpleStateMachine.DoNothing);
    public Action DoManualUpdate = new Action(SimpleStateMachine.DoNothing);
    public Action enterState = new Action(SimpleStateMachine.DoNothing);
    public Action exitState = new Action(SimpleStateMachine.DoNothing);
    public Enum currentState;
  }
}
