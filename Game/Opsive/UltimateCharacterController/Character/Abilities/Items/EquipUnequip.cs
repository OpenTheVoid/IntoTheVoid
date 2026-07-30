// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.EquipUnequip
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
[DefaultInputName("Equip First Item", 0)]
[DefaultInputName("Equip Second Item", 1)]
[DefaultInputName("Equip Third Item", 2)]
[DefaultInputName("Equip Fourth Item", 3)]
[DefaultInputName("Equip Fifth Item", 4)]
[DefaultInputName("Equip Sixth Item", 5)]
[DefaultInputName("Equip Seventh Item", 6)]
[DefaultInputName("Equip Eighth Item", 7)]
[DefaultInputName("Equip Ninth Item", 8)]
[DefaultInputName("Equip Tenth Item", 9)]
[AllowDuplicateTypes]
public class EquipUnequip : ItemSetAbilityBase
{
  [Tooltip("Mask which specifies when to auto equip a new item.")]
  [HideInInspector]
  [SerializeField]
  protected EquipUnequip.AutoEquipType m_AutoEquip = EquipUnequip.AutoEquipType.Unequipped | EquipUnequip.AutoEquipType.OutOfUsableItem | EquipUnequip.AutoEquipType.NotPreset | EquipUnequip.AutoEquipType.FirstTime;
  [Tooltip("The Item State Index while equipping.")]
  [SerializeField]
  protected int m_EquipItemStateIndex = 4;
  [Tooltip("The Item State Index while unequipping.")]
  [SerializeField]
  protected int m_UnequipItemStateIndex = 5;
  [Tooltip("The value to add to the Item Substate Index when the character is aiming.")]
  [SerializeField]
  protected int m_AimItemSubstateIndexAddition = 100;
  private bool m_StartEquipUnequip;
  private int m_StartEquipUnequipIndex;
  private int m_ActiveItemSetIndex = -1;
  private int m_PrevActiveItemSetIndex = -1;
  private EquipUnequip.EquipUnequipAction[] m_EquipUnequipActions;
  private Item[] m_EquipItems;
  private Item[] m_UnequipItems;
  private ScheduledEventBase[] m_ItemEvents;
  private bool m_CanEquip;
  private bool[] m_EquippingItems;
  private bool[] m_UnequippingItems;
  private Dictionary<IItemIdentifier, int> m_InventoryAmount = new Dictionary<IItemIdentifier, int>();
  private bool m_ImmediateEquipUnequip;
  private bool m_PlayEquipAudio;
  private bool m_Aiming;

  public EquipUnequip.AutoEquipType AutoEquip
  {
    get => this.m_AutoEquip;
    set => this.m_AutoEquip = value;
  }

  public override bool CanReceiveMultipleStarts => true;

  public int ActiveItemSetIndex => this.m_ActiveItemSetIndex;

  public override bool CanStayActivatedOnDeath => true;

