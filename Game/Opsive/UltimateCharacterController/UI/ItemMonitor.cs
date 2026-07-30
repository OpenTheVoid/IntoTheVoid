// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.ItemMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public abstract class ItemMonitor : CharacterMonitor
{
  [Tooltip("A reference to the text used for primary ItemType count.")]
  [SerializeField]
  protected Text m_PrimaryCount;
  protected InventoryBase m_CharacterInventory;

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_Character, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, bool>((object) this.m_Character, "OnItemUpdateDominantItem", new Action<Item, bool>(this.OnUpdateDominantItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, IItemIdentifier, int>((object) this.m_Character, "OnItemUseConsumableItemIdentifier", new Action<Item, IItemIdentifier, int>(this.OnUseConsumableItemIdentifier));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<IItemIdentifier, int>((object) this.m_Character, "OnInventoryAdjustItemIdentifierAmount", new Action<IItemIdentifier, int>(this.OnAdjustItemIdentifierAmount));
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    this.m_CharacterInventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_Character);
    if ((UnityEngine.Object) this.m_CharacterInventory == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<IItemIdentifier, int, bool, bool>((object) this.m_Character, "OnInventoryPickupItemIdentifier", new Action<IItemIdentifier, int, bool, bool>(this.OnPickupItemIdentifier));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, bool>((object) this.m_Character, "OnItemUpdateDominantItem", new Action<Item, bool>(this.OnUpdateDominantItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, IItemIdentifier, int>((object) this.m_Character, "OnItemUseConsumableItemIdentifier", new Action<Item, IItemIdentifier, int>(this.OnUseConsumableItemIdentifier));
    Opsive.Shared.Events.EventHandler.RegisterEvent<IItemIdentifier, int>((object) this.m_Character, "OnInventoryAdjustItemIdentifierAmount", new Action<IItemIdentifier, int>(this.OnAdjustItemIdentifierAmount));
  }

  protected virtual void OnPickupItemIdentifier(
    IItemIdentifier itemIdentifier,
    int amount,
    bool immediatePickup,
    bool forceEquip)
  {
  }

  protected virtual void OnUpdateDominantItem(Item item, bool dominantItem)
  {
  }

  protected virtual void OnUseConsumableItemIdentifier(
    Item item,
    IItemIdentifier itemIdentifier,
    int amount)
  {
  }

  protected virtual void OnAdjustItemIdentifierAmount(IItemIdentifier itemIdentifier, int amount)
  {
  }
}
