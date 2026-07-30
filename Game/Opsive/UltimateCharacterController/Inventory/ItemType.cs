// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public class ItemType : ItemDefinitionBase, IItemIdentifier
{
  [Tooltip("The unique ID of the object within the collection.")]
  [SerializeField]
  protected uint m_ID;
  [Tooltip("The ID of the categories that the ItemType belongs to.")]
  [SerializeField]
  protected uint[] m_CategoryIDs = new uint[0];
  [Tooltip("Describes what the ItemType represents.")]
  [SerializeField]
  protected string m_Description;
  [Tooltip("The maximum number of ItemTypes the character can hold.")]
  [SerializeField]
  protected int m_Capacity = int.MaxValue;
  private IItemCategoryIdentifier m_Category;

  public uint ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }

  public uint[] CategoryIDs
  {
    get => this.m_CategoryIDs;
    set => this.m_CategoryIDs = value;
  }

  public string Description
  {
    get => this.m_Description;
    set => this.m_Description = value;
  }

  public int Capacity
  {
    get => this.m_Capacity;
    set => this.m_Capacity = value;
  }

  public override IItemIdentifier CreateItemIdentifier() => (IItemIdentifier) this;

  public void Initialize(ItemCollection itemCollection)
  {
    if (this.CategoryIDs == null || this.CategoryIDs.Length == 0)
      return;
    if (this.CategoryIDs.Length > 1)
    {
      Category[] categoryArray = new Category[this.CategoryIDs.Length];
      for (int index = 0; index < this.CategoryIDs.Length; ++index)
        categoryArray[index] = itemCollection.GetCategory(this.CategoryIDs[index]);
      Category instance = ScriptableObject.CreateInstance<Category>();
      instance.hideFlags = HideFlags.HideAndDontSave;
      instance.Parents = categoryArray;
      this.m_Category = (IItemCategoryIdentifier) instance;
    }
    else
      this.m_Category = (IItemCategoryIdentifier) itemCollection.GetCategory(this.CategoryIDs[0]);
  }

  public override ItemDefinitionBase GetParent() => (ItemDefinitionBase) null;

  public override IItemCategoryIdentifier GetItemCategory() => this.m_Category;

  public ItemDefinitionBase GetItemDefinition() => (ItemDefinitionBase) this;

  public virtual string ToString() => ((Object) this).name;
}
