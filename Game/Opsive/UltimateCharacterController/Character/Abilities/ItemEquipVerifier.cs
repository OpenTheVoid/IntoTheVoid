// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.ItemEquipVerifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
public class ItemEquipVerifier : Ability
{
  private EquipUnequip[] m_EquipUnequipAbilities;
  private bool m_Equip;
  private Ability m_StartingAbility;
  private bool m_UnequippedItems;
  private ItemSetManager m_ItemSetManager;
  private bool m_CanToggleItem = true;
  private bool m_CanStopAbility;
  private HashSet<ItemAbility> m_ActiveEquipUnequipAbilities = new HashSet<ItemAbility>();
  private int m_StartEquippedSlotMask;
  private bool m_StartAllowPositionalInput;
  private bool m_StartAllowRotationalInput;
  private int[] m_StartingItemSetIndex;
  private int[] m_TargetItemSetIndex;

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    this.m_EquipUnequipAbilities = this.m_CharacterLocomotion.GetAbilities<EquipUnequip>();
    if (this.m_EquipUnequipAbilities == null || this.m_EquipUnequipAbilities.Length == 0)
    {
      Debug.LogError((object) "Error: At least one EquipUnequip ability must be added to the character in order for the ItemEquipVerifier ability to work.");
      this.Enabled = false;
    }
    else
    {
      this.m_ItemSetManager = GameObjectExtensions.GetCachedComponent<ItemSetManager>(this.m_GameObject);
      this.m_StartingItemSetIndex = new int[this.m_EquipUnequipAbilities.Length];
      this.m_TargetItemSetIndex = new int[this.m_EquipUnequipAbilities.Length];
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    }
  }

  public bool TryToggleItem(Ability ability, bool activate)
  {
    if (!this.Enabled || !this.m_CanToggleItem || ability is PickupItem || ability == null)
      return false;
    if (ability == this.m_StartingAbility && this.IsActive && !activate)
    {
      this.StopAbility();
      for (int index = 0; index < this.m_EquipUnequipAbilities.Length; ++index)
        this.m_EquipUnequipAbilities[index].StartEquipUnequip(this.m_StartingItemSetIndex[index]);
      this.m_StartingAbility = (Ability) null;
      return true;
    }
    if (this.m_StartingAbility != null && (!activate && this.m_StartingAbility != ability || activate && !this.m_Equip && this.m_StartingAbility == ability))
      return false;
    bool flag1 = false;
    bool flag2 = false;
    bool flag3 = false;
    bool flag4 = this.m_UnequippedItems;
    int num = 0;
    if (activate && (ability.AllowEquippedSlotsMask != -1 || ability.AllowItemDefinitions != null && ability.AllowItemDefinitions.Length != 0))
    {
      flag1 = true;
      if (ability.AllowEquippedSlotsMask != -1)
      {
        if (this.IsActive)
          this.StartEquipUnequip(true);
        int layer = 0;
        for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
        {
          Item activeItem;
          if ((UnityEngine.Object) (activeItem = this.m_Inventory.GetActiveItem(slotID)) != (UnityEngine.Object) null && !this.IsDefaultItemIdentifier(activeItem.ItemIdentifier))
            layer |= 1 << slotID;
        }
        if (layer != 0 && !MathUtility.InLayerMask(layer, 1 << ability.AllowEquippedSlotsMask))
        {
          flag2 = true;
          flag4 = true;
          num = ability.AllowEquippedSlotsMask;
        }
        else
          flag4 = false;
      }
      if (!flag4 && ability.AllowItemDefinitions != null && ability.AllowItemDefinitions.Length != 0)
      {
        for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
        {
          Item activeItem;
          if ((UnityEngine.Object) (activeItem = this.m_Inventory.GetActiveItem(slotID)) != (UnityEngine.Object) null && !this.IsDefaultItemIdentifier(activeItem.ItemIdentifier))
          {
            bool flag5 = true;
            for (int index = 0; index < ability.AllowItemDefinitions.Length; ++index)
            {
              if (!((UnityEngine.Object) ability.AllowItemDefinitions[index] == (UnityEngine.Object) null) && (UnityEngine.Object) activeItem.ItemIdentifier.GetItemDefinition() == (UnityEngine.Object) ability.AllowItemDefinitions[index])
              {
                num |= 1 << slotID;
                flag5 = false;
                break;
              }
            }
            if (!flag4 & flag5)
            {
              flag2 = true;
              flag4 = true;
            }
          }
        }
      }
    }
    else if (((activate ? 0 : (ability.ReequipSlots ? 1 : 0)) & (flag4 ? 1 : 0)) != 0)
    {
      flag2 = true;
      flag3 = true;
    }
    if (flag2)
    {
      this.m_Equip = flag3;
      this.m_UnequippedItems = flag4;
      if (ability is MoveTowards && (ability as MoveTowards).OnArriveAbility != null)
        ability = (ability as MoveTowards).OnArriveAbility;
      if (!this.m_Equip)
      {
        this.m_StartEquippedSlotMask = this.m_AllowEquippedSlotsMask;
        this.m_StartAllowPositionalInput = this.m_AllowPositionalInput;
        this.m_StartAllowRotationalInput = this.m_AllowRotationalInput;
        this.m_AllowEquippedSlotsMask = num;
        this.m_AllowPositionalInput = ability.AllowPositionalInput;
        this.m_AllowRotationalInput = ability.AllowRotationalInput;
      }
      else
      {
        this.m_AllowEquippedSlotsMask = this.m_StartEquippedSlotMask;
        this.m_AllowPositionalInput = this.m_StartAllowPositionalInput;
        this.m_AllowRotationalInput = this.m_StartAllowRotationalInput;
      }
      this.m_StartingAbility = ability;
      if (this.IsActive)
        this.StartEquipUnequip(false);
      else
        this.StartAbility();
    }
    else if (flag1 & activate && this.IsActive && this.m_StartingAbility != null && this.m_StartingAbility != ability)
    {
      this.m_Equip = flag3;
      this.m_UnequippedItems = true;
      this.m_AllowEquippedSlotsMask = num;
      this.m_AllowPositionalInput = ability.AllowPositionalInput;
      this.m_AllowRotationalInput = ability.AllowRotationalInput;
      this.m_StartingAbility = ability;
      for (int index = 0; index < this.m_EquipUnequipAbilities.Length; ++index)
        this.m_EquipUnequipAbilities[index].StartEquipUnequip(this.m_TargetItemSetIndex[index]);
    }
    return flag2;
  }

  private bool IsDefaultItemIdentifier(IItemIdentifier itemIdentifier)
  {
    return (UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null && this.m_ItemSetManager.IsDefaultItemCategory(itemIdentifier.GetItemDefinition());
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_ActiveEquipUnequipAbilities.Clear();
    Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    if (this.m_StartingAbility != null)
    {
      this.m_CanStopAbility = !this.m_Equip && this.m_StartingAbility.ImmediateUnequip;
      this.StartEquipUnequip(false);
    }
    this.m_CanStopAbility = true;
    if (this.m_ActiveEquipUnequipAbilities.Count != 0)
      return;
    this.ItemToggled();
  }

  private void StartEquipUnequip(bool immediateEquipUnequip)
  {
    for (int index = 0; index < this.m_EquipUnequipAbilities.Length; ++index)
    {
      if (this.m_Equip)
      {
        if (this.m_ItemSetManager.ActiveItemSetIndex[this.m_EquipUnequipAbilities[index].ItemSetCategoryIndex] == this.m_TargetItemSetIndex[index])
          this.m_EquipUnequipAbilities[index].StartEquipUnequip(this.m_StartingItemSetIndex[index], true, immediateEquipUnequip);
      }
      else
      {
        int targetItemSetIndex = this.m_ItemSetManager.GetTargetItemSetIndex(this.m_EquipUnequipAbilities[index].ItemSetCategoryIndex, this.m_AllowEquippedSlotsMask);
        int num = this.m_ItemSetManager.ActiveItemSetIndex[this.m_EquipUnequipAbilities[index].ItemSetCategoryIndex];
        this.m_StartingItemSetIndex[index] = num;
        if (targetItemSetIndex != num)
        {
          this.m_TargetItemSetIndex[index] = targetItemSetIndex;
          this.m_EquipUnequipAbilities[index].StartEquipUnequip(targetItemSetIndex, true, this.m_StartingAbility.ImmediateUnequip | immediateEquipUnequip);
        }
        else
          this.m_TargetItemSetIndex[index] = -1;
      }
    }
  }

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    if (!(itemAbility is EquipUnequip))
      return;
    if (active)
      this.m_ActiveEquipUnequipAbilities.Add(itemAbility);
    else
      this.m_ActiveEquipUnequipAbilities.Remove(itemAbility);
    if (this.m_ActiveEquipUnequipAbilities.Count != 0 || !this.m_CanStopAbility)
      return;
    this.ItemToggled();
  }

  private void ItemToggled()
  {
    if (this.m_StartingAbility == null)
      return;
    this.StopAbility();
    if (this.m_Equip || this.m_CharacterLocomotion.MoveTowardsAbility != null && this.m_CharacterLocomotion.MoveTowardsAbility.OnArriveAbility != null)
      return;
    this.m_CanToggleItem = false;
    if (!this.m_StartingAbility.IsActive)
      this.m_CharacterLocomotion.TryStartAbility(this.m_StartingAbility, true, true);
    else if (this.m_StartingAbility is IItemToggledReceiver)
      (this.m_StartingAbility as IItemToggledReceiver).ItemToggled();
    this.m_CanToggleItem = true;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_Equip)
      this.Reset();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker) => this.Reset();

  public void Reset()
  {
    this.m_StartingAbility = (Ability) null;
    this.m_UnequippedItems = false;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
  }
}
