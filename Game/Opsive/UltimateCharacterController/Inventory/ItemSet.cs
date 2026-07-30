// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Inventory.ItemSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Inventory;

[Serializable]
public class ItemSet : StateObject
{
  [Tooltip("The Item Definitions that occupy the inventory slots.")]
  [SerializeField]
  protected ItemDefinitionBase[] m_Slots;
  [Tooltip("The state to change to when the ItemSet is active.")]
  [SerializeField]
  protected string m_State;
  [Tooltip("Is the ItemSet enabled?")]
  [SerializeField]
  protected bool m_Enabled = true;
  [Tooltip("Can the ItemSet be switched to by the EquipNext/EquipPrevious abilities?")]
  [SerializeField]
  protected bool m_CanSwitchTo = true;
  [Tooltip("The ItemSet index that should be activated when the current ItemSet is active and disabled.")]
  [SerializeField]
  protected int m_DisabledIndex = -1;
  private ItemSetManagerBase m_ItemSetManager;
  private EquipUnequip m_EquipUnequip;
  private int m_CategoryIndex;
  private int m_Index;
  private IItemIdentifier[] m_ItemIdentifiers;
  private bool m_Active;
  private bool m_EmptyItemSet;

  [@NonSerialized]
  public ItemDefinitionBase[] Slots
  {
    get => this.m_Slots;
    set => this.m_Slots = value;
  }

  [@NonSerialized]
  public string State
  {
    get => this.m_State;
    set => this.m_State = value;
  }

  public bool Enabled
  {
    get => this.m_Enabled;
    set => this.m_Enabled = value;
  }

  public bool CanSwitchTo
  {
    get => this.m_CanSwitchTo;
    set => this.m_CanSwitchTo = value;
  }

  public int DisabledIndex
  {
    get => this.m_DisabledIndex;
    set => this.m_DisabledIndex = value;
  }

  public IItemIdentifier[] ItemIdentifiers
  {
    get => this.m_ItemIdentifiers;
    set => this.m_ItemIdentifiers = value;
  }

  public int Index
  {
    set => this.m_Index = value;
  }

  public bool Active
  {
    set => this.m_Active = value;
  }

  public ItemSet() => this.m_Enabled = true;

  public ItemSet(ItemSet itemSet)
  {
    this.m_Slots = new ItemDefinitionBase[itemSet.Slots.Length];
    Array.Copy((Array) itemSet.Slots, (Array) this.m_Slots, itemSet.Slots.Length);
    this.m_State = itemSet.State;
    this.m_Enabled = itemSet.Enabled;
    this.m_CanSwitchTo = itemSet.CanSwitchTo;
    this.m_DisabledIndex = itemSet.DisabledIndex;
    this.m_ItemIdentifiers = new IItemIdentifier[itemSet.Slots.Length];
    if (itemSet.ItemIdentifiers != null && itemSet.ItemIdentifiers.Length != 0)
      Array.Copy((Array) itemSet.ItemIdentifiers, (Array) this.m_ItemIdentifiers, itemSet.ItemIdentifiers.Length);
    if (itemSet.States == null || itemSet.States.Length <= 1)
      return;
    this.m_States = new Opsive.UltimateCharacterController.StateSystem.State[itemSet.States.Length];
    Array.Copy((Array) itemSet.States, (Array) this.m_States, itemSet.States.Length);
  }

  public ItemSet(
    int slotCount,
    int slotID,
    ItemDefinitionBase itemDefinition,
    IItemIdentifier itemIdentifier,
    string state)
  {
    this.m_Slots = new ItemDefinitionBase[slotCount];
    this.m_Slots[slotID] = itemDefinition;
    this.m_State = state;
    this.m_Enabled = true;
    this.m_ItemIdentifiers = new IItemIdentifier[slotCount];
    this.m_ItemIdentifiers[slotID] = itemIdentifier;
  }

  public void Initialize(
    GameObject gameObject,
    ItemSetManagerBase itemSetManager,
    uint categoryID,
    int categoryIndex,
    int index)
  {
    if ((UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null)
      return;
    this.Initialize(gameObject);
    this.m_ItemSetManager = itemSetManager;
    EquipUnequip[] abilities = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(gameObject).GetAbilities<EquipUnequip>();
    if (abilities != null)
    {
      for (int index1 = 0; index1 < abilities.Length; ++index1)
      {
        if ((int) abilities[index1].ItemSetCategoryID == (int) categoryID)
        {
          this.m_EquipUnequip = abilities[index1];
          break;
        }
      }
    }
    this.m_CategoryIndex = categoryIndex;
    this.m_Index = index;
    if (this.m_ItemIdentifiers == null)
      this.m_ItemIdentifiers = new IItemIdentifier[this.m_Slots.Length];
    this.m_EmptyItemSet = true;
    for (int index2 = 0; index2 < this.m_Slots.Length; ++index2)
    {
      if ((UnityEngine.Object) this.m_Slots[index2] != (UnityEngine.Object) null)
      {
        this.m_EmptyItemSet = false;
        return;
      }
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_ItemSetManager.gameObject, "OnItemSetManagerUpdateItemSet", new Action<int, int>(this.OnUpdateItemSet));
  }

  public override void StateChange()
  {
    base.StateChange();
    if (this.m_Active)
    {
      if (this.m_Enabled)
      {
        int num = this.m_EquipUnequip.IsActive ? this.m_EquipUnequip.ActiveItemSetIndex : this.m_ItemSetManager.ActiveItemSetIndex[this.m_CategoryIndex];
        if (num != -1 && num != this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_CategoryIndex) || num == this.m_Index)
          return;
        this.m_EquipUnequip.StartEquipUnequip(this.m_Index);
      }
      else if (this.m_DisabledIndex == -1)
      {
        int defaultItemSetIndex = this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_CategoryIndex);
        if (this.m_Index == defaultItemSetIndex || !this.m_ItemSetManager.IsItemSetValid(this.m_CategoryIndex, defaultItemSetIndex, false))
          this.m_EquipUnequip.StartEquipUnequip(-1);
        else
          this.m_EquipUnequip.StartEquipUnequip(defaultItemSetIndex);
      }
      else if (this.m_ItemSetManager.IsItemSetValid(this.m_CategoryIndex, this.m_DisabledIndex, false))
        this.m_EquipUnequip.StartEquipUnequip(this.m_DisabledIndex);
      else
        this.m_EquipUnequip.StartEquipUnequip(-1);
    }
    else
    {
      if (!this.m_Enabled || !this.m_EmptyItemSet && !this.m_ItemSetManager.IsItemSetValid(this.m_CategoryIndex, this.m_Index, false) || (this.m_EquipUnequip.IsActive ? this.m_EquipUnequip.ActiveItemSetIndex : this.m_ItemSetManager.ActiveItemSetIndex[this.m_CategoryIndex]) != -1)
        return;
      this.m_EquipUnequip.StartEquipUnequip(this.m_Index);
    }
  }

  private void OnUpdateItemSet(int categoryIndex, int itemSetIndex)
  {
    if (categoryIndex == this.m_CategoryIndex || !this.m_Enabled || this.m_ItemSetManager.ActiveItemSetIndex[this.m_CategoryIndex] != -1 || this.m_EquipUnequip.IsActive)
      return;
    this.m_EquipUnequip.StartEquipUnequip(this.m_Index);
  }

  public void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_ItemSetManager == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_ItemSetManager.gameObject, "OnItemSetManagerUpdateItemSet", new Action<int, int>(this.OnUpdateItemSet));
  }
}
