// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.SlotItemMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class SlotItemMonitor : ItemMonitor
{
  [SerializeField]
  protected GameObject m_CountParent;
  [Tooltip("A reference to the text used for the usable item loaded count.")]
  [SerializeField]
  protected Text m_LoadedCount;
  [Tooltip("A reference to the text used for the usable item unloaded count.")]
  [SerializeField]
  protected Text m_UnloadedCount;
  [Tooltip("The ID that UI represents.")]
  [SerializeField]
  protected int m_ID;
  [Tooltip("A reference to the image used for the item's icon.")]
  [SerializeField]
  protected Image m_ItemIcon;
  [Tooltip("The action ID that the UI represents.")]
  [SerializeField]
  protected int m_ItemActionID;
  private GameObject m_GameObject;
  private RectTransform m_ItemRectTransform;
  private Item m_EquippedItem;
  private IItemIdentifier m_ConsumableItemIdentifier;

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    if ((UnityEngine.Object) this.m_ItemIcon == (UnityEngine.Object) null)
      this.m_ItemIcon = this.GetComponent<Image>();
    this.m_ItemRectTransform = this.m_ItemIcon.GetComponent<RectTransform>();
    this.m_ItemIcon.sprite = (Sprite) null;
    this.m_GameObject.SetActive(false);
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnEquipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
      this.ResetMonitor();
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null || (UnityEngine.Object) this.m_CharacterInventory == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
    for (int slotID = 0; slotID < this.m_CharacterInventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_CharacterInventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
        this.OnEquipItem(activeItem, slotID);
    }
  }

  protected override void OnPickupItemIdentifier(
    IItemIdentifier itemIdentifier,
    int amount,
    bool immediatePickup,
    bool forceEquip)
  {
    if (itemIdentifier != this.m_ConsumableItemIdentifier)
      return;
    string str = this.m_CharacterInventory.GetItemIdentifierAmount(this.m_ConsumableItemIdentifier).ToString();
    if (this.m_PrimaryCount.enabled)
      this.m_PrimaryCount.text = str;
    else
      this.m_UnloadedCount.text = str;
  }

  private void OnEquipItem(Item item, int slotID)
  {
    if (!item.DominantItem || item.UIMonitorID != this.m_ID)
      return;
    this.m_EquippedItem = item;
    this.m_ItemIcon.sprite = item.Icon;
    UnityEngineUtility.SizeSprite(this.m_ItemIcon.sprite, this.m_ItemRectTransform);
    this.m_GameObject.SetActive(this.m_ShowUI && (UnityEngine.Object) this.m_ItemIcon.sprite != (UnityEngine.Object) null);
    ItemAction itemAction = (ItemAction) null;
    if (this.m_ItemActionID < item.ItemActions.Length)
      itemAction = item.ItemActions[this.m_ItemActionID];
    if (itemAction is IUsableItem)
    {
      IUsableItem usableItem = itemAction as IUsableItem;
      if ((this.m_ConsumableItemIdentifier = usableItem.GetConsumableItemIdentifier()) != null)
      {
        if (usableItem.GetConsumableItemIdentifierAmount() != -1)
        {
          this.m_LoadedCount.text = usableItem.GetConsumableItemIdentifierAmount().ToString();
          this.m_UnloadedCount.text = this.m_CharacterInventory.GetItemIdentifierAmount(usableItem.GetConsumableItemIdentifier()).ToString();
          this.m_LoadedCount.enabled = this.m_UnloadedCount.enabled = true;
          this.m_PrimaryCount.enabled = false;
        }
        else
        {
          this.m_PrimaryCount.text = this.m_CharacterInventory.GetItemIdentifierAmount(usableItem.GetConsumableItemIdentifier()).ToString();
          this.m_PrimaryCount.enabled = true;
          this.m_LoadedCount.enabled = this.m_UnloadedCount.enabled = false;
        }
        if (!((UnityEngine.Object) this.m_CountParent != (UnityEngine.Object) null))
          return;
        this.m_CountParent.SetActive(true);
      }
      else
        this.DisableCountText();
    }
    else
      this.DisableCountText();
  }

  private void DisableCountText()
  {
    if ((UnityEngine.Object) this.m_CountParent != (UnityEngine.Object) null)
      this.m_CountParent.SetActive(false);
    if ((UnityEngine.Object) this.m_PrimaryCount != (UnityEngine.Object) null)
      this.m_PrimaryCount.enabled = false;
    if ((UnityEngine.Object) this.m_LoadedCount != (UnityEngine.Object) null)
      this.m_LoadedCount.enabled = false;
    if (!((UnityEngine.Object) this.m_UnloadedCount != (UnityEngine.Object) null))
      return;
    this.m_UnloadedCount.enabled = false;
  }

  protected override void OnUpdateDominantItem(Item item, bool dominantItem)
  {
    if ((UnityEngine.Object) this.m_EquippedItem != (UnityEngine.Object) null && (UnityEngine.Object) item != (UnityEngine.Object) this.m_EquippedItem || this.m_CharacterInventory.GetItemIdentifierAmount(item.ItemIdentifier) == 0 || (UnityEngine.Object) this.m_CharacterInventory.GetActiveItem(item.SlotID) != (UnityEngine.Object) item)
      return;
    if (item.DominantItem)
      this.OnEquipItem(item, item.SlotID);
    else
      this.ResetMonitor();
  }

  protected override void OnUseConsumableItemIdentifier(
    Item item,
    IItemIdentifier itemIdentifier,
    int amount)
  {
    if (item.UIMonitorID != this.m_ID || itemIdentifier != this.m_ConsumableItemIdentifier)
      return;
    this.m_LoadedCount.text = amount.ToString();
  }

  protected override void OnAdjustItemIdentifierAmount(IItemIdentifier itemIdentifier, int amount)
  {
    if (itemIdentifier != this.m_ConsumableItemIdentifier)
      return;
    if (this.m_PrimaryCount.enabled)
      this.m_PrimaryCount.text = amount.ToString();
    else
      this.m_UnloadedCount.text = amount.ToString();
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    Item activeItem;
    if (!item.DominantItem || item.UIMonitorID != this.m_ID || (UnityEngine.Object) (activeItem = this.m_CharacterInventory.GetActiveItem(slotID)) != (UnityEngine.Object) null && activeItem.DominantItem && (UnityEngine.Object) activeItem != (UnityEngine.Object) item)
      return;
    this.ResetMonitor();
  }

  protected override bool CanShowUI()
  {
    return base.CanShowUI() && (UnityEngine.Object) this.m_EquippedItem != (UnityEngine.Object) null && (UnityEngine.Object) this.m_ItemIcon.sprite != (UnityEngine.Object) null;
  }

  private void ResetMonitor()
  {
    this.m_EquippedItem = (Item) null;
    this.m_ConsumableItemIdentifier = (IItemIdentifier) null;
    this.m_GameObject.SetActive(false);
  }
}
