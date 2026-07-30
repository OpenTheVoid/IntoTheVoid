// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.GrenadeItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class GrenadeItem : ThrowableItem
{
  [Tooltip("Is the pin removal animated?")]
  [SerializeField]
  protected bool m_AnimatePinRemoval = true;
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemRemovePin animation event or wait for the specified duration before removing the pin from the object?")]
  [SerializeField]
  protected AnimationEventTrigger m_RemovePinEvent = new AnimationEventTrigger(true, 0.4f);
  private Grenade m_InstantiatedGrenade;

  public bool AnimatePinRemoval
  {
    get => this.m_AnimatePinRemoval;
    set => this.m_AnimatePinRemoval = value;
  }

  public AnimationEventTrigger RemovePinEvent
  {
    get => this.m_RemovePinEvent;
    set => this.m_RemovePinEvent = value;
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    if (!this.IsItemInUse())
      return;
    this.m_InstantiatedGrenade = this.m_InstantiatedTrajectoryObject as Grenade;
    this.m_InstantiatedGrenade.StartCooking(this.m_Character);
    if (!((UnityEngine.Object) this.m_InstantiatedGrenade.Pin != (UnityEngine.Object) null) || !this.m_AnimatePinRemoval || this.m_DisableVisibleObject)
      return;
    if (this.m_RemovePinEvent.WaitForAnimationEvent)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemRemovePin", new Action(this.RemovePin));
    else
      SchedulerBase.ScheduleFixed(this.m_RemovePinEvent.Duration, new Action(this.RemovePin));
  }

  private void RemovePin()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemRemovePin", new Action(this.RemovePin));
    this.m_InstantiatedGrenade.DetachAttachPin((this.m_ActivePerspectiveProperties as IGrenadeItemPerspectiveProperties).PinAttachmentLocation);
  }
}
