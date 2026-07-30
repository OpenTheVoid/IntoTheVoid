// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.HitFlyAdsorbedStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using MEC;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class HitFlyAdsorbedStrategy(
  CollisionDetector collisionDetector,
  CollisionResolver collisionResolver) : MovementStrategyBase(collisionDetector, collisionResolver)
{
  private static readonly Dictionary<GameObject, HitFlyAdsorbedUnitState> _activeUnitStates = new Dictionary<GameObject, HitFlyAdsorbedUnitState>();
  private static readonly Dictionary<GameObject, CommonHitFlyAdsorbedEnemy> _componentReferences = new Dictionary<GameObject, CommonHitFlyAdsorbedEnemy>();
  private static readonly List<BeAIUnit> _activeUnitsList = new List<BeAIUnit>();
  private static CoroutineHandle _globalUpdateCoroutine;
  private static float _lastGlobalUpdateTime = 0.0f;
  private static readonly float _globalUpdateInterval = 0.1f;
  private static HitFlyAdsorbedUnitState[] _updateValuesBuffer = Array.Empty<HitFlyAdsorbedUnitState>();
  private static readonly HashSet<GameObject> _pendingRemovals = new HashSet<GameObject>();
  private static readonly HashSet<CommonHitFlyAdsorbedEnemy> _registeredComponents = new HashSet<CommonHitFlyAdsorbedEnemy>();

  public override MoveType SupportedMoveType => MoveType.HitFlyAdsorbed;

  public override void OnEnter() => this.EnsureGlobalUpdateRunning();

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

  public override void Execute(AIMovementState state, MoveData request)
  {
    BeAIUnit beAiUnit = state.beAIUnit;
    BeAIObject beAiObject = state.beAIObject;
    if (beAiUnit == null || beAiUnit.isDestroyed)
      return;
    Timing.KillCoroutines(state.timer);
    this.SetupMovementState(state, request);
    HitFlyAdsorbedUnitState unitState = this.CreateUnitState(beAiUnit, state, request);
    HitFlyAdsorbedStrategy._activeUnitStates[beAiObject.gameObject] = unitState;
    HitFlyAdsorbedStrategy._activeUnitsList.Add(beAiUnit);
    if (request.sourceComponent is CommonHitFlyAdsorbedEnemy sourceComponent)
      HitFlyAdsorbedStrategy._componentReferences[beAiObject.gameObject] = sourceComponent;
    unitState.MovementProcessor = new Action<HitFlyAdsorbedUnitState, Vector3>(this.ProcessUnitMovement);
    unitState.onCompleted += new Action<HitFlyAdsorbedUnitState>(this.OnUnitCompleted);
  }

  private void ProcessUnitMovement(HitFlyAdsorbedUnitState unitState, Vector3 deltaPosition)
  {
    this.ProcessMovementFrame(unitState.movementState, unitState.moveRequest, deltaPosition);
  }

  private void OnUnitCompleted(HitFlyAdsorbedUnitState unitState)
  {
    GameObject unitGameObject = HitFlyAdsorbedStrategy.GetUnitGameObject(unitState);
    if ((UnityEngine.Object) unitGameObject == (UnityEngine.Object) null)
      return;
    HitFlyAdsorbedStrategy.EnqueueRemoval(unitGameObject);
  }

  private static GameObject GetUnitGameObject(HitFlyAdsorbedUnitState unitState)
  {
    if (unitState == null)
      return (GameObject) null;
    GameObject gameObject = unitState.targetUnit?.beObject?.gameObject;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
      return gameObject;
    return unitState.movementState?.beAIObject?.gameObject;
  }

  private void SetupMovementState(AIMovementState state, MoveData request)
  {
    state.currentPriority = request.Priority > 0 ? request.Priority : MovementPriorityManager.GetDefaultPriority(request.MoveType);
    state.hadChange = true;
    state.direction = request.direction;
    state.fromFalter = request.FromFalter;
    state.inMove = true;
  }

  private HitFlyAdsorbedUnitState CreateUnitState(
    BeAIUnit unit,
    AIMovementState state,
    MoveData request)
  {
    return new HitFlyAdsorbedUnitState(unit, state, request);
  }

  public void EnsureGlobalUpdateRunning()
  {
    Timing.KillCoroutines(HitFlyAdsorbedStrategy._globalUpdateCoroutine);
    HitFlyAdsorbedStrategy._globalUpdateCoroutine = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateAllUnits), MEC.Segment.FixedUpdate);
  }

  private bool UpdateSingleUnit(HitFlyAdsorbedUnitState unitState)
  {
    return unitState != null && unitState.isActive && unitState.UpdateState();
  }

  private void UpdateAllUnits()
  {
    int count = HitFlyAdsorbedStrategy._activeUnitStates.Count;
    if (count > 0)
    {
      HitFlyAdsorbedStrategy.EnsureBufferCapacity(count);
      HitFlyAdsorbedStrategy._activeUnitStates.Values.CopyTo(HitFlyAdsorbedStrategy._updateValuesBuffer, 0);
      for (int index = 0; index < count; ++index)
      {
        HitFlyAdsorbedUnitState adsorbedUnitState = HitFlyAdsorbedStrategy._updateValuesBuffer[index];
        if (adsorbedUnitState != null && adsorbedUnitState.isActive)
          adsorbedUnitState.UpdateState();
      }
    }
    float time = Time.time;
    if ((double) time - (double) HitFlyAdsorbedStrategy._lastGlobalUpdateTime >= (double) HitFlyAdsorbedStrategy._globalUpdateInterval)
    {
      HitFlyAdsorbedStrategy._lastGlobalUpdateTime = time;
      this.ProcessDynamicTargetUpdates();
    }
    this.ProcessPendingRemovals();
  }

  private static void EnsureBufferCapacity(int required)
  {
    if (HitFlyAdsorbedStrategy._updateValuesBuffer.Length >= required)
      return;
    int newSize = HitFlyAdsorbedStrategy._updateValuesBuffer.Length == 0 ? required : HitFlyAdsorbedStrategy._updateValuesBuffer.Length;
    while (newSize < required)
      newSize *= 2;
    Array.Resize<HitFlyAdsorbedUnitState>(ref HitFlyAdsorbedStrategy._updateValuesBuffer, newSize);
  }

  private static void EnqueueRemoval(GameObject key)
  {
    if (!((UnityEngine.Object) key != (UnityEngine.Object) null))
      return;
    HitFlyAdsorbedStrategy._pendingRemovals.Add(key);
  }

  private void ProcessPendingRemovals()
  {
    if (HitFlyAdsorbedStrategy._pendingRemovals.Count == 0)
      return;
    GameObject[] array = HitFlyAdsorbedStrategy._pendingRemovals.ToArray<GameObject>();
    HitFlyAdsorbedStrategy._pendingRemovals.Clear();
    for (int index = 0; index < array.Length; ++index)
    {
      GameObject key = array[index];
      HitFlyAdsorbedUnitState adsorbedUnitState;
      if (HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(key, out adsorbedUnitState))
      {
        HitFlyAdsorbedStrategy._activeUnitStates.Remove(key);
        if (adsorbedUnitState?.targetUnit != null)
          HitFlyAdsorbedStrategy._activeUnitsList.Remove(adsorbedUnitState.targetUnit);
      }
      if (HitFlyAdsorbedStrategy._componentReferences.ContainsKey(key))
        HitFlyAdsorbedStrategy._componentReferences.Remove(key);
    }
  }

  private void ProcessDynamicTargetUpdates()
  {
    List<Action> actionList = new List<Action>();
    foreach (CommonHitFlyAdsorbedEnemy registeredComponent in HitFlyAdsorbedStrategy.GetAllRegisteredComponents())
    {
      if (registeredComponent != null)
      {
        HashSet<BeAIUnit> currentTargets = registeredComponent.GetCurrentTargets();
        List<BeAIUnit> currentManagedTargets = this.GetCurrentManagedTargets(registeredComponent);
        foreach (BeAIUnit beAiUnit in currentTargets)
        {
          if (!currentManagedTargets.Contains(beAiUnit))
          {
            BeAIUnit capturedTarget = beAiUnit;
            CommonHitFlyAdsorbedEnemy capturedComponent = registeredComponent;
            actionList.Add((Action) (() => this.StartHitFlyForNewTarget(capturedTarget, capturedComponent)));
          }
        }
      }
    }
    foreach (Action action in actionList)
      action();
  }

  private List<BeAIUnit> GetCurrentManagedTargets(CommonHitFlyAdsorbedEnemy component)
  {
    return HitFlyAdsorbedStrategy._activeUnitsList;
  }

  public static void RegisterComponent(CommonHitFlyAdsorbedEnemy component)
  {
    if (component == null)
      return;
    HitFlyAdsorbedStrategy._registeredComponents.Add(component);
  }

  public static void UnregisterComponent(CommonHitFlyAdsorbedEnemy component)
  {
    if (component == null)
      return;
    HitFlyAdsorbedStrategy._registeredComponents.Remove(component);
    List<GameObject> gameObjectList = new List<GameObject>();
    foreach (KeyValuePair<GameObject, CommonHitFlyAdsorbedEnemy> componentReference in HitFlyAdsorbedStrategy._componentReferences)
    {
      if (componentReference.Value == component)
        gameObjectList.Add(componentReference.Key);
    }
    foreach (GameObject key in gameObjectList)
      HitFlyAdsorbedStrategy._componentReferences.Remove(key);
  }

  private static HashSet<CommonHitFlyAdsorbedEnemy> GetAllRegisteredComponents()
  {
    return HitFlyAdsorbedStrategy._registeredComponents;
  }

  private void CleanupRemovedTargets(List<BeAIUnit> targetsToRemove)
  {
    foreach (BeAIUnit beAiUnit in targetsToRemove)
    {
      GameObject gameObject = beAiUnit.beObject.gameObject;
      if (HitFlyAdsorbedStrategy._activeUnitStates.ContainsKey(gameObject))
      {
        HitFlyAdsorbedStrategy._activeUnitStates[gameObject].ForceExit();
        HitFlyAdsorbedStrategy.EnqueueRemoval(gameObject);
      }
    }
  }

  private void StartHitFlyForNewTarget(BeAIUnit newTarget, CommonHitFlyAdsorbedEnemy component)
  {
    if ((UnityEngine.Object) newTarget?.beObject == (UnityEngine.Object) null || component == null)
      return;
    component.ExecuteHitFlyAdsorbed(newTarget);
  }

  private void StartHitFlyForNewTargets(
    HashSet<BeAIUnit> newTargets,
    CommonHitFlyAdsorbedEnemy component)
  {
    if (newTargets == null || newTargets.Count == 0 || component == null)
      return;
    component.ExecuteHitFlyAdsorbedForGroup(newTargets);
  }

  private void StopHitFlyForTarget(BeAIUnit target)
  {
    if ((UnityEngine.Object) target?.beObject == (UnityEngine.Object) null)
      return;
    HitFlyAdsorbedStrategy.ForceExitHitFlyAdsorbed(target.beObject.gameObject);
  }

  public bool IsGrounded(HitFlyAdsorbedContext context)
  {
    if (!this.CheckGroundedDirect(context.state.beAIObject))
      return false;
    context.isGrounded = true;
    return true;
  }

  private bool CheckGroundedDirect(BeAIObject enemyObject)
  {
    return (UnityEngine.Object) enemyObject == (UnityEngine.Object) null || (UnityEngine.Object) enemyObject.gameObject == (UnityEngine.Object) null || enemyObject.Grounded;
  }

  public override void Complete(AIMovementState state)
  {
    BeAIObject beAiObject = state.beAIObject;
    HitFlyAdsorbedUnitState adsorbedUnitState;
    if ((UnityEngine.Object) beAiObject?.gameObject != (UnityEngine.Object) null && HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(beAiObject.gameObject, out adsorbedUnitState))
    {
      adsorbedUnitState.Complete();
      HitFlyAdsorbedStrategy.EnqueueRemoval(beAiObject.gameObject);
    }
    this.PerformStandardExit(state);
  }

  public override void ForceComplete(AIMovementState state) => this.Complete(state);

  private void ResetFlyData(AIMovementState state)
  {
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

  public static bool ForceExitHitFlyAdsorbed(GameObject gameObject)
  {
    HitFlyAdsorbedUnitState adsorbedUnitState;
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null || !HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(gameObject, out adsorbedUnitState))
      return false;
    adsorbedUnitState.ForceExit();
    return true;
  }

  public static bool HasActiveState(GameObject gameObject)
  {
    return HitFlyAdsorbedStrategy._activeUnitStates.ContainsKey(gameObject);
  }

  public static HitFlyAdsorbedUnitState GetUnitState(GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return (HitFlyAdsorbedUnitState) null;
    HitFlyAdsorbedUnitState unitState;
    HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(gameObject, out unitState);
    return unitState;
  }

  public static void HandleGrounded(GameObject gameObject, bool isGrounded)
  {
    HitFlyAdsorbedUnitState adsorbedUnitState;
    if (!HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(gameObject, out adsorbedUnitState))
      return;
    adsorbedUnitState.HandleGrounded(isGrounded);
  }

  public static bool HasActiveContext(GameObject gameObject)
  {
    return HitFlyAdsorbedStrategy._activeUnitStates.ContainsKey(gameObject);
  }

  public static void ClearContext(GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    HitFlyAdsorbedUnitState adsorbedUnitState;
    if (HitFlyAdsorbedStrategy._activeUnitStates.TryGetValue(gameObject, out adsorbedUnitState))
    {
      Timing.KillCoroutines(adsorbedUnitState.collapseTimer);
      Timing.KillCoroutines(adsorbedUnitState.resetTimer);
      HitFlyAdsorbedStrategy._activeUnitStates.Remove(gameObject);
      if (adsorbedUnitState.targetUnit != null)
        HitFlyAdsorbedStrategy._activeUnitsList.Remove(adsorbedUnitState.targetUnit);
    }
    if (HitFlyAdsorbedStrategy._componentReferences.ContainsKey(gameObject))
      HitFlyAdsorbedStrategy._componentReferences.Remove(gameObject);
    if (!HitFlyAdsorbedStrategy._pendingRemovals.Contains(gameObject))
      return;
    HitFlyAdsorbedStrategy._pendingRemovals.Remove(gameObject);
  }

  private void PerformStandardExit(AIMovementState state)
  {
    Timing.KillCoroutines(state.timer);
    this.ResetFlyData(state);
    state.inMove = false;
    state.hadChange = false;
  }

  public void ProcessMovementFrame(AIMovementState state, MoveData request, Vector3 deltaPosition)
  {
    BeAIObject beAiObject = state.beAIObject;
    if ((UnityEngine.Object) beAiObject == (UnityEngine.Object) null || (UnityEngine.Object) beAiObject.gameObject == (UnityEngine.Object) null)
    {
      this.Complete(state);
    }
    else
    {
      RichAI ai = beAiObject.AI;
      if ((UnityEngine.Object) ai == (UnityEngine.Object) null)
      {
        this.Complete(state);
      }
      else
      {
        MovementConfig movementConfig = this.CreateMovementConfig(request);
        Vector3 position = beAiObject.transform.position;
        Vector3 nextPos = position + deltaPosition;
        Vector3 deltaPosPerFrame = deltaPosition;
        if (this._collisionResolver.ResolveStopCollision(this._collisionDetector.DetectStopCollision(beAiObject, deltaPosition, deltaPosition.magnitude, movementConfig.stopLayers), state, movementConfig, ref nextPos, ref deltaPosPerFrame))
          return;
        this._collisionResolver.ResolveStuckCollision(this._collisionDetector.DetectStuckCollision(beAiObject, deltaPosition, deltaPosition.magnitude, movementConfig.stuckLayers), state, movementConfig, ref nextPos, ref deltaPosPerFrame);
        CollisionResult result = this._collisionDetector.DetectCharacterCollision(beAiObject, deltaPosition, deltaPosition.magnitude);
        UltimateCharacterLocomotion characterLocomotion = Singleton<AIMovementManager>.GetInstance().TryGetCharacterLocomotion();
        this._collisionResolver.ResolveCharacterCollision(result, state, movementConfig, deltaPosition, characterLocomotion);
        if (movementConfig.stickOnGround)
          this.ProcessGroundSticking(state, ref deltaPosPerFrame, position);
        if ((double) deltaPosPerFrame.magnitude > 1.0 / 1000.0)
        {
          ai.Move(deltaPosPerFrame);
          ai.FinalizeMovement(ai.position, ((AIBase) ai).rotation);
        }
        if (!GlobalConfig.instance.drawEnemyMove)
          return;
        DrawInGame.DrawSphereAndHideDelayed(3f, beAiObject.transform.position + deltaPosPerFrame, Quaternion.identity, Vector3.one, 0.1f, DrawType.Outline, Color.cyan);
      }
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
}
