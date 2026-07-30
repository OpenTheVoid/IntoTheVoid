// Decompiled with JetBrains decompiler
// Type: FSM.State
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace FSM;

public class State : StateBase
{
  private Action<State> onEnter;
  private Action<State> onLogic;
  private Action<State> onExit;
  private Func<State, bool> canExit;
  public Timer timer;
  public Timer timer2;

  public State(
    Action<State> onEnter = null,
    Action<State> onLogic = null,
    Action<State> onExit = null,
    Func<State, bool> canExit = null,
    bool needsExitTime = false)
    : base(needsExitTime)
  {
    this.onEnter = onEnter;
    this.onLogic = onLogic;
    this.onExit = onExit;
    this.canExit = canExit;
    this.timer = new Timer();
    this.timer2 = new Timer();
  }

  public override void OnEnter()
  {
    this.timer.Reset();
    this.timer2.Reset();
    if (this.onEnter == null)
      return;
    this.onEnter(this);
  }

  public override void OnLogic()
  {
    if (this.onLogic == null)
      return;
    this.onLogic(this);
  }

  public override void OnExit()
  {
    if (this.onExit == null)
      return;
    this.onExit(this);
  }

  public override void RequestExit()
  {
    if (this.needsExitTime && (this.canExit == null || !this.canExit(this)))
      return;
    this.fsm.StateCanExit();
  }
}
