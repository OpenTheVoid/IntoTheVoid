// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.HitFlyAdsorbedUnitState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class HitFlyAdsorbedUnitState
{
  public Action<HitFlyAdsorbedUnitState> onPhaseChanged;
  public Action<HitFlyAdsorbedUnitState> onCompleted;
  public CoroutineHandle collapseTimer;
  public CoroutineHandle resetTimer;

  public BeAIUnit targetUnit { get; private set; }

  public RichAI AI { get; private set; }

  public AIMovementState movementState { get; private set; }

  public MoveData moveRequest { get; private set; }

  public HitFlyAdsorbedPhase currentPhase { get; private set; }

  public float phaseStartTime { get; private set; }

  public bool isActive { get; private set; }

  public float hitFlyDuration { get; private set; }

  public Vector3 hitFlyDirection { get; private set; }

  public Vector3 originalPosition { get; private set; }

  public GameObject adsorbTarget { get; private set; }

  public float totalAdsorptionDuration { get; private set; }

  public float adsorptionInterval { get; private set; }

  public float adsorptionMoveDuration { get; private set; }

  public bool useRealtimeTarget { get; private set; }

  public Vector3 targetPositionSnapshot { get; private set; }

  public bool isInAdsorption { get; private set; }

  public bool forceExitInAdsorption { get; private set; }

  public float lastAdsorptionStartTime { get; private set; }

  public float[] adsorptionFrameDistances { get; private set; }

  public int currentAdsorptionFrame { get; private set; }

  public Vector3 adsorptionDirection { get; private set; }

  public bool isGrounded { get; private set; }

  public HitFlyAdsorbedUnitState(BeAIUnit unit, AIMovementState state, MoveData request)
  {
    this.targetUnit = unit;
    this.AI = this.targetUnit.beObject.AI;
    this.movementState = state;
    this.moveRequest = request;
    this.Initialize();
  }

  private void Initialize()
  {
    this.currentPhase = HitFlyAdsorbedPhase.HitFly;
    this.phaseStartTime = Time.time;
    this.isActive = true;
    this.hitFlyDuration = this.moveRequest.hitFlyDuration / 1000f;
    this.hitFlyDirection = this.movementState.direction.normalized;
    this.originalPosition = this.targetUnit.beObject.transform.position;
    if (this.moveRequest.hasAdsorbTarget)
    {
      this.adsorbTarget = this.moveRequest.adsorbTarget;
      this.totalAdsorptionDuration = (float) this.moveRequest.lifeTime / 1000f;
      this.adsorptionInterval = this.moveRequest.interval / 1000f;
      this.adsorptionMoveDuration = this.moveRequest.adsorbMoveDuration / 1000f;
      this.useRealtimeTarget = this.moveRequest.useRealtimeTarget;
      if (!this.useRealtimeTarget)
        this.targetPositionSnapshot = this.adsorbTarget.transform.position;
    }
    this.lastAdsorptionStartTime = Time.time;
    this.isInAdsorption = false;
    this.forceExitInAdsorption = false;
    this.isGrounded = false;
    this.SetupUnitStates();
    this.SetupRichAI();
    this.StartHitFlyAnimation();
  }

  private void SetupUnitStates()
  {
    this.targetUnit.AddState(StateFlag.InterruptSkills);
    this.targetUnit.AddState(StateFlag.StopAITree);
    this.targetUnit.AddState(StateFlag.BlockSeek);
  }

  private void SetupRichAI()
  {
    if (!((UnityEngine.Object) this.AI != (UnityEngine.Object) null))
      return;
    this.AI.canMove = false;
    this.AI.forceMove = true;
    this.AI.ForceClearPath();
    this.AI.SetPath((Path) null, true);
  }

  private void StartHitFlyAnimation()
  {
    AnimatorMonitor animatorMonitor = this.movementState.beAIObject.AnimatorMonitor;
    if (!((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null))
      return;
    animatorMonitor.SetHitFall(false);
    animatorMonitor.SetHitFly(true);
  }

  public bool UpdateState()
  {
    if (!this.isActive || this.targetUnit == null || this.targetUnit.isDestroyed || this.targetUnit.HasState(StateFlag.Stun))
      return false;
    float phaseElapsed = Time.time - this.phaseStartTime;
    switch (this.currentPhase)
    {
      case HitFlyAdsorbedPhase.HitFly:
        return this.UpdateHitFlyPhase(phaseElapsed);
      case HitFlyAdsorbedPhase.Falling:
        return this.UpdateFallingPhase(phaseElapsed);
      case HitFlyAdsorbedPhase.GetUp:
        return this.UpdateGetUpPhase(phaseElapsed);
      default:
        return false;
    }
  }

  private bool UpdateHitFlyPhase(float phaseElapsed)
  {
    if ((UnityEngine.Object) this.adsorbTarget != (UnityEngine.Object) null && (double) this.totalAdsorptionDuration > 0.0)
      this.ProcessAdsorptionMovement();
    else
      this.ProcessHitFlyMovement(phaseElapsed);
    if ((double) phaseElapsed >= (double) this.hitFlyDuration)
      this.TransitionToFallingPhase();
    return true;
  }

  private bool UpdateFallingPhase(float phaseElapsed)
  {
    if ((double) this.totalAdsorptionDuration > 0.0 && (double) phaseElapsed < (double) this.totalAdsorptionDuration)
    {
      this.ProcessAdsorptionMovement();
      return true;
    }
    this.TransitionToGetUpPhase();
    return true;
  }

  private bool UpdateGetUpPhase(float phaseElapsed)
  {
    if ((double) phaseElapsed < 1.0)
      return true;
    this.Complete();
    return false;
  }

  private void ProcessHitFlyMovement(float phaseElapsed)
  {
    float hitFlyDistance = this.CalculateHitFlyDistance(phaseElapsed);
    if ((double) hitFlyDistance <= 0.0)
      return;
    this.ProcessMovement(this.hitFlyDirection * hitFlyDistance);
  }

  private void ProcessAdsorptionMovement()
  {
    float time = Time.time;
    this.isInAdsorption = (double) time - (double) this.lastAdsorptionStartTime < (double) this.adsorptionMoveDuration;
    if (this.forceExitInAdsorption)
      this.PerformNaturalFalling();
    else if (this.isInAdsorption)
      this.PerformAdsorption();
    else if ((double) time - (double) this.lastAdsorptionStartTime >= (double) this.adsorptionInterval)
    {
      this.StartNewAdsorption();
    }
    else
    {
      if (this.currentPhase != HitFlyAdsorbedPhase.Falling)
        return;
      this.PerformNaturalFalling();
    }
  }

  private void StartNewAdsorption()
  {
    if (!this.useRealtimeTarget && (UnityEngine.Object) this.adsorbTarget != (UnityEngine.Object) null)
      this.targetPositionSnapshot = this.adsorbTarget.transform.position;
    this.adsorptionFrameDistances = (float[]) null;
    this.currentAdsorptionFrame = 0;
    this.isInAdsorption = true;
    this.lastAdsorptionStartTime = Time.time;
    this.PerformAdsorption();
  }

  private void PerformAdsorption()
  {
    Vector3 position = this.targetUnit.beObject.transform.position;
    Vector3 vector3 = (this.useRealtimeTarget ? this.adsorbTarget.transform.position : this.targetPositionSnapshot) - position;
    float magnitude = vector3.magnitude;
    if ((double) magnitude <= 0.10000000149011612)
      return;
    if (this.adsorptionFrameDistances == null)
      this.InitializeAdsorptionFrames(magnitude, vector3.normalized);
    if (this.currentAdsorptionFrame >= this.adsorptionFrameDistances.Length)
      return;
    this.ProcessMovement(this.adsorptionDirection * this.adsorptionFrameDistances[this.currentAdsorptionFrame]);
    ++this.currentAdsorptionFrame;
  }

  private void InitializeAdsorptionFrames(float distanceToTarget, Vector3 direction)
  {
    int length = Mathf.CeilToInt(this.adsorptionMoveDuration / Time.deltaTime);
    this.adsorptionFrameDistances = new float[length];
    float num = distanceToTarget / (float) length;
    for (int index = 0; index < length; ++index)
      this.adsorptionFrameDistances[index] = num;
    this.currentAdsorptionFrame = 0;
    this.adsorptionDirection = direction;
  }

  private void PerformNaturalFalling()
  {
    if (!this.moveRequest.stickOnGround || this.isGrounded)
      return;
    this.ProcessMovement(Vector3.down * 9.8f * Time.deltaTime);
  }

  private void ProcessMovement(Vector3 deltaPosition)
  {
    Action<HitFlyAdsorbedUnitState, Vector3> movementProcessor = this.MovementProcessor;
    if (movementProcessor == null)
      return;
    movementProcessor(this, deltaPosition);
  }

  private float CalculateHitFlyDistance(float phaseElapsed)
  {
    float magnitude = this.hitFlyDirection.magnitude;
    if ((double) this.hitFlyDuration <= 0.0)
      return 0.0f;
    float num = Mathf.Clamp01(phaseElapsed / this.hitFlyDuration);
    return magnitude * (1f - num) * Time.deltaTime / this.hitFlyDuration;
  }

  private void TransitionToFallingPhase()
  {
    this.currentPhase = HitFlyAdsorbedPhase.Falling;
    this.phaseStartTime = Time.time;
    this.lastAdsorptionStartTime = Time.time;
    AnimatorMonitor animatorMonitor = this.movementState.beAIObject.AnimatorMonitor;
    if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
    {
      animatorMonitor.SetHitFly(false);
      animatorMonitor.SetHitFall(true);
    }
    Action<HitFlyAdsorbedUnitState> onPhaseChanged = this.onPhaseChanged;
    if (onPhaseChanged == null)
      return;
    onPhaseChanged(this);
  }

  private void TransitionToGetUpPhase()
  {
    this.currentPhase = HitFlyAdsorbedPhase.GetUp;
    this.phaseStartTime = Time.time;
    AnimatorMonitor animatorMonitor = this.movementState.beAIObject.AnimatorMonitor;
    if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
      animatorMonitor.SetHitFall(false);
    Action<HitFlyAdsorbedUnitState> onPhaseChanged = this.onPhaseChanged;
    if (onPhaseChanged == null)
      return;
    onPhaseChanged(this);
  }

  public void Complete()
  {
    this.isActive = false;
    this.CleanupUnitStates();
    this.CleanupRichAIStates();
    this.CleanupAnimations();
    Action<HitFlyAdsorbedUnitState> onCompleted = this.onCompleted;
    if (onCompleted == null)
      return;
    onCompleted(this);
  }

  public void ForceExit()
  {
    if (this.targetUnit == null || this.targetUnit.isDestroyed || !this.isActive)
    {
      this.Complete();
    }
    else
    {
      BeAIObject beObject = this.targetUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        this.Complete();
      else if (!this.CheckGroundedDirect(beObject))
      {
        this.currentPhase = HitFlyAdsorbedPhase.Falling;
        this.phaseStartTime = Time.time;
        this.forceExitInAdsorption = true;
        AnimatorMonitor animatorMonitor = this.movementState?.beAIObject?.AnimatorMonitor;
        if ((UnityEngine.Object) animatorMonitor != (UnityEngine.Object) null)
        {
          animatorMonitor.SetHitFly(false);
          animatorMonitor.SetHitFall(true);
        }
        this.targetUnit.ResetGravity();
        if ((UnityEngine.Object) this.AI != (UnityEngine.Object) null)
        {
          this.AI.canMove = true;
          this.AI.forceMove = false;
          this.AI.ForceClearPath();
          this.AI.SetPath((Path) null, true);
        }
        Action<HitFlyAdsorbedUnitState> onPhaseChanged = this.onPhaseChanged;
        if (onPhaseChanged == null)
          return;
        onPhaseChanged(this);
      }
      else
        this.StartCollapseToResetSequence();
    }
  }

  private bool CheckGroundedDirect(BeAIObject enemyObject)
  {
    return (UnityEngine.Object) enemyObject == (UnityEngine.Object) null || (UnityEngine.Object) enemyObject.gameObject == (UnityEngine.Object) null || enemyObject.Grounded;
  }

  private void CleanupRichAIStates()
  {
    this.targetUnit.ResetGravity();
    if (!((UnityEngine.Object) this.AI != (UnityEngine.Object) null))
      return;
    this.AI.canMove = true;
    this.AI.forceMove = false;
    this.AI.ForceClearPath();
    this.AI.SetPath((Path) null, true);
  }

  private void CleanupUnitStates()
  {
    if (this.targetUnit == null || this.targetUnit.isDestroyed)
      return;
    this.targetUnit.RemoveState(StateFlag.InterruptSkills);
    this.targetUnit.RemoveState(StateFlag.StopAITree);
    this.targetUnit.RemoveState(StateFlag.BlockSeek);
  }

  private void CleanupAnimations()
  {
    if (!((UnityEngine.Object) this.movementState?.beAIObject?.AnimatorMonitor != (UnityEngine.Object) null))
      return;
    AnimatorMonitor animatorMonitor = this.movementState.beAIObject.AnimatorMonitor;
    animatorMonitor.SetHitFly(false);
    animatorMonitor.SetHitFall(false);
  }

  public void HandleGrounded(bool isGrounded)
  {
    if (this.collapseTimer.IsValid || this.resetTimer.IsValid || this.currentPhase == HitFlyAdsorbedPhase.GetUp)
      return;
    this.isGrounded = isGrounded;
    if (!isGrounded || this.currentPhase != HitFlyAdsorbedPhase.Falling)
      return;
    int num = (UnityEngine.Object) this.targetUnit.beObject != (UnityEngine.Object) null ? 1 : 0;
    this.StartCollapseToResetSequence();
  }

  private void StartCollapseToResetSequence()
  {
    BeAIObject enemyObject = this.targetUnit.beObject;
    AnimatorMonitor animator = enemyObject.AnimatorMonitor;
    if (this.collapseTimer.IsValid || this.resetTimer.IsValid)
      return;
    Timing.KillCoroutines(this.collapseTimer);
    Timing.KillCoroutines(this.resetTimer);
    if ((UnityEngine.Object) animator != (UnityEngine.Object) null)
    {
      animator.SetHitFall(false);
      animator.SetHitCollapse(true);
    }
    this.collapseTimer = Timing.CallDelayed(HitFlyAdsorbedUnitState.GetCollapseTime(this.targetUnit), (Action) (() =>
    {
      if (this.targetUnit == null || this.targetUnit.isDestroyed || this.targetUnit.IsDead)
        this.Complete();
      else if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
      {
        this.Complete();
      }
      else
      {
        animator.SetHitReset(true);
        this.resetTimer = Timing.CallDelayed(HitFlyAdsorbedUnitState.GetRestTime(this.targetUnit), (Action) (() =>
        {
          if (this.targetUnit == null || this.targetUnit.isDestroyed)
            this.Complete();
          else if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
          {
            this.Complete();
          }
          else
          {
            animator.SetHitReset(false, AnimatorMonitor.HitStateEnum.None);
            this.CleanupUnitStates();
            if ((UnityEngine.Object) enemyObject?.AI != (UnityEngine.Object) null)
              enemyObject.AI.forceMove = false;
            this.Complete();
          }
        }));
      }
    }));
  }

  public Action<HitFlyAdsorbedUnitState, Vector3> MovementProcessor { get; set; }

  private static float GetCollapseTime(BeAIUnit beAIUnit)
  {
    float collapseTime = 1f;
    switch (beAIUnit)
    {
      case EnemyUnit enemyUnit:
        EnemyAsset objectAsset1 = (EnemyAsset) enemyUnit.beObject.objectAsset;
        if ((UnityEngine.Object) objectAsset1 != (UnityEngine.Object) null)
        {
          collapseTime = objectAsset1.CollapseTime;
          break;
        }
        break;
      case InteractiveUnit interactiveUnit:
        InteractionAsset objectAsset2 = (InteractionAsset) interactiveUnit.beObject.objectAsset;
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
        EnemyAsset objectAsset1 = (EnemyAsset) enemyUnit.beObject.objectAsset;
        if ((UnityEngine.Object) objectAsset1 != (UnityEngine.Object) null)
        {
          restTime = objectAsset1.Reset;
          break;
        }
        break;
      case InteractiveUnit interactiveUnit:
        InteractionAsset objectAsset2 = (InteractionAsset) interactiveUnit.beObject.objectAsset;
        if ((UnityEngine.Object) objectAsset2 != (UnityEngine.Object) null)
        {
          restTime = objectAsset2.Reset;
          break;
        }
        break;
    }
    return restTime;
  }
}
