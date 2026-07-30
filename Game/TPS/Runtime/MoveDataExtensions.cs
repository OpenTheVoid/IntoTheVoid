// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MoveDataExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Movement;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class MoveDataExtensions
{
  public static MoveData CreateMoveRequest(
    Vector3 direction,
    int duration,
    LayerMask stop,
    LayerMask stuck,
    bool stickOnGround = false,
    bool ignoreCharging = false,
    float force = 0.0f,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal,
    bool moveByCurve = false,
    AnimationCurve animationCurve = null,
    float endReachedDistance = 0.1f,
    bool fromFalter = false,
    int priority = 0,
    MoveType moveType = MoveType.BeatBack)
  {
    return new MoveData()
    {
      MoveType = moveType,
      direction = direction,
      lifeTime = duration,
      Priority = priority > 0 ? priority : MovementPriorityManager.GetDefaultPriority(moveType),
      stop = stop,
      stuck = stuck,
      stickOnGround = stickOnGround,
      ignoreCharging = ignoreCharging,
      force = force,
      queryTriggerInteraction = queryTriggerInteraction,
      MoveByCurve = moveByCurve,
      animationCurve = animationCurve,
      endReachedDistance = endReachedDistance,
      FromFalter = fromFalter
    };
  }

  public static MoveData CreateTeleportRequest(
    Vector3 direction,
    LayerMask stop,
    LayerMask stuck,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal,
    int priority = 0,
    bool fromFalter = false,
    float endReachedDistance = 0.1f)
  {
    return new MoveData()
    {
      MoveType = MoveType.Teleport,
      direction = direction,
      lifeTime = 0,
      Priority = priority > 0 ? priority : MovementPriorityManager.GetDefaultPriority(MoveType.Teleport),
      stop = stop,
      stuck = stuck,
      queryTriggerInteraction = queryTriggerInteraction,
      FromFalter = fromFalter,
      endReachedDistance = endReachedDistance
    };
  }

  public static MoveData CreatePhysicsKnockbackRequest(
    this MoveData moveData,
    Vector3 direction,
    float initialForce,
    float friction = 0.5f,
    float bounciness = 0.3f,
    float minVelocity = 0.1f,
    bool enableBounce = true,
    bool enableFriction = true)
  {
    return new MoveData()
    {
      MoveType = MoveType.PhysicsKnockback,
      direction = direction,
      lifeTime = 5000,
      Priority = moveData.Priority,
      stop = moveData.stop,
      stuck = moveData.stuck,
      stickOnGround = moveData.stickOnGround,
      ignoreCharging = moveData.ignoreCharging,
      queryTriggerInteraction = moveData.queryTriggerInteraction,
      force = initialForce,
      FromFalter = moveData.FromFalter,
      endReachedDistance = moveData.endReachedDistance
    };
  }

  public static MoveData CreateHitFlyRequest(
    Vector3 velocity,
    int duration,
    LayerMask stopLayer,
    LayerMask stuckLayer,
    float gravity = -9.8f,
    float damageValue = 0.0f,
    int priority = 0)
  {
    if (duration <= 0)
      duration = 1000;
    double magnitude = (double) velocity.magnitude;
    return new MoveData()
    {
      MoveType = MoveType.HitFly,
      direction = velocity.normalized,
      lifeTime = duration,
      Priority = priority > 0 ? priority : MovementPriorityManager.GetDefaultPriority(MoveType.HitFly),
      velocity = velocity,
      gravity = gravity,
      damageValue = damageValue,
      stop = stopLayer,
      stuck = stuckLayer,
      stickOnGround = true,
      queryTriggerInteraction = QueryTriggerInteraction.Ignore
    };
  }

  public static MoveData CreateHitFlyAdsorbedData(
    Vector3 direction,
    LayerMask stopLayers,
    LayerMask stuckLayers,
    float force = 0.0f,
    int lifeTime = 60,
    GameObject adsorbTarget = null,
    bool stickOnGround = true,
    int hitFlyDuration = 1000,
    int adsorptionInterval = 500,
    float adsorbMoveDuration = 1f,
    bool useRealtimeTarget = true)
  {
    return new MoveData()
    {
      MoveType = MoveType.HitFlyAdsorbed,
      direction = direction,
      stop = stopLayers,
      stuck = stuckLayers,
      force = force,
      lifeTime = lifeTime,
      adsorbTarget = adsorbTarget ?? (GameObject) null,
      hitFlyDuration = (float) hitFlyDuration,
      interval = (float) adsorptionInterval,
      adsorbMoveDuration = adsorbMoveDuration,
      useRealtimeTarget = useRealtimeTarget,
      Priority = MovementPriorityManager.GetDefaultPriority(MoveType.HitFlyAdsorbed),
      stickOnGround = stickOnGround,
      ignoreCharging = true,
      queryTriggerInteraction = QueryTriggerInteraction.Ignore
    };
  }
}
