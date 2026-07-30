// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.ItemSetAbilityBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Inventory;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

public abstract class ItemSetAbilityBase : ItemAbility
{
  [Tooltip("The category that the ability should respond to.")]
  [HideInInspector]
  [SerializeField]
  protected uint m_ItemSetCategoryID;
  protected EquipUnequip m_EquipUnequipItemAbility;
  protected ItemSetManagerBase m_ItemSetManager;
  protected int m_ItemSetCategoryIndex;

  public uint ItemSetCategoryID => this.m_ItemSetCategoryID;

  public int ItemSetCategoryIndex => this.m_ItemSetCategoryIndex;

  public override void Awake()
  {
    base.Awake();
    this.m_ItemSetManager = GameObjectExtensions.GetCachedComponent<ItemSetManagerBase>(this.m_GameObject);
    this.m_ItemSetManager.Initialize(false);
    if (RandomID.IsIDEmpty(this.m_ItemSetCategoryID) && this.m_ItemSetManager.CategoryItemSets.Length != 0)
      this.m_ItemSetCategoryID = this.m_ItemSetManager.CategoryItemSets[0].CategoryID;
    this.m_ItemSetCategoryIndex = this.m_ItemSetManager.CategoryIDToIndex(this.m_ItemSetCategoryID);
    EquipUnequip[] abilities = this.GetAbilities<EquipUnequip>();
    if (abilities == null)
      return;
    for (int index = 0; index < abilities.Length; ++index)
    {
      if ((int) abilities[index].ItemSetCategoryID == (int) this.m_ItemSetCategoryID)
      {
        this.m_EquipUnequipItemAbility = abilities[index];
        break;
      }
    }
  }

  public override bool CanStartAbility()
  {
    return !this.m_CharacterLocomotion.IsAbilityTypeActive<Use>() && !this.m_CharacterLocomotion.IsAbilityTypeActive<Reload>() && base.CanStartAbility();
  }
}
