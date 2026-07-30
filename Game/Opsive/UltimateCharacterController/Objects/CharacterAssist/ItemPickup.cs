// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.ItemPickup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Inventory;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class ItemPickup : ItemPickupBase
{
  [Tooltip("An array of ItemIdentifiers to be picked up.")]
  [FormerlySerializedAs("m_ItemTypeCounts")]
  [SerializeField]
  protected ItemDefinitionAmount[] m_ItemDefinitionAmounts;

  public override ItemDefinitionAmount[] GetItemDefinitionAmounts() => this.m_ItemDefinitionAmounts;

  public override void SetItemDefinitionAmounts(ItemDefinitionAmount[] itemDefinitionAmounts)
  {
    this.m_ItemDefinitionAmounts = itemDefinitionAmounts;
  }

  protected override bool DoItemIdentifierPickupInternal(
    GameObject character,
    InventoryBase inventory,
    int slotID,
    bool immediatePickup,
    bool forceEquip)
  {
    bool flag = false;
    if (this.m_ItemDefinitionAmounts != null)
    {
      for (int index = 0; index < this.m_ItemDefinitionAmounts.Length; ++index)
      {
        if (inventory.Pickup(this.m_ItemDefinitionAmounts[index].ItemIdentifier, this.m_ItemDefinitionAmounts[index].Amount, slotID, immediatePickup, forceEquip))
          flag = true;
      }
    }
    return flag;
  }
}
