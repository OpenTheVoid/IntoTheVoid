// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemSetManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public class ItemSetManager : ItemSetManagerBase
{
  [Tooltip("A reference to the ItemCollection that the inventory is using.")]
  [SerializeField]
  protected ItemCollection m_ItemCollection;

  public ItemCollection ItemCollection
  {
    get => this.m_ItemCollection;
    set
    {
      ItemCollection itemCollection = this.m_ItemCollection;
      this.m_ItemCollection = value;
      this.Initialize((UnityEngine.Object) itemCollection != (UnityEngine.Object) this.m_ItemCollection);
    }
  }

  public override void Initialize(bool force)
  {
    if (this.m_Initialized && !force)
      return;
    this.m_Initialized = true;
    if ((UnityEngine.Object) this.m_ItemCollection == (UnityEngine.Object) null)
    {
      this.m_CategoryItemSets = (CategoryItemSet[]) null;
    }
    else
    {
      for (int index = 0; index < this.m_ItemCollection.ItemTypes.Length; ++index)
        this.m_ItemCollection.ItemTypes[index].Initialize(this.m_ItemCollection);
      if (this.m_CategoryItemSets == null || this.m_CategoryItemSets.Length == 0)
      {
        if (this.m_ItemCollection.Categories.Length != 0)
          this.m_CategoryItemSets = new CategoryItemSet[this.m_ItemCollection.Categories.Length];
      }
      else if (this.m_CategoryItemSets.Length != this.m_ItemCollection.Categories.Length)
        Array.Resize<CategoryItemSet>(ref this.m_CategoryItemSets, this.m_ItemCollection.Categories.Length);
      if (this.m_CategoryIndexMap == null)
        this.m_CategoryIndexMap = new Dictionary<IItemCategoryIdentifier, int>();
      else
        this.m_CategoryIndexMap.Clear();
      this.m_ActiveItemSetIndex = new int[this.m_CategoryItemSets.Length];
      this.m_NextItemSetIndex = new int[this.m_ActiveItemSetIndex.Length];
      for (int categoryIndex = 0; categoryIndex < this.m_CategoryItemSets.Length; ++categoryIndex)
      {
        this.m_ActiveItemSetIndex[categoryIndex] = -1;
        this.m_NextItemSetIndex[categoryIndex] = -1;
        if (this.m_CategoryItemSets[categoryIndex] == null)
        {
          this.m_CategoryItemSets[categoryIndex] = new CategoryItemSet(this.m_ItemCollection.Categories[categoryIndex].ID, this.m_ItemCollection.Categories[categoryIndex].name, (IItemCategoryIdentifier) this.m_ItemCollection.Categories[categoryIndex]);
        }
        else
        {
          this.m_CategoryItemSets[categoryIndex].CategoryID = this.m_ItemCollection.Categories[categoryIndex].ID;
          this.m_CategoryItemSets[categoryIndex].CategoryName = this.m_ItemCollection.Categories[categoryIndex].name;
          this.m_CategoryItemSets[categoryIndex].ItemCategory = (IItemCategoryIdentifier) this.m_ItemCollection.Categories[categoryIndex];
        }
        this.m_CategoryIndexMap.Add((IItemCategoryIdentifier) this.m_ItemCollection.GetCategory(this.m_CategoryItemSets[categoryIndex].CategoryID), categoryIndex);
        for (int index = 0; index < this.m_CategoryItemSets[categoryIndex].ItemSetList.Count; ++index)
          this.m_CategoryItemSets[categoryIndex].ItemSetList[index].Initialize(this.gameObject, (ItemSetManagerBase) this, this.m_CategoryItemSets[categoryIndex].CategoryID, categoryIndex, index);
      }
    }
  }
}
