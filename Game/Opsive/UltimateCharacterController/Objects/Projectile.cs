// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.Projectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.SurfaceSystem;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class Projectile : Destructible
{
  [Tooltip("The length of time the projectile should exist before it deactivates if no collision occurs.")]
  [SerializeField]
  protected float m_Lifespan = 10f;
  private ScheduledEventBase m_ScheduledDeactivation;

  public override void Initialize(
    Vector3 velocity,
    Vector3 torque,
    float damageAmount,
    float impactForce,
    int impactForceFrames,
    LayerMask impactLayers,
    string impactStateName,
    float impactStateDisableTimer,
    SurfaceImpact surfaceImpact,
    GameObject originator,
    bool originatorCollisionCheck = true)
  {
    this.m_ScheduledDeactivation = SchedulerBase.Schedule(this.m_Lifespan, new Action(this.Deactivate));
    base.Initialize(velocity, torque, damageAmount, impactForce, impactForceFrames, impactLayers, impactStateName, impactStateDisableTimer, surfaceImpact, originator, originatorCollisionCheck);
  }

  private void Deactivate() => this.OnCollision(new RaycastHit?());

  protected override void OnCollision(RaycastHit? hit)
  {
    if (this.m_ScheduledDeactivation != null)
    {
      SchedulerBase.Cancel(this.m_ScheduledDeactivation);
      this.m_ScheduledDeactivation = (ScheduledEventBase) null;
    }
    base.OnCollision(hit);
  }

  public override void OnDisable()
  {
    base.OnDisable();
    if (this.m_ScheduledDeactivation == null)
      return;
    SchedulerBase.Cancel(this.m_ScheduledDeactivation);
    this.m_ScheduledDeactivation = (ScheduledEventBase) null;
  }
}
