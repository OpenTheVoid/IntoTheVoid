// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.Drop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[AllowDuplicateTypes]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Drop")]
[DefaultItemStateIndex(6)]
public class Drop : ItemAbility
{
  [Tooltip("The slot that should be dropped. -1 will drop all of the slots.")]
  [SerializeField]
  protected int m_SlotID = -1;
  [Tooltip("The ItemIdentifiers that cannot be dropped.")]
  [FormerlySerializedAs("m_NoDropItemTypes")]
  [FormerlySerializedAs("m_NoDropItemIdentifiers")]
  [SerializeField]
  protected ItemDefinitionBase[] m_NoDropItemDefinitions;
  [Tooltip("Should the item wait to be dropped until it is unequipped?")]
  [SerializeField]
  protected bool m_WaitForUnequip;
  [Tooltip("Specifies if the item should be dropped when the OnAnimatorDropItem event is received or wait for the specified duration before dropping the item.")]
  [SerializeField]
  protected AnimationEventTrigger m_DropEvent;
  private ItemSetManager m_ItemSetManager;
  private Item[] m_Items;
  private EquipUnequip[] m_EquipUnequipAbilities;

  public int SlotID
  {
    get => this.m_SlotID;
    set => this.m_SlotID = value;
  }

  public ItemDefinitionBase[] NoDropItemDefinitions
  {
    get => this.m_NoDropItemDefinitions;
    set => this.m_NoDropItemDefinitions = value;
  }

  public bool WaitForUnequip
  {
    get => this.m_WaitForUnequip;
    set => this.m_WaitForUnequip = value;
  }

  public AnimationEventTrigger DropEvent
  {
    get => this.m_DropEvent;
    set => this.m_DropEvent = value;
  }

  public override void Awake()
  {
    base.Awake();
    this.m_ItemSetManager = GameObjectExtensions.GetCachedComponent<ItemSetManager>(this.m_GameObject);
    this.m_Items = new Item[this.m_SlotID == -1 ? this.m_Inventory.SlotCount : 1];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorDropItem", new Action(this.DropItem));
    if (!((UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
  }

  public override void Start()
  {
    base.Start();
    this.m_EquipUnequipAbilities = this.m_CharacterLocomotion.GetAbilities<EquipUnequip>();
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
      return false;
    bool flag1 = false;
    if (this.m_SlotID == -1)
    {
      for (int slotID = 0; slotID < this.m_Items.Length; ++slotID)
      {
        this.m_Items[slotID] = this.m_Inventory.GetActiveItem(slotID);
        if (!((UnityEngine.Object) this.m_Items[slotID] == (UnityEngine.Object) null))
        {
          if (this.m_NoDropItemDefinitions != null)
          {
            bool flag2 = false;
            for (int index = 0; index < this.m_NoDropItemDefinitions.Length; ++index)
            {
              if ((UnityEngine.Object) this.m_Items[slotID].ItemIdentifier.GetItemDefinition() == (UnityEngine.Object) this.m_NoDropItemDefinitions[index])
              {
                flag2 = true;
                break;
              }
            }
            if (flag2)
              continue;
          }
          flag1 = true;
        }
      }
    }
    else
    {
      this.m_Items[0] = this.m_Inventory.GetActiveItem(this.m_SlotID);
      bool flag3 = false;
      if (this.m_NoDropItemDefinitions != null)
      {
        for (int index = 0; index < this.m_NoDropItemDefinitions.Length; ++index)
        {
          if (this.m_Items[0].ItemIdentifier.GetItemDefinition() == this.m_NoDropItemDefinitions[index])
          {
            flag3 = true;
            break;
          }
        }
      }
      flag1 = !flag3 && (UnityEngine.Object) this.m_Items[0] != (UnityEngine.Object) null;
    }
    return flag1;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (base.ShouldBlockAbilityStart(startingAbility))
      return true;
    switch (startingAbility)
    {
      case Use _:
      case Reload _:
        return true;
      default:
        return false;
    }
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    switch (activeAbility)
    {
      case Use _:
      case Reload _:
        return true;
      default:
        return false;
    }
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    bool flag = false;
    if ((UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null && this.m_WaitForUnequip)
    {
      for (int index1 = 0; index1 < this.m_Items.Length; ++index1)
      {
        if ((UnityEngine.Object) this.m_Items[index1] != (UnityEngine.Object) null)
        {
          for (int index2 = 0; index2 < this.m_EquipUnequipAbilities.Length; ++index2)
          {
            if (this.m_ItemSetManager.IsCategoryMember(this.m_Items[index1].ItemIdentifier.GetItemDefinition(), this.m_EquipUnequipAbilities[index2].ItemSetCategoryIndex))
            {
              this.m_EquipUnequipAbilities[index2].StartEquipUnequip(this.m_ItemSetManager.GetDefaultItemSetIndex(this.m_EquipUnequipAbilities[index2].ItemSetCategoryIndex));
              flag = true;
            }
          }
        }
      }
    }
    if (flag || this.m_DropEvent.WaitForAnimationEvent)
      return;
    SchedulerBase.ScheduleFixed(this.m_DropEvent.Duration, new Action(this.DropItem));
  }

  private void DropItem()
  {
    if (!this.IsActive)
      return;
    for (int index = 0; index < this.m_Items.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_Items[index] != (UnityEngine.Object) null)
      {
        this.m_Inventory.RemoveItem(this.m_Items[index].ItemIdentifier, this.m_Items[index].SlotID, true);
        this.m_Items[index] = (Item) null;
      }
    }
    this.StopAbility();
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    if (!this.IsActive || (UnityEngine.Object) item != (UnityEngine.Object) this.m_Items[slotID])
      return;
    this.m_Inventory.RemoveItem(this.m_Items[slotID].ItemIdentifier, this.m_Items[slotID].SlotID, true);
    this.m_Items[slotID] = (Item) null;
    bool flag = true;
    for (int index = 0; index < this.m_Items.Length; ++index)
    {
      if ((UnityEngine.Object) this.m_Items[index] != (UnityEngine.Object) null)
        flag = false;
    }
    if (!flag)
      return;
    this.StopAbility();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorDropItem", new Action(this.DropItem));
    if (!((UnityEngine.Object) this.m_ItemSetManager != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
  }
}
