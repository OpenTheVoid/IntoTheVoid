// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.MovementStateManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class MovementStateManager
{
  private readonly Dictionary<BeAIUnit, AIMovementState> _states = new Dictionary<BeAIUnit, AIMovementState>();
  private readonly Queue<AIMovementState> _statePool = new Queue<AIMovementState>();

  public AIMovementState GetOrCreateState(BeAIUnit enemyUnit)
  {
    AIMovementState state1;
    if (this._states.TryGetValue(enemyUnit, out state1))
      return state1;
    AIMovementState state2;
    if (this._statePool.Count > 0)
    {
      state2 = this._statePool.Dequeue();
      state2.Reset();
    }
    else
      state2 = new AIMovementState();
    state2.beAIUnit = enemyUnit;
    state2.beAIObject = enemyUnit.beObject;
    int num = (Object) state2.beAIObject == (Object) null ? 1 : 0;
    this._states[enemyUnit] = state2;
    return state2;
  }

  public void RemoveState(BeAIUnit enemyUnit)
  {
    AIMovementState aiMovementState;
    if (!this._states.TryGetValue(enemyUnit, out aiMovementState))
      return;
    aiMovementState.Dispose();
    this._states.Remove(enemyUnit);
    if (this._statePool.Count >= 50)
      return;
    this._statePool.Enqueue(aiMovementState);
  }

  public bool CanExecuteMovement(EnemyUnit enemyUnit, int priority)
  {
    AIMovementState aiMovementState;
    return !this._states.TryGetValue((BeAIUnit) enemyUnit, out aiMovementState) || !aiMovementState.inMove || priority >= aiMovementState.currentPriority;
  }

  public void ClearAllStates()
  {
    foreach (AIMovementState aiMovementState in this._states.Values)
      aiMovementState.Dispose();
    this._states.Clear();
    this._statePool.Clear();
  }

  public int GetActiveStateCount() => this._states.Count;
}
