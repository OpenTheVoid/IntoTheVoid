// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemSetManagerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public abstract class ItemSetManagerBase : MonoBehaviour
{
  [Tooltip("Sepcifies the order that the items can be equipped.")]
  [SerializeField]
  protected CategoryItemSet[] m_CategoryItemSets;
  [NonSerialized]
  protected bool m_Initialized;
  protected GameObject m_GameObject;
  protected InventoryBase m_Inventory;
  protected int[] m_ActiveItemSetIndex;
  protected int[] m_NextItemSetIndex;
  private HashSet<IItemIdentifier> m_CheckedItemIdentifiers = new HashSet<IItemIdentifier>();
  protected Dictionary<IItemCategoryIdentifier, int> m_CategoryIndexMap;

  public CategoryItemSet[] CategoryItemSets
  {
    get => this.m_CategoryItemSets;
    set => this.m_CategoryItemSets = value;
  }

  public int[] ActiveItemSetIndex => this.m_ActiveItemSetIndex;

  public int[] NextItemSetIndex => this.m_NextItemSetIndex;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_GameObject);
    this.Initialize(true);
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item>((object) this.m_GameObject, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
  }

  public abstract void Initialize(bool force);

  public int CategoryToIndex(IItemCategoryIdentifier category)
  {
    int num;
    return category == null || !this.m_CategoryIndexMap.TryGetValue(category, out num) ? -1 : num;
  }

  public int CategoryIDToIndex(uint categoryID)
  {
    for (int index = 0; index < this.m_CategoryItemSets.Length; ++index)
    {
      if ((int) this.m_CategoryItemSets[index].CategoryID == (int) categoryID)
        return index;
    }
    Debug.LogError((object) $"Error: Category with ID {categoryID} cannot be found.");
    return -1;
  }

  public bool IsCategoryMember(ItemDefinitionBase itemDefinition, int categoryIndex)
  {
    return itemDefinition.GetItemCategory() == null || this.IsCategoryMember(itemDefinition.GetItemCategory(), categoryIndex);
  }

  private bool IsCategoryMember(IItemCategoryIdentifier itemCategory, int categoryIndex)
  {
    if (categoryIndex >= this.m_CategoryItemSets.Length)
      return false;
    if (itemCategory == this.m_CategoryItemSets[categoryIndex].ItemCategory)
      return true;
    IReadOnlyList<IItemCategoryIdentifier> directParents = itemCategory.GetDirectParents();
    if (directParents == null)
      return false;
    for (int index = 0; index < ((IReadOnlyCollection<IItemCategoryIdentifier>) directParents).Count; ++index)
    {
      if (this.IsCategoryMember(directParents[index], categoryIndex))
        return true;
    }
    return false;
  }

  public bool IsDefaultItemCategory(ItemDefinitionBase itemDefinition)
  {
    if ((UnityEngine.Object) itemDefinition == (UnityEngine.Object) null)
      return false;
    IItemCategoryIdentifier itemCategory = itemDefinition.GetItemCategory();
    return itemCategory != null && this.IsDefaultItemCategory(itemDefinition, itemCategory);
  }

  private bool IsDefaultItemCategory(
    ItemDefinitionBase itemDefinition,
    IItemCategoryIdentifier itemCategory)
  {
    IReadOnlyList<IItemCategoryIdentifier> directParents = itemCategory.GetDirectParents();
    if (directParents != null)
    {
      for (int index = 0; index < ((IReadOnlyCollection<IItemCategoryIdentifier>) directParents).Count; ++index)
      {
        if (this.IsDefaultItemCategory(itemDefinition, directParents[index]))
          return true;
      }
    }
    int index1 = this.CategoryToIndex(itemCategory);
    if (index1 == -1 || this.m_CategoryItemSets[index1].DefaultItemSetIndex != this.m_ActiveItemSetIndex[index1])
      return false;
    bool flag = false;
    ItemSet itemSet = this.m_CategoryItemSets[index1].ItemSetList[this.m_ActiveItemSetIndex[index1]];
    for (int index2 = 0; index2 < itemSet.Slots.Length; ++index2)
    {
      if (this.IsChildOf(itemDefinition, itemSet.Slots[index2]))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  private void OnAddItem(Item item) => this.AddItem(item, item.ItemDefinition.GetItemCategory());

  private void AddItem(Item item, IItemCategoryIdentifier category)
  {
    if (category == null)
    {
      Debug.LogError((object) "Error: No category has been specified. Ensure the ItemIdentifier has been added to a category.");
    }
    else
    {
      this.AddItemSet(item, category);
      IReadOnlyList<IItemCategoryIdentifier> directParents = category.GetDirectParents();
      if (directParents == null)
        return;
      for (int index = 0; index < ((IReadOnlyCollection<IItemCategoryIdentifier>) directParents).Count; ++index)
        this.AddItem(item, directParents[index]);
    }
  }

  private void AddItemSet(Item item, IItemCategoryIdentifier category)
  {
    int categoryIndex;
    if (category == null || !this.m_CategoryIndexMap.TryGetValue(category, out categoryIndex))
      return;
    bool flag1 = item.UniqueItemSet;
    for (int index1 = 0; index1 < this.m_CategoryItemSets.Length; ++index1)
    {
      List<ItemSet> itemSetList = this.m_CategoryItemSets[index1].ItemSetList;
      for (int index2 = 0; index2 < itemSetList.Count; ++index2)
      {
        if (itemSetList[index2].ItemIdentifiers[item.SlotID] == item.ItemIdentifier)
        {
          flag1 = false;
          break;
        }
        if (itemSetList[index2].ItemIdentifiers[item.SlotID] == null && (UnityEngine.Object) itemSetList[index2].Slots[item.SlotID] == (UnityEngine.Object) item.ItemDefinition)
        {
          itemSetList[index2].ItemIdentifiers[item.SlotID] = item.ItemIdentifier;
          bool flag2 = true;
          for (int index3 = 0; index3 < itemSetList[index2].Slots.Length; ++index3)
          {
            if (index3 != item.SlotID && (UnityEngine.Object) itemSetList[index2].Slots[index3] != (UnityEngine.Object) null)
            {
              flag2 = false;
              break;
            }
          }
          if (flag2)
            flag1 = false;
        }
      }
    }
    if (!flag1)
      return;
    List<ItemSet> itemSetList1 = this.m_CategoryItemSets[categoryIndex].ItemSetList;
    ItemSet itemSet1 = new ItemSet(this.m_Inventory.SlotCount, item.SlotID, item.ItemDefinition, item.ItemIdentifier, string.Empty);
    if ((UnityEngine.Object) item.ItemDefinition.GetParent() != (UnityEngine.Object) null)
    {
      int num = -1;
      for (int index4 = 0; index4 < itemSetList1.Count; ++index4)
      {
        if (this.IsChildOf(item.ItemDefinition, itemSetList1[index4].Slots[item.SlotID]))
        {
          bool flag3 = true;
          for (int index5 = 0; index5 < itemSetList1[index4].Slots.Length; ++index5)
          {
            if (index5 != item.SlotID && (UnityEngine.Object) itemSetList1[index4].Slots[index5] != (UnityEngine.Object) null)
            {
              flag3 = false;
              break;
            }
          }
          if (flag3)
            num = index4 + 1;
        }
        else if (num != -1)
          break;
      }
      int index6 = num != -1 ? num : itemSetList1.Count;
      itemSetList1.Insert(index6, itemSet1);
      if (index6 <= this.m_ActiveItemSetIndex[categoryIndex])
      {
        ++this.m_ActiveItemSetIndex[categoryIndex];
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", categoryIndex, this.m_ActiveItemSetIndex[categoryIndex]);
      }
      for (int index7 = itemSetList1.Count - 1; index7 >= 0; --index7)
      {
        bool flag4 = false;
        if (this.IsChildOf(item.ItemDefinition, itemSetList1[index7].Slots[item.SlotID]))
        {
          for (int index8 = 0; index8 < itemSetList1[index7].Slots.Length; ++index8)
          {
            if (index8 != item.SlotID && (UnityEngine.Object) itemSetList1[index7].Slots[index8] != (UnityEngine.Object) null)
            {
              flag4 = true;
              break;
            }
          }
        }
        if (flag4)
        {
          ItemSet itemSet2 = new ItemSet(itemSetList1[index7]);
          itemSet2.Slots[item.SlotID] = item.ItemDefinition;
          itemSet2.ItemIdentifiers[item.SlotID] = item.ItemIdentifier;
          itemSet2.Initialize(this.m_GameObject, this, this.m_CategoryItemSets[categoryIndex].CategoryID, categoryIndex, index7 + 1);
          itemSetList1.Insert(index7 + 1, itemSet2);
          for (int index9 = index7 + 2; index9 < itemSetList1.Count; ++index9)
            itemSetList1[index9].Index = index9;
          if (index7 + 1 <= this.m_ActiveItemSetIndex[categoryIndex])
          {
            ++this.m_ActiveItemSetIndex[categoryIndex];
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", categoryIndex, this.m_ActiveItemSetIndex[categoryIndex]);
          }
        }
      }
    }
    else
    {
      itemSet1.Initialize(this.m_GameObject, this, this.m_CategoryItemSets[categoryIndex].CategoryID, categoryIndex, itemSetList1.Count);
      itemSetList1.Add(itemSet1);
    }
  }

  private bool IsChildOf(ItemDefinitionBase possibleChild, ItemDefinitionBase possibleParent)
  {
    if ((UnityEngine.Object) possibleChild == (UnityEngine.Object) null || (UnityEngine.Object) possibleParent == (UnityEngine.Object) null)
      return false;
    for (ItemDefinitionBase itemDefinitionBase = possibleChild; (UnityEngine.Object) itemDefinitionBase != (UnityEngine.Object) null; itemDefinitionBase = itemDefinitionBase.GetParent())
    {
      if ((UnityEngine.Object) itemDefinitionBase == (UnityEngine.Object) possibleParent)
        return true;
    }
    return false;
  }

  public void AddItemSet(Item item, ItemSet itemSet, bool defaultItemSet)
  {
    this.AddItemSet(item, itemSet, defaultItemSet, item.ItemDefinition.GetItemCategory());
  }

  private void AddItemSet(
    Item item,
    ItemSet itemSet,
    bool defaultItemSet,
    IItemCategoryIdentifier category)
  {
    IReadOnlyList<IItemCategoryIdentifier> directParents = category.GetDirectParents();
    if (directParents != null)
    {
      for (int index = 0; index < ((IReadOnlyCollection<IItemCategoryIdentifier>) directParents).Count; ++index)
        this.AddItemSet(item, itemSet, defaultItemSet, directParents[index]);
    }
    int categoryIndex;
    if (!this.m_CategoryIndexMap.TryGetValue(category, out categoryIndex))
      return;
    bool flag1 = true;
    List<ItemSet> itemSetList = this.m_CategoryItemSets[categoryIndex].ItemSetList;
    for (int index1 = 0; index1 < itemSetList.Count; ++index1)
    {
      ItemDefinitionBase[] slots = itemSetList[index1].Slots;
      bool flag2 = true;
      for (int index2 = 0; index2 < slots.Length; ++index2)
      {
        if ((UnityEngine.Object) slots[index2] != (UnityEngine.Object) itemSet.Slots[index2])
        {
          flag2 = false;
          break;
        }
      }
      if (flag2)
      {
        flag1 = false;
        break;
      }
    }
    if (!flag1)
      return;
    this.AddItemSet(itemSet, defaultItemSet, categoryIndex);
  }

  public void AddItemSet(
    ItemSet itemSet,
    bool defaultItemSet,
    IItemCategoryIdentifier category,
    bool addParents)
  {
    bool flag1 = false;
    for (int index = 0; index < itemSet.Slots.Length; ++index)
    {
      if ((UnityEngine.Object) itemSet.Slots[index] != (UnityEngine.Object) null)
      {
        flag1 = true;
        break;
      }
    }
    if (!flag1)
      return;
    if (addParents)
    {
      IReadOnlyList<IItemCategoryIdentifier> directParents = category.GetDirectParents();
      if (directParents != null)
      {
        for (int index = 0; index < ((IReadOnlyCollection<IItemCategoryIdentifier>) directParents).Count; ++index)
          this.AddItemSet(itemSet, defaultItemSet, directParents[index], addParents);
      }
    }
    int categoryIndex;
    if (!this.m_CategoryIndexMap.TryGetValue(category, out categoryIndex))
      return;
    List<ItemSet> itemSetList = this.m_CategoryItemSets[categoryIndex].ItemSetList;
    for (int index1 = 0; index1 < itemSetList.Count; ++index1)
    {
      bool flag2 = true;
      for (int index2 = 0; index2 < itemSetList[index1].Slots.Length; ++index2)
      {
        if ((UnityEngine.Object) itemSet.Slots[index2] != (UnityEngine.Object) itemSetList[index1].Slots[index2])
        {
          flag2 = false;
          break;
        }
      }
      if (flag2)
        return;
    }
    this.AddItemSet(itemSet, defaultItemSet, categoryIndex);
  }

  private void AddItemSet(ItemSet itemSet, bool defaultItemSet, int categoryIndex)
  {
    List<ItemSet> itemSetList = this.m_CategoryItemSets[categoryIndex].ItemSetList;
    itemSet = new ItemSet(itemSet);
    itemSetList.Add(itemSet);
    itemSet.Initialize(this.m_GameObject, this, this.m_CategoryItemSets[categoryIndex].CategoryID, categoryIndex, itemSetList.Count - 1);
    if (!defaultItemSet || this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex != -1)
      return;
    this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex = itemSetList.Count - 1;
  }

  public int GetItemSetIndex(Item item, int categoryIndex, bool checkIfValid)
  {
    if (categoryIndex == -1)
      return -1;
    if (this.m_NextItemSetIndex[categoryIndex] != -1 && this.m_CategoryItemSets[categoryIndex].ItemSetList[this.m_NextItemSetIndex[categoryIndex]].ItemIdentifiers[item.SlotID] == item.ItemIdentifier && (!checkIfValid || this.IsItemSetValid(categoryIndex, this.m_NextItemSetIndex[categoryIndex], false)))
      return this.m_NextItemSetIndex[categoryIndex];
    int identifierAmount = this.m_Inventory.GetItemIdentifierAmount(item.ItemIdentifier);
    List<ItemSet> itemSetList = this.m_CategoryItemSets[categoryIndex].ItemSetList;
    int itemSetIndex1 = -1;
    for (int itemSetIndex2 = 0; itemSetIndex2 < itemSetList.Count; ++itemSetIndex2)
    {
      if (itemSetList[itemSetIndex2].ItemIdentifiers[item.SlotID] == item.ItemIdentifier && (!checkIfValid || this.IsItemSetValid(categoryIndex, itemSetIndex2, false)))
      {
        int num = 1;
        for (int index = 0; index < itemSetList[itemSetIndex2].ItemIdentifiers.Length; ++index)
        {
          if (index != item.SlotID && this.IsChildOf(item.ItemDefinition, itemSetList[itemSetIndex2].Slots[index]))
            ++num;
        }
        if (identifierAmount == num)
          return itemSetIndex2;
        if (itemSetIndex1 == -1)
          itemSetIndex1 = itemSetIndex2;
      }
    }
    return itemSetIndex1;
  }

  public int GetDefaultItemSetIndex(int categoryIndex)
  {
    return categoryIndex == -1 ? -1 : this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex;
  }

  public int GetTargetItemSetIndex(int categoryIndex, int allowedMask)
  {
    if (categoryIndex == -1)
      return -1;
    int targetItemSetIndex1 = this.m_ActiveItemSetIndex[categoryIndex];
    if (this.IsItemSetValid(categoryIndex, targetItemSetIndex1, false, allowedMask))
      return targetItemSetIndex1;
    int count = this.m_CategoryItemSets[categoryIndex].ItemSetList.Count;
    int targetItemSetIndex2 = targetItemSetIndex1 - 1;
    if (targetItemSetIndex2 < 0)
      targetItemSetIndex2 = count - 1;
    if (targetItemSetIndex1 != -1 && targetItemSetIndex2 != targetItemSetIndex1 && this.IsItemSetValid(categoryIndex, targetItemSetIndex2, false, allowedMask))
    {
      for (int index = 0; index < this.m_CategoryItemSets[categoryIndex].ItemSetList[targetItemSetIndex2].Slots.Length; ++index)
      {
        ItemDefinitionBase[] slots = this.m_CategoryItemSets[categoryIndex].ItemSetList[targetItemSetIndex2].Slots;
        if ((UnityEngine.Object) this.m_CategoryItemSets[categoryIndex].ItemSetList[targetItemSetIndex1].Slots[index] == (UnityEngine.Object) slots[index] && (UnityEngine.Object) slots[index] != (UnityEngine.Object) null)
          return targetItemSetIndex2;
      }
    }
    if (this.IsItemSetValid(categoryIndex, this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex, false, allowedMask))
      return this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex;
    int num = 0;
    while (num != count)
    {
      ++num;
      targetItemSetIndex1 = (targetItemSetIndex1 + 1) % count;
      if (targetItemSetIndex1 != targetItemSetIndex2 && targetItemSetIndex1 != this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex && this.IsItemSetValid(categoryIndex, targetItemSetIndex1, false, allowedMask))
        return targetItemSetIndex1;
    }
    return -1;
  }

  public bool IsItemSetValid(
    int categoryIndex,
    int itemSetIndex,
    bool checkIfCanSwitchTo,
    int allowedSlotsMask = -1)
  {
    if (itemSetIndex == -1 || itemSetIndex >= this.m_CategoryItemSets[categoryIndex].ItemSetList.Count)
      return false;
    ItemSet itemSet = this.m_CategoryItemSets[categoryIndex].ItemSetList[itemSetIndex];
    if (!itemSet.Enabled || checkIfCanSwitchTo && !itemSet.CanSwitchTo)
      return false;
    int num1 = 0;
    int num2 = 0;
    this.m_CheckedItemIdentifiers.Clear();
    for (int index1 = 0; index1 < itemSet.Slots.Length; ++index1)
    {
      if (!((UnityEngine.Object) itemSet.Slots[index1] == (UnityEngine.Object) null))
      {
        if (itemSet.ItemIdentifiers[index1] == null || allowedSlotsMask != -1 && this.m_CategoryItemSets[categoryIndex].DefaultItemSetIndex != itemSetIndex && !MathUtility.InLayerMask(index1, allowedSlotsMask))
          return false;
        Item obj = this.m_Inventory.GetItem(itemSet.ItemIdentifiers[index1], index1);
        if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
          return false;
        for (int index2 = 0; index2 < obj.ItemActions.Length; ++index2)
        {
          if (obj.ItemActions[index2] is IUsableItem itemAction && !itemAction.CanEquipEmptyItem && itemAction.GetConsumableItemIdentifier() != null && this.m_Inventory.GetItemIdentifierAmount(itemAction.GetConsumableItemIdentifier()) == 0)
            return false;
        }
        ++num1;
        if (!this.m_CheckedItemIdentifiers.Contains(obj.ItemIdentifier))
        {
          num2 += this.m_Inventory.GetItemIdentifierAmount(obj.ItemIdentifier);
          this.m_CheckedItemIdentifiers.Add(obj.ItemIdentifier);
        }
      }
    }
    return num2 >= num1;
  }

  public int NextActiveItemSetIndex(int categoryIndex, int currentItemSetIndex, bool next)
  {
    if (currentItemSetIndex == -1)
      return -1;
    int count = this.m_CategoryItemSets[categoryIndex].ItemSetList.Count;
    if (count <= 1)
      return -1;
    int itemSetIndex = currentItemSetIndex;
    do
    {
      itemSetIndex = (itemSetIndex + (next ? 1 : -1)) % count;
      if (itemSetIndex < 0)
        itemSetIndex = count - 1;
    }
    while (itemSetIndex != currentItemSetIndex && !this.IsItemSetValid(categoryIndex, itemSetIndex, true));
    return itemSetIndex;
  }

  public void UpdateNextItemSet(int categoryIndex, int itemSetIndex)
  {
    int num1 = this.m_NextItemSetIndex[categoryIndex];
    if (num1 == itemSetIndex)
      return;
    int num2 = num1 != -1 ? num1 : this.m_ActiveItemSetIndex[categoryIndex];
    this.m_NextItemSetIndex[categoryIndex] = itemSetIndex;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int>((object) this.m_GameObject, "OnItemSetManagerUpdateNextItemSet", categoryIndex, num2, itemSetIndex);
  }

  public void UpdateActiveItemSet(int categoryIndex, int itemSetIndex)
  {
    int index = this.m_ActiveItemSetIndex[categoryIndex];
    if (index == itemSetIndex)
      return;
    if (this.m_ActiveItemSetIndex[categoryIndex] != -1)
      this.m_CategoryItemSets[categoryIndex].ItemSetList[this.m_ActiveItemSetIndex[categoryIndex]].Active = false;
    this.m_ActiveItemSetIndex[categoryIndex] = itemSetIndex;
    this.m_NextItemSetIndex[categoryIndex] = -1;
    if (itemSetIndex != -1)
      this.m_CategoryItemSets[categoryIndex].ItemSetList[itemSetIndex].Active = true;
    string str = (string) null;
    string state1;
    if (itemSetIndex != -1 && !string.IsNullOrEmpty(state1 = this.m_CategoryItemSets[categoryIndex].ItemSetList[itemSetIndex].State))
    {
      StateManager.SetState(this.m_GameObject, state1, true);
      str = state1;
    }
    string state2;
    if (index != -1 && !string.IsNullOrEmpty(state2 = this.m_CategoryItemSets[categoryIndex].ItemSetList[index].State) && (string.IsNullOrEmpty(str) || state2 != str))
      StateManager.SetState(this.m_GameObject, state2, false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_GameObject, "OnItemSetManagerUpdateItemSet", categoryIndex, itemSetIndex);
  }

  public void SetDefaultItemSet(int categoryIndex)
  {
    int defaultItemSetIndex = this.GetDefaultItemSetIndex(categoryIndex);
    if (!this.IsItemSetValid(categoryIndex, defaultItemSetIndex, false))
      return;
    this.UpdateActiveItemSet(categoryIndex, defaultItemSetIndex);
  }

  public IItemIdentifier GetEquipItemIdentifier(int slot)
  {
    if (slot == -1 || slot >= this.m_Inventory.SlotCount)
      return (IItemIdentifier) null;
    for (int index = 0; index < this.m_CategoryItemSets.Length; ++index)
    {
      if (this.m_ActiveItemSetIndex[index] != -1)
      {
        ItemSet itemSet = this.m_CategoryItemSets[index].ItemSetList[this.m_ActiveItemSetIndex[index]];
        if (itemSet.Enabled && itemSet.ItemIdentifiers[slot] != null)
          return itemSet.ItemIdentifiers[slot];
      }
    }
    return (IItemIdentifier) null;
  }

  public IItemIdentifier GetEquipItemIdentifier(int categoryIndex, int slot)
  {
    if (categoryIndex == -1 || categoryIndex >= this.m_CategoryItemSets.Length || slot == -1 || slot >= this.m_Inventory.SlotCount)
      return (IItemIdentifier) null;
    return this.m_ActiveItemSetIndex[categoryIndex] != -1 ? this.m_CategoryItemSets[categoryIndex].ItemSetList[this.m_ActiveItemSetIndex[categoryIndex]].ItemIdentifiers[slot] : (IItemIdentifier) null;
  }

  public IItemIdentifier GetEquipItemIdentifier(
    int categoryIndex,
    int targetItemSetIndex,
    int slot)
  {
    return categoryIndex == -1 || categoryIndex >= this.m_CategoryItemSets.Length || targetItemSetIndex == -1 || targetItemSetIndex >= this.m_CategoryItemSets[categoryIndex].ItemSetList.Count || slot == -1 || slot >= this.m_Inventory.SlotCount ? (IItemIdentifier) null : this.m_CategoryItemSets[categoryIndex].ItemSetList[targetItemSetIndex].ItemIdentifiers[slot];
  }

  public IItemIdentifier GetNextItemIdentifier(int slot, out int categoryIndex)
  {
    categoryIndex = -1;
    if (slot == -1 || slot >= this.m_Inventory.SlotCount)
      return (IItemIdentifier) null;
    for (int index1 = 0; index1 < this.m_CategoryItemSets.Length; ++index1)
    {
      int index2 = this.m_NextItemSetIndex[index1] != -1 ? this.m_NextItemSetIndex[index1] : this.m_ActiveItemSetIndex[index1];
      if (index2 != -1)
      {
        categoryIndex = index1;
        return this.m_CategoryItemSets[index1].ItemSetList[index2].ItemIdentifiers[slot];
      }
    }
    return (IItemIdentifier) null;
  }

  private void OnDestroy()
  {
    for (int index1 = 0; index1 < this.m_CategoryItemSets.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.m_CategoryItemSets[index1].ItemSetList.Count; ++index2)
        this.m_CategoryItemSets[index1].ItemSetList[index2].OnDestroy();
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item>((object) this.gameObject, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
  }
}
