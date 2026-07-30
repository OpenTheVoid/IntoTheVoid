// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Idle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
public class Idle : Ability
{
  [Tooltip("Specifies how long the ability should wait until it is started.")]
  [SerializeField]
  protected float m_StartDelay = 15f;
  [Tooltip("The maximum AbilityFloatData animator parameter.")]
  [SerializeField]
  protected float m_MaxAbilityFloatDataValue;
  [Tooltip("Should a random int between 0 and MaxAbilityFloatDataValue be used? If false AbilityFloatData will be increased sequentially.")]
  [SerializeField]
  protected bool m_RandomValue = true;
  [Tooltip("The minimum amount of time that the current AbilityFloatData value should be set.")]
  [SerializeField]
  protected float m_MinDuration = 5f;
  [Tooltip("The maximum amount of time that the current AbilityFloatData value should be set.")]
  [SerializeField]
  protected float m_MaxDuration = 10f;
  private float m_CanStartTime = -1f;
  private float m_AbilityFloatDataValue;
  private ScheduledEventBase m_FloatChangeEvent;

  public float MaxAbilityFloatDataValue
  {
    get => this.m_MaxAbilityFloatDataValue;
    set => this.m_MaxAbilityFloatDataValue = value;
  }

  public bool RandomValue
  {
    get => this.m_RandomValue;
    set => this.m_RandomValue = value;
  }

  public float MinDuration
  {
    get => this.m_MinDuration;
    set => this.m_MinDuration = value;
  }

  public float MaxDuration
  {
    get => this.m_MaxDuration;
    set => this.m_MaxDuration = value;
  }

  public override float AbilityFloatData => this.m_AbilityFloatDataValue;

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    if (!this.m_CharacterLocomotion.Moving && this.m_CharacterLocomotion.Grounded)
    {
      if ((double) this.m_CanStartTime != -1.0)
        return (double) this.m_CanStartTime + (double) this.m_StartDelay < (double) Time.time;
      this.m_CanStartTime = Time.time;
      return false;
    }
    if ((double) this.m_CanStartTime != -1.0)
      this.m_CanStartTime = -1f;
    return false;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.DetermineAbilityFloatDataValue();
  }

  private void DetermineAbilityFloatDataValue()
  {
    this.m_AbilityFloatDataValue = !this.m_RandomValue ? (float) ((int) ((double) this.m_AbilityFloatDataValue + 1.0) % (int) ((double) this.m_MaxAbilityFloatDataValue + 1.0)) : (float) UnityEngine.Random.Range(0, (int) ((double) this.m_MaxAbilityFloatDataValue + 1.0));
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_FloatChangeEvent = SchedulerBase.ScheduleFixed(UnityEngine.Random.Range(this.m_MinDuration, this.m_MaxDuration), new Action(this.DetermineAbilityFloatDataValue));
  }

  public override bool CanStopAbility()
  {
    return this.m_CharacterLocomotion.Moving || !this.m_CharacterLocomotion.Grounded;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_CanStartTime = -1f;
    SchedulerBase.Cancel(this.m_FloatChangeEvent);
    this.m_FloatChangeEvent = (ScheduledEventBase) null;
  }
}
