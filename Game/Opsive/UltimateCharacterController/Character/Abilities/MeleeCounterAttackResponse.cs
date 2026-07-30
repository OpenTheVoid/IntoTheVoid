// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.MeleeCounterAttackResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultAbilityIndex(13)]
public class MeleeCounterAttackResponse : Ability
{
  [Tooltip("Specifies if the ability should stop when the OnAnimatorMeleeCounterAttackResponseComplete event is received or wait the specified amount of time before ending the ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_StopEvent = new AnimationEventTrigger(true, 0.2f);
  private int m_ResponseID;

  public AnimationEventTrigger StopEvent
  {
    get => this.m_StopEvent;
    set => this.m_StopEvent = value;
  }

  public override int AbilityIntData => this.m_ResponseID;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorMeleeCounterAttackResponseComplete", new Action(this.OnComplete));
  }

  public void StartResponse(int id)
  {
    this.m_ResponseID = id;
    this.StartAbility();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if (this.m_StopEvent.WaitForAnimationEvent)
      return;
    SchedulerBase.ScheduleFixed(this.m_StopEvent.Duration, new Action(this.OnComplete));
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility) => true;

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is Use || base.ShouldStopActiveAbility(activeAbility);
  }

  private void OnComplete() => this.StopAbility();

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorMeleeCounterAttackResponseComplete", new Action(this.OnComplete));
  }
}
