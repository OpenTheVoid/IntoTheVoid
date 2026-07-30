// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.PhysicsKnockbackStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class PhysicsKnockbackStrategy(
  CollisionDetector collisionDetector,
  CollisionResolver collisionResolver) : MovementStrategyBase(collisionDetector, collisionResolver)
{
  public override MoveType SupportedMoveType => MoveType.PhysicsKnockback;

  public override void Execute(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || beAiUnit.isDestroyed)
      return;
    Timing.KillCoroutines(state.timer);
    state.currentPriority = request.Priority > 0 ? request.Priority : MovementPriorityManager.GetDefaultPriority(request.MoveType);
    state.hadChange = true;
    state.direction = request.direction;
    state.fromFalter = request.FromFalter;
    state.inMove = true;
    Vector3 vector3 = request.direction.normalized * request.initialForce;
    state.physicsVelocity = vector3;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) beAiUnit, "GameEventStartDash", request.ignoreCharging);
    beAiUnit.AddState(StateFlag.BlockSeek);
    RichAI ai = beAiObject.AI;
    state.oldEndReachedDistance = ai.endReachedDistance;
    ai.endReachedDistance = request.endReachedDistance;
    ai.forceMove = true;
    ai.ForceClearPath();
    ai.SetPath((Path) null, true);
    state.timer = Timing.CallContinuously((float) int.MaxValue, (Action) (() => this.UpdatePhysics(state, request)), MEC.Segment.FixedUpdate, (Action) (() => this.Complete(state)));
  }

  private MovementConfig CreateMovementConfig(MoveData request)
  {
    return new MovementConfig()
    {
      stopLayers = request.stop,
      stuckLayers = request.stuck,
      stickOnGround = request.stickOnGround,
      ignoreCharging = request.ignoreCharging,
      force = request.force,
      queryTriggerInteraction = request.queryTriggerInteraction,
      moveByCurve = request.MoveByCurve,
      animationCurve = request.animationCurve,
      initialForce = request.initialForce,
      friction = request.friction,
      bounciness = request.bounciness,
      minVelocity = request.minVelocity,
      enableBounce = request.enableBounce,
      enableFriction = request.enableFriction,
      bounceableLayers = request.bounceableLayers
    };
  }

  private void ProcessCollisions(
    AIMovementState state,
    MoveData request,
    Vector3 currentPos,
    ref Vector3 nextPos,
    ref Vector3 moveDirection,
    float moveDistance)
  {
    BeAIObject beAiObject = state.beAIObject;
    MovementConfig movementConfig = this.CreateMovementConfig(request);
    CollisionResult collisionResult1 = this._collisionDetector.DetectStopCollision(beAiObject, moveDirection, moveDistance, movementConfig.stopLayers);
    if (collisionResult1.hasCollision)
    {
      nextPos = collisionResult1.resolvedPosition;
      state.physicsVelocity = Vector3.zero;
    }
    else
    {
      if (movementConfig.enableBounce)
      {
        CollisionResult collisionResult2 = this._collisionDetector.DetectStopCollision(beAiObject, moveDirection, moveDistance, movementConfig.bounceableLayers);
        if (collisionResult2.hasCollision && collisionResult2.hitCount > 0)
        {
          this.ProcessBounce(state, request, collisionResult2.hits[0], ref nextPos);
          return;
        }
      }
      CollisionResult result1 = this._collisionDetector.DetectStuckCollision(beAiObject, moveDirection, moveDistance, movementConfig.stuckLayers);
      if (result1.hasCollision)
      {
        Vector3 deltaPosPerFrame = nextPos - currentPos;
        this._collisionResolver.ResolveStuckCollision(result1, state, movementConfig, ref nextPos, ref deltaPosPerFrame);
        Vector3 vector3 = nextPos - currentPos;
        if ((double) Time.fixedDeltaTime > 0.0)
          state.physicsVelocity = vector3 / Time.fixedDeltaTime;
      }
      CollisionResult result2 = this._collisionDetector.DetectCharacterCollision(beAiObject, moveDirection, moveDistance);
      UltimateCharacterLocomotion characterLocomotion = Singleton<AIMovementManager>.GetInstance().TryGetCharacterLocomotion();
      this._collisionResolver.ResolveCharacterCollision(result2, state, movementConfig, moveDirection, characterLocomotion);
    }
  }

  private void UpdatePhysics(AIMovementState state, MoveData request)
  {
    BeAIObject beAiObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null)
      this.Complete(state);
    else if (beAiUnit.HasState(StateFlag.Stun))
      this.ForceComplete(state);
    else if ((double) state.physicsVelocity.magnitude < (double) request.minVelocity)
    {
      this.Complete(state);
    }
    else
    {
      Vector3 position = beAiObject.transform.position;
      float deltaTime = Time.fixedDeltaTime * beAiUnit.TimeScale;
      if (request.enableFriction)
        this.ApplyFriction(ref state.physicsVelocity, request.friction, deltaTime);
      Vector3 nextPos = position + state.physicsVelocity * deltaTime;
      Vector3 normalized = (nextPos - position).normalized;
      float moveDistance = Vector3.Distance(nextPos, position);
      this.ProcessCollisions(state, request, position, ref nextPos, ref normalized, moveDistance);
      if (request.stickOnGround)
        this.ProcessGroundSticking(state, ref nextPos, position);
      Vector3 deltaPos = nextPos - position;
      RichAI ai = beAiObject.AI;
      ai.Move(deltaPos);
      ai.FinalizeMovement(ai.position, ((AIBase) ai).rotation);
      if (!GlobalConfig.instance.drawEnemyMove)
        return;
      this.DrawPhysicsDebugInfo(state, nextPos, deltaPos);
    }
  }

  private void ApplyFriction(ref Vector3 velocity, float friction, float deltaTime)
  {
    float num = velocity.magnitude * friction;
    Vector3 rhs = -velocity.normalized;
    Vector3 vector3 = rhs * num;
    velocity += vector3 * deltaTime;
    if ((double) Vector3.Dot(velocity.normalized, rhs) <= 0.0)
      return;
    velocity = Vector3.zero;
  }

  private void ProcessBounce(
    AIMovementState state,
    MoveData request,
    RaycastHit hit,
    ref Vector3 nextPos)
  {
    Vector3 normalized = state.physicsVelocity.normalized;
    Vector3 normal = hit.normal;
    Vector3 inNormal = normal;
    Vector3 dir = Vector3.Reflect(normalized, inNormal);
    float num = state.physicsVelocity.magnitude * request.bounciness;
    state.physicsVelocity = dir * num;
    nextPos = hit.point + normal * 0.1f;
    if (!GlobalConfig.instance.drawEnemyMove)
      return;
    Debug.DrawRay(hit.point, normal, Color.yellow, 1f);
    Debug.DrawRay(hit.point, dir, Color.green, 1f);
  }

  private void ProcessGroundSticking(
    AIMovementState state,
    ref Vector3 nextPos,
    Vector3 currentPos)
  {
    Vector3 vector3 = state.beAIUnit.HasFlag(AIFlag.CanFly) ? nextPos.AstarPosFixed(true) : state.beAIObject.AI.GetGroundPos(nextPos);
    nextPos = vector3;
  }

  private void DrawPhysicsDebugInfo(AIMovementState state, Vector3 nextPos, Vector3 deltaPos)
  {
    Vector3 position = state.beAIObject.transform.position;
    DrawInGame.DrawSphereAndHideDelayed(3f, nextPos, Quaternion.identity, Vector3.one, 0.1f, DrawType.Outline, Color.cyan, "physicsKnockback");
    Debug.DrawRay(position, state.physicsVelocity * 0.5f, Color.red, 0.1f);
    Debug.DrawRay(position, deltaPos, Color.blue, 0.1f);
  }

  public override void Complete(AIMovementState state)
  {
    Timing.KillCoroutines(state.timer);
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || (UnityEngine.Object) beAiObject == (UnityEngine.Object) null)
      return;
    beAiUnit.RemoveState(StateFlag.BlockSeek);
    RichAI ai = beAiObject.AI;
    ai.endReachedDistance = state.oldEndReachedDistance;
    ai.forceMove = false;
    state.physicsVelocity = Vector3.zero;
    state.inMove = false;
    state.hadChange = false;
  }

  public override void ForceComplete(AIMovementState state) => this.Complete(state);
}
