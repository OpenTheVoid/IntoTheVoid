// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.Inventory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public class Inventory : InventoryBase
{
  [Tooltip("Items to load when the Inventory is initially created or on a character respawn.")]
  [FormerlySerializedAs("m_ItemTypeCount")]
  [SerializeField]
  protected ItemDefinitionAmount[] m_DefaultLoadout;
  private Dictionary<IItemIdentifier, Item>[] m_ItemIdentifierMap;
  private Dictionary<IItemIdentifier, int> m_ItemIdentifierAmount = new Dictionary<IItemIdentifier, int>();
  private Item[] m_ActiveItem;

  public ItemDefinitionAmount[] DefaultLoadout
  {
    get => this.m_DefaultLoadout;
    set => this.m_DefaultLoadout = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_ItemIdentifierMap = new Dictionary<IItemIdentifier, Item>[this.m_SlotCount];
    for (int index = 0; index < this.m_SlotCount; ++index)
      this.m_ItemIdentifierMap[index] = new Dictionary<IItemIdentifier, Item>();
    this.m_ActiveItem = new Item[this.m_SlotCount];
  }

  public override void LoadDefaultLoadout()
  {
    if (this.m_DefaultLoadout == null)
      return;
    for (int index = 0; index < this.m_DefaultLoadout.Length; ++index)
      this.Pickup(this.m_DefaultLoadout[index].ItemIdentifier, this.m_DefaultLoadout[index].Amount, -1, true, false);
  }

  protected override bool HasItemInternal(Item item)
  {
    return !((Object) item == (Object) null) && (Object) this.GetItemInternal(item.ItemIdentifier, item.SlotID) != (Object) null;
  }

  protected override bool AddItemInternal(Item item)
  {
    if ((Object) item.ItemDefinition == (Object) null)
    {
      Debug.LogError((object) $"Error: Item {item.gameObject.name} has no ItemDefinition.");
      return false;
    }
    if (this.m_ItemIdentifierMap == null)
    {
      Debug.LogError((object) $"Error: Unable to add {item.gameObject.name} because the inventory component doesn't exist.");
      return false;
    }
    if (item.SlotID >= this.m_ItemIdentifierMap.Length)
    {
      Debug.LogError((object) $"Error: Unable to add {item.gameObject.name} because the slot id is greater than the number of slots that exist in the inventory.");
      return false;
    }
    IItemIdentifier key = item.ItemIdentifier ?? item.ItemDefinition.CreateItemIdentifier();
    if (this.m_ItemIdentifierMap[item.SlotID].ContainsKey(key))
      return false;
    this.m_ItemIdentifierMap[item.SlotID].Add(key, item);
    if (!this.m_ItemIdentifierAmount.ContainsKey(key))
      this.m_ItemIdentifierAmount.Add(key, 0);
    return true;
  }

  protected override bool PickupInternal(IItemIdentifier itemIdentifier, int amount)
  {
    int num;
    if (!this.m_ItemIdentifierAmount.TryGetValue(itemIdentifier, out num))
    {
      if (itemIdentifier is ItemType)
      {
        ItemType itemType = itemIdentifier as ItemType;
        this.m_ItemIdentifierAmount.Add(itemIdentifier, Mathf.Min(amount, itemType.Capacity));
      }
      else
        this.m_ItemIdentifierAmount.Add(itemIdentifier, amount);
    }
    else if (itemIdentifier is ItemType)
    {
      ItemType itemType = itemIdentifier as ItemType;
      if (num == itemType.Capacity)
        return false;
      this.m_ItemIdentifierAmount[itemIdentifier] = Mathf.Clamp(num + amount, 0, itemType.Capacity);
    }
    else
      this.m_ItemIdentifierAmount[itemIdentifier] = num + amount;
    return true;
  }

  protected override Item GetActiveItemInternal(int slotID)
  {
    return slotID < -1 || slotID >= this.m_ItemIdentifierMap.Length ? (Item) null : this.m_ActiveItem[slotID];
  }

  protected override Item GetItemInternal(IItemIdentifier itemIdentifier, int slotID)
  {
    if (itemIdentifier == null || slotID < -1 || slotID >= this.m_ItemIdentifierMap.Length)
      return (Item) null;
    Item obj;
    return this.m_ItemIdentifierMap[slotID].TryGetValue(itemIdentifier, out obj) ? obj : (Item) null;
  }

  protected override Item EquipItemInternal(IItemIdentifier itemIdentifier, int slotID)
  {
    if (itemIdentifier == null || slotID < -1 || slotID >= this.m_ItemIdentifierMap.Length)
      return (Item) null;
    Item obj;
    if (!this.m_ItemIdentifierMap[slotID].TryGetValue(itemIdentifier, out obj))
    {
      Debug.LogError((object) $"Error: Unable to equip item with ItemIdentifier {itemIdentifier}: the itemIdentifier hasn't been added to the inventory.");
      return (Item) null;
    }
    this.m_ActiveItem[slotID] = obj;
    return obj;
  }

  protected override Item UnequipItemInternal(int slotID)
  {
    if (slotID < -1 || slotID >= this.m_ItemIdentifierMap.Length)
      return (Item) null;
    Item obj = this.m_ActiveItem[slotID];
    this.m_ActiveItem[slotID] = (Item) null;
    return obj;
  }

  protected override int GetItemIdentifierAmountInternal(IItemIdentifier itemIdentifier)
  {
    int identifierAmountInternal;
    this.m_ItemIdentifierAmount.TryGetValue(itemIdentifier, out identifierAmountInternal);
    return identifierAmountInternal;
  }

  protected override void AdjustItemIdentifierAmountInternal(
    IItemIdentifier itemIdentifier,
    int amount)
  {
    int num;
    if (!this.m_ItemIdentifierAmount.TryGetValue(itemIdentifier, out num))
      Debug.LogError((object) $"Error: Trying to use item {itemIdentifier} when the ItemIdentifier doesn't exist.");
    else if (itemIdentifier is ItemType)
    {
      ItemType itemType = itemIdentifier as ItemType;
      this.m_ItemIdentifierAmount[itemIdentifier] = Mathf.Clamp(num + amount, 0, itemType.Capacity);
    }
    else
      this.m_ItemIdentifierAmount[itemIdentifier] = num + amount;
  }

  protected override void RemoveItemIdentifierInternal(IItemIdentifier itemIdentifier, int slotID)
  {
    int num;
    if (itemIdentifier == null || !(itemIdentifier is ItemType) || slotID < -1 || slotID >= this.m_ItemIdentifierMap.Length || !this.m_ItemIdentifierAmount.TryGetValue(itemIdentifier, out num))
      return;
    Item obj;
    if (!this.m_ItemIdentifierMap[slotID].TryGetValue(itemIdentifier, out obj))
    {
      this.m_ItemIdentifierAmount[itemIdentifier] = 0;
    }
    else
    {
      ItemType key = itemIdentifier as ItemType;
      this.m_ItemIdentifierAmount[(IItemIdentifier) key] = Mathf.Clamp(obj.FullInventoryDrop ? 0 : num - 1, 0, key.Capacity);
      if (slotID == -1 || !((Object) this.m_ActiveItem[slotID] != (Object) null) || this.m_ActiveItem[slotID].ItemIdentifier != itemIdentifier)
        return;
      this.m_ActiveItem[slotID] = (Item) null;
    }
  }
}
