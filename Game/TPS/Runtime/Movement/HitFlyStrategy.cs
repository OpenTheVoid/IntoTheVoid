// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.HitFlyStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using MEC;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class HitFlyStrategy(
  CollisionDetector collisionDetector,
  CollisionResolver collisionResolver) : MovementStrategyBase(collisionDetector, collisionResolver)
{
  private static Dictionary<GameObject, HitFlyStrategy.HitFlyContext> _activeContexts = new Dictionary<GameObject, HitFlyStrategy.HitFlyContext>();

  public override MoveType SupportedMoveType => MoveType.HitFly;

  public override void Execute(AIMovementState state, MoveData request)
  {
    if (state.inMove && (double) request.velocity.magnitude < (double) state.direction.magnitude)
      return;
    this.ForceComplete(state);
    state.currentPriority = request.Priority;
    state.currentRequest = request;
    state.inMove = true;
    state.hadChange = true;
    state.direction = request.velocity;
    state.startTime = Time.time;
    BeAIUnit beAiUnit = state.beAIUnit;
    if (beAiUnit == null || beAiUnit.IsDead)
      return;
    BeAIObject beAiObject = state.beAIObject;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null)
      return;
    beAiUnit.AddState(StateFlag.InterruptSkills);
    beAiUnit.AddState(StateFlag.StopAITree);
    beAiUnit.AddState(StateFlag.BlockSeek);
    AnimatorMonitor animatorMonitor = beAiObject.AnimatorMonitor;
    if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
    {
      animatorMonitor.SetHitFall(false);
      animatorMonitor.SetHitFly(true);
    }
    RichAI ai = beAiObject.AI;
    if ((UnityEngine.Object) ai != (UnityEngine.Object) null)
    {
      ai.StopMove();
      ai.forceMove = true;
    }
    this.CalculateFrameDistances(state, request);
    state.raycastHits = IArrayPool<RaycastHit>.Get(10);
    this.HandleLookDirection(state, request);
    state.timer = Timing.CallContinuously((float) int.MaxValue, (Action) (() => this.UpdateMovement(state)), MEC.Segment.FixedUpdate, (Action) (() => this.Complete(state)));
  }

  private void UpdateMovement(AIMovementState state)
  {
    BeAIObject beAiObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null || beAiUnit == null || beAiUnit.isDestroyed)
      this.Complete(state);
    else if (beAiUnit.HasState(StateFlag.Stun))
    {
      this.Complete(state);
    }
    else
    {
      int frameIndex = Mathf.FloorToInt((Time.time - state.startTime) / Time.deltaTime);
      int allFrame = state.allFrame;
      if (frameIndex >= allFrame)
        this.Complete(state);
      else
        this.ProcessMovementFrame(state, frameIndex);
    }
  }

  public override void Complete(AIMovementState state)
  {
    if (!state.hadChange)
      return;
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    MoveData currentRequest = state.currentRequest;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null || beAiUnit == null || beAiUnit.isDestroyed)
    {
      this.CleanupResources(state);
    }
    else
    {
      this.CleanupResources(state);
      int currentFrame = Mathf.FloorToInt((Time.time - state.startTime) / Time.deltaTime);
      float[] cachedFrameDis = state.cachedFrameDis;
      int num = cachedFrameDis != null ? cachedFrameDis.Length : 1;
      if (currentFrame < num)
        this.HitFlyDamage(state, currentFrame);
      this.ResetFlyData(state);
      AnimatorMonitor animatorMonitor = beAiObject.AnimatorMonitor;
      if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
        animatorMonitor.SetHitFly(false);
      if (!this.CheckGroundedDirect(beAiObject))
        this.EnterFallState(state);
      else
        HitFlyStrategy.EnterCollapseState(state);
      beAiUnit.RemoveState(StateFlag.BlockSeek);
      beAiUnit.ResetGravity();
      RichAI ai = beAiObject.AI;
      if (!((UnityEngine.Object) ai != (UnityEngine.Object) null))
        return;
      ai.canMove = true;
      ai.SetPath((Path) null, true);
    }
  }

  private void EnterFallState(AIMovementState state)
  {
    BeAIObject enemyObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    AnimatorMonitor animatorMonitor = enemyObject.AnimatorMonitor;
    HitFlyStrategy.HitFlyContext hitFlyContext = new HitFlyStrategy.HitFlyContext()
    {
      inAir = true,
      maxHeight = enemyObject.transform.position.y,
      state = state
    };
    HitFlyStrategy._activeContexts[enemyObject.gameObject] = hitFlyContext;
    RichAI ai = enemyObject.AI;
    if ((UnityEngine.Object) ai != (UnityEngine.Object) null)
      ai.specialMove = true;
    if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
      animatorMonitor.SetHitFall(true);
    state.timer = Timing.CallContinuously((float) int.MaxValue, (Action) (() => this.CheckGroundedPeriodically(enemyObject)));
  }

  private static void EnterCollapseState(AIMovementState state)
  {
    BeAIUnit enemyUnit = state.beAIUnit;
    BeAIObject enemyObject = state.beAIObject;
    MoveData currentRequest = state.currentRequest;
    AnimatorMonitor animator = enemyObject.AnimatorMonitor;
    if ((UnityEngine.Object) animator == (UnityEngine.Object) null || enemyUnit == null)
      return;
    RichAI ai = enemyObject.AI;
    if ((UnityEngine.Object) ai != (UnityEngine.Object) null)
      ai.specialMove = false;
    animator.SetHitCollapse(true);
    HitFlyStrategy.HitFlyContext context = (HitFlyStrategy.HitFlyContext) null;
    if (HitFlyStrategy._activeContexts.ContainsKey(enemyObject.gameObject))
    {
      context = HitFlyStrategy._activeContexts[enemyObject.gameObject];
    }
    else
    {
      context = new HitFlyStrategy.HitFlyContext()
      {
        state = state
      };
      HitFlyStrategy._activeContexts[enemyObject.gameObject] = context;
    }
    Timing.KillCoroutines(context.collapseTimer);
    float collapseTime = HitFlyStrategy.GetCollapseTime(enemyUnit);
    context.collapseTimer = Timing.CallDelayed(collapseTime, (Action) (() =>
    {
      if (enemyUnit == null || enemyUnit.isDestroyed || enemyUnit.IsDead)
        HitFlyStrategy._activeContexts.Remove(enemyObject.gameObject);
      else if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
      {
        HitFlyStrategy._activeContexts.Remove(enemyObject.gameObject);
      }
      else
      {
        animator.SetHitReset(true);
        Timing.KillCoroutines(context.resetTimer);
        context.resetTimer = Timing.CallDelayed(HitFlyStrategy.GetRestTime(enemyUnit), (Action) (() =>
        {
          if (enemyUnit.isDestroyed)
            HitFlyStrategy._activeContexts.Remove(enemyObject.gameObject);
          else if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
          {
            HitFlyStrategy._activeContexts.Remove(enemyObject.gameObject);
          }
          else
          {
            animator.SetHitReset(false, AnimatorMonitor.HitStateEnum.None);
            enemyUnit.RemoveState(StateFlag.StopAITree);
            enemyUnit.RemoveState(StateFlag.InterruptSkills);
            if ((UnityEngine.Object) enemyObject != (UnityEngine.Object) null && (UnityEngine.Object) enemyObject.AI != (UnityEngine.Object) null)
              enemyObject.AI.forceMove = true;
            HitFlyStrategy._activeContexts.Remove(enemyObject.gameObject);
          }
        }));
      }
    }));
  }

  private static float GetCollapseTime(BeAIUnit beAIUnit)
  {
    float collapseTime = 1f;
    switch (beAIUnit)
    {
      case EnemyUnit enemyUnit:
        EnemyAsset objectAsset1 = enemyUnit.beObject?.objectAsset as EnemyAsset;
        if ((UnityEngine.Object) objectAsset1 != (UnityEngine.Object) null)
        {
          collapseTime = objectAsset1.CollapseTime;
          break;
        }
        break;
      case InteractiveUnit interactiveUnit:
        InteractionAsset objectAsset2 = interactiveUnit.beObject?.objectAsset as InteractionAsset;
        if ((UnityEngine.Object) objectAsset2 != (UnityEngine.Object) null)
        {
          collapseTime = objectAsset2.CollapseTime;
          break;
        }
        break;
    }
    return collapseTime;
  }

  private static float GetRestTime(BeAIUnit beAIUnit)
  {
    float restTime = 0.5f;
    switch (beAIUnit)
    {
      case EnemyUnit enemyUnit:
        EnemyAsset objectAsset1 = enemyUnit.beObject?.objectAsset as EnemyAsset;
        if ((UnityEngine.Object) objectAsset1 != (UnityEngine.Object) null)
        {
          restTime = objectAsset1.Reset;
          break;
        }
        break;
      case InteractiveUnit interactiveUnit:
        InteractionAsset objectAsset2 = interactiveUnit.beObject?.objectAsset as InteractionAsset;
        if ((UnityEngine.Object) objectAsset2 != (UnityEngine.Object) null)
        {
          restTime = objectAsset2.Reset;
          break;
        }
        break;
    }
    return restTime;
  }

  private void CleanupResources(AIMovementState state)
  {
    if (state.cachedFrameDis != null)
    {
      IArrayPool<float>.Release(state.cachedFrameDis);
      state.cachedFrameDis = (float[]) null;
    }
    if (state.raycastHits != null)
    {
      IArrayPool<RaycastHit>.Release(state.raycastHits);
      state.raycastHits = (RaycastHit[]) null;
    }
    Timing.KillCoroutines(state.timer);
    state.hadChange = false;
  }

  private void ResetFlyData(AIMovementState state)
  {
    state.direction = Vector3.zero;
    state.inMove = false;
  }

  public override void ForceComplete(AIMovementState state)
  {
    Timing.KillCoroutines(state.timer);
    if ((UnityEngine.Object) state.beAIObject != (UnityEngine.Object) null)
    {
      GameObject gameObject = state.beAIObject.gameObject;
      if (HitFlyStrategy._activeContexts.ContainsKey(gameObject))
      {
        HitFlyStrategy.HitFlyContext activeContext = HitFlyStrategy._activeContexts[gameObject];
        Timing.KillCoroutines(activeContext.collapseTimer);
        Timing.KillCoroutines(activeContext.resetTimer);
        HitFlyStrategy._activeContexts.Remove(gameObject);
      }
    }
    this.CleanupResources(state);
  }

  private void ProcessMovementFrame(AIMovementState state, int frameIndex)
  {
    BeAIObject beAiObject = state.beAIObject;
    MoveData currentRequest = state.currentRequest;
    if (state.cachedFrameDis == null || frameIndex >= state.cachedFrameDis.Length)
      return;
    Vector3 position = beAiObject.transform.position;
    Vector3 deltaPosPerFrame = state.cachedFrameDis[frameIndex] * state.direction.normalized;
    Vector3 nextPos = position + deltaPosPerFrame;
    float magnitude = deltaPosPerFrame.magnitude;
    MovementConfig movementConfig = this.CreateMovementConfig(currentRequest);
    CollisionResult result = this._collisionDetector.DetectStopCollision(beAiObject, deltaPosPerFrame, magnitude, currentRequest.stop);
    if (result.hasCollision && this._collisionResolver.ResolveStopCollision(result, state, movementConfig, ref nextPos, ref deltaPosPerFrame))
    {
      this.HitFlyDamage(state, frameIndex);
      this.Complete(state);
    }
    else
    {
      this._collisionResolver.ResolveStuckCollision(this._collisionDetector.DetectStuckCollision(beAiObject, deltaPosPerFrame, magnitude, currentRequest.stuck), state, movementConfig, ref nextPos, ref deltaPosPerFrame);
      RichAI ai = beAiObject.AI;
      if ((UnityEngine.Object) ai != (UnityEngine.Object) null)
      {
        ai.Move(nextPos - position);
        ai.FinalizeMovement(ai.position, ((AIBase) ai).rotation);
      }
      GlobalConfig instance = GlobalConfig.instance;
      if ((instance != null ? (instance.drawLine ? 1 : 0) : 0) == 0)
        return;
      DrawInGame.DrawLineAndHideDelayed(5f, beAiObject.transform.position, beAiObject.transform.position + deltaPosPerFrame, Color.green);
    }
  }

  private void CalculateFrameDistances(AIMovementState state, MoveData request)
  {
    float timeScale = state.beAIUnit.TimeScale;
    int minimumLength = Mathf.CeilToInt((float) request.lifeTime / 1000f / Time.deltaTime / timeScale);
    if (minimumLength <= 0 || minimumLength >= 1000)
      return;
    state.cachedFrameDis = IArrayPool<float>.Get(minimumLength);
    state.allFrame = minimumLength;
    Vector3 velocity = request.velocity;
    for (int index = 0; index < minimumLength; ++index)
    {
      velocity += Vector3.up * request.gravity * Time.deltaTime;
      state.cachedFrameDis[index] = velocity.magnitude * Time.deltaTime;
    }
  }

  private void HandleLookDirection(AIMovementState state, MoveData request)
  {
    BeAIObject beAiObject = state.beAIObject;
    BeAIUnit beAiUnit = state.beAIUnit;
    try
    {
      if (beAiUnit.ExcelID == EffectTools.ExcelID_WANGCAI)
      {
        SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
        if (!((UnityEngine.Object) characterObj != (UnityEngine.Object) null))
          return;
        beAiObject.transform.LookAt(characterObj.transform.position);
      }
      else
      {
        Vector3 velocity = request.velocity;
        Vector3 forward = new Vector3(-velocity.x, 0.0f, -velocity.z);
        if (!(forward != Vector3.zero))
          return;
        beAiObject.transform.rotation = Quaternion.LookRotation(forward);
      }
    }
    catch
    {
      Vector3 velocity = request.velocity;
      Vector3 forward = new Vector3(-velocity.x, 0.0f, -velocity.z);
      if (!(forward != Vector3.zero))
        return;
      beAiObject.transform.rotation = Quaternion.LookRotation(forward);
    }
  }

  private void HitFlyDamage(AIMovementState state, int currentFrame)
  {
    MoveData currentRequest = state.currentRequest;
    float[] cachedFrameDis = state.cachedFrameDis;
    int num = cachedFrameDis != null ? cachedFrameDis.Length : 1;
    try
    {
      FormulaCalculate.ImpactTime.TheoryTime = (double) num;
      FormulaCalculate.ImpactTime.RealTime = (double) currentFrame;
      FormulaCalculate.ImpactDmg.FullImpactDmg = (double) currentRequest.damageValue;
      FormulaCalculate.ImpactDmg.ImpactTime = FormulaCalculate.ImpactTime.GetValue();
      float damage = (float) FormulaCalculate.ImpactDmg.GetValue();
      state.beAIObject.OnHitFly(damage);
    }
    catch
    {
      state.beAIObject.OnHitFly(currentRequest.damageValue);
    }
  }

  public static void ClearContext(GameObject gameObject)
  {
    HitFlyStrategy.HitFlyContext hitFlyContext;
    if (!HitFlyStrategy._activeContexts.TryGetValue(gameObject, out hitFlyContext))
      return;
    Timing.KillCoroutines(hitFlyContext.collapseTimer);
    Timing.KillCoroutines(hitFlyContext.resetTimer);
    HitFlyStrategy._activeContexts.Remove(gameObject);
  }

  public static bool HasActiveContext(GameObject gameObject)
  {
    return HitFlyStrategy._activeContexts.ContainsKey(gameObject);
  }

  public static void HandleGrounded(GameObject gameObject, bool isGrounded)
  {
    HitFlyStrategy.HitFlyContext hitFlyContext;
    if (!(HitFlyStrategy._activeContexts.TryGetValue(gameObject, out hitFlyContext) & isGrounded) || !hitFlyContext.inAir)
      return;
    BeAIObject component = gameObject.GetComponent<BeAIObject>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.OnFallDmg(hitFlyContext.maxHeight);
    AnimatorMonitor animatorMonitor = component.AnimatorMonitor;
    if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
      animatorMonitor.SetHitFall(false);
    hitFlyContext.inAir = false;
    HitFlyStrategy.EnterCollapseState(hitFlyContext.state);
  }

  private bool CheckGroundedDirect(BeAIObject enemyObject) => enemyObject.Grounded;

  private void CheckGroundedPeriodically(BeAIObject beAI)
  {
    if ((UnityEngine.Object) beAI == (UnityEngine.Object) null)
      return;
    GameObject gameObject = beAI.gameObject;
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null || !HitFlyStrategy._activeContexts.ContainsKey(gameObject))
      return;
    BeAIObject component = gameObject.GetComponent<BeAIObject>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      HitFlyStrategy._activeContexts.Remove(gameObject);
    }
    else
    {
      if (!this.CheckGroundedDirect(component))
        return;
      HitFlyStrategy.HandleGrounded(gameObject, true);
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

  private class HitFlyContext
  {
    public bool inAir;
    public float maxHeight;
    public AIMovementState state;
    public CoroutineHandle collapseTimer;
    public CoroutineHandle resetTimer;
  }
}
