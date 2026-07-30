// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DamageVisualization
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
[DefaultAbilityIndex(10)]
public class DamageVisualization : Ability
{
  [Tooltip("The minimum amount of damage required for the ability to start.")]
  [SerializeField]
  protected float m_MinDamageAmount;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorDamageVisualizationComplete animation event or wait for the specified duration before interacting with the item.")]
  [SerializeField]
  protected AnimationEventTrigger m_DamageVisualizationCompleteEvent = new AnimationEventTrigger(false, 0.2f);
  private int m_TakeDamageIndex;
  private ScheduledEventBase m_CompleteEvent;

  private float MinDamageAmount
  {
    get => this.m_MinDamageAmount;
    set => this.m_MinDamageAmount = value;
  }

  private AnimationEventTrigger DamageVisualizationCompleteEvent
  {
    get => this.m_DamageVisualizationCompleteEvent;
    set => this.m_DamageVisualizationCompleteEvent = value;
  }

  public override int AbilityIntData => this.m_TakeDamageIndex;

  public override void Awake()
  {
    base.Awake();
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_GameObject, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorDamageVisualizationComplete", new Action(this.OnDamageVisualizationComplete));
  }

  private void OnDamage(
    float amount,
    Vector3 position,
    Vector3 force,
    GameObject attacker,
    Collider hitCollider)
  {
    if ((double) amount < (double) this.m_MinDamageAmount || (UnityEngine.Object) attacker == (UnityEngine.Object) null)
      return;
    this.m_TakeDamageIndex = this.GetDamageTypeIndex(amount, position, force, attacker);
    if (this.m_TakeDamageIndex == -1)
      return;
    this.StartAbility();
  }

  protected virtual int GetDamageTypeIndex(
    float amount,
    Vector3 position,
    Vector3 force,
    GameObject attacker)
  {
    Vector3 vector3 = this.m_Transform.InverseTransformPoint(position);
    if ((double) vector3.z > 0.0)
      return (double) vector3.x > 0.0 ? 1 : 0;
    if ((double) vector3.z >= 0.0)
      return -1;
    return (double) vector3.x > 0.0 ? 3 : 2;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if (this.m_DamageVisualizationCompleteEvent.WaitForAnimationEvent)
      return;
    this.m_CompleteEvent = SchedulerBase.Schedule(this.m_DamageVisualizationCompleteEvent.Duration, new Action(this.OnDamageVisualizationComplete));
  }

  private void OnDamageVisualizationComplete() => this.StopAbility();

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    SchedulerBase.Cancel(this.m_CompleteEvent);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_GameObject, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorDamageVisualizationComplete", new Action(this.OnDamageVisualizationComplete));
  }

  private enum TakeDamageIndex
  {
    FrontLeft,
    FrontRight,
    BackLeft,
    BackRight,
  }
}
