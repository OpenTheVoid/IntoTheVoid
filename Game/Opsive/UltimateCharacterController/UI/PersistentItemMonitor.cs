// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.PersistentItemMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using System;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class PersistentItemMonitor : ItemMonitor
{
  [Tooltip("The ItemDefinition that the UI should monitor.")]
  [FormerlySerializedAs("m_ItemType")]
  [SerializeField]
  protected ItemDefinitionBase m_ItemDefinition;
  [Tooltip("Should the UI only be shown when the item is unequipped?")]
  [SerializeField]
  protected bool m_AlwaysVisible = true;
  [Tooltip("Should the UI still be shown when the character dies?")]
  [SerializeField]
  protected bool m_VisibleOnDeath = true;
  private GameObject m_GameObject;
  private IItemIdentifier m_ItemIdentifier;
  private bool m_Alive = true;

  public ItemDefinitionBase ItemDefinition
  {
    get => this.m_ItemDefinition;
    set => this.m_ItemDefinition = value;
  }

  public bool AlwaysVisible
  {
    get => this.m_AlwaysVisible;
    set => this.m_AlwaysVisible = value;
  }

  public bool VisibleOnDeath
  {
    get => this.m_VisibleOnDeath;
    set => this.m_VisibleOnDeath = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_PrimaryCount.text = "0";
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null || (UnityEngine.Object) this.m_CharacterInventory == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
  }

  protected override void OnPickupItemIdentifier(
    IItemIdentifier itemIdentifier,
    int amount,
    bool immediatePickup,
    bool forceEquip)
  {
    if ((UnityEngine.Object) itemIdentifier.GetItemDefinition() != (UnityEngine.Object) this.m_ItemDefinition)
      return;
    this.m_ItemIdentifier = itemIdentifier;
    if (!this.m_AlwaysVisible && !this.ShowCount())
      return;
    this.m_PrimaryCount.text = this.m_CharacterInventory.GetItemIdentifierAmount(itemIdentifier).ToString();
    this.m_GameObject.SetActive(this.m_ShowUI);
  }

  private bool ShowCount()
  {
    bool flag1 = true;
    bool flag2 = false;
    for (int slotID = 0; slotID < this.m_CharacterInventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_CharacterInventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem == (UnityEngine.Object) null)
        flag1 = false;
      else if (this.ItemIdentifierMatch(activeItem))
      {
        flag2 = !activeItem.DominantItem;
        if (!flag2)
        {
          flag1 = true;
          break;
        }
      }
    }
    return !flag1 | flag2;
  }

  private void OnEquipItem(Item item, int slotID)
  {
    this.UpdateActiveState(!item.DominantItem && this.ItemIdentifierMatch(item));
  }

  protected override void OnUpdateDominantItem(Item item, bool dominantItem)
  {
    if (this.m_CharacterInventory.GetItemIdentifierAmount(item.ItemIdentifier) == 0)
      return;
    this.UpdateActiveState(!item.DominantItem && this.ItemIdentifierMatch(item));
  }

  private void UpdateActiveState(bool forceActive)
  {
    bool flag = this.m_ShowUI && (this.m_VisibleOnDeath || this.m_Alive) && (this.m_AlwaysVisible | forceActive || this.ShowCount());
    this.m_GameObject.SetActive(flag);
    if (!flag)
      return;
    this.m_PrimaryCount.text = this.m_CharacterInventory.GetItemIdentifierAmount(this.m_ItemIdentifier).ToString();
  }

  private bool ItemIdentifierMatch(Item item)
  {
    if ((UnityEngine.Object) item.ItemIdentifier.GetItemDefinition() == (UnityEngine.Object) this.m_ItemDefinition)
      return true;
    foreach (ItemAction itemAction in item.ItemActions)
    {
      if (itemAction is IUsableItem usableItem)
      {
        IItemIdentifier consumableItemIdentifier = usableItem.GetConsumableItemIdentifier();
        if (consumableItemIdentifier != null && (UnityEngine.Object) consumableItemIdentifier.GetItemDefinition() == (UnityEngine.Object) this.m_ItemDefinition)
          return true;
      }
    }
    return false;
  }

  protected override void OnUseConsumableItemIdentifier(
    Item item,
    IItemIdentifier itemIdentifier,
    int amount)
  {
    if ((UnityEngine.Object) itemIdentifier.GetItemDefinition() != (UnityEngine.Object) this.m_ItemDefinition)
      return;
    this.m_PrimaryCount.text = amount.ToString();
  }

  protected override void OnAdjustItemIdentifierAmount(IItemIdentifier itemIdentifier, int amount)
  {
    if ((UnityEngine.Object) itemIdentifier.GetItemDefinition() != (UnityEngine.Object) this.m_ItemDefinition)
      return;
    this.m_PrimaryCount.text = amount.ToString();
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_Alive = false;
    this.UpdateActiveState(false);
  }

  private void OnRespawn()
  {
    this.m_Alive = true;
    this.UpdateActiveState(false);
  }

  protected override bool CanShowUI()
  {
    if (!base.CanShowUI() || !this.m_VisibleOnDeath && !this.m_Alive)
      return false;
    return this.m_AlwaysVisible || this.ShowCount();
  }
}
