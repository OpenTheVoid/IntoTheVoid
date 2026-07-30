// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.HitFlyAdsorbedContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

public class HitFlyAdsorbedContext
{
  public CommonHitFlyAdsorbedEnemy sourceComponent;
  public HashSet<BeAIUnit> currentTargets;
  public float lastTargetUpdateTime;
  public float targetUpdateInterval;
  public bool inAir;
  public float maxHeight;
  public AIMovementState state;
  public float collapseTime;
  public float resetTime;
  public CoroutineHandle collapseTimer;
  public CoroutineHandle resetTimer;
  public HitFlyAdsorbedPhase currentPhase;
  public float phaseStartTime;
  public float hitFlyDuration;
  public float totalAdsorptionDuration;
  public float adsorptionInterval;
  public float adsorptionMoveDuration;
  public float lastAdsorptionStartTime;
  public bool isInAdsorption;
  public float[] adsorptionFrameDistances;
  public int currentAdsorptionFrame;
  public Vector3 adsorptionDirection;
  public bool isGrounded;
  public Vector3 originalPosition;
  public GameObject adsorbTarget;
  public float adsorbMoveDuration;
  public bool useRealtimeTarget;
  public Vector3 targetPositionSnapshot;
}
