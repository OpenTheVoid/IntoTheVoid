// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.ToggleEquip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Toggle Item Equip")]
[AllowDuplicateTypes]
public class ToggleEquip : EquipSwitcher
{
  [Tooltip("Should the default ItemSet be toggled upon start?")]
  [SerializeField]
  protected bool m_ToggleDefaultItemSetOnStart;
  private int m_PrevItemSetIndex = -1;
  private bool m_ShouldEquipItem = true;

  public bool ToggleDefaultItemSetOnStart
  {
    get => this.m_ToggleDefaultItemSetOnStart;
    set => this.m_ToggleDefaultItemSetOnStart = value;
  }

  public override void Start()
  {
    if (!this.m_ToggleDefaultItemSetOnStart || this.m_ItemSetManager.ActiveItemSetIndex[this.m_ItemSetCategoryIndex] != -1)
      return;
    this.m_ShouldEquipItem = false;
    this.StartAbility();
  }

  protected override void OnItemSetIndexChange(int itemSetIndex)
  {
    if (!this.Enabled)
      return;
    int defaultItemSetIndex = this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_ItemSetCategoryIndex);
    this.m_ShouldEquipItem = itemSetIndex == defaultItemSetIndex;
    if (itemSetIndex == defaultItemSetIndex)
    {
      if (this.m_ItemSetManager.IsItemSetValid(this.m_ItemSetCategoryIndex, this.m_PrevItemSetIndex, false))
        return;
      this.m_PrevItemSetIndex = -1;
    }
    else
      this.m_PrevItemSetIndex = itemSetIndex;
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_PrevItemSetIndex != -1 && this.m_PrevItemSetIndex != this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_ItemSetCategoryIndex);
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    int defaultItemSetIndex = this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_ItemSetCategoryIndex);
    int itemSetIndex = this.m_ShouldEquipItem ? this.m_PrevItemSetIndex : defaultItemSetIndex;
    this.m_EquipUnequipItemAbility.StartEquipUnequip(itemSetIndex, false, false);
    this.m_ShouldEquipItem = itemSetIndex == defaultItemSetIndex;
    this.StopAbility();
  }

  protected override void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_Inventory.RemoveAllOnDeath)
      return;
    this.m_PrevItemSetIndex = -1;
  }
}
