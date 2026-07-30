// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.EquipPrevious
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Equip Previous Item")]
[AllowDuplicateTypes]
public class EquipPrevious : EquipSwitcher
{
  private int m_PrevItemSetIndex;
  private int m_ItemSetIndex = -1;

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
    this.m_ItemSetIndex = this.m_ItemSetManager.NextActiveItemSetIndex(this.m_ItemSetCategoryIndex, this.m_PrevItemSetIndex, false);
    return this.m_ItemSetIndex != -1 && this.m_ItemSetIndex != this.m_EquipUnequipItemAbility.ActiveItemSetIndex;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_EquipUnequipItemAbility.StartEquipUnequip(this.m_ItemSetIndex);
    this.StopAbility();
  }

  protected override void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_Inventory.RemoveAllOnDeath)
      return;
    this.m_PrevItemSetIndex = this.m_ItemSetIndex = -1;
  }
}
