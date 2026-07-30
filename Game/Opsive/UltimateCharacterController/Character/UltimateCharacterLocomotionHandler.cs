// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.UltimateCharacterLocomotionHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class UltimateCharacterLocomotionHandler : StateBehavior
{
  [Tooltip("The name of the horizontal input mapping.")]
  [SerializeField]
  protected string m_HorizontalInputName = "Horizontal";
  [Tooltip("The name of the forward input mapping.")]
  [SerializeField]
  protected string m_ForwardInputName = "Vertical";
  private GameObject m_GameObject;
  private PlayerInput m_PlayerInput;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  private List<ActiveInputEvent> m_ActiveInputList;
  private bool m_InputEnabled;
  protected float m_HorizontalMovement;
  protected float m_ForwardMovement;
  protected float m_HorizontalMovementRaw;
  protected float m_ForwardMovementRaw;

  public string HorizontalInputName
  {
    get => this.m_HorizontalInputName;
    set => this.m_HorizontalInputName = value;
  }

  public string ForwardInputName
  {
    get => this.m_ForwardInputName;
    set => this.m_ForwardInputName = value;
  }

  public PlayerInput PlayerInput
  {
    get => this.m_PlayerInput;
    set => this.m_PlayerInput = value;
  }

  public float RawHorizontalMovement => this.m_HorizontalMovementRaw;

  public float RawForwardMovement => this.m_ForwardMovementRaw;

  public float HorizontalMovement => this.m_HorizontalMovement;

  public float ForwardMovement => this.m_ForwardMovement;

  public PlayerInput getPlayerInput => this.m_PlayerInput;

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_PlayerInput = GameObjectExtensions.GetCachedComponent<PlayerInput>(this.m_GameObject);
    if (!((UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", (Action<Ability, bool>)new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_GameObject, "OnItemSetManagerUpdateItemSet", new Action<int, int>(this.OnUpdateItemSet));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
    this.m_InputEnabled = true;
  }

  private void Update() => this._Update();

  private void _Update()
  {
    if (!this.m_CharacterLocomotion.enabled)
      return;
    if (this.m_CharacterLocomotion.LockedMovement)
    {
      this.m_HorizontalMovement = this.m_CharacterLocomotion.LockHorizontalMovement;
      this.m_ForwardMovement = this.m_CharacterLocomotion.LockForwardMovement;
    }
    else
    {
      this.m_HorizontalMovement = this.m_PlayerInput.GetAxis(this.m_HorizontalInputName);
      this.m_ForwardMovement = this.m_PlayerInput.GetAxis(this.m_ForwardInputName);
      this.m_HorizontalMovementRaw = this.m_PlayerInput.GetAxisRaw(this.m_HorizontalInputName);
      this.m_ForwardMovementRaw = this.m_PlayerInput.GetAxisRaw(this.m_ForwardInputName);
    }
    KinematicObjectManager.SetCharacterMovementInput(this.m_CharacterLocomotion.KinematicObjectIndex, this.m_HorizontalMovement, this.m_ForwardMovement);
    this.UpdateAbilityInput();
    if ((double) new Vector2(this.m_HorizontalMovement, this.m_ForwardMovement).magnitude <= 0.0099999997764825821)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_Fixed_joy);
  }

  private void UpdateAbilityInput()
  {
    if (!this.m_InputEnabled)
      return;
    if (this.m_ActiveInputList != null)
    {
      for (int index = 0; index < this.m_ActiveInputList.Count; ++index)
      {
        if (this.m_ActiveInputList[index].HasButtonEvent(this.m_PlayerInput))
          this.ExecuteInputEvent(this.m_ActiveInputList[index].EventName);
        else if (this.m_ActiveInputList[index].HasAxisEvent(this.m_PlayerInput))
          this.ExecuteInputEvent(this.m_ActiveInputList[index].EventName, this.m_ActiveInputList[index].GetAxisValue(this.m_PlayerInput));
      }
    }
    this.UpdateAbilityInput(this.m_CharacterLocomotion.Abilities);
    this.UpdateAbilityInput((Ability[]) this.m_CharacterLocomotion.ItemAbilities);
  }

  private void UpdateAbilityInput(Ability[] abilities)
  {
    if (abilities == null)
      return;
    for (int index = 0; index < abilities.Length; ++index)
    {
      if (!abilities[index].Enabled)
      {
        if (abilities[index].IsActive)
          this.TryStopAbility(abilities[index]);
      }
      else
      {
        bool flag = false;
        if (abilities[index].IsActive && abilities[index].CanInputStopAbility(this.m_PlayerInput))
          flag = this.TryStopAbility(abilities[index]);
        if ((!flag || abilities[index].CanReceiveMultipleStarts) && abilities[index].CanInputStartAbility(this.m_PlayerInput))
          this.TryStartAbility(abilities[index]);
      }
    }
  }

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!active)
      return;
    this.CheckAbilityInput(this.m_CharacterLocomotion.Abilities);
  }

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    if (!active)
      return;
    this.CheckAbilityInput((Ability[]) this.m_CharacterLocomotion.ItemAbilities);
  }

  private void OnUpdateItemSet(int categoryIndex, int itemSetIndex)
  {
    this.CheckAbilityInput((Ability[]) this.m_CharacterLocomotion.ItemAbilities);
  }

  private void CheckAbilityInput(Ability[] abilities)
  {
    for (int index = 0; index < abilities.Length; ++index)
    {
      if (!abilities[index].IsActive)
        abilities[index].CheckInput(this.m_PlayerInput);
    }
  }

  public float GetDeltaYawRotation()
  {
    if (!this.enabled)
      return 0.0f;
    Vector2 lookVector = this.m_PlayerInput.GetLookVector(true);
    return this.m_CharacterLocomotion.ActiveMovementType.GetDeltaYawRotation(this.m_HorizontalMovement, this.m_ForwardMovement, lookVector.x, lookVector.y);
  }

  public virtual void RegisterInputEvent(ActiveInputEvent inputEvent)
  {
    if (this.m_ActiveInputList == null)
      this.m_ActiveInputList = new List<ActiveInputEvent>();
    this.m_ActiveInputList.Add(inputEvent);
  }

  public void UnregisterInputEvent(ActiveInputEvent inputEvent)
  {
    if (this.m_ActiveInputList == null || inputEvent == null)
      return;
    this.m_ActiveInputList.Remove(inputEvent);
  }

  protected virtual bool TryStartAbility(Ability ability)
  {
    return this.m_CharacterLocomotion.TryStartAbility(ability);
  }

  protected virtual bool TryStopAbility(Ability ability)
  {
    return this.m_CharacterLocomotion.TryStopAbility(ability);
  }

  protected virtual void ExecuteInputEvent(string eventName)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, eventName);
  }

  protected virtual void ExecuteInputEvent(string eventName, float axisValue)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, eventName, axisValue);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.enabled = false;
  }

  protected virtual void OnRespawn()
  {
    this.enabled = true;
    this.Update();
  }

  private void OnEnableGameplayInput(bool enable)
  {
    this.enabled = this.m_InputEnabled = enable;
    if (this.m_InputEnabled)
      return;
    this.m_HorizontalMovement = this.m_ForwardMovement = 0.0f;
    if (this.m_CharacterLocomotion.KinematicObjectIndex == -1)
      return;
    KinematicObjectManager.SetCharacterMovementInput(this.m_CharacterLocomotion.KinematicObjectIndex, 0.0f, 0.0f);
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) this.m_PlayerInput != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_GameObject, "OnItemSetManagerUpdateItemSet", new Action<int, int>(this.OnUpdateItemSet));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", new Action<bool>(this.OnEnableGameplayInput));
  }
}
