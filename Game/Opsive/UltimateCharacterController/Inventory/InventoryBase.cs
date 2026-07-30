// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.InventoryBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public abstract class InventoryBase : MonoBehaviour
{
  [Tooltip("Should all of the IItemIdentifier be removed when the character dies?")]
  [SerializeField]
  protected bool m_RemoveAllOnDeath = true;
  [Tooltip("Should the default loadout be loaded when the character respawns?")]
  [SerializeField]
  protected bool m_LoadDefaultLoadoutOnRespawn = true;
  [Tooltip("The name of the state when the inventory is unequipped.")]
  [SerializeField]
  protected string m_UnequippedStateName = "Unequipped";
  [Tooltip("Unity event that is invoked when an item is initially added to the inventory.")]
  [SerializeField]
  protected UnityItemEvent m_OnAddItemEvent;
  [Tooltip("Unity event that is invoked when an IItemIdentifier is picked up.")]
  [SerializeField]
  protected UnityItemIdentifierFloatBoolBoolEvent m_OnPickupItemIdentifierEvent;
  [Tooltip("Unity event that is invoked when an item is picked up.")]
  [SerializeField]
  protected UnityItemFloatBoolBoolEvent m_OnPickupItemEvent;
  [Tooltip("Unity event that is invoked when an item is equipped.")]
  [SerializeField]
  protected UnityItemIntEvent m_OnEquipItemEvent;
  [Tooltip("Unity event that is invoked when an IItemIdentifier is adjusted.")]
  [SerializeField]
  protected UnityItemIdentifierFloatEvent m_OnAdjustItemIdentifierAmountEvent;
  [Tooltip("Unity event that is invoked when an item is unequipped.")]
  [SerializeField]
  protected UnityItemIntEvent m_OnUnequipItemEvent;
  [Tooltip("Unity event that is invoked when an item is removed.")]
  [SerializeField]
  protected UnityItemIntEvent m_OnRemoveItemEvent;
  protected GameObject m_GameObject;
  protected int m_SlotCount = 1;
  private List<Item> m_AllItems = new List<Item>();
  private List<IItemIdentifier> m_AllItemIdentifiers = new List<IItemIdentifier>();

  public bool RemoveAllOnDeath
  {
    get => this.m_RemoveAllOnDeath;
    set => this.m_RemoveAllOnDeath = value;
  }

  public bool LoadDefaultLoadoutOnRespawn
  {
    get => this.m_LoadDefaultLoadoutOnRespawn;
    set => this.m_LoadDefaultLoadoutOnRespawn = value;
  }

  public string UnequippedStateName
  {
    get => this.m_UnequippedStateName;
    set => this.m_UnequippedStateName = value;
  }

  public UnityItemEvent OnAddItemEvent
  {
    get => this.m_OnAddItemEvent;
    set => this.m_OnAddItemEvent = value;
  }

  public UnityItemIdentifierFloatBoolBoolEvent OnPickupItemIdentifierEvent
  {
    get => this.m_OnPickupItemIdentifierEvent;
    set => this.m_OnPickupItemIdentifierEvent = value;
  }

  public UnityItemFloatBoolBoolEvent OnPickupItemEvent
  {
    get => this.m_OnPickupItemEvent;
    set => this.m_OnPickupItemEvent = value;
  }

  public UnityItemIntEvent OnEquipItemEvent
  {
    get => this.m_OnEquipItemEvent;
    set => this.m_OnEquipItemEvent = value;
  }

  public UnityItemIdentifierFloatEvent OnAdjustItemIdentifierAmountEvent
  {
    get => this.m_OnAdjustItemIdentifierAmountEvent;
    set => this.m_OnAdjustItemIdentifierAmountEvent = value;
  }

  public UnityItemIntEvent OnUnequipItemEvent
  {
    get => this.m_OnUnequipItemEvent;
    set => this.m_OnUnequipItemEvent = value;
  }

  public UnityItemIntEvent OnRemoveItemEvent
  {
    get => this.m_OnRemoveItemEvent;
    set => this.m_OnRemoveItemEvent = value;
  }

  public int SlotCount => this.m_SlotCount;

  protected virtual void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.DetermineSlotCount();
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  public void DetermineSlotCount()
  {
    ItemSlot[] componentsInChildren = this.GetComponentsInChildren<ItemSlot>(true);
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (this.m_SlotCount <= componentsInChildren[index].ID)
        this.m_SlotCount = componentsInChildren[index].ID + 1;
    }
  }

  protected virtual void Start()
  {
    this.LoadDefaultLoadout();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterSnapAnimator");
  }

  public abstract void LoadDefaultLoadout();

  public bool HasItem(Item item) => this.HasItemInternal(item);

  protected abstract bool HasItemInternal(Item item);

  public void AddItem(Item item, bool immediateEquip, bool forceEquip)
  {
    if (!this.AddItemInternal(item))
      return;
    this.m_AllItems.Add(item);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Item>((object) this.m_GameObject, "OnInventoryAddItem", item);
    if (this.m_OnAddItemEvent != null)
      this.m_OnAddItemEvent.Invoke(item);
    if (this.GetItemIdentifierAmount(item.ItemIdentifier) <= 0)
      return;
    this.ItemIdentifierPickedUp(item.ItemIdentifier, 1, item.SlotID, immediateEquip, forceEquip);
  }

  protected abstract bool AddItemInternal(Item item);

  public bool Pickup(
    IItemIdentifier itemIdentifier,
    int amount,
    int slotID,
    bool immediatePickup,
    bool forceEquip)
  {
    return this.Pickup(itemIdentifier, amount, slotID, immediatePickup, forceEquip, true);
  }

  public bool Pickup(
    IItemIdentifier itemIdentifier,
    int amount,
    int slotID,
    bool immediatePickup,
    bool forceEquip,
    bool notifyOnPickup)
  {
    if (itemIdentifier == null || !this.enabled || amount == 0)
      return false;
    bool flag = this.PickupInternal(itemIdentifier, amount);
    if (notifyOnPickup)
    {
      if (slotID == -1)
      {
        for (int slotID1 = 0; slotID1 < this.m_SlotCount; ++slotID1)
        {
          if ((UnityEngine.Object) this.GetItem(itemIdentifier, slotID1) != (UnityEngine.Object) null)
          {
            this.ItemIdentifierPickedUp(itemIdentifier, amount, slotID1, immediatePickup, forceEquip);
            slotID = slotID1;
          }
        }
        if (slotID == -1)
          this.ItemIdentifierPickedUp(itemIdentifier, amount, -1, immediatePickup, forceEquip);
      }
      else
        this.ItemIdentifierPickedUp(itemIdentifier, amount, slotID, immediatePickup, forceEquip);
      if (slotID != -1)
      {
        Item obj = this.GetItem(itemIdentifier, slotID);
        if ((UnityEngine.Object) obj != (UnityEngine.Object) null && !this.m_AllItems.Contains(obj))
          this.m_AllItems.Add(obj);
      }
    }
    return flag;
  }

  protected abstract bool PickupInternal(IItemIdentifier itemIdentifier, int amount);

  protected void ItemIdentifierPickedUp(
    IItemIdentifier itemIdentifier,
    int amount,
    int slotID,
    bool immediatePickup,
    bool forceEquip)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<IItemIdentifier, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItemIdentifier", itemIdentifier, amount, immediatePickup, forceEquip);
    if (this.m_OnPickupItemIdentifierEvent != null)
      this.m_OnPickupItemIdentifierEvent.Invoke(itemIdentifier, (float) amount, immediatePickup, forceEquip);
    if (slotID != -1)
    {
      Item obj = this.GetItem(itemIdentifier, slotID);
      if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
      {
        obj.Pickup();
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int, bool, bool>((object) this.m_GameObject, "OnInventoryPickupItem", obj, amount, immediatePickup, forceEquip);
        if (this.m_OnPickupItemEvent != null)
          this.m_OnPickupItemEvent.Invoke(obj, (float) amount, immediatePickup, forceEquip);
      }
    }
    if (this.m_AllItemIdentifiers.Contains(itemIdentifier))
      return;
    this.m_AllItemIdentifiers.Add(itemIdentifier);
  }

  public Item GetActiveItem(int slotID) => this.GetActiveItemInternal(slotID);

  protected abstract Item GetActiveItemInternal(int slotID);

  public Item GetItem(IItemIdentifier itemIdentifier, int slotID)
  {
    return this.GetItemInternal(itemIdentifier, slotID);
  }

  protected abstract Item GetItemInternal(IItemIdentifier itemIdentifier, int slotID);

  public List<Item> GetAllItems() => this.m_AllItems;

  public List<IItemIdentifier> GetAllItemIdentifiers() => this.m_AllItemIdentifiers;

  public void EquipItem(IItemIdentifier itemIdentifier, int slotID, bool immediateEquip)
  {
    if (itemIdentifier == null)
      return;
    Item activeItem = this.GetActiveItem(slotID);
    if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
    {
      if (activeItem.ItemIdentifier == itemIdentifier)
        return;
      this.UnequipItem(slotID);
    }
    Item obj = this.EquipItemInternal(itemIdentifier, slotID);
    if (!((UnityEngine.Object) obj != (UnityEngine.Object) null))
      return;
    obj.Equip(immediateEquip);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnInventoryEquipItem", obj, slotID);
    if (this.m_OnEquipItemEvent != null)
      this.m_OnEquipItemEvent.Invoke(obj, slotID);
    if (string.IsNullOrEmpty(this.m_UnequippedStateName))
      return;
    StateManager.SetState(this.m_GameObject, this.m_UnequippedStateName, false);
  }

  protected abstract Item EquipItemInternal(IItemIdentifier itemIdentifier, int slotID);

  public void UnequipItem(IItemIdentifier itemIdentifier, int slotID)
  {
    Item activeItem = this.GetActiveItem(slotID);
    if ((UnityEngine.Object) activeItem == (UnityEngine.Object) null || activeItem.ItemIdentifier != itemIdentifier)
      return;
    this.UnequipItem(slotID);
  }

  public void UnequipItem(int slotID)
  {
    if ((UnityEngine.Object) this.GetActiveItem(slotID) == (UnityEngine.Object) null)
      return;
    Item obj = this.UnequipItemInternal(slotID);
    if (!((UnityEngine.Object) obj != (UnityEngine.Object) null))
      return;
    obj.Unequip();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", obj, slotID);
    if (this.m_OnUnequipItemEvent != null)
      this.m_OnUnequipItemEvent.Invoke(obj, slotID);
    if (string.IsNullOrEmpty(this.m_UnequippedStateName))
      return;
    bool flag = true;
    for (int slotID1 = 0; slotID1 < this.m_SlotCount; ++slotID1)
    {
      if (slotID1 != slotID && (UnityEngine.Object) this.GetActiveItem(slotID1) != (UnityEngine.Object) null)
        flag = false;
    }
    if (!flag)
      return;
    StateManager.SetState(this.m_GameObject, this.m_UnequippedStateName, true);
  }

  protected abstract Item UnequipItemInternal(int slotID);

  public int GetItemIdentifierAmount(IItemIdentifier itemIdentifier)
  {
    return itemIdentifier == null ? 0 : this.GetItemIdentifierAmountInternal(itemIdentifier);
  }

  protected abstract int GetItemIdentifierAmountInternal(IItemIdentifier itemIdentifier);

  public void AdjustItemIdentifierAmount(IItemIdentifier itemIdentifier, int amount)
  {
    if (itemIdentifier == null || amount == 0)
      return;
    this.AdjustItemIdentifierAmountInternal(itemIdentifier, amount);
    int identifierAmount = this.GetItemIdentifierAmount(itemIdentifier);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<IItemIdentifier, int>((object) this.m_GameObject, "OnInventoryAdjustItemIdentifierAmount", itemIdentifier, identifierAmount);
    if (this.m_OnAdjustItemIdentifierAmountEvent == null)
      return;
    this.m_OnAdjustItemIdentifierAmountEvent.Invoke(itemIdentifier, (float) identifierAmount);
  }

  protected abstract void AdjustItemIdentifierAmountInternal(
    IItemIdentifier itemIdentifier,
    int amount);

  public void RemoveItem(IItemIdentifier itemIdentifier, int slotID, bool drop)
  {
    Item obj = this.GetItem(itemIdentifier, slotID);
    if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
    {
      if (drop)
        obj.Drop(false);
      this.UnequipItem(itemIdentifier, slotID);
      if (!drop)
        obj.Remove();
      if (obj.DropConsumableItems)
      {
        ItemAction[] itemActions = obj.ItemActions;
        if (itemActions != null)
        {
          for (int index = 0; index < itemActions.Length; ++index)
          {
            IItemIdentifier consumableItemIdentifier;
            if (itemActions[index] is IUsableItem usableItem && (consumableItemIdentifier = usableItem.GetConsumableItemIdentifier()) != null)
            {
              usableItem.RemoveConsumableItemIdentifierAmount();
              if (this.GetItemIdentifierAmount(itemIdentifier) == 1)
              {
                this.RemoveItemIdentifierInternal(consumableItemIdentifier, slotID);
                this.m_AllItemIdentifiers.Remove(consumableItemIdentifier);
              }
              this.SendItemIdentifierAdjustmentEvents(consumableItemIdentifier);
            }
          }
        }
      }
      this.m_AllItems.Remove(obj);
    }
    this.RemoveItemIdentifierInternal(itemIdentifier, slotID);
    if (this.GetItemIdentifierAmount(itemIdentifier) == 0)
      this.m_AllItemIdentifiers.Remove(itemIdentifier);
    if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, int>((object) this.m_GameObject, "OnInventoryRemoveItem", obj, slotID);
      if (this.m_OnRemoveItemEvent == null)
        return;
      this.m_OnRemoveItemEvent.Invoke(obj, slotID);
    }
    else
      this.SendItemIdentifierAdjustmentEvents(itemIdentifier);
  }

  private void SendItemIdentifierAdjustmentEvents(IItemIdentifier itemIdentifier)
  {
    int identifierAmount = this.GetItemIdentifierAmount(itemIdentifier);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<IItemIdentifier, int>((object) this.m_GameObject, "OnInventoryAdjustItemIdentifierAmount", itemIdentifier, identifierAmount);
    if (this.m_OnAdjustItemIdentifierAmountEvent != null)
      this.m_OnAdjustItemIdentifierAmountEvent.Invoke(itemIdentifier, (float) identifierAmount);
    if (identifierAmount != 0)
      return;
    this.m_AllItemIdentifiers.Remove(itemIdentifier);
  }

  protected abstract void RemoveItemIdentifierInternal(IItemIdentifier itemIdentifier, int slotID);

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.enabled = false;
    if (!this.m_RemoveAllOnDeath)
      return;
    this.RemoveAllItems();
  }

  public void RemoveAllItems()
  {
    List<Item> allItems = this.GetAllItems();
    for (int index = allItems.Count - 1; index >= 0; --index)
    {
      if (allItems.Count > index)
      {
        IItemIdentifier itemIdentifier = allItems[index].ItemIdentifier;
        int slotId = allItems[index].SlotID;
        while (this.GetItemIdentifierAmount(itemIdentifier) > 0)
          this.RemoveItem(itemIdentifier, slotId, true);
      }
    }
  }

  private void OnRespawn()
  {
    this.enabled = true;
    if (this.m_LoadDefaultLoadoutOnRespawn)
      this.LoadDefaultLoadout();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnInventoryRespawned");
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
