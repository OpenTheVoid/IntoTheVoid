// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.ItemHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class ItemHandler : MonoBehaviour
{
  private InventoryBase m_Inventory;
  private PlayerInput m_PlayerInput;

  private void Start()
  {
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.gameObject);
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.gameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.gameObject, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
  }

  private void FixedUpdate()
  {
    Vector2 lookVector = this.m_PlayerInput.GetLookVector(false);
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_Inventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && activeItem.IsActive() && activeItem.DominantItem)
        activeItem.Move(lookVector.x, lookVector.y);
    }
    UnityEngineUtility.ClearUpdatedObjects();
  }

  private void OnEquipItem(Item item, int slotID)
  {
    if (!item.IsActive() || !item.DominantItem)
      return;
    UnityEngineUtility.ClearUpdatedObjects();
    item.Move(0.0f, 0.0f);
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.gameObject, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
  }
}
