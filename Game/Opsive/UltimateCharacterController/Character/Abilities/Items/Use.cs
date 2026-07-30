// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.Use
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultInputName("Fire1")]
[DefaultItemStateIndex(2)]
[DefaultState("Use")]
[AllowDuplicateTypes]
public class Use : ItemAbility
{
  [Tooltip("The slot that should be used. -1 will use all of the slots.")]
  [SerializeField]
  protected int m_SlotID = -1;
  [Tooltip("The ID of the ItemAction component that can be used.")]
  [SerializeField]
  protected int m_ActionID;
  [Tooltip("Should the ability rotate the character to face the look source target?")]
  [SerializeField]
  protected bool m_RotateTowardsLookSourceTarget = true;
  private ILookSource m_LookSource;
  protected IUsableItem[] m_UsableItems;
  private PlayerInput m_PlayerInput;
  private bool[] m_WaitForUseEvent;
  private bool[] m_CanStopAbility;
  private bool[] m_WaitForUseCompleteEvent;
  private bool[] m_UseCompleted;
  private Item m_FaceTargetItem;
  private ScheduledEventBase[] m_UseEvent;
  private ScheduledEventBase[] m_CanStopEvent;
  private bool m_Started;

  public int SlotID
  {
    get => this.m_SlotID;
    set
    {
      if (this.m_SlotID == value)
        return;
      this.UnregisterSlotEvents(this.m_SlotID);
      this.m_SlotID = value;
      this.RegisterSlotEvents(this.m_SlotID);
    }
  }

  public int ActionID
  {
    get => this.m_ActionID;
    set => this.m_ActionID = value;
  }

  public bool RotateTowardsLookSourceTarget
  {
    get => this.m_RotateTowardsLookSourceTarget;
    set => this.m_RotateTowardsLookSourceTarget = value;
  }

  public IUsableItem[] UsableItems => this.m_UsableItems;

  public Item FaceTargetItem => this.m_FaceTargetItem;

  public override bool CanReceiveMultipleStarts => true;