  public override void Awake()
  {
    base.Awake();
    this.m_EquipUnequipActions = new EquipUnequip.EquipUnequipAction[this.m_Inventory.SlotCount];
    this.m_EquipItems = new Item[this.m_Inventory.SlotCount];
    this.m_UnequipItems = new Item[this.m_Inventory.SlotCount];
    this.m_ItemEvents = new ScheduledEventBase[this.m_Inventory.SlotCount];
    this.m_EquippingItems = new bool[this.m_Inventory.SlotCount];
    this.m_UnequippingItems = new bool[this.m_Inventory.SlotCount];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnItemPickupStartPickup", new Action(this.WillStartPickup));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnItemPickupStopPickup", new Action(this.StopPickup));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItem", new Action<Item, int, bool, bool>(this.OnPickupItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", new Action<int, int>(this.OnItemSetIndexChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequip", new Action(this.OnItemUnequip));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipComplete", new Action(this.OnItemUnequipComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipFirstSlot", new Action(this.OnItemUnequipFirstSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteFirstSlot", new Action(this.OnItemUnequipCompleteFirstSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipSecondSlot", new Action(this.OnItemUnequipSecondSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteSecondSlot", new Action(this.OnItemUnequipCompleteSecondSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipThirdSlot", new Action(this.OnItemUnequipThirdSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteThirdSlot", new Action(this.OnItemUnequipCompleteThirdSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_GameObject, "OnEquipUnequipVerifyUnequipItem", new Action<int, int>(this.OnVerifyUnequipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquip", new Action(this.OnItemEquip));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipComplete", new Action(this.OnItemEquipComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipFirstSlot", new Action(this.OnItemEquipFirstSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteFirstSlot", new Action(this.OnItemEquipCompleteFirstSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipSecondSlot", new Action(this.OnItemEquipSecondSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteSecondSlot", new Action(this.OnItemEquipCompleteSecondSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipThirdSlot", new Action(this.OnItemEquipThirdSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteThirdSlot", new Action(this.OnItemEquipCompleteThirdSlot));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryRemoveItem", new Action<Item, int>(this.OnRemoveItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnInventoryRespawned", new Action(this.OnInventoryRespawned));
  }

  public void WillStartPickup()
  {
    this.m_InventoryAmount.Clear();
    List<Item> allItems = this.m_Inventory.GetAllItems();
    for (int index = 0; index < allItems.Count; ++index)
    {
      if (!this.m_InventoryAmount.ContainsKey(allItems[index].ItemIdentifier))
        this.m_InventoryAmount.Add(allItems[index].ItemIdentifier, this.m_Inventory.GetItemIdentifierAmount(allItems[index].ItemIdentifier));
    }
    this.m_PlayEquipAudio = true;
  }

  private void StopPickup() => this.m_PlayEquipAudio = false;

  private void OnPickupItem(Item item, int amount, bool immediatePickup, bool forceEquip)
  {
    if (!this.m_ItemSetManager.IsCategoryMember(item.ItemDefinition, this.m_ItemSetCategoryIndex) || !this.Enabled || !this.ShouldEquip(item.ItemIdentifier, item.SlotID, amount))
      return;
    int itemSetIndex = this.m_ItemSetManager.GetItemSetIndex(item, this.m_ItemSetCategoryIndex, true);
    if (itemSetIndex != -1)
    {
      if (immediatePickup && (forceEquip || this.m_ActiveItemSetIndex == -1 || itemSetIndex < this.m_ActiveItemSetIndex))
      {
        this.m_ActiveItemSetIndex = itemSetIndex;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this, "OnEquipUnequipItemSetIndexChange", this.m_ActiveItemSetIndex);
        this.m_ItemSetManager.UpdateActiveItemSet(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex);
        for (int index = 0; index < this.m_Inventory.SlotCount; ++index)
        {
          this.ForceEquipUnequip(index, false);
          IItemIdentifier equipItemIdentifier = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, itemSetIndex, index);
          if (equipItemIdentifier == null)
          {
            Item activeItem = this.m_Inventory.GetActiveItem(index);
            if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && this.m_ItemSetManager.IsCategoryMember(activeItem.ItemIdentifier.GetItemDefinition(), this.m_ItemSetCategoryIndex))
            {
              this.m_Inventory.UnequipItem(index);
              Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", activeItem, index);
            }
          }
          else if (this.m_ItemSetManager.IsCategoryMember(equipItemIdentifier.GetItemDefinition(), this.m_ItemSetCategoryIndex))
          {
            Item activeItem = this.m_Inventory.GetActiveItem(index);
            if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
            {
              if (equipItemIdentifier != activeItem.ItemIdentifier)
              {
                this.m_Inventory.UnequipItem(index);
                Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", activeItem, index);
              }
              else
                continue;
            }
            Item obj = this.m_Inventory.GetItem(equipItemIdentifier, index);
            if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
            {
              obj.WillEquip();
              Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityWillEquipItem", obj, index);
              obj.StartEquip(true);
            }
            this.m_Inventory.EquipItem(equipItemIdentifier, index, !this.m_PlayEquipAudio);
          }
        }
      }
      else
      {
        if (!forceEquip)
          return;
        this.StartEquipUnequip(itemSetIndex);
      }
    }
    else
    {
      if (this.m_ItemSetManager.ActiveItemSetIndex[this.m_ItemSetCategoryIndex] != -1)
        return;
      this.m_ItemSetManager.SetDefaultItemSet(this.m_ItemSetCategoryIndex);
    }
  }

  public bool ShouldEquip(IItemIdentifier itemIdentifier, int slotID, int amount)
  {
    if (this.m_CharacterLocomotion.IsAbilityTypeActive<Use>() || this.m_CharacterLocomotion.IsAbilityTypeActive<Reload>())
      return false;
    bool flag = false;
    Item activeItem = this.m_Inventory.GetActiveItem(slotID);
    int num;
    if (!this.m_InventoryAmount.TryGetValue(itemIdentifier, out num))
      num = -1;
    if ((this.m_AutoEquip & EquipUnequip.AutoEquipType.Always) != (EquipUnequip.AutoEquipType) 0)
      flag = true;
    else if ((this.m_AutoEquip & EquipUnequip.AutoEquipType.Unequipped) != (EquipUnequip.AutoEquipType) 0 && (UnityEngine.Object) activeItem == (UnityEngine.Object) null && (UnityEngine.Object) this.m_EquipItems[slotID] == (UnityEngine.Object) null)
      flag = true;
    else if ((this.m_AutoEquip & EquipUnequip.AutoEquipType.NotPreset) != (EquipUnequip.AutoEquipType) 0 && num < amount)
      flag = true;
    else if ((this.m_AutoEquip & EquipUnequip.AutoEquipType.FirstTime) != (EquipUnequip.AutoEquipType) 0 && num <= 0)
      flag = true;
    else if ((this.m_AutoEquip & EquipUnequip.AutoEquipType.OutOfUsableItem) != (EquipUnequip.AutoEquipType) 0 && activeItem is IUsableItem && this.m_Inventory.GetItemIdentifierAmount((activeItem as IUsableItem).GetConsumableItemIdentifier()) == 0)
      flag = true;
    if (flag && !this.IsEquipAllowed(-1, itemIdentifier.GetItemDefinition(), slotID))
      flag = false;
    return flag;
  }

  private bool IsEquipAllowed(int itemSetIndex, ItemDefinitionBase itemDefinition, int slotID)
  {
    if ((UnityEngine.Object) itemDefinition == (UnityEngine.Object) null || itemSetIndex != -1 && (UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null && this.m_ItemSetManager.CategoryItemSets[this.m_ItemSetCategoryIndex].DefaultItemSetIndex == itemSetIndex)
      return true;
    for (int index1 = 0; index1 < this.m_CharacterLocomotion.ActiveAbilityCount; ++index1)
    {
      Ability activeAbility = this.m_CharacterLocomotion.ActiveAbilities[index1];
      if (!MathUtility.InLayerMask(slotID, activeAbility.AllowEquippedSlotsMask))
        return false;
      if (activeAbility.AllowItemDefinitions != null && activeAbility.AllowItemDefinitions.Length != 0)
      {
        bool flag = false;
        for (int index2 = 0; index2 < activeAbility.AllowItemDefinitions.Length; ++index2)
        {
          if ((UnityEngine.Object) activeAbility.AllowItemDefinitions[index2] == (UnityEngine.Object) itemDefinition)
          {
            flag = true;
            break;
          }
        }
        if (!flag)
          return false;
      }
    }
    return true;
  }

  private void OnPickupItemIdentifier(
    IItemIdentifier itemIdentifier,
    int amount,
    bool immediatePickup,
    bool forceEquip)
  {
    if (!this.m_ItemSetManager.IsCategoryMember(itemIdentifier.GetItemDefinition(), this.m_ItemSetCategoryIndex) || !this.Enabled)
      return;
    List<Item> allItems = this.m_Inventory.GetAllItems();
    for (int index = 0; index < allItems.Count; ++index)
    {
      if (allItems[index].ItemIdentifier != itemIdentifier)
      {
        foreach (ItemAction itemAction in allItems[index].ItemActions)
        {
          if (itemAction is IUsableItem usableItem && usableItem.GetConsumableItemIdentifier() == itemIdentifier)
            this.OnPickupItem(allItems[index], this.m_Inventory.GetItemIdentifierAmount(allItems[index].ItemIdentifier), immediatePickup, forceEquip);
        }
      }
    }
  }

  public void StartEquipUnequip(int itemSetIndex) => this.StartEquipUnequip(itemSetIndex, false);

  public void StartEquipUnequip(int itemSetIndex, bool forceEquipUnequip)
  {
    this.StartEquipUnequip(itemSetIndex, forceEquipUnequip, this.m_ImmediateEquipUnequip);
  }

  public void StartEquipUnequip(
    int itemSetIndex,
    bool forceEquipUnequip,
    bool immediateEquipUnequip)
  {
    if (this.IsActive && itemSetIndex == this.m_ActiveItemSetIndex && !immediateEquipUnequip)
      return;
    if (forceEquipUnequip)
    {
      ItemAbility[] activeItemAbilities = this.m_CharacterLocomotion.ActiveItemAbilities;
      for (int index = this.m_CharacterLocomotion.ActiveItemAbilityCount - 1; index > -1; --index)
      {
        if (activeItemAbilities[index] is Use || activeItemAbilities[index] is Reload)
          this.m_CharacterLocomotion.TryStopAbility((Ability) activeItemAbilities[index], true);
      }
    }
    this.m_ActiveItemSetIndex = itemSetIndex;
    this.m_ImmediateEquipUnequip = immediateEquipUnequip;
    this.StartAbility();
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    int num = this.m_ActiveItemSetIndex;
    if (this.InputIndex != -1)
      num = this.InputIndex;
    if (this.InputIndex != -1 && (num == this.m_ActiveItemSetIndex || !this.m_ItemSetManager.IsItemSetValid(this.m_ItemSetCategoryIndex, num, true)))
    {
      this.InputIndex = -1;
      return false;
    }
    for (int index = 0; index < this.m_Inventory.SlotCount; ++index)
    {
      IItemIdentifier equipItemIdentifier = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, num, index);
      if (equipItemIdentifier != null && !this.IsEquipAllowed(num, equipItemIdentifier.GetItemDefinition(), index))
        return false;
    }
    if (num >= this.m_ItemSetManager.CategoryItemSets[this.m_ItemSetCategoryIndex].ItemSetList.Count)
      return false;
    this.m_ActiveItemSetIndex = num;
    return true;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_StartEquipUnequip = true;
    this.m_StartEquipUnequipIndex = this.m_ActiveItemSetIndex;
    if (!this.m_ImmediateEquipUnequip)
      return;
    this.Update();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (this.ShouldStopActiveAbility(startingAbility))
      return true;
    switch (startingAbility)
    {
      case EquipScroll _:
        return true;
      case Use _:
      case Reload _:
        for (int index = 0; index < this.m_UnequipItems.Length; ++index)
        {
          if ((UnityEngine.Object) this.m_UnequipItems[index] != (UnityEngine.Object) null)
            return true;
        }
        break;
    }
    return false;
  }

  public override int GetItemStateIndex(int slotID)
  {
    if ((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
      return this.m_UnequipItemStateIndex;
    return this.m_CanEquip && (UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null ? this.m_EquipItemStateIndex : -1;
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    if ((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
      return this.m_UnequipItems[slotID].UnequipAnimatorAudioStateSet.GetItemSubstateIndex() + (this.m_Aiming ? this.m_AimItemSubstateIndexAddition : 0);
    return this.m_CanEquip && (UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null ? this.m_EquipItems[slotID].EquipAnimatorAudioStateSet.GetItemSubstateIndex() + (this.m_Aiming ? this.m_AimItemSubstateIndexAddition : 0) : -1;
  }

  public override void Update()
  {
    base.Update();
    if (this.m_StartEquipUnequip)
    {
      this.m_StartEquipUnequip = false;
      this.m_ActiveItemSetIndex = this.m_StartEquipUnequipIndex;
      bool flag1 = false;
      bool flag2 = false;
      for (int index = 0; index < this.m_Inventory.SlotCount; ++index)
      {
        this.ForceEquipUnequip(index, true);
        this.m_EquipUnequipActions[index] = EquipUnequip.EquipUnequipAction.Inactive;
        Item obj1 = (Item) null;
        Item obj2 = (Item) null;
        IItemIdentifier equipItemIdentifier1 = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, index);
        if (equipItemIdentifier1 != null)
          obj1 = this.m_Inventory.GetItem(equipItemIdentifier1, index);
        IItemIdentifier equipItemIdentifier2 = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex, index);
        bool flag3 = false;
        for (int categoryIndex = 0; categoryIndex < this.m_ItemSetCategoryIndex; ++categoryIndex)
        {
          IItemIdentifier equipItemIdentifier3 = this.m_ItemSetManager.GetEquipItemIdentifier(categoryIndex, index);
          if (equipItemIdentifier3 != null && equipItemIdentifier3 != equipItemIdentifier2)
          {
            flag3 = true;
            break;
          }
        }
        if (!flag3)
        {
          if (equipItemIdentifier2 != null && this.m_Inventory.GetItemIdentifierAmount(equipItemIdentifier2) > 0)
            obj2 = this.m_Inventory.GetItem(equipItemIdentifier2, index);
          if (!((UnityEngine.Object) obj1 == (UnityEngine.Object) obj2) || !((UnityEngine.Object) obj2 == (UnityEngine.Object) null) && (!((UnityEngine.Object) obj2 != (UnityEngine.Object) null) || !obj2.IsActive()))
          {
            if ((UnityEngine.Object) this.m_UnequipItems[index] != (UnityEngine.Object) null)
              flag1 = true;
            else if ((UnityEngine.Object) obj1 != (UnityEngine.Object) obj2 && (UnityEngine.Object) obj1 != (UnityEngine.Object) null && obj1.IsActive() && this.m_ItemSetManager.IsCategoryMember(obj1.ItemIdentifier.GetItemDefinition(), this.m_ItemSetCategoryIndex))
            {
              this.m_UnequipItems[index] = obj1;
              this.m_UnequippingItems[index] = true;
              flag1 = true;
              obj1.StartUnequip(this.m_ImmediateEquipUnequip);
            }
            if (equipItemIdentifier2 != null && this.m_ItemSetManager.IsCategoryMember(equipItemIdentifier2.GetItemDefinition(), this.m_ItemSetCategoryIndex))
            {
              this.m_EquipItems[index] = obj2;
              this.m_EquippingItems[index] = false;
              flag2 = true;
            }
          }
        }
      }
      if (flag1 | flag2)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this, "OnEquipUnequipItemSetIndexChange", this.m_ActiveItemSetIndex);
        this.m_ItemSetManager.UpdateNextItemSet(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex);
        this.m_CanEquip = !flag1;
        bool canEquip = this.m_CanEquip;
        for (int index = 0; index < this.m_Inventory.SlotCount; ++index)
        {
          if (!((UnityEngine.Object) this.m_UnequipItems[index] == (UnityEngine.Object) null) || !((UnityEngine.Object) this.m_EquipItems[index] == (UnityEngine.Object) null))
          {
            if ((UnityEngine.Object) this.m_UnequipItems[index] != (UnityEngine.Object) null)
            {
              if (!this.m_UnequipItems[index].UnequipEvent.WaitForAnimationEvent || this.m_ImmediateEquipUnequip)
              {
                float num = this.m_ImmediateEquipUnequip ? 0.0f : this.m_UnequipItems[index].UnequipEvent.Duration;
                this.m_ItemEvents[index] = SchedulerBase.ScheduleFixed<int, bool>(num, new Action<int, bool>(this.ItemUnequip), index, (double) num == 0.0);
              }
            }
            else if ((UnityEngine.Object) this.m_EquipItems[index] != (UnityEngine.Object) null & canEquip)
            {
              this.m_EquippingItems[index] = true;
              this.m_EquipItems[index].WillEquip();
              Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityWillEquipItem", this.m_EquipItems[index], index);
              this.m_EquipItems[index].StartEquip(this.m_ImmediateEquipUnequip);
              if (!this.m_EquipItems[index].EquipEvent.WaitForAnimationEvent || this.m_ImmediateEquipUnequip)
              {
                float num = this.m_ImmediateEquipUnequip ? 0.0f : this.m_EquipItems[index].EquipEvent.Duration;
                this.m_ItemEvents[index] = SchedulerBase.ScheduleFixed<int, bool>(num, new Action<int, bool>(this.ItemEquip), index, (double) num == 0.0);
              }
            }
          }
        }
        this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      }
      else
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this, "OnEquipUnequipItemSetIndexChange", this.m_ActiveItemSetIndex);
        this.StopAbility();
      }
    }
    else
    {
      for (int slotID = 0; slotID < this.m_EquipUnequipActions.Length; ++slotID)
      {
        if (this.m_EquipUnequipActions[slotID] != EquipUnequip.EquipUnequipAction.Inactive)
        {
          switch (this.m_EquipUnequipActions[slotID])
          {
            case EquipUnequip.EquipUnequipAction.Unequip:
              this.ItemUnequip(slotID, true);
              continue;
            case EquipUnequip.EquipUnequipAction.UnequipComplete:
              this.ItemUnequipComplete(slotID, true);
              continue;
            case EquipUnequip.EquipUnequipAction.Equip:
              this.ItemEquip(slotID, true);
              continue;
            case EquipUnequip.EquipUnequipAction.EquipComplete:
              this.ItemEquipComplete(slotID, true);
              continue;
            default:
              continue;
          }
        }
      }
    }
  }

  private void ForceEquipUnequip(int slotID, bool startAbility)
  {
    if (!((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null) && !((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null))
      return;
    SchedulerBase.Cancel(this.m_ItemEvents[slotID]);
    bool flag = false;
    if (startAbility)
    {
      if ((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null && this.m_EquippingItems[slotID])
      {
        this.m_EquipItems[slotID].StartUnequip(true);
        this.m_Inventory.UnequipItem(this.m_EquipItems[slotID].ItemIdentifier, slotID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", this.m_EquipItems[slotID], slotID);
      }
      else if ((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null && this.m_CanEquip)
      {
        IItemIdentifier equipItemIdentifier = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex, slotID);
        if (equipItemIdentifier == null || this.m_EquipItems[slotID].ItemIdentifier != equipItemIdentifier)
        {
          if ((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
          {
            this.m_Inventory.UnequipItem(this.m_UnequipItems[slotID].ItemIdentifier, slotID);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", this.m_UnequipItems[slotID], slotID);
          }
          this.m_UnequipItems[slotID] = this.m_EquipItems[slotID];
          this.m_UnequippingItems[slotID] = true;
          this.m_UnequipItems[slotID].StartUnequip(this.m_ImmediateEquipUnequip);
          flag = true;
        }
      }
    }
    else if ((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null)
    {
      this.m_EquipItems[slotID].WillEquip();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityWillEquipItem", this.m_EquipItems[slotID], slotID);
      this.m_EquipItems[slotID].StartEquip(this.m_ImmediateEquipUnequip);
      this.m_Inventory.EquipItem(this.m_EquipItems[slotID].ItemIdentifier, slotID, this.m_ImmediateEquipUnequip);
    }
    this.m_EquipItems[slotID] = (Item) null;
    this.m_EquippingItems[slotID] = false;
    if (!flag && (UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
    {
      if (this.m_UnequippingItems[slotID] & startAbility)
      {
        if (this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex, slotID) == this.m_UnequipItems[slotID].ItemIdentifier)
        {
          this.m_UnequipItems[slotID].WillEquip();
          Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityWillEquipItem", this.m_UnequipItems[slotID], slotID);
          this.m_UnequipItems[slotID].StartEquip(this.m_ImmediateEquipUnequip);
          this.m_Inventory.EquipItem(this.m_UnequipItems[slotID].ItemIdentifier, slotID, true);
          this.m_UnequipItems[slotID] = (Item) null;
          this.m_UnequippingItems[slotID] = false;
        }
        else if (this.m_EquipUnequipActions[slotID] == EquipUnequip.EquipUnequipAction.Unequip)
        {
          this.m_Inventory.UnequipItem(this.m_UnequipItems[slotID].ItemIdentifier, slotID);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", this.m_UnequipItems[slotID], slotID);
          this.m_UnequipItems[slotID] = (Item) null;
          this.m_UnequippingItems[slotID] = false;
        }
      }
      else
      {
        this.m_UnequipItems[slotID].StartUnequip(true);
        this.m_Inventory.UnequipItem(this.m_UnequipItems[slotID].ItemIdentifier, slotID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", this.m_UnequipItems[slotID], slotID);
        this.m_UnequipItems[slotID] = (Item) null;
        this.m_UnequippingItems[slotID] = false;
      }
    }
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
  }

  private void OnItemUnequip()
  {
    for (int slotID = 0; slotID < this.m_UnequipItems.Length; ++slotID)
    {
      if ((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
        this.ItemUnequip(slotID, false);
    }
  }

  private void OnItemUnequipFirstSlot() => this.ItemUnequip(0, false);

  private void OnItemUnequipSecondSlot() => this.ItemUnequip(1, false);

  private void OnItemUnequipThirdSlot() => this.ItemUnequip(2, false);

  private void ItemUnequip(int slotID, bool canUpdate)
  {
    Item unequipItem = this.m_UnequipItems[slotID];
    if ((UnityEngine.Object) unequipItem == (UnityEngine.Object) null || !this.m_UnequippingItems[slotID])
      return;
    if (!canUpdate)
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Unequip;
    }
    else
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Inactive;
      this.m_Inventory.UnequipItem(slotID);
      this.m_UnequippingItems[slotID] = false;
      if (unequipItem.UnequipCompleteEvent.WaitForAnimationEvent)
        return;
      float num = this.m_ImmediateEquipUnequip ? 0.0f : unequipItem.UnequipCompleteEvent.Duration;
      this.m_ItemEvents[slotID] = SchedulerBase.ScheduleFixed<int, bool>(num, new Action<int, bool>(this.ItemUnequipComplete), slotID, (double) num == 0.0);
    }
  }

  private void OnItemUnequipComplete()
  {
    for (int slotID = 0; slotID < this.m_UnequipItems.Length; ++slotID)
    {
      if ((UnityEngine.Object) this.m_UnequipItems[slotID] != (UnityEngine.Object) null)
        this.ItemUnequipComplete(slotID, false);
    }
  }

  private void OnItemUnequipCompleteFirstSlot() => this.ItemUnequipComplete(0, false);

  private void OnItemUnequipCompleteSecondSlot() => this.ItemUnequipComplete(1, false);

  private void OnItemUnequipCompleteThirdSlot() => this.ItemUnequipComplete(2, false);

  private void ItemUnequipComplete(int slotID, bool canUpdate)
  {
    Item unequipItem = this.m_UnequipItems[slotID];
    if ((UnityEngine.Object) unequipItem == (UnityEngine.Object) null)
      return;
    if (!canUpdate)
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.UnequipComplete;
    }
    else
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Inactive;
      this.m_UnequipItems[slotID] = (Item) null;
      SchedulerBase.Cancel(this.m_ItemEvents[slotID]);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", unequipItem, slotID);
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      for (int index = 0; index < this.m_UnequipItems.Length; ++index)
      {
        if ((UnityEngine.Object) this.m_UnequipItems[index] != (UnityEngine.Object) null)
          return;
      }
      this.m_CanEquip = true;
      bool flag = true;
      for (int index = 0; index < this.m_EquipItems.Length; ++index)
      {
        if ((UnityEngine.Object) this.m_EquipItems[index] != (UnityEngine.Object) null && !this.m_EquippingItems[index])
        {
          flag = false;
          this.m_EquippingItems[index] = true;
          this.m_EquipItems[index].WillEquip();
          Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnAbilityWillEquipItem", this.m_EquipItems[index], index);
          if ((UnityEngine.Object) this.m_EquipItems[index] != (UnityEngine.Object) null && (this.m_ImmediateEquipUnequip || !this.m_EquipItems[index].EquipEvent.WaitForAnimationEvent))
          {
            float num = this.m_ImmediateEquipUnequip ? 0.0f : this.m_EquipItems[index].EquipEvent.Duration;
            this.m_ItemEvents[index] = SchedulerBase.ScheduleFixed<int, bool>(num, new Action<int, bool>(this.ItemEquip), index, (double) num == 0.0);
          }
        }
      }
      if (!flag)
        return;
      this.TryStopEquipUnequipAbility();
    }
  }

  private void OnVerifyUnequipItem(int categoryIndex, int slotID)
  {
    if ((UnityEngine.Object) this.m_UnequipItems[slotID] == (UnityEngine.Object) null || this.m_ItemSetCategoryIndex == categoryIndex || this.m_UnequipItems[slotID].ItemIdentifier != this.m_ItemSetManager.GetEquipItemIdentifier(slotID))
      return;
    this.m_UnequipItems[slotID] = (Item) null;
    this.m_UnequippingItems[slotID] = false;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
  }

  private void OnItemEquip()
  {
    for (int slotID = 0; slotID < this.m_EquipItems.Length; ++slotID)
    {
      if ((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null)
        this.ItemEquip(slotID, false);
    }
  }

  private void OnItemEquipFirstSlot() => this.ItemEquip(0, false);

  private void OnItemEquipSecondSlot() => this.ItemEquip(1, false);

  private void OnItemEquipThirdSlot() => this.ItemEquip(2, false);

  private void ItemEquip(int slotID, bool canUpdate)
  {
    if (!this.m_CanEquip)
      return;
    Item equipItem = this.m_EquipItems[slotID];
    if ((UnityEngine.Object) equipItem == (UnityEngine.Object) null || !this.m_EquippingItems[slotID])
      return;
    if (!canUpdate)
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Equip;
    }
    else
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Inactive;
      this.m_EquippingItems[slotID] = false;
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      equipItem.StartEquip(this.m_ImmediateEquipUnequip);
      this.m_Inventory.EquipItem(equipItem.ItemIdentifier, slotID, this.m_ImmediateEquipUnequip);
      bool flag = false;
      for (int index = 0; index < this.m_EquipItems.Length; ++index)
      {
        if (this.m_EquippingItems[slotID])
        {
          flag = true;
          break;
        }
      }
      if (!flag)
      {
        this.m_ItemSetManager.UpdateActiveItemSet(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_GameObject, "OnEquipUnequipVerifyUnequipItem", this.m_ItemSetCategoryIndex, slotID);
      }
      if (equipItem.EquipCompleteEvent.WaitForAnimationEvent && !this.m_ImmediateEquipUnequip)
        return;
      float num = this.m_ImmediateEquipUnequip ? 0.0f : equipItem.EquipCompleteEvent.Duration;
      this.m_ItemEvents[slotID] = SchedulerBase.ScheduleFixed<int, bool>(num, new Action<int, bool>(this.ItemEquipComplete), slotID, (double) num == 0.0);
    }
  }

  private void OnItemEquipComplete()
  {
    for (int slotID = 0; slotID < this.m_EquipItems.Length; ++slotID)
    {
      if ((UnityEngine.Object) this.m_EquipItems[slotID] != (UnityEngine.Object) null)
        this.ItemEquipComplete(slotID, false);
    }
  }

  private void OnItemEquipCompleteFirstSlot() => this.ItemEquipComplete(0, false);

  private void OnItemEquipCompleteSecondSlot() => this.ItemEquipComplete(1, false);

  private void OnItemEquipCompleteThirdSlot() => this.ItemEquipComplete(2, false);

  private void ItemEquipComplete(int slotID, bool canUpdate)
  {
    if (!this.m_CanEquip || (UnityEngine.Object) this.m_EquipItems[slotID] == (UnityEngine.Object) null)
      return;
    if (!canUpdate)
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.EquipComplete;
    }
    else
    {
      this.m_EquipUnequipActions[slotID] = EquipUnequip.EquipUnequipAction.Inactive;
      this.m_EquipItems[slotID] = (Item) null;
      SchedulerBase.Cancel(this.m_ItemEvents[slotID]);
      this.TryStopEquipUnequipAbility();
    }
  }

  private void TryStopEquipUnequipAbility()
  {
    bool flag = true;
    for (int index = 0; index < this.m_EquipItems.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_EquipItems[index] != (UnityEngine.Object) null || (UnityEngine.Object) this.m_UnequipItems[index] != (UnityEngine.Object) null)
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
    this.m_ImmediateEquipUnequip = false;
    if (force)
    {
      for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
        this.ForceEquipUnequip(slotID, false);
    }
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    this.m_ItemSetManager.UpdateActiveItemSet(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex);
  }

  protected void OnItemSetIndexChange(int categoryIndex, int itemSetIndex)
  {
    if (this.m_ItemSetCategoryIndex != categoryIndex)
      return;
    this.m_ActiveItemSetIndex = itemSetIndex;
  }

  private void OnRemoveItem(Item item, int slotID)
  {
    if (!this.m_ItemSetManager.IsCategoryMember(item.ItemDefinition, this.m_ItemSetCategoryIndex) || this.m_ActiveItemSetIndex != this.m_ItemSetManager.GetItemSetIndex(item, this.m_ItemSetCategoryIndex, false))
      return;
    bool immediateEquipUnequip = this.m_ImmediateEquipUnequip;
    for (int slot = 0; slot < this.m_Inventory.SlotCount; ++slot)
    {
      IItemIdentifier equipItemIdentifier = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, this.m_ActiveItemSetIndex, slot);
      if (equipItemIdentifier != null && equipItemIdentifier != item.ItemIdentifier)
      {
        this.m_ImmediateEquipUnequip = false;
        break;
      }
    }
    this.StartEquipUnequip(this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_ItemSetCategoryIndex), true, true);
    this.m_ImmediateEquipUnequip = immediateEquipUnequip;
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_PrevActiveItemSetIndex = this.m_ActiveItemSetIndex;
    this.StartEquipUnequip(-1, false, !this.m_CharacterLocomotion.FirstPersonPerspective);
    if (!this.m_Inventory.RemoveAllOnDeath)
      return;
    this.m_InventoryAmount.Clear();
  }

  private void OnInventoryRespawned()
  {
    if (this.m_Inventory.RemoveAllOnDeath || this.m_PrevActiveItemSetIndex == -1)
      return;
    this.StartEquipUnequip(this.m_PrevActiveItemSetIndex, true, true);
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterSnapAnimator");
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnItemPickupStartPickup", new Action(this.WillStartPickup));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnItemPickupStopPickup", new Action(this.StopPickup));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItem", new Action<Item, int, bool, bool>(this.OnPickupItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", new Action<int, int>(this.OnItemSetIndexChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequip", new Action(this.OnItemUnequip));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipComplete", new Action(this.OnItemUnequipComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipFirstSlot", new Action(this.OnItemUnequipFirstSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteFirstSlot", new Action(this.OnItemUnequipCompleteFirstSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipSecondSlot", new Action(this.OnItemUnequipSecondSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteSecondSlot", new Action(this.OnItemUnequipCompleteSecondSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipThirdSlot", new Action(this.OnItemUnequipThirdSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUnequipCompleteThirdSlot", new Action(this.OnItemUnequipCompleteThirdSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_GameObject, "OnEquipUnequipVerifyUnequip", new Action<int, int>(this.OnVerifyUnequipItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquip", new Action(this.OnItemEquip));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipComplete", new Action(this.OnItemEquipComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipFirstSlot", new Action(this.OnItemEquipFirstSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteFirstSlot", new Action(this.OnItemEquipCompleteFirstSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipSecondSlot", new Action(this.OnItemEquipSecondSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteSecondSlot", new Action(this.OnItemEquipCompleteSecondSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipThirdSlot", new Action(this.OnItemEquipThirdSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemEquipCompleteThirdSlot", new Action(this.OnItemEquipCompleteThirdSlot));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryRemoveItem", new Action<Item, int>(this.OnRemoveItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnInventoryRespawned", new Action(this.OnInventoryRespawned));
  }

  public enum AutoEquipType
  {
    Always = 1,
    Unequipped = 2,
    OutOfUsableItem = 4,
    NotPreset = 8,
    FirstTime = 16, // 0x00000010
  }

  private enum EquipUnequipAction
  {
    Inactive,
    Unequip,
    UnequipComplete,
    Equip,
    EquipComplete,
  }
}
