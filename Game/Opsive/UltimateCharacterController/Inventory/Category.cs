// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.Category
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
public class Category : ScriptableObject, IItemCategoryIdentifier
{
  [Tooltip("The ID of the category.")]
  [SerializeField]
  protected uint m_ID;
  private Category[] m_Parents;

  public uint ID
  {
    get
    {
      if (RandomID.IsIDEmpty(this.m_ID))
        this.m_ID = RandomID.Generate();
      return this.m_ID;
    }
    set => this.m_ID = value;
  }

  public Category[] Parents
  {
    set => this.m_Parents = value;
  }

  public IReadOnlyList<IItemCategoryIdentifier> GetDirectParents()
  {
    return (IReadOnlyList<IItemCategoryIdentifier>) this.m_Parents;
  }

  public override string ToString() => this.name;
}
