// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.MovementStrategyBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public abstract class MovementStrategyBase : IMovementStrategy
{
  protected CollisionDetector _collisionDetector;
  protected CollisionResolver _collisionResolver;

  public abstract MoveType SupportedMoveType { get; }

  public MovementStrategyBase(
    CollisionDetector collisionDetector,
    CollisionResolver collisionResolver)
  {
    this._collisionDetector = collisionDetector;
    this._collisionResolver = collisionResolver;
  }

  public virtual bool CanExecute(AIMovementState state, MoveData request)
  {
    return state.beAIUnit != null && !state.beAIUnit.isDestroyed;
  }

  public abstract void Execute(AIMovementState state, MoveData request);

  public abstract void Complete(AIMovementState state);

  public abstract void ForceComplete(AIMovementState state);

  public virtual void OnEnter()
  {
  }

  protected virtual void HandleMoveComplete(AIMovementState state)
  {
    state.Reset();
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if ((Object) beAiUnit?.beObject?.AI == (Object) null)
      return;
    RichAI ai = beAiObject.AI;
    ai.forceMove = false;
    beAiUnit.RemoveState(StateFlag.BlockSeek);
    ai.SetPath((Path) null, true);
    ai.endReachedDistance = state.oldEndReachedDistance;
  }
}
