// Decompiled with JetBrains decompiler
// Type: ControlFreak2.GameState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public abstract class GameState : MonoBehaviour
{
  protected GameState parentState;
  protected GameState subState;
  protected bool isRunning;

  public bool IsRunning() => this.isRunning;

  protected virtual void OnStartState(GameState parentState)
  {
    this.parentState = parentState;
    this.isRunning = true;
  }

  protected virtual void OnExitState()
  {
    this.isRunning = false;
    if (!((UnityEngine.Object) this.subState != (UnityEngine.Object) null))
      return;
    this.subState.OnExitState();
  }

  protected virtual void OnPreSubStateStart(GameState prevState, GameState nextState)
  {
  }

  protected virtual void OnPostSubStateStart(GameState prevState, GameState nextState)
  {
  }

  protected virtual void OnUpdateState()
  {
    if (!((UnityEngine.Object) this.subState != (UnityEngine.Object) null))
      return;
    this.subState.OnUpdateState();
  }

  protected virtual void OnFixedUpdateState()
  {
    if (!((UnityEngine.Object) this.subState != (UnityEngine.Object) null))
      return;
    this.subState.OnFixedUpdateState();
  }

  public void StartSubState(GameState state)
  {
    if (this.FindStateInHierarchy(state))
      throw new Exception($"Gamestate ({this.name}) tries to start sub state ({state.name}) that's already running!");
    GameState subState = this.subState;
    this.OnPreSubStateStart(subState, state);
    if ((UnityEngine.Object) this.subState != (UnityEngine.Object) null)
      this.subState.OnExitState();
    if ((UnityEngine.Object) (this.subState = state) != (UnityEngine.Object) null)
      this.subState.OnStartState(this);
    this.OnPostSubStateStart(subState, state);
  }

  protected bool FindStateInHierarchy(GameState state)
  {
    if ((UnityEngine.Object) state == (UnityEngine.Object) null)
      return false;
    for (GameState gameState = this; (UnityEngine.Object) gameState != (UnityEngine.Object) null; gameState = gameState.parentState)
    {
      if ((UnityEngine.Object) gameState == (UnityEngine.Object) state)
        return true;
    }
    return false;
  }

  public void EndState()
  {
    if (!((UnityEngine.Object) this.parentState != (UnityEngine.Object) null))
      return;
    this.parentState.EndSubState();
  }

  public void EndSubState() => this.StartSubState((GameState) null);

  public GameState GetSubState() => this.subState;

  public bool IsSubStateRunning() => (UnityEngine.Object) this.subState != (UnityEngine.Object) null;
}
