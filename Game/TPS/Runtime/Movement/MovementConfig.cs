// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.MovementConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Movement;

[Serializable]
public struct MovementConfig
{
  public LayerMask stopLayers;
  public LayerMask stuckLayers;
  public bool stickOnGround;
  public bool ignoreCharging;
  public float force;
  public QueryTriggerInteraction queryTriggerInteraction;
  public bool moveByCurve;
  public AnimationCurve animationCurve;
  public float initialForce;
  public float friction;
  public float bounciness;
  public float minVelocity;
  public bool enableBounce;
  public bool enableFriction;
  public LayerMask bounceableLayers;
}
