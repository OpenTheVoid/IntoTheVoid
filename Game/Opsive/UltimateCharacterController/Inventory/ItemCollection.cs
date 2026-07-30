// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemCollection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

public class ItemCollection : ScriptableObject
{
  [Tooltip("An array of all of the possible Categories.")]
  [SerializeField]
  protected Category[] m_Categories;
  [Tooltip("An array of all of the possible ItemTypes.")]
  [SerializeField]
  protected ItemType[] m_ItemTypes;

  public Category[] Categories
  {
    get => this.m_Categories;
    set => this.m_Categories = value;
  }

  public ItemType[] ItemTypes
  {
    get => this.m_ItemTypes;
    set => this.m_ItemTypes = value;
  }

  public Category GetCategory(uint id)
  {
    if (this.m_Categories == null)
      return (Category) null;
    for (int index = 0; index < this.m_Categories.Length; ++index)
    {
      if ((Object) this.m_Categories[index] == (Object) null)
        Debug.LogError((object) $"The category at index {index} doesn't exist. Ensure the new categories have been created within the Item Type Manager.");
      else if ((int) this.m_Categories[index].ID == (int) id)
        return this.m_Categories[index];
    }
    return (Category) null;
  }
}
