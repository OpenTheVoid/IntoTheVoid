// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Generic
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

[AllowDuplicateTypes]
[DefaultAbilityIndex(10000)]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Action")]
public class Generic : Ability
{
  [Tooltip("Specifies if the ability should stop when the OnAnimatorGenericAbilityComplete event is received or wait the specified amount of time before ending the ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_StopEvent = new AnimationEventTrigger(false, 0.5f);

  public AnimationEventTrigger StopEvent
  {
    get => this.m_StopEvent;
    set => this.m_StopEvent = value;
  }

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorGenericAbilityComplete", new Action(this.OnComplete));
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if (this.m_StopEvent.WaitForAnimationEvent)
      return;
    SchedulerBase.ScheduleFixed(this.m_StopEvent.Duration, new Action(this.OnComplete));
  }

  private void OnComplete() => this.StopAbility();

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorGenericAbilityComplete", new Action(this.OnComplete));
  }
}
