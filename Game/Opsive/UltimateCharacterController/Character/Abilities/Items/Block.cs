// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.Block
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
public class Block : ItemAbility
{
  [Tooltip("The slot that should be used. -1 will block all of the slots.")]
  [SerializeField]
  protected int m_SlotID = -1;
  [Tooltip("The Animator's Item State Index when the character blocks.")]
  [SerializeField]
  protected int m_BlockItemStateIndex = 7;
  [Tooltip("The Animator's Item State Index when the character parries.")]
  [SerializeField]
  protected int m_ParryItemStateIndex = 8;
  private Shield[] m_Shields;
  private object[] m_ImpactSources;
  private ScheduledEventBase[] m_BlockEvents;
  private bool m_Parry;

  public int SlotID
  {
    get => this.m_SlotID;
    set
    {
      if (this.m_SlotID == value)
        return;
      this.UnregisterSlotEvents(this.m_SlotID);
      this.m_SlotID = value;
      this.RegisterSlotEvents(this.m_SlotID);
    }
  }

  public int BlockItemStateIndex
  {
    get => this.m_BlockItemStateIndex;
    set => this.m_BlockItemStateIndex = value;
  }

  public int ParryItemStateIndex
  {
    get => this.m_ParryItemStateIndex;
    set => this.m_ParryItemStateIndex = value;
  }

  public object[] ImpactSources => this.m_ImpactSources;

  public override void Awake()
  {
    base.Awake();
    int length = this.m_SlotID == -1 ? this.m_Inventory.SlotCount : 1;
    this.m_Shields = new Shield[length];
    this.m_ImpactSources = new object[length];
    this.m_BlockEvents = new ScheduledEventBase[length];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactComplete", new Action(this.OnItemImpactComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Shield, object>((object) this.m_GameObject, "OnShieldImpact", new Action<Shield, object>(this.StartBlock));
    this.RegisterSlotEvents(this.m_SlotID);
  }

  private void RegisterSlotEvents(int slotID)
  {
    if (!Application.isPlaying)
      return;
    switch (slotID)
    {
      case -1:
        break;
      case 0:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteFirstSlot", new Action(this.OnItemImpactCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteSecondSlot", new Action(this.OnItemImpactCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteThirdSlot", new Action(this.OnItemImpactCompleteThirdSlot));
        break;
      default:
        Debug.LogError((object) ("Error: The Block ability does not listen to slot " + this.m_SlotID.ToString()));
        break;
    }
  }

  private void UnregisterSlotEvents(int slotID)
  {
    if (!Application.isPlaying)
      return;
    switch (slotID)
    {
      case 0:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteFirstSlot", new Action(this.OnItemImpactCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteSecondSlot", new Action(this.OnItemImpactCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactCompleteThirdSlot", new Action(this.OnItemImpactCompleteThirdSlot));
        break;
    }
  }

  public override int GetItemStateIndex(int slotID)
  {
    if (this.m_SlotID == -1)
    {
      if ((UnityEngine.Object) this.m_Shields[slotID] != (UnityEngine.Object) null)
        return !this.m_Parry ? this.m_BlockItemStateIndex : this.m_ParryItemStateIndex;
    }
    else if (this.m_SlotID == slotID && (UnityEngine.Object) this.m_Shields[0] != (UnityEngine.Object) null)
      return !this.m_Parry ? this.m_BlockItemStateIndex : this.m_ParryItemStateIndex;
    return -1;
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    int c = -1;
    object obj = (object) null;
    if (this.m_SlotID == -1)
    {
      if ((UnityEngine.Object) this.m_Shields[slotID] != (UnityEngine.Object) null)
      {
        c = this.m_Shields[slotID].GetItemSubstateIndex();
        obj = this.m_ImpactSources[slotID];
      }
    }
    else if (this.m_SlotID == slotID && (UnityEngine.Object) this.m_Shields[0] != (UnityEngine.Object) null)
    {
      c = this.m_Shields[0].GetItemSubstateIndex();
      obj = this.m_ImpactSources[0];
    }
    if (c == -1)
      return -1;
    if (obj != null && obj is MeleeWeapon)
    {
      MeleeWeapon meleeWeapon = obj as MeleeWeapon;
      int usedSubstateIndex = meleeWeapon.UsedSubstateIndex;
      if (usedSubstateIndex != -1)
        return MathUtility.Concatenate(meleeWeapon.Item.AnimatorItemID, usedSubstateIndex, c);
    }
    return c;
  }

  public void StartBlock(Shield shield, object source)
  {
    int index = shield.Item.SlotID;
    if (this.m_SlotID != -1 && index != this.m_SlotID)
      return;
    if (index == this.m_SlotID)
      index = 0;
    if ((UnityEngine.Object) this.m_Shields[index] != (UnityEngine.Object) null || this.m_CharacterLocomotion.IsAbilityTypeActive<Use>())
      return;
    this.m_Shields[index] = shield;
    this.m_ImpactSources[index] = source;
    this.m_Parry = (UnityEngine.Object) GameObjectExtensions.GetCachedComponent<MeleeWeapon>(shield.gameObject) != (UnityEngine.Object) null;
    this.StartAbility();
    if (!shield.ImpactCompleteEvent.WaitForAnimationEvent)
      this.m_BlockEvents[index] = SchedulerBase.ScheduleFixed<int>(shield.ImpactCompleteEvent.Duration, new Action<int>(this.ImpactComplete), index);
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
  }

  private void OnItemImpactComplete()
  {
    for (int slotID = 0; slotID < this.m_Shields.Length; ++slotID)
    {
      if ((UnityEngine.Object) this.m_Shields[slotID] != (UnityEngine.Object) null)
        this.ImpactComplete(slotID);
    }
  }

  private void OnItemImpactCompleteFirstSlot() => this.ImpactComplete(0);

  private void OnItemImpactCompleteSecondSlot() => this.ImpactComplete(1);

  private void OnItemImpactCompleteThirdSlot() => this.ImpactComplete(2);

  private void ImpactComplete(int slotID)
  {
    if ((UnityEngine.Object) this.m_Shields[slotID] == (UnityEngine.Object) null)
      return;
    this.m_Shields[slotID].StopBlockImpact();
    this.m_Shields[slotID] = (Shield) null;
    this.m_BlockEvents[slotID] = (ScheduledEventBase) null;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    bool flag = true;
    for (int index = 0; index < this.m_Shields.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_Shields[index] != (UnityEngine.Object) null)
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    for (int index = 0; index < this.m_Shields.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_Shields[index] != (UnityEngine.Object) null)
      {
        this.m_Shields[index].StopBlockImpact();
        this.m_Shields[index] = (Shield) null;
        if (this.m_BlockEvents[index] != null)
        {
          SchedulerBase.Cancel(this.m_BlockEvents[index]);
          this.m_BlockEvents[index] = (ScheduledEventBase) null;
        }
      }
    }
  }

  public override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemImpactComplete", new Action(this.OnItemImpactComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Shield, object>((object) this.m_GameObject, "OnShieldImpact", new Action<Shield, object>(this.StartBlock));
    this.UnregisterSlotEvents(this.m_SlotID);
  }
}
