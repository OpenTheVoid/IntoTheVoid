// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.AdsorbedStrategy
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

public class AdsorbedStrategy(
  CollisionDetector collisionDetector,
  CollisionResolver collisionResolver) : MovementStrategyBase(collisionDetector, collisionResolver)
{
  public override MoveType SupportedMoveType => MoveType.Adsorbed;

  public override bool CanExecute(AIMovementState state, MoveData request)
  {
    return (!state.inMove || state.currentRequest.MoveType != MoveType.HitFly) && base.CanExecute(state, request);
  }

  public override void Execute(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || beAiUnit.isDestroyed)
      return;
    if (state.inMove && state.currentRequest.MoveType == MoveType.BeatBack)
      this.ExecuteAdditiveAdsorption(state, request);
    else
      this.ExecuteStandaloneAdsorption(state, request);
  }

  public void ExecuteAsSecondary(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    Vector3 adsorbDirection = new Vector3(request.direction.x, 0.0f, request.direction.z);
    Timing.CallContinuously((float) int.MaxValue, (Action) (() => this.UpdateAdsorbMovement(state, adsorbDirection, request)), MEC.Segment.FixedUpdate);
  }

  private void UpdateAdsorbMovement(
    AIMovementState state,
    Vector3 adsorbDirection,
    MoveData request)
  {
    BeAIObject beAiObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null || beAiUnit == null || beAiUnit.isDestroyed)
      return;
    Vector3 position = beAiObject.transform.position;
    Vector3 vector3_1 = adsorbDirection.normalized * request.force * Time.deltaTime;
    Vector3 vector3_2 = new Vector3(position.x + vector3_1.x, position.y, position.z + vector3_1.z);
    beAiObject.transform.position = vector3_2;
  }

  private void ExecuteAdditiveAdsorption(AIMovementState state, MoveData request)
  {
    Vector3 direction1 = state.direction;
    Vector3 direction2 = request.direction;
    float num1 = 0.3f;
    double num2 = 1.0 - (double) num1;
    Vector3 vector3 = direction1 * (float) num2 + direction2 * num1;
    state.direction = vector3;
  }

  private void ExecuteStandaloneAdsorption(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    int allFrame = Mathf.CeilToInt((float) request.lifeTime / 1000f / Time.deltaTime / beAiUnit.TimeScale);
    if (allFrame <= 0 || allFrame >= 1000)
      return;
    Timing.KillCoroutines(state.timer);
    state.currentPriority = request.Priority > 0 ? request.Priority : MovementPriorityManager.GetDefaultPriority(request.MoveType);
    state.hadChange = true;
    state.direction = request.direction;
    state.fromFalter = request.FromFalter;
    state.inMove = true;
    state.currentRequest = request;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) beAiUnit, "GameEventStartDash", request.ignoreCharging);
    if (state.fromFalter)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) beAiUnit, "OnFalterEnd", (Action) (() => this.Complete(state)));
    float magnitude = state.direction.magnitude;
    float deltaOffsetPerFrame = magnitude / (float) allFrame;
    float[] frameDis = (float[]) null;
    this.CalculateFrameDistances(state, request, deltaOffsetPerFrame, magnitude, ref allFrame, ref frameDis);
    beAiUnit.AddState(StateFlag.BlockSeek);
    RichAI ai = beAiObject.AI;
    state.oldEndReachedDistance = ai.endReachedDistance;
    ai.endReachedDistance = request.endReachedDistance;
    ai.forceMove = true;
    ai.ForceClearPath();
    ai.SetPath((Path) null, true);
    state.hasAddIgnoredCollider = false;
    int curFrame = 1;
    state.timer = Timing.CallContinuously((float) int.MaxValue, (Action) (() => this.UpdateMovement(state, request, frameDis, curFrame++)), MEC.Segment.FixedUpdate, (Action) (() => this.Complete(state)));
  }

  private void UpdateMovement(
    AIMovementState state,
    MoveData request,
    float[] frameDis,
    int curFrame)
  {
    BeAIObject beAiObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null || curFrame > frameDis.Length)
      this.Complete(state);
    else
      this.ProcessMovementFrame(state, request, frameDis, curFrame);
  }

  private void ProcessMovementFrame(
    AIMovementState state,
    MoveData request,
    float[] frameDis,
    int curFrame)
  {
    BeAIObject beAiObject = state.beAIObject;
    RichAI ai = beAiObject.AI;
    MovementConfig movementConfig = this.CreateMovementConfig(request);
    Vector3 position = beAiObject.transform.position;
    Vector3 vector3 = state.direction.normalized * frameDis[curFrame - 1];
    Vector3 nextPos = position + vector3;
    Vector3 deltaPosPerFrame = nextPos - position;
    if (this._collisionResolver.ResolveStopCollision(this._collisionDetector.DetectStopCollision(beAiObject, vector3, frameDis[curFrame - 1], movementConfig.stopLayers), state, movementConfig, ref nextPos, ref deltaPosPerFrame))
    {
      this.Complete(state);
    }
    else
    {
      this._collisionResolver.ResolveStuckCollision(this._collisionDetector.DetectStuckCollision(beAiObject, vector3, frameDis[curFrame - 1], movementConfig.stuckLayers), state, movementConfig, ref nextPos, ref deltaPosPerFrame);
      CollisionResult result = this._collisionDetector.DetectCharacterCollision(beAiObject, vector3, frameDis[curFrame - 1]);
      UltimateCharacterLocomotion characterLocomotion = Singleton<AIMovementManager>.GetInstance().TryGetCharacterLocomotion();
      this._collisionResolver.ResolveCharacterCollision(result, state, movementConfig, vector3, characterLocomotion);
      if (request.stickOnGround)
        this.ProcessGroundSticking(state, ref deltaPosPerFrame, position);
      ai.Move(deltaPosPerFrame);
      ai.FinalizeMovement(ai.position, ((AIBase) ai).rotation);
      if (!GlobalConfig.instance.drawEnemyMove)
        return;
      DrawInGame.DrawSphereAndHideDelayed(3f, beAiObject.transform.position + deltaPosPerFrame, Quaternion.identity, Vector3.one, 0.1f, DrawType.Outline, Color.blue, "adsorbedMove");
    }
  }

  private void ProcessGroundSticking(
    AIMovementState state,
    ref Vector3 deltaPosPerFrame,
    Vector3 currentPos)
  {
    Vector3 vector3_1 = currentPos + deltaPosPerFrame;
    Vector3 vector3_2 = state.beAIUnit.HasFlag(AIFlag.CanFly) ? vector3_1.AstarPosFixed(true) : state.beAIObject.AI.GetGroundPos(vector3_1);
    deltaPosPerFrame = vector3_2 - currentPos;
  }

  private void CalculateFrameDistances(
    AIMovementState state,
    MoveData request,
    float deltaOffsetPerFrame,
    float distance,
    ref int allFrame,
    ref float[] frameDis)
  {
    if (state.cachedFrameDis != null)
    {
      IArrayPool<float>.Release(state.cachedFrameDis);
      state.cachedFrameDis = (float[]) null;
    }
    if (state.cachedCurveVal != null)
    {
      IArrayPool<float>.Release(state.cachedCurveVal);
      state.cachedCurveVal = (float[]) null;
    }
    if (request.MoveByCurve && request.animationCurve != null)
    {
      AnimationCurve animationCurve = request.animationCurve;
      float time1 = animationCurve[animationCurve.length - 1].time;
      allFrame = (int) ((double) time1 / 0.019999999552965164);
      state.cachedFrameDis = IArrayPool<float>.Get(allFrame);
      frameDis = state.cachedFrameDis;
      float num1 = animationCurve.Evaluate(0.0f);
      for (int index = 1; index <= allFrame; ++index)
      {
        float time2 = (float) index / 50f;
        float num2 = animationCurve.Evaluate(time2);
        frameDis[index - 1] = (num2 - num1) * distance;
        num1 = num2;
      }
    }
    else
    {
      state.cachedFrameDis = IArrayPool<float>.Get(allFrame);
      frameDis = state.cachedFrameDis;
      for (int index = 0; index < allFrame; ++index)
        frameDis[index] = deltaOffsetPerFrame;
    }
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

  public override void Complete(AIMovementState state)
  {
    Timing.KillCoroutines(state.timer);
    if (state.fromFalter)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) state.beAIUnit, "OnFalterEnd", (Action) (() => this.Complete(state)));
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || (UnityEngine.Object) beAiObject == (UnityEngine.Object) null)
      return;
    beAiUnit.RemoveState(StateFlag.BlockSeek);
    RichAI ai = beAiObject.AI;
    ai.endReachedDistance = state.oldEndReachedDistance;
    ai.forceMove = false;
    if (state.hasAddIgnoredCollider)
    {
      UltimateCharacterLocomotion characterLocomotion = Singleton<AIMovementManager>.GetInstance().TryGetCharacterLocomotion();
      if ((UnityEngine.Object) characterLocomotion != (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) beAiObject.DatumBox?.Collider != (UnityEngine.Object) null)
          characterLocomotion.RemoveIgnoredCollider(beAiObject.DatumBox.Collider);
        else if ((UnityEngine.Object) beAiObject.HurtBox?.hurtCollider != (UnityEngine.Object) null)
          characterLocomotion.RemoveIgnoredCollider(beAiObject.HurtBox.hurtCollider);
      }
      state.hasAddIgnoredCollider = false;
    }
    state.inMove = false;
    state.hadChange = false;
    if (state.cachedFrameDis != null)
    {
      IArrayPool<float>.Release(state.cachedFrameDis);
      state.cachedFrameDis = (float[]) null;
    }
    if (state.cachedCurveVal == null)
      return;
    IArrayPool<float>.Release(state.cachedCurveVal);
    state.cachedCurveVal = (float[]) null;
  }

  public override void ForceComplete(AIMovementState state) => this.Complete(state);
}
