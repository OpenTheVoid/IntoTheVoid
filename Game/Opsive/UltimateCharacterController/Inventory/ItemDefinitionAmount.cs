// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemDefinitionAmount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using System;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

[Serializable]
public class ItemDefinitionAmount
{
  [Tooltip("The type of item.")]
  [FormerlySerializedAs("m_ItemType")]
  [SerializeField]
  protected ItemDefinitionBase m_ItemDefinition;
  [Tooltip("The number of ItemIdentifier units to pickup.")]
  [FormerlySerializedAs("m_Count")]
  [SerializeField]
  protected int m_Amount = 1;
  private IItemIdentifier m_ItemIdentifier;

  public ItemDefinitionBase ItemDefinition
  {
    get => this.m_ItemDefinition;
    set => this.m_ItemDefinition = value;
  }

  public int Amount
  {
    get => this.m_Amount;
    set => this.m_Amount = value;
  }

  public IItemIdentifier ItemIdentifier
  {
    get
    {
      if (Application.isPlaying && this.m_ItemIdentifier == null)
        this.m_ItemIdentifier = this.m_ItemDefinition.CreateItemIdentifier();
      return this.m_ItemIdentifier;
    }
  }

  public ItemDefinitionAmount()
  {
  }

  public ItemDefinitionAmount(ItemDefinitionBase itemDefinition, int amount)
  {
    this.Initialize(itemDefinition, amount);
  }

  public void Initialize(ItemDefinitionBase itemDefinition, int amount)
  {
    this.m_ItemDefinition = itemDefinition;
    this.m_Amount = amount;
  }
}
