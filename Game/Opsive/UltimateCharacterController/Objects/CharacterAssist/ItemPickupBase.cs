// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.ItemPickupBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public abstract class ItemPickupBase : ObjectPickup
{
  [Tooltip("An array of items and ItemSets to pick up.")]
  [SerializeField]
  protected ItemPickupBase.PickupSet[] m_ItemPickupSet;
  [Tooltip("Should the object be picked up even if the inventory cannot hold any more of the ItemIdentifier?")]
  [SerializeField]
  protected bool m_AlwaysPickup;
  private bool m_PickedUp;

  public ItemPickupBase.PickupSet[] ItemPickupSet
  {
    get => this.m_ItemPickupSet;
    set => this.m_ItemPickupSet = value;
  }

  public bool AlwaysPickup
  {
    get => this.m_AlwaysPickup;
    set => this.m_AlwaysPickup = value;
  }

  protected override void Awake()
  {
    base.Awake();
    if (this.m_ItemPickupSet == null)
      return;
    for (int index = 0; index < this.m_ItemPickupSet.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_ItemPickupSet[index].Item != (UnityEngine.Object) null && (UnityEngine.Object) this.m_ItemPickupSet[index].Item.GetComponent<Item>() == (UnityEngine.Object) null)
        Debug.LogError((object) $"Error: {this.m_ItemPickupSet[index].Item.name} doesn't contain the Item component.");
    }
  }

  public override void TriggerEnter(GameObject other) => this.TriggerEnter(other, -1);

  public void TriggerEnter(GameObject other, int slotID)
  {
    InventoryBase cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<InventoryBase>(other);
    if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null || !cachedParentComponent.enabled)
      return;
    CharacterLayerManager cachedComponent = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(cachedParentComponent.gameObject);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null || !MathUtility.InLayerMask(other.gameObject.layer, (int) cachedComponent.CharacterLayer))
      return;
    this.TryItemPickup(cachedParentComponent, slotID);
  }

  private void TryItemPickup(InventoryBase inventory, int slotID)
  {
    if (this.m_PickupOnTriggerEnter)
    {
      this.DoItemPickup(inventory.gameObject, inventory, slotID, false, true);
    }
    else
    {
      UltimateCharacterLocomotion cachedComponent = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(inventory.gameObject);
      if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
        return;
      PickupItem ability = cachedComponent.GetAbility<PickupItem>();
      if (ability == null || !ability.CanItemPickup())
        return;
      this.DoItemPickup(inventory.gameObject, inventory, slotID, false, true);
    }
  }

  public void DoItemPickup(
    GameObject character,
    InventoryBase inventory,
    int slotID,
    bool immediatePickup,
    bool pickupItemIdentifier)
  {
    if (this.m_ItemPickupSet != null && this.m_ItemPickupSet.Length != 0)
    {
      if ((UnityEngine.Object) character.GetComponentInChildren<ItemPlacement>(true) == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: ItemPlacement doesn't exist under the character {character.name}.");
        return;
      }
      for (int index1 = 0; index1 < this.m_ItemPickupSet.Length; ++index1)
      {
        if ((UnityEngine.Object) this.m_ItemPickupSet[index1].Item == (UnityEngine.Object) null)
        {
          ItemSetManagerBase cachedComponent = GameObjectExtensions.GetCachedComponent<ItemSetManagerBase>(character);
          if (!((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null))
          {
            IItemCategoryIdentifier category = (IItemCategoryIdentifier) null;
            bool addParents = true;
            if (this.m_ItemPickupSet[index1].CategoryID == 0U)
            {
              for (int index2 = 0; index2 < this.m_ItemPickupSet[index1].ItemSet.Slots.Length; ++index2)
              {
                ItemDefinitionBase slot = this.m_ItemPickupSet[index1].ItemSet.Slots[index2];
                if ((UnityEngine.Object) slot != (UnityEngine.Object) null)
                  category = slot.GetItemCategory();
              }
            }
            else if (cachedComponent.CategoryItemSets != null)
            {
              for (int index3 = 0; index3 < cachedComponent.CategoryItemSets.Length; ++index3)
              {
                if ((int) cachedComponent.CategoryItemSets[index3].CategoryID == (int) this.m_ItemPickupSet[index1].CategoryID)
                {
                  category = cachedComponent.CategoryItemSets[index3].ItemCategory;
                  addParents = false;
                  break;
                }
              }
            }
            if (category != null)
              cachedComponent.AddItemSet(this.m_ItemPickupSet[index1].ItemSet, this.m_ItemPickupSet[index1].Default, category, addParents);
          }
        }
        else if (slotID == -1 || slotID < this.m_ItemPickupSet[index1].ItemSet.Slots.Length && !((UnityEngine.Object) this.m_ItemPickupSet[index1].ItemSet.Slots[slotID] == (UnityEngine.Object) null))
        {
          Item cachedComponent1 = GameObjectExtensions.GetCachedComponent<Item>(this.m_ItemPickupSet[index1].Item);
          if (!inventory.HasItem(cachedComponent1))
          {
            Item obj = Item.SpawnItem(character, cachedComponent1);
            if (this.m_ItemPickupSet[index1].ItemSet != null)
            {
              ItemSetManager cachedComponent2 = GameObjectExtensions.GetCachedComponent<ItemSetManager>(character);
              if ((UnityEngine.Object) cachedComponent2 != (UnityEngine.Object) null)
              {
                this.m_ItemPickupSet[index1].ItemSet.ItemIdentifiers = new IItemIdentifier[this.m_ItemPickupSet[index1].ItemSet.Slots.Length];
                this.m_ItemPickupSet[index1].ItemSet.ItemIdentifiers[obj.SlotID] = obj.ItemIdentifier;
                cachedComponent2.AddItemSet(obj, this.m_ItemPickupSet[index1].ItemSet, this.m_ItemPickupSet[index1].Default);
              }
            }
            inventory.AddItem(obj, false, false);
          }
        }
      }
    }
    this.m_PickedUp = this.m_AlwaysPickup;
    if (pickupItemIdentifier)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnWillEquipItem));
      if (this.DoItemIdentifierPickup(character, inventory, slotID, immediatePickup, true))
        this.m_PickedUp = true;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnWillEquipItem));
    }
    else
      this.m_PickedUp = true;
    if (!this.m_PickedUp)
      return;
    this.ObjectPickedUp(character);
  }

  public abstract ItemDefinitionAmount[] GetItemDefinitionAmounts();

  public abstract void SetItemDefinitionAmounts(ItemDefinitionAmount[] itemDefinitionAmounts);

  public bool DoItemIdentifierPickup(
    GameObject character,
    InventoryBase inventory,
    int slotID,
    bool immediatePickup,
    bool forceEquip)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) character, "OnItemPickupStartPickup");
    int num = this.DoItemIdentifierPickupInternal(character, inventory, slotID, immediatePickup, forceEquip) ? 1 : 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) character, "OnItemPickupStopPickup");
    return num != 0;
  }

  protected abstract bool DoItemIdentifierPickupInternal(
    GameObject character,
    InventoryBase inventory,
    int slotID,
    bool immediatePickup,
    bool forceEquip);

  private void OnWillEquipItem(Item item, int slotID) => this.m_PickedUp = true;

  [Serializable]
  public class PickupSet
  {
    [Tooltip("The item prefab that can be picked up.")]
    [SerializeField]
    protected GameObject m_Item;
    [Tooltip("The ID of the category that the ItemSet should be added to.")]
    [SerializeField]
    protected uint m_CategoryID;
    [Tooltip("The ItemSet to load when the item is picked up.")]
    [SerializeField]
    protected ItemSet m_ItemSet;
    [Tooltip("Is the ItemSet the default ItemSet within the category?")]
    [SerializeField]
    protected bool m_Default;

    public GameObject Item
    {
      get => this.m_Item;
      set => this.m_Item = value;
    }

    public uint CategoryID
    {
      get => this.m_CategoryID;
      set => this.m_CategoryID = value;
    }

    public ItemSet ItemSet
    {
      get => this.m_ItemSet;
      set => this.m_ItemSet = value;
    }

    public bool Default
    {
      get => this.m_Default;
      set => this.m_Default = value;
    }

    public PickupSet() => this.m_ItemSet = new ItemSet();
  }
}
