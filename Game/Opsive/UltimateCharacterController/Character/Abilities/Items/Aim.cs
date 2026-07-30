// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.Aim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDownContinuous)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultInputName("Fire2")]
[DefaultItemStateIndex(1)]
[DefaultState("Aim")]
public class Aim : ItemAbility
{
  [Tooltip("When the Aim ability is activated should it stop the speed change ability?")]
  [SerializeField]
  protected bool m_StopSpeedChange = true;
  [Tooltip("Should the ability activate when the first person perspective is enabled?")]
  [SerializeField]
  protected bool m_ActivateInFirstPerson = true;
  [Tooltip("Should the ability rotate the character to face the look source target?")]
  [SerializeField]
  protected bool m_RotateTowardsLookSourceTarget = true;
  private ILookSource m_LookSource;
  private bool m_FirstPersonPerspective;
  private bool m_InputStart;
  private bool m_PerspectiveSwitch;
  private ItemPullback m_ItemPullback;

  public bool StopSpeedChange
  {
    get => this.m_StopSpeedChange;
    set => this.m_StopSpeedChange = value;
  }

  public bool ActivateInFirstPerson
  {
    get => this.m_ActivateInFirstPerson;
    set => this.m_ActivateInFirstPerson = value;
  }

  public bool RotateTowardsLookSourceTarget
  {
    get => this.m_RotateTowardsLookSourceTarget;
    set => this.m_RotateTowardsLookSourceTarget = value;
  }

  public override bool CanReceiveMultipleStarts => true;

  public bool InputStart => this.m_InputStart;

  public override void Awake()
  {
    base.Awake();
    this.m_ItemPullback = this.m_CharacterLocomotion.GetAbility<ItemPullback>();
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCameraWillChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.m_FirstPersonPerspective = firstPersonPerspective;
    if (!this.m_ActivateInFirstPerson)
      return;
    if (!this.IsActive & firstPersonPerspective)
    {
      this.StartAbility();
    }
    else
    {
      if (!this.IsActive || firstPersonPerspective || this.m_InputStart)
        return;
      this.m_PerspectiveSwitch = true;
      this.StopAbility(true);
      this.m_PerspectiveSwitch = false;
    }
  }

  public override int GetItemStateIndex(int slotID)
  {
    return this.m_ItemPullback != null && this.m_ItemPullback.IsActive ? -1 : base.GetItemStateIndex(slotID);
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    if (this.m_ItemPullback != null && this.m_ItemPullback.IsActive)
      return -1;
    Item activeItem = this.m_Inventory.GetActiveItem(slotID);
    if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && activeItem.DominantItem)
    {
      foreach (ItemAction itemAction in activeItem.ItemActions)
      {
        if (itemAction is IUsableItem usableItem)
        {
          int itemSubstateIndex = usableItem.GetItemSubstateIndex();
          if (itemSubstateIndex != -1)
            return itemSubstateIndex;
        }
      }
    }
    return !this.m_InputStart ? 0 : 1;
  }

  public override bool CanStartAbility()
  {
    return !this.m_InputStart && (this.m_ItemPullback == null || !this.m_ItemPullback.IsActive) && base.CanStartAbility();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility) || this.PreventAbility(startingAbility);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return base.ShouldStopActiveAbility(activeAbility) || this.PreventAbility(activeAbility);
  }

  private bool PreventAbility(Ability activeAbility)
  {
    return this.m_StopSpeedChange && (this.InputIndex != -1 || this.m_InputStart) && activeAbility is SpeedChange;
  }

  protected override void AbilityStarted()
  {
    if (this.InputIndex != -1 || this.m_StartType == Ability.AbilityStartType.Automatic)
    {
      base.AbilityStarted();
      this.m_InputStart = true;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", true, this.m_InputStart);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnPressSkill", true);
  }

  public override void UpdateRotation()
  {
    if (this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true) || this.m_LookSource == null || !this.m_RotateTowardsLookSourceTarget)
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

  public override bool CanInputStopAbility(PlayerInput playerInput)
  {
    return (!this.m_ActivateInFirstPerson || this.m_InputStart) && base.CanInputStopAbility(playerInput);
  }

  public override bool CanStopAbility()
  {
    if (!this.m_ActivateInFirstPerson || !this.m_FirstPersonPerspective)
      return true;
    if (this.m_InputStart)
    {
      base.AbilityStopped(false);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", false, this.m_InputStart);
      this.m_InputStart = false;
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    }
    return false;
  }

  protected override void AbilityStopped(bool force)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnPressSkill", false);
    if (this.m_PerspectiveSwitch && !this.m_InputStart)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_GameObject, "OnAimAbilityStart", false, this.m_InputStart);
    this.m_InputStart = false;
    base.AbilityStopped(force);
  }

  protected override bool ShouldCheckInput() => false;

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (this.IsActive || active || !this.m_ActivateInFirstPerson || !this.m_CharacterLocomotion.FirstPersonPerspective)
      return;
    this.StartAbility();
  }

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    if (itemAbility is Reload && !active && this.m_CharacterLocomotion.FirstPersonPerspective)
      this.OnChangePerspectives(true);
    if (!this.IsActive || itemAbility != this.m_ItemPullback)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnPressSkill", !active);
  }

  private void OnRespawn()
  {
    if (!this.m_ActivateInFirstPerson || !this.m_CharacterLocomotion.FirstPersonPerspective)
      return;
    this.StartAbility();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCameraWillChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
