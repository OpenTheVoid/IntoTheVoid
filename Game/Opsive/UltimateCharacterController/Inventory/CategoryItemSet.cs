// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.CategoryItemSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using Opsive.Shared.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

[Serializable]
public class CategoryItemSet
{
  [Tooltip("The ID of the category.")]
  [SerializeField]
  protected uint m_CategoryID;
  [Tooltip("The name of the category.")]
  [SerializeField]
  protected string m_CategoryName;
  [Tooltip("The index of the ItemSet that should be activated when no other ItemSets are activated.")]
  [SerializeField]
  protected int m_DefaultItemSetIndex = -1;
  [Tooltip("A list of the belonging ItemSets.")]
  [SerializeField]
  protected List<ItemSet> m_ItemSetList;
  private IItemCategoryIdentifier m_ItemCategory;

  public uint CategoryID
  {
    get
    {
      if (RandomID.IsIDEmpty(this.m_CategoryID))
        this.m_CategoryID = RandomID.Generate();
      return this.m_CategoryID;
    }
    set => this.m_CategoryID = value;
  }

  public string CategoryName
  {
    get => this.m_CategoryName;
    set => this.m_CategoryName = value;
  }

  public int DefaultItemSetIndex
  {
    get => this.m_DefaultItemSetIndex;
    set => this.m_DefaultItemSetIndex = value;
  }

  public List<ItemSet> ItemSetList
  {
    get => this.m_ItemSetList;
    set => this.m_ItemSetList = value;
  }

  public IItemCategoryIdentifier ItemCategory
  {
    get => this.m_ItemCategory;
    set => this.m_ItemCategory = value;
  }

  public CategoryItemSet() => this.m_ItemSetList = new List<ItemSet>();

  public CategoryItemSet(
    uint categoryID,
    string categoryName,
    IItemCategoryIdentifier itemCategory)
  {
    this.CategoryID = categoryID;
    this.m_CategoryName = categoryName;
    this.m_ItemCategory = itemCategory;
    this.m_ItemSetList = new List<ItemSet>();
  }
}
