// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.PickupItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Action")]
[DefaultAbilityIndex(11)]
[DefaultObjectDetection(DetectObjectAbilityBase.ObjectDetectionMode.Trigger)]
[DefaultReequipSlots(false)]
public class PickupItem : DetectObjectAbilityBase
{
  [Tooltip("The slot ID to pick up. A value of -1 indicates any slot.")]
  [SerializeField]
  protected int m_SlotID = -1;
  [Tooltip("Specifies a list of ItemIdentifiers that should be picked up. If the list is empty any ItemIdentifier will trigger the animation.")]
  [FormerlySerializedAs("m_PickupItemTypes")]
  [SerializeField]
  protected ItemDefinitionBase[] m_PickupItemDefinitions;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorPickupItem animation event or wait for the specified duration before picking up the item.")]
  [SerializeField]
  protected AnimationEventTrigger m_PickupEvent = new AnimationEventTrigger(true, 0.2f);
  [Tooltip("Specifies if the ability should wait for the OnAnimatorPickupItemComplete animation event or wait for the specified duration before stopping the ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_PickupCompleteEvent = new AnimationEventTrigger(false, 0.4f);
  private ItemPickupBase m_ItemPickup;
  private ItemPickupBase[] m_AvailableItemPickups;
  private int m_AvailablePickupCount;
  private EquipUnequip[] m_EquipUnequipAbilities;
  private ItemSetManagerBase m_ItemSetManager;

  public int SlotID
  {
    get => this.m_SlotID;
    set => this.m_SlotID = value;
  }

  public ItemDefinitionBase[] PickupItemDefinitions
  {
    get => this.m_PickupItemDefinitions;
    set => this.m_PickupItemDefinitions = value;
  }

  public AnimationEventTrigger PickupEvent
  {
    get => this.m_PickupEvent;
    set => this.m_PickupEvent = value;
  }

  public AnimationEventTrigger PickupCompleteEvent
  {
    get => this.m_PickupCompleteEvent;
    set => this.m_PickupCompleteEvent = value;
  }

  public override bool CanReceiveMultipleStarts => true;

  public override bool ImmediateStartItemVerifier => true;

  public override string AbilityMessageText
  {
    get
    {
      string format = this.m_AbilityMessageText;
      if (this.m_AvailablePickupCount > 0)
        format = string.Format(format, (object) this.m_AvailableItemPickups[0].PickupMessageText);
      return format;
    }
    set => base.AbilityMessageText = value;
  }

  public override void Awake()
  {
    base.Awake();
    this.m_AvailableItemPickups = new ItemPickupBase[this.m_MaxTriggerObjectCount];
    this.m_ItemSetManager = GameObjectExtensions.GetCachedComponent<ItemSetManagerBase>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorPickupItem", new Action(this.DoItemPickup));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorPickupItemComplete", new Action(this.PickupComplete));
  }

  public override void Start()
  {
    this.m_EquipUnequipAbilities = this.m_CharacterLocomotion.GetAbilities<EquipUnequip>();
    this.m_AllowEquippedSlotsMask = (1 << this.m_Inventory.SlotCount) - 1;
  }

  public bool CanItemPickup()
  {
    if (this.m_StartType != Ability.AbilityStartType.Automatic)
      return false;
    if (this.m_CharacterLocomotion.IsAbilityTypeActive<Ride>())
      return true;
    for (int index = 0; index < this.m_CharacterLocomotion.ActiveAbilityCount && this.m_CharacterLocomotion.ActiveAbilities[index].Index <= this.Index; ++index)
    {
      if (!this.m_CharacterLocomotion.ActiveAbilities[index].IsConcurrent)
        return true;
    }
    return !this.Enabled;
  }

  protected override bool ValidateObject(GameObject obj, RaycastHit? raycastHit)
  {
    if (!base.ValidateObject(obj, raycastHit))
      return false;
    if (this.m_AvailablePickupCount > 0)
    {
      for (int index = 0; index < this.m_AvailablePickupCount; ++index)
      {
        if ((UnityEngine.Object) obj == (UnityEngine.Object) this.m_AvailableItemPickups[index].gameObject)
          return true;
      }
    }
    ItemPickupBase cachedComponent;
    if (!((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<ItemPickupBase>(obj)) != (UnityEngine.Object) null) || cachedComponent.PickupOnTriggerEnter || cachedComponent.IsDepleted)
      return false;
    if (this.m_AvailableItemPickups.Length == this.m_AvailablePickupCount)
    {
      Debug.LogWarning((object) $"Warning: Unable to pickup {cachedComponent.name}. Ensure the MaxTriggerObject count is at least {(this.m_AvailablePickupCount + 1).ToString()} on the PickupItem ability.");
      return false;
    }
    this.m_AvailableItemPickups[this.m_AvailablePickupCount] = cachedComponent;
    ++this.m_AvailablePickupCount;
    return true;
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_AvailablePickupCount != 0;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    if ((UnityEngine.Object) this.m_ItemPickup != (UnityEngine.Object) null && (UnityEngine.Object) this.m_ItemPickup != (UnityEngine.Object) this.m_AvailableItemPickups[0])
      this.m_ItemPickup.DoItemIdentifierPickup(this.m_GameObject, this.m_Inventory, this.m_SlotID, true, false);
    this.m_ItemPickup = this.m_AvailableItemPickups[0];
    --this.m_AvailablePickupCount;
    for (int index = 0; index < this.m_AvailablePickupCount; ++index)
      this.m_AvailableItemPickups[index] = this.m_AvailableItemPickups[index + 1];
    ItemDefinitionAmount[] definitionAmounts = this.m_ItemPickup.GetItemDefinitionAmounts();
    bool pickupItemIdentifier = false;
    if (this.m_PickupItemDefinitions != null && this.m_PickupItemDefinitions.Length != 0)
    {
      pickupItemIdentifier = true;
      for (int index1 = 0; index1 < this.m_PickupItemDefinitions.Length; ++index1)
      {
        for (int index2 = 0; index2 < definitionAmounts.Length; ++index2)
        {
          if ((UnityEngine.Object) this.m_PickupItemDefinitions[index1] == (UnityEngine.Object) definitionAmounts[index2].ItemIdentifier.GetItemDefinition())
          {
            pickupItemIdentifier = false;
            break;
          }
        }
        if (pickupItemIdentifier)
          break;
      }
    }
    this.m_ItemPickup.DoItemPickup(this.m_GameObject, this.m_Inventory, this.m_SlotID, !pickupItemIdentifier, pickupItemIdentifier);
    if (pickupItemIdentifier)
    {
      this.StopAbility();
    }
    else
    {
      for (int index = 0; index < this.m_EquipUnequipAbilities.Length; ++index)
        this.m_EquipUnequipAbilities[index].WillStartPickup();
      int num = 0;
      for (int index3 = 0; index3 < definitionAmounts.Length; ++index3)
      {
        ItemDefinitionBase itemDefinition = definitionAmounts[index3].ItemDefinition;
        IItemIdentifier itemIdentifier = definitionAmounts[index3].ItemIdentifier;
        for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
        {
          bool flag = false;
          for (int index4 = 0; index4 < this.m_EquipUnequipAbilities.Length; ++index4)
          {
            if (this.m_ItemSetManager.IsCategoryMember(itemDefinition, this.m_EquipUnequipAbilities[index4].ItemSetCategoryIndex) && this.m_EquipUnequipAbilities[index4].ShouldEquip(itemIdentifier, slotID, definitionAmounts[index3].Amount))
            {
              flag = true;
              int setCategoryIndex = this.m_EquipUnequipAbilities[index4].ItemSetCategoryIndex;
              break;
            }
          }
          if (flag)
          {
            Item activeItem = this.m_Inventory.GetActiveItem(slotID);
            if ((UnityEngine.Object) activeItem == (UnityEngine.Object) null || itemIdentifier != activeItem.ItemIdentifier)
            {
              num |= 1 << slotID;
              break;
            }
            break;
          }
        }
      }
      if (num == 0)
      {
        this.m_ItemPickup.DoItemPickup(this.m_GameObject, this.m_Inventory, this.m_SlotID, false, true);
        this.StopAbility();
      }
      else if (this.m_AbilityIndexParameter == -1)
      {
        this.DoItemPickup();
      }
      else
      {
        if (this.m_PickupEvent.WaitForAnimationEvent)
          return;
        SchedulerBase.ScheduleFixed(this.m_PickupEvent.Duration, new Action(this.DoItemPickup));
      }
    }
  }

  private void DoItemPickup()
  {
    if ((UnityEngine.Object) this.m_ItemPickup == (UnityEngine.Object) null)
      return;
    this.m_ItemPickup.DoItemIdentifierPickup(this.m_GameObject, this.m_Inventory, this.m_SlotID, true, true);
    if (this.m_PickupCompleteEvent.WaitForAnimationEvent)
      return;
    SchedulerBase.ScheduleFixed(this.m_PickupCompleteEvent.Duration, new Action(this.PickupComplete));
  }

  private void PickupComplete() => this.StopAbility();

  protected override void AbilityStopped(bool force)
  {
    this.AbilityStopped(force, true);
    this.m_ItemPickup = (ItemPickupBase) null;
  }

  protected override bool TriggerExit(GameObject other)
  {
    if (!base.TriggerExit(other) || this.IsActive)
      return false;
    int num = -1;
    for (int index = 0; index < this.m_AvailablePickupCount; ++index)
    {
      if ((UnityEngine.Object) this.m_AvailableItemPickups[index].gameObject == (UnityEngine.Object) other)
      {
        this.m_AvailableItemPickups[index] = (ItemPickupBase) null;
        num = index;
        break;
      }
    }
    if (num != -1)
    {
      --this.m_AvailablePickupCount;
      for (int index = num; index < this.m_AvailablePickupCount; ++index)
        this.m_AvailableItemPickups[index] = this.m_AvailableItemPickups[index + 1];
    }
    return true;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorPickupItem", new Action(this.DoItemPickup));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorPickupItemComplete", new Action(this.PickupComplete));
  }
}