  public override void Awake()
  {
    base.Awake();
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.m_GameObject);
    int length = this.m_SlotID == -1 ? this.m_Inventory.SlotCount : 1;
    this.m_UsableItems = new IUsableItem[length];
    this.m_WaitForUseEvent = new bool[length];
    this.m_CanStopAbility = new bool[length];
    this.m_WaitForUseCompleteEvent = new bool[length];
    this.m_UseCompleted = new bool[length];
    this.m_UseEvent = new ScheduledEventBase[length];
    this.m_CanStopEvent = new ScheduledEventBase[length];
    for (int index = 0; index < length; ++index)
    {
      this.m_WaitForUseEvent[index] = false;
      this.m_UseCompleted[index] = true;
    }
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUse", new Action(this.OnItemUse));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseComplete", new Action(this.OnItemUseComplete));
    Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    this.RegisterSlotEvents(this.m_SlotID);
  }

  private void RegisterSlotEvents(int slotID)
  {
    if (!Application.isPlaying)
      return;
    switch (slotID)
    {
      case -1:
        break;
      case 0:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseFirstSlot", new Action(this.OnItemUseFirstSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteFirstSlot", new Action(this.OnItemUseCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseSecondSlot", new Action(this.OnItemUseSecondSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteSecondSlot", new Action(this.OnItemUseCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseThirdSlot", new Action(this.OnItemUseThirdSlot));
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteThirdSlot", new Action(this.OnItemUseCompleteThirdSlot));
        break;
      default:
        Debug.LogError((object) ("Error: The Use ability does not listen to slot " + this.m_SlotID.ToString()));
        break;
    }
  }

  private void UnregisterSlotEvents(int slotID)
  {
    if (!Application.isPlaying)
      return;
    switch (slotID)
    {
      case 0:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseFirstSlot", new Action(this.OnItemUseFirstSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteFirstSlot", new Action(this.OnItemUseCompleteFirstSlot));
        break;
      case 1:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseSecondSlot", new Action(this.OnItemUseSecondSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteSecondSlot", new Action(this.OnItemUseCompleteSecondSlot));
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseThirdSlot", new Action(this.OnItemUseThirdSlot));
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseCompleteThirdSlot", new Action(this.OnItemUseCompleteThirdSlot));
        break;
    }
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public override int GetItemStateIndex(int slotID)
  {
    if (this.m_SlotID == -1)
    {
      if (this.m_UsableItems[slotID] != null)
        return this.m_ItemStateIndex;
    }
    else if (this.m_SlotID == slotID && this.m_UsableItems[0] != null)
      return this.m_ItemStateIndex;
    return -1;
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    if (this.m_SlotID == -1)
    {
      if (this.m_UsableItems[slotID] != null)
        return this.m_UsableItems[slotID].GetItemSubstateIndex();
    }
    else if (this.m_SlotID == slotID && this.m_UsableItems[0] != null)
      return this.m_UsableItems[0].GetItemSubstateIndex();
    return -1;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || (UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null && this.m_PlayerInput.IsPointerOverUI() || this.m_LookSource == null)
      return false;
    bool flag = false;
    if (this.m_SlotID == -1)
    {
      for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
      {
        Item activeItem = this.m_Inventory.GetActiveItem(slotID);
        if (!((UnityEngine.Object) activeItem == (UnityEngine.Object) null))
        {
          ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
          if (!((UnityEngine.Object) itemAction == (UnityEngine.Object) null))
          {
            this.m_UsableItems[slotID] = itemAction as IUsableItem;
            if (this.m_UsableItems[slotID] != null)
            {
              if (this.m_UseCompleted[slotID] && !this.m_CanStopAbility[slotID] && this.m_UsableItems[slotID].IsItemInUse() && this.m_UsableItems[slotID].CanStopItemUse())
                this.m_UsableItems[slotID].StopItemUse();
              if (this.m_UsableItems[slotID].CanUseItem((ItemAbility) this, UsableItem.UseAbilityState.Start))
                flag = true;
            }
          }
        }
      }
    }
    else
    {
      Item activeItem = this.m_Inventory.GetActiveItem(this.m_SlotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
      {
        ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
        if ((UnityEngine.Object) itemAction != (UnityEngine.Object) null)
        {
          this.m_UsableItems[0] = itemAction as IUsableItem;
          if (this.m_UsableItems[0] != null)
          {
            if (this.m_UseCompleted[0] && !this.m_CanStopAbility[0] && this.m_UsableItems[0].IsItemInUse() && this.m_UsableItems[0].CanStopItemUse())
              this.m_UsableItems[0].StopItemUse();
            if (this.m_UsableItems[0].CanUseItem((ItemAbility) this, UsableItem.UseAbilityState.Start))
              flag = true;
          }
        }
      }
    }
    return flag;
  }

  public bool UsesItemActionType(System.Type itemActionType)
  {
    if (this.m_SlotID == -1)
    {
      for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
      {
        Item activeItem = this.m_Inventory.GetActiveItem(slotID);
        if (!((UnityEngine.Object) activeItem == (UnityEngine.Object) null))
        {
          ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
          if ((UnityEngine.Object) itemAction == (UnityEngine.Object) null)
            return false;
          if (itemAction.GetType().IsAssignableFrom(itemActionType))
            return true;
        }
      }
    }
    else
    {
      Item activeItem = this.m_Inventory.GetActiveItem(this.m_SlotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
      {
        ItemAction itemAction = activeItem.GetItemAction(this.m_ActionID);
        return !((UnityEngine.Object) itemAction == (UnityEngine.Object) null) && itemAction.GetType().IsAssignableFrom(itemActionType);
      }
    }
    return false;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (base.ShouldBlockAbilityStart(startingAbility))
      return true;
    if (startingAbility is Use && startingAbility != this)
    {
      Use use = startingAbility as Use;
      for (int index1 = 0; index1 < this.m_UsableItems.Length; ++index1)
      {
        if (this.m_UsableItems[index1] != null)
        {
          for (int index2 = 0; index2 < use.UsableItems.Length; ++index2)
          {
            IUsableItem usableItem = use.UsableItems[index2];
          }
        }
      }
    }
    if (startingAbility is Reload && startingAbility.InputIndex != -1)
    {
      bool flag1 = false;
      for (int index = 0; index < this.m_UsableItems.Length; ++index)
      {
        if (this.m_UsableItems[index] != null && !this.m_UseCompleted[index])
        {
          flag1 = true;
          break;
        }
      }
      if (!flag1)
        return false;
      Reload reloadAbility = startingAbility as Reload;
      this.StopItemReload(reloadAbility);
      bool flag2 = true;
      for (int index = 0; index < reloadAbility.ReloadableItems.Length; ++index)
      {
        if (reloadAbility.ReloadableItems[index] != null)
          flag2 = false;
      }
      return flag2;
    }
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
    {
      if (this.m_UsableItems[index] != null && !this.m_UsableItems[index].CanStartAbility(startingAbility))
        return true;
    }
    return false;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    switch (activeAbility)
    {
      case EquipUnequip _:
        return true;
      case Reload _:
        this.StopItemReload(activeAbility as Reload);
        break;
    }
    return base.ShouldStopActiveAbility(activeAbility);
  }

  private void StopItemReload(Reload reloadAbility)
  {
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
    {
      if (this.m_UsableItems[index] != null)
      {
        for (int slotID = 0; slotID < reloadAbility.ReloadableItems.Length; ++slotID)
        {
          if (reloadAbility.ReloadableItems[slotID] != null && (UnityEngine.Object) this.m_UsableItems[index].Item == (UnityEngine.Object) reloadAbility.ReloadableItems[slotID].Item)
            reloadAbility.StopItemReload(slotID);
        }
      }
    }
  }

  protected override void AbilityStarted()
  {
    bool enableAttributeModifier = true;
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
    {
      if (enableAttributeModifier && this.m_UsableItems[index] != null && this.m_UsableItems[index] is ShootableWeapon)
      {
        enableAttributeModifier = false;
        break;
      }
    }
    this.AbilityStarted(enableAttributeModifier);
    this.m_FaceTargetItem = (Item) null;
    bool flag1 = false;
    for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
    {
      if (this.m_UsableItems[slotID] == null)
      {
        this.m_CanStopAbility[slotID] = true;
      }
      else
      {
        this.m_UsableItems[slotID].StartItemUse((ItemAbility) this);
        if (!this.m_UsableItems[slotID].IsItemInUse())
        {
          this.m_CanStopAbility[slotID] = true;
        }
        else
        {
          flag1 = true;
          this.m_WaitForUseEvent[slotID] = true;
          this.m_WaitForUseCompleteEvent[slotID] = false;
          this.m_UseCompleted[slotID] = false;
          this.ResetCanStopEvent(slotID);
          if (this.m_UsableItems[slotID].ForceRootMotionPosition)
            this.m_CharacterLocomotion.ForceRootMotionPosition = true;
          if (this.m_UsableItems[slotID].ForceRootMotionRotation)
            this.m_CharacterLocomotion.ForceRootMotionRotation = true;
          if (this.m_UsableItems[slotID].FaceTarget && !this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true))
            this.m_FaceTargetItem = this.m_UsableItems[slotID].Item;
          this.ScheduleUseEvent(slotID);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<IUsableItem, bool>((object) this.m_GameObject, "OnItemStartUse", this.m_UsableItems[slotID], true);
        }
      }
    }
    if (flag1 && !this.m_Started)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", true, this);
      this.m_Started = true;
    }
    else
    {
      if (flag1)
        return;
      bool flag2 = true;
      for (int index = 0; index < this.m_UseCompleted.Length; ++index)
      {
        if (this.m_UsableItems[index] != null && (!this.m_UseCompleted[index] || !this.m_CanStopAbility[index]))
        {
          flag2 = false;
          break;
        }
      }
      if (!flag2)
        return;
      this.StopAbility();
    }
  }

  private void ResetCanStopEvent(int slotID)
  {
    if (this.m_UsableItems[slotID] != null && (double) this.m_UsableItems[slotID].StopUseAbilityDelay == 0.0)
    {
      this.m_CanStopAbility[slotID] = true;
    }
    else
    {
      this.m_CanStopAbility[slotID] = this.m_StopType == Ability.AbilityStopType.Manual;
      if (this.m_CanStopEvent[slotID] == null)
        return;
      SchedulerBase.Cancel(this.m_CanStopEvent[slotID]);
      this.m_CanStopEvent[slotID] = (ScheduledEventBase) null;
    }
  }

  private void ScheduleUseEvent(int slotID)
  {
    if (this.m_UseEvent[slotID] != null)
      SchedulerBase.Cancel(this.m_UseEvent[slotID]);
    if (this.m_UsableItems[slotID].UseEvent.WaitForAnimationEvent)
      return;
    this.m_UseEvent[slotID] = SchedulerBase.ScheduleFixed<int>(this.m_UsableItems[slotID].UseEvent.Duration, new Action<int>(this.UseItem), slotID);
  }

  private void OnItemUse()
  {
    for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
    {
      if (this.m_UsableItems[slotID] != null)
        this.UseItem(slotID);
    }
  }

  private void OnItemUseFirstSlot() => this.UseItem(0);

  private void OnItemUseSecondSlot() => this.UseItem(1);

  private void OnItemUseThirdSlot() => this.UseItem(2);

  private void UseItem(int slotID)
  {
    if (this.m_UsableItems[slotID] == null)
      return;
    this.m_WaitForUseEvent[slotID] = false;
  }

  public override void Update()
  {
  }

  public override void LateUpdate()
  {
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
    {
      if (this.m_UsableItems[index] != null)
      {
        this.m_UsableItems[index].UseItemUpdate();
        if ((this.InputIndex == -1 || this.m_CanStopEvent[index] == null || !this.m_UsableItems[index].CanStopItemUse()) && !this.m_WaitForUseEvent[index] && this.m_UsableItems[index].CanUseItem((ItemAbility) this, UsableItem.UseAbilityState.Update))
        {
          this.m_UsableItems[index].UseItem();
          if (this.m_UsableItems[index] is ShootableWeapon && this.m_AttributeModifier != null)
            this.m_AttributeModifier.EnableModifier(true);
          if (!this.IsActive)
            return;
          if (this.m_UsableItems[index] != null)
          {
            this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
            if ((double) this.m_UsableItems[index].StopUseAbilityDelay > 0.0)
            {
              this.ResetCanStopEvent(index);
              this.m_CanStopEvent[index] = SchedulerBase.ScheduleFixed<int>(this.m_UsableItems[index].StopUseAbilityDelay, new Action<int>(this.AbilityCanStop), index);
            }
            else
              this.m_CanStopAbility[index] = true;
            if (!this.m_UsableItems[index].IsItemUsePending())
              this.ScheduleCompleteEvent(index, true);
          }
        }
      }
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
  }

  protected void ScheduleCompleteEvent(int index, bool scheduleEvent)
  {
    this.m_WaitForUseCompleteEvent[index] = true;
    if (!scheduleEvent)
      return;
    if (this.m_UseEvent[index] != null)
      SchedulerBase.Cancel(this.m_UseEvent[index]);
    if (this.m_UsableItems[index].UseCompleteEvent.WaitForAnimationEvent)
      return;
    this.m_UseEvent[index] = SchedulerBase.ScheduleFixed<int>(this.m_UsableItems[index].UseCompleteEvent.Duration, new Action<int>(this.UseCompleteItem), index);
  }

  private void AbilityCanStop(int slotID)
  {
    this.m_CanStopAbility[slotID] = true;
    this.m_CanStopEvent[slotID] = (ScheduledEventBase) null;
    bool flag = true;
    for (int index = 0; index < this.m_UseCompleted.Length; ++index)
    {
      if (!this.m_UseCompleted[index])
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.StopAbility();
  }

  public override void UpdateRotation()
  {
    if ((UnityEngine.Object) this.m_FaceTargetItem == (UnityEngine.Object) null || this.m_LookSource == null || !this.m_RotateTowardsLookSourceTarget)
      return;
    Vector3 direction = this.m_LookSource.LookDirection(this.m_LookSource.LookPosition(), true, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, false);
    Quaternion rotation1 = this.m_Transform.rotation * Quaternion.Euler(this.m_CharacterLocomotion.DeltaRotation);
    Quaternion rotation2 = rotation1;
    Quaternion quaternion = Quaternion.LookRotation(MathUtility.TransformDirection(MathUtility.InverseTransformDirection(direction, rotation2) with
    {
      y = 0.0f
    }, rotation1), rotation1 * Vector3.up);
    this.m_CharacterLocomotion.DeltaRotation = (Quaternion.Inverse(this.m_Transform.rotation) * quaternion).eulerAngles;
  }

  private void OnItemUseComplete()
  {
    for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
    {
      if (this.m_UsableItems[slotID] != null)
        this.UseCompleteItem(slotID);
    }
  }

  private void OnItemUseCompleteFirstSlot() => this.UseCompleteItem(0);

  private void OnItemUseCompleteSecondSlot() => this.UseCompleteItem(1);

  private void OnItemUseCompleteThirdSlot() => this.UseCompleteItem(2);

  protected virtual void UseCompleteItem(int slotID)
  {
    if (this.m_UsableItems[slotID] == null || !this.m_WaitForUseCompleteEvent[slotID])
      return;
    this.m_WaitForUseCompleteEvent[slotID] = false;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    this.m_UseCompleted[slotID] = true;
    this.m_UsableItems[slotID].ItemUseComplete();
    bool flag = true;
    for (int index = 0; index < this.m_UseCompleted.Length; ++index)
    {
      if (this.m_UsableItems[index] != null && (!this.m_UseCompleted[index] || !this.m_CanStopAbility[index]))
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.StopAbility();
  }

  public override bool CanStopAbility()
  {
    for (int index = 0; index < this.m_UsableItems.Length; ++index)
    {
      if (this.m_UsableItems[index] != null && this.m_UsableItems[index].IsItemInUse())
      {
        this.m_UsableItems[index].TryStopItemUse();
        if (!this.m_UsableItems[index].CanStopItemUse())
          return false;
        if (!this.m_UseCompleted[index])
        {
          if (this.m_UseEvent[index] == null || !this.m_UseEvent[index].Active)
            this.ScheduleCompleteEvent(index, true);
          return false;
        }
      }
      if (!this.m_CanStopAbility[index] && !this.m_CharacterLocomotion.IsAbilityTypeActive<Reload>())
        return false;
    }
    return true;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
    {
      if (this.m_UsableItems[slotID] != null)
      {
        if (this.m_UsableItems[slotID].ForceRootMotionPosition)
          this.m_CharacterLocomotion.ForceRootMotionPosition = false;
        if (this.m_UsableItems[slotID].ForceRootMotionRotation)
          this.m_CharacterLocomotion.ForceRootMotionRotation = false;
        this.m_UsableItems[slotID].StopItemUse();
        Opsive.Shared.Events.EventHandler.ExecuteEvent<IUsableItem, bool>((object) this.m_GameObject, "OnItemStartUse", this.m_UsableItems[slotID], false);
        this.m_UsableItems[slotID] = (IUsableItem) null;
        this.m_UseCompleted[slotID] = true;
        if (this.m_UseEvent[slotID] != null)
        {
          SchedulerBase.Cancel(this.m_UseEvent[slotID]);
          this.m_UseEvent[slotID] = (ScheduledEventBase) null;
        }
        this.ResetCanStopEvent(slotID);
      }
    }
    this.m_Started = false;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", false, this);
  }

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    if (!(itemAbility is Reload))
      return;
    if (!active && this.InputIndex != -1 && (UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null)
    {
      Ability.AbilityStartType startType = this.m_StartType;
      if (startType == Ability.AbilityStartType.ButtonDown)
        this.m_StartType = Ability.AbilityStartType.ButtonDownContinuous;
      if (this.CanInputStartAbility(this.m_PlayerInput))
      {
        if (this.IsActive)
        {
          for (int slotID = 0; slotID < this.m_UsableItems.Length; ++slotID)
          {
            if (this.m_UsableItems[slotID] != null)
            {
              this.m_UsableItems[slotID].StartItemUse((ItemAbility) this);
              this.ResetCanStopEvent(slotID);
            }
          }
          this.InputIndex = -1;
        }
        else
          this.StartAbility();
      }
      this.m_StartType = startType;
    }
    else
    {
      Reload reload = itemAbility as Reload;
      for (int index = 0; index < reload.ReloadableItems.Length; ++index)
      {
        if (reload.ReloadableItems[index] != null)
        {
          int slotID = reload.ReloadableItems[index].Item.SlotID;
          if (this.m_SlotID != -1)
          {
            if (this.m_SlotID == slotID)
              slotID = 0;
            else
              continue;
          }
          if (active)
          {
            if (this.InputIndex != -1)
              this.StopAbility(true);
            else
              this.ResetCanStopEvent(slotID);
          }
          else
            this.m_CanStopEvent[slotID] = SchedulerBase.ScheduleFixed<int>(this.m_UsableItems[slotID].StopUseAbilityDelay, new Action<int>(this.AbilityCanStop), slotID);
        }
      }
    }
  }

  private void OnEnableGameplayInput(bool enable)
  {
    if (enable || !this.IsActive)
      return;
    this.StopAbility(true);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUse", new Action(this.OnItemUse));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorItemUseComplete", new Action(this.OnItemUseComplete));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    this.UnregisterSlotEvents(this.m_SlotID);
  }
}
