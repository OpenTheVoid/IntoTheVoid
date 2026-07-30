// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.TeleportStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class TeleportStrategy(
  CollisionDetector collisionDetector,
  CollisionResolver collisionResolver) : MovementStrategyBase(collisionDetector, collisionResolver)
{
  public override MoveType SupportedMoveType => MoveType.Teleport;

  public override void Execute(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || beAiUnit.isDestroyed)
      return;
    state.currentPriority = request.Priority > 0 ? request.Priority : MovementPriorityManager.GetDefaultPriority(request.MoveType);
    state.hadChange = true;
    state.direction = request.direction;
    state.fromFalter = request.FromFalter;
    state.inMove = true;
    Vector3 position = beAiObject.transform.position;
    Vector3 vector3 = position + request.direction;
    beAiUnit.AddState(StateFlag.BlockSeek);
    RichAI ai = beAiObject.AI;
    state.oldEndReachedDistance = ai.endReachedDistance;
    ai.endReachedDistance = request.endReachedDistance;
    RaycastHit result = new RaycastHit();
    if (beAiObject.SingleCast(request.direction, Vector3.zero, (int) request.stop | (int) request.stuck, ref result))
    {
      float num = Vector3.Dot(request.direction.normalized, result.point - position);
      vector3 = position + request.direction.normalized * num;
    }
    ((AIBase) ai).Teleport(vector3, true);
    this.Complete(state);
  }

  public override void Complete(AIMovementState state)
  {
    Singleton<AIMovementManager>.GetInstance().CleanupEnemyState(state.beAIUnit);
    this.HandleMoveComplete(state);
  }

  public override void ForceComplete(AIMovementState state) => this.Complete(state);
}
