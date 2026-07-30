// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.Reload
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Reload")]
[DefaultItemStateIndex(3)]
[AllowDuplicateTypes]
public class Reload : ItemAbility
{
  [Tooltip("The slot that should be reloaded. -1 will use all of the slots.")]
  [SerializeField]
  protected int m_SlotID = -1;
  [Tooltip("The ID of the ItemAction component that can be reloaded.")]
  [SerializeField]
  protected int m_ActionID;
  private IReloadableItem[] m_ReloadableItems;
  private ScheduledEventBase[] m_ReloadEvents;
  private HashSet<Item> m_InventoryItems = new HashSet<Item>();
  private HashSet<Item> m_EquippedItems = new HashSet<Item>();
  private IReloadableItem[] m_CanReloadItems;
  private bool[] m_Reloaded;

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

  public int ActionID
  {
    get => this.m_ActionID;
    set => this.m_ActionID = value;
  }

  public IReloadableItem[] ReloadableItems => this.m_ReloadableItems;

  public override void Awake()
  {
    base.Awake();
    this.m_ReloadableItems = new IReloadableItem[this.m_SlotID == -1 ? this.m_Inventory.SlotCount : 1];
    this.m_ReloadEvents = new ScheduledEventBase[this.m_ReloadableItems.Length];
    this.m_Reloaded = new bool[this.m_ReloadableItems.Length];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnItemPickupStartPickup", new Action(this.OnStartPickup));
    Opsive.Shared.Events.EventHandler.RegisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, IItemIdentifier, bool, bool>((object) this.m_GameObject, "OnItemTryReload", new Action<int, IItemIdentifier, bool, bool>(this.OnTryReload));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReload", new Action(this.OnItemReload));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadComplete", new Action(this.OnItemReloadComplete));
    this.RegisterSlotEvents(this.m_SlotID);
  }

  private void RegisterSlotEvents(int slotID)
  {
    switch (slotID)
    {
      case -1:
        break;
      case 0:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadFirstSlot", new Action(this.OnItemReloadFirstSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteFirstSlot", new Action(this.OnItemReloadCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadSecondSlot", new Action(this.OnItemReloadSecondSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteSecondSlot", new Action(this.OnItemReloadCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadThirdSlot", new Action(this.OnItemReloadThirdSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteThirdSlot", new Action(this.OnItemReloadCompleteThirdSlot));
        break;
      default:
        Debug.LogError((object) ("Error: The Reload ability does not listen to slot " + this.m_SlotID.ToString()));
        break;
    }
  }

  private void UnregisterSlotEvents(int slotID)
  {
    switch (slotID)
    {
      case 0:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadFirstSlot", new Action(this.OnItemReloadFirstSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteFirstSlot", new Action(this.OnItemReloadCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadSecondSlot", new Action(this.OnItemReloadSecondSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteSecondSlot", new Action(this.OnItemReloadCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadThirdSlot", new Action(this.OnItemReloadThirdSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadCompleteThirdSlot", new Action(this.OnItemReloadCompleteThirdSlot));
        break;
    }
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    bool flag = false;
    if (this.m_SlotID == -1)
    {
      for (int slotID = 0; slotID < this.m_ReloadableItems.Length; ++slotID)
      {
        Item activeItem = this.m_Inventory.GetActiveItem(slotID);
        if (!((UnityEngine.Object) activeItem == (UnityEngine.Object) null))
        {
          ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
          if ((UnityEngine.Object) itemAction == (UnityEngine.Object) null)
          {
            Debug.LogWarning((object) $"Warning: The item {activeItem.name} must have an ItemAction component attached to it in order to be reloaded.");
          }
          else
          {
            this.m_ReloadableItems[slotID] = itemAction as IReloadableItem;
            if (this.m_ReloadableItems[slotID] != null && this.m_ReloadableItems[slotID].CanReloadItem(true))
              flag = true;
            else
              this.m_ReloadableItems[slotID] = (IReloadableItem) null;
          }
        }
      }
    }
    else
    {
      Item activeItem = this.m_Inventory.GetActiveItem(this.m_SlotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
      {
        ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
        if ((UnityEngine.Object) itemAction == (UnityEngine.Object) null)
        {
          Debug.LogWarning((object) $"Warning: The item {activeItem.name} must have an ItemAction component attached to it in order to be used.");
        }
        else
        {
          this.m_ReloadableItems[0] = itemAction as IReloadableItem;
          flag = this.m_ReloadableItems[0] != null && this.m_ReloadableItems[0].CanReloadItem(true);
        }
      }
    }
    return flag;
  }

  protected override void AbilityStarted()
  {
    this.AbilityStarted(false);
    for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
    {
      if (this.m_ReloadableItems[index] != null)
      {
        this.m_Reloaded[index] = false;
        this.m_ReloadableItems[index].StartItemReload();
        if (!this.m_ReloadableItems[index].ReloadEvent.WaitForAnimationEvent)
          this.m_ReloadEvents[index] = SchedulerBase.ScheduleFixed<int>(this.m_ReloadableItems[index].ReloadEvent.Duration, new Action<int>(this.ReloadItem), index);
      }
    }
  }

  public void StopItemReload(int slotID)
  {
    if (this.m_ReloadableItems[slotID] == null)
      return;
    this.m_ReloadableItems[slotID].ItemReloadComplete(false, false);
    this.m_ReloadableItems[slotID] = (IReloadableItem) null;
    this.m_Reloaded[slotID] = false;
    SchedulerBase.Cancel(this.m_ReloadEvents[slotID]);
    this.m_ReloadEvents[slotID] = (ScheduledEventBase) null;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    if (!this.IsActive)
      return;
    bool flag = true;
    for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
    {
      if (this.m_ReloadableItems[index] != null)
        flag = false;
    }
    if (!flag)
      return;
    this.StopAbility(true);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (base.ShouldBlockAbilityStart(startingAbility))
      return true;
    if (startingAbility is Use)
    {
      bool flag = true;
      for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
      {
        if (this.m_ReloadableItems[index] != null && !this.m_ReloadableItems[index].Item.DominantItem)
        {
          flag = false;
          break;
        }
      }
      Use use = startingAbility as Use;
      for (int index = 0; index < use.UsableItems.Length; ++index)
      {
        if (use.UsableItems[index] != null && flag != use.UsableItems[index].Item.DominantItem)
          return true;
      }
    }
    return startingAbility is EquipUnequip;
  }

  public override int GetItemStateIndex(int slotID)
  {
    if (this.m_SlotID == -1)
    {
      if (this.m_ReloadableItems[slotID] != null)
        return this.m_ItemStateIndex;
    }
    else if (this.m_SlotID == slotID && this.m_ReloadableItems[0] != null)
      return this.m_ItemStateIndex;
    return -1;
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    if (this.m_SlotID == -1)
    {
      if (this.m_ReloadableItems[slotID] != null)
        return this.m_Reloaded[slotID] ? 0 : this.m_ReloadableItems[slotID].ReloadAnimatorAudioStateSet.GetItemSubstateIndex();
    }
    else if (this.m_SlotID == slotID && this.m_ReloadableItems[0] != null)
      return this.m_Reloaded[0] ? 0 : this.m_ReloadableItems[0].ReloadAnimatorAudioStateSet.GetItemSubstateIndex();
    return -1;
  }

  private void OnItemReload()
  {
    for (int slotID = 0; slotID < this.m_ReloadableItems.Length; ++slotID)
    {
      if (this.m_ReloadableItems[slotID] != null && !this.m_Reloaded[slotID])
        this.ReloadItem(slotID);
    }
  }

  private void OnItemReloadFirstSlot() => this.ReloadItem(0);

  private void OnItemReloadSecondSlot() => this.ReloadItem(1);

  private void OnItemReloadThirdSlot() => this.ReloadItem(2);

  private void ReloadItem(int slotID)
  {
    IReloadableItem reloadableItem = this.m_ReloadableItems[slotID];
    if (reloadableItem == null)
      return;
    reloadableItem.ReloadItem(false);
    if (this.m_AttributeModifier != null)
      this.m_AttributeModifier.EnableModifier(true);
    bool flag = true;
    if (this.m_AttributeModifier != null && !this.m_AttributeModifier.IsValid())
      flag = false;
    if (flag && reloadableItem.CanReloadItem(true))
    {
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      if (reloadableItem.ReloadEvent.WaitForAnimationEvent)
        return;
      this.m_ReloadEvents[slotID] = SchedulerBase.ScheduleFixed<int>(reloadableItem.ReloadEvent.Duration, new Action<int>(this.ReloadItem), slotID);
    }
    else
    {
      this.m_Reloaded[slotID] = true;
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      if (reloadableItem.ReloadCompleteEvent.WaitForAnimationEvent)
        return;
      this.m_ReloadEvents[slotID] = SchedulerBase.ScheduleFixed<int>(reloadableItem.ReloadCompleteEvent.Duration, new Action<int>(this.ReloadItemComplete), slotID);
    }
  }

  private void OnItemReloadComplete()
  {
    for (int slotID = 0; slotID < this.m_ReloadableItems.Length; ++slotID)
    {
      if (this.m_ReloadableItems[slotID] != null)
        this.ReloadItemComplete(slotID);
    }
  }

  private void OnItemReloadCompleteFirstSlot() => this.ReloadItemComplete(0);

  private void OnItemReloadCompleteSecondSlot() => this.ReloadItemComplete(1);

  private void OnItemReloadCompleteThirdSlot() => this.ReloadItemComplete(2);

  private void ReloadItemComplete(int slotID)
  {
    if (this.m_ReloadableItems[slotID] == null)
      return;
    this.m_ReloadableItems[slotID].ItemReloadComplete(true, false);
    this.m_ReloadableItems[slotID] = (IReloadableItem) null;
    if (this.m_ReloadEvents[slotID] != null)
    {
      SchedulerBase.Cancel(this.m_ReloadEvents[slotID]);
      this.m_ReloadEvents[slotID] = (ScheduledEventBase) null;
    }
    bool flag = true;
    for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
    {
      if (this.m_ReloadableItems[index] != null)
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.StopAbility();
  }

  private void OnStartPickup()
  {
    this.m_InventoryItems.Clear();
    List<Item> allItems = this.m_Inventory.GetAllItems();
    for (int index = 0; index < allItems.Count; ++index)
    {
      if (this.m_Inventory.GetItemIdentifierAmount(allItems[index].ItemIdentifier) != 0)
        this.m_InventoryItems.Add(allItems[index]);
    }
    this.m_EquippedItems.Clear();
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      Item activeItem;
      if ((UnityEngine.Object) (activeItem = this.m_Inventory.GetActiveItem(slotID)) != (UnityEngine.Object) null)
        this.m_EquippedItems.Add(activeItem);
    }
  }

  private void OnPickupItemIdentifier(
    IItemIdentifier itemIdentifier,
    int amount,
    bool immediatePickup,
    bool forceEquip)
  {
    this.OnTryReload(-1, itemIdentifier, immediatePickup, true);
  }

  private void OnTryReload(
    int slotID,
    IItemIdentifier itemIdentifier,
    bool immediateReload,
    bool equipCheck)
  {
    if (this.m_SlotID != -1 && slotID != -1 && this.m_SlotID != slotID)
      return;
    List<Item> allItems = this.m_Inventory.GetAllItems();
    int index1 = 0;
    for (int index2 = 0; index2 < allItems.Count; ++index2)
    {
      Item obj = allItems[index2];
      IReloadableItem reloadableItem;
      if ((slotID == -1 || obj.SlotID == slotID) && (reloadableItem = this.ShouldReload(obj, itemIdentifier, slotID == -1)) != null)
      {
        if (this.m_CanReloadItems == null || this.m_CanReloadItems.Length == index1)
          Array.Resize<IReloadableItem>(ref this.m_CanReloadItems, index1 + 1);
        this.m_CanReloadItems[index1] = reloadableItem;
        ++index1;
      }
    }
    if (index1 <= 0)
      return;
    bool flag = false;
    for (int index3 = 0; index3 < index1; ++index3)
    {
      IReloadableItem canReloadItem = this.m_CanReloadItems[index3];
      if (immediateReload || equipCheck && !this.m_EquippedItems.Contains(canReloadItem.Item))
      {
        canReloadItem.ReloadItem(true);
        canReloadItem.ItemReloadComplete(true, immediateReload);
      }
      else
      {
        flag = true;
        if (this.m_SlotID == -1)
          this.m_ReloadableItems[canReloadItem.Item.SlotID] = canReloadItem;
        else
          this.m_ReloadableItems[0] = canReloadItem;
      }
    }
    if (!flag)
      return;
    this.StartAbility();
  }

  private IReloadableItem ShouldReload(Item item, IItemIdentifier itemIdentifier, bool fromPickup)
  {
    if (!(item.GetItemAction(this.m_ActionID) is IReloadableItem itemAction))
      return (IReloadableItem) null;
    if (itemAction.GetReloadableItemIdentifier() != itemIdentifier)
      return (IReloadableItem) null;
    bool flag = false;
    if ((itemAction.AutoReload & Reload.AutoReloadType.Empty) != (Reload.AutoReloadType) 0 && itemAction is IUsableItem && (itemAction as IUsableItem).GetConsumableItemIdentifierAmount() == 0)
      flag = true;
    else if ((itemAction.AutoReload & Reload.AutoReloadType.Pickup) != 0 & fromPickup)
      flag = true;
    if (!flag)
      return (IReloadableItem) null;
    return !itemAction.CanReloadItem(true) ? (IReloadableItem) null : itemAction;
  }

  public override bool CanCameraZoom()
  {
    for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
    {
      if (this.m_ReloadableItems[index] != null && !this.m_ReloadableItems[index].CanCameraZoom)
        return false;
    }
    return true;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    for (int index = 0; index < this.m_ReloadableItems.Length; ++index)
    {
      if (this.m_ReloadableItems[index] != null)
      {
        this.m_ReloadableItems[index].ItemReloadComplete(!force, force);
        this.m_ReloadableItems[index] = (IReloadableItem) null;
        SchedulerBase.Cancel(this.m_ReloadEvents[index]);
        this.m_ReloadEvents[index] = (ScheduledEventBase) null;
      }
    }
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnItemPickupStartPickup", new Action(this.OnStartPickup));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, IItemIdentifier, bool, bool>((object) this.m_GameObject, "OnItemTryReload", new Action<int, IItemIdentifier, bool, bool>(this.OnTryReload));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReload", new Action(this.OnItemReload));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemReloadComplete", new Action(this.OnItemReloadComplete));
    this.UnregisterSlotEvents(this.m_SlotID);
  }

  public enum AutoReloadType
  {
    Pickup = 1,
    Empty = 2,
  }
}
