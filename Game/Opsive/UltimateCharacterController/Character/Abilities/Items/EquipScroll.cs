// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.EquipScroll
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.Axis)]
[DefaultInputName("Mouse ScrollWheel")]
[AllowDuplicateTypes]
public class EquipScroll : ItemSetAbilityBase
{
  [Tooltip("The sensitivity for switching between items. The higher the value the faster the scroll wheel has to scroll in order to switch items.")]
  [SerializeField]
  protected float m_ScrollSensitivity = 0.1f;
  private int m_ScrollItemSetIndex = -1;

  public float ScrollSensitivity
  {
    get => this.m_ScrollSensitivity;
    set => this.m_ScrollSensitivity = value;
  }

  public override void Awake()
  {
    base.Awake();
    if (this.m_EquipUnequipItemAbility != null)
      return;
    Debug.LogError((object) $"Error: The EquipUnequip ItemAbility with the category ID {this.m_ItemSetCategoryID} must be added to the character.");
    this.Enabled = false;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || (double) Mathf.Abs(this.InputAxisValue) < (double) this.m_ScrollSensitivity)
      return false;
    this.m_ScrollItemSetIndex = this.m_ItemSetManager.NextActiveItemSetIndex(this.m_ItemSetCategoryIndex, this.m_EquipUnequipItemAbility.ActiveItemSetIndex, (double) this.InputAxisValue > 0.0);
    return this.m_ScrollItemSetIndex != -1 && this.m_ScrollItemSetIndex != this.m_EquipUnequipItemAbility.ActiveItemSetIndex;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_EquipUnequipItemAbility.StartEquipUnequip(this.m_ScrollItemSetIndex);
    this.StopAbility();
  }
}
