// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.EquipNext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Equip Next Item")]
[AllowDuplicateTypes]
public class EquipNext : EquipSwitcher
{
  private int m_PrevItemSetIndex;
  private int m_ItemSetIndex = -1;

  public override void Awake()
  {
    base.Awake();
    if (this.m_EquipUnequipItemAbility == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, bool>((object) this.m_GameObject, "OnNextItemSet", new Action<Item, bool>(this.OnNextItemSet));
  }

  protected override void OnItemSetIndexChange(int itemSetIndex)
  {
    if (itemSetIndex == -1 || this.m_ItemSetIndex != -1 && itemSetIndex == this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_ItemSetCategoryIndex) && !this.m_ItemSetManager.CategoryItemSets[this.m_ItemSetCategoryIndex].ItemSetList[itemSetIndex].CanSwitchTo)
      return;
    this.m_PrevItemSetIndex = itemSetIndex;
    if (this.m_ItemSetIndex != -1)
      return;
    this.m_ItemSetIndex = itemSetIndex;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    this.m_ItemSetIndex = this.m_ItemSetManager.NextActiveItemSetIndex(this.m_ItemSetCategoryIndex, this.m_PrevItemSetIndex, true);
    return this.m_ItemSetIndex != -1 && this.m_ItemSetIndex != this.m_EquipUnequipItemAbility.ActiveItemSetIndex;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_EquipUnequipItemAbility.StartEquipUnequip(this.m_ItemSetIndex);
    this.StopAbility();
  }

  private void OnNextItemSet(Item item, bool unequipOnFailure)
  {
    IItemIdentifier itemIdentifier = item.ItemIdentifier;
    if (!this.m_ItemSetManager.IsCategoryMember(itemIdentifier.GetItemDefinition(), this.m_ItemSetCategoryIndex))
      return;
    IItemIdentifier equipItemIdentifier = this.m_ItemSetManager.GetEquipItemIdentifier(this.m_ItemSetCategoryIndex, item.SlotID);
    if (itemIdentifier != equipItemIdentifier || !(!this.StartAbility() & unequipOnFailure))
      return;
    this.m_EquipUnequipItemAbility.StartEquipUnequip(-1);
  }

  protected override void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_Inventory.RemoveAllOnDeath)
      return;
    this.m_PrevItemSetIndex = this.m_ItemSetIndex = -1;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_EquipUnequipItemAbility != null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, bool>((object) this.m_GameObject, "OnNextItemSet", new Action<Item, bool>(this.OnNextItemSet));
  }
}
