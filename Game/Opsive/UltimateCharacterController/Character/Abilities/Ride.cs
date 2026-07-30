// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Ride
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonToggle)]
[DefaultInputName("Action")]
[DefaultAbilityIndex(12)]
[DefaultAllowRotationalInput(false)]
[DefaultUseGravity(Ability.AbilityBoolOverride.False)]
[DefaultDetectHorizontalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultDetectVerticalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.True)]
[DefaultEquippedSlots(0)]
[AllowDuplicateTypes]
public class Ride : DetectObjectAbilityBase, IItemToggledReceiver
{
  [Tooltip("Specifies if the ability should wait for the OnAnimatorMount animation event or wait for the specified duration before mounting to the rideable object.")]
  [SerializeField]
  protected AnimationEventTrigger m_MountEvent;
  [Tooltip("The speed at which the character moves towards the ride location.")]
  [SerializeField]
  protected float m_MoveSpeed = 0.2f;
  [Tooltip("The speed at which the character rotates towards ride location.")]
  [SerializeField]
  protected float m_RotationSpeed = 2f;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorDismount animation event or wait for the specified duration before dismounting from the rideable object.")]
  [SerializeField]
  protected AnimationEventTrigger m_DismountEvent;
  [Tooltip("After the character mounts should the ability reequip the item that the character had before mounting?")]
  [SerializeField]
  protected bool m_ReequipItemAfterMount = true;
  private Rideable m_Rideable;
  private bool m_LeftMount;
  private KinematicObjectManager.UpdateLocation m_StartUpdateLocation;
  private ScheduledEventBase m_MountDismountEvent;
  private Ride.RideState m_RideState = Ride.RideState.DismountComplete;
  private float m_Epsilon = 1f - Mathf.Epsilon;

  public AnimationEventTrigger MountEvent
  {
    get => this.m_MountEvent;
    set => this.m_MountEvent = value;
  }

  public float MoveSpeed
  {
    get => this.m_MoveSpeed;
    set => this.m_MoveSpeed = value;
  }

  public float RotationSpeed
  {
    get => this.m_RotationSpeed;
    set => this.m_RotationSpeed = value;
  }

  public AnimationEventTrigger DismountEvent
  {
    get => this.m_DismountEvent;
    set => this.m_DismountEvent = value;
  }

  public bool ReequipItemAfterMount
  {
    get => this.m_ReequipItemAfterMount;
    set => this.m_ReequipItemAfterMount = value;
  }

  public override int AbilityIntData
  {
    get
    {
      if (this.m_RideState == Ride.RideState.Mount)
        return !this.m_LeftMount ? 2 : 1;
      if (this.m_RideState == Ride.RideState.Ride)
        return 3;
      if (this.m_RideState != Ride.RideState.Dismount)
        return base.AbilityIntData;
      return !this.m_LeftMount ? 5 : 4;
    }
  }

  public UltimateCharacterLocomotion CharacterLocomotion => this.m_CharacterLocomotion;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorRideMount", new Action(this.OnMount));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorRideDismount", new Action(this.OnDismount));
  }

  protected override bool ValidateObject(GameObject obj, RaycastHit? raycastHit)
  {
    if (!base.ValidateObject(obj, raycastHit))
      return false;
    UltimateCharacterLocomotion cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(obj);
    if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null)
      return false;
    Rideable ability = cachedParentComponent.GetAbility<Rideable>();
    if (ability == null)
      return false;
    this.m_Rideable = ability;
    return true;
  }

  public override MoveTowardsLocation[] GetMoveTowardsLocations()
  {
    return this.m_Rideable.GameObject.GetComponentsInChildren<MoveTowardsLocation>();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_StartUpdateLocation = this.m_CharacterLocomotion.UpdateLocation;
    this.m_CharacterLocomotion.UpdateLocation = KinematicObjectManager.UpdateLocation.FixedUpdate;
    this.m_LeftMount = (double) this.m_Rideable.Transform.InverseTransformPoint(this.m_Transform.position).x < 0.0;
    this.m_Rideable.Mount(this);
    this.m_CharacterLocomotion.SetPlatform(this.m_Rideable.Transform);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", true);
    this.m_RideState = Ride.RideState.Mount;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_Rideable.CharacterLocomotion.UpdateAbilityAnimatorParameters();
    if (this.m_MountEvent.WaitForAnimationEvent)
      return;
    this.m_MountDismountEvent = SchedulerBase.Schedule(this.m_MountEvent.Duration, new Action(this.OnMount));
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is ItemPullback || startingAbility is InAirMeleeUse || this.m_RideState != Ride.RideState.Ride && startingAbility is ItemAbility || startingAbility is HeightChange || base.ShouldBlockAbilityStart(startingAbility);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is ItemPullback || base.ShouldStopActiveAbility(activeAbility);
  }

  private void OnMount()
  {
    this.m_RideState = Ride.RideState.Ride;
    this.m_CharacterLocomotion.ForceRootMotionPosition = false;
    this.m_CharacterLocomotion.AllowRootMotionPosition = false;
    this.m_CharacterLocomotion.UpdateLocation = this.m_StartUpdateLocation;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_Rideable.OnCharacterMount();
    if (this.m_CharacterLocomotion.ItemEquipVerifierAbility == null)
      return;
    if (this.m_ReequipItemAfterMount)
      this.m_CharacterLocomotion.ItemEquipVerifierAbility.TryToggleItem((Ability) this, false);
    else
      this.m_CharacterLocomotion.ItemEquipVerifierAbility.Reset();
  }

  public override void Update()
  {
    if (this.m_RideState != Ride.RideState.Ride && this.m_RideState != Ride.RideState.WaitForItemUnequip)
      return;
    this.m_CharacterLocomotion.InputVector = this.m_Rideable.CharacterLocomotion.InputVector;
    this.m_CharacterLocomotion.DeltaRotation = this.m_Rideable.CharacterLocomotion.DeltaRotation;
  }

  public override void UpdateRotation()
  {
    Quaternion quaternion1 = Quaternion.identity;
    Quaternion rotation = this.m_Transform.rotation;
    if (this.m_RideState != Ride.RideState.Ride && this.m_RideState != Ride.RideState.WaitForItemUnequip)
    {
      Vector3 vector3 = this.m_RideState == Ride.RideState.Mount ? this.m_Rideable.Transform.up : -this.m_CharacterLocomotion.GravityDirection;
      Vector3 forward = rotation * Vector3.forward - Vector3.Dot(rotation * Vector3.forward, vector3) * vector3;
      if ((double) forward.sqrMagnitude > 9.9999997473787516E-05)
      {
        float t = (float) ((double) this.m_RotationSpeed * (double) this.m_CharacterLocomotion.TimeScale * (double) Time.timeScale * (double) Time.deltaTime * (this.m_RideState == Ride.RideState.DismountComplete ? 100.0 : 1.0));
        Quaternion quaternion2 = Quaternion.Slerp(rotation, Quaternion.LookRotation(forward, vector3), t);
        quaternion1 *= Quaternion.Inverse(rotation) * quaternion2;
      }
    }
    else if ((UnityEngine.Object) this.m_Rideable.RideLocation != (UnityEngine.Object) null)
      quaternion1 = MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, this.m_Rideable.RideLocation.rotation);
    this.m_CharacterLocomotion.DeltaRotation = quaternion1.eulerAngles;
  }

  public override void UpdatePosition()
  {
    if (this.m_RideState != Ride.RideState.Ride && this.m_RideState != Ride.RideState.WaitForItemUnequip)
      return;
    this.m_CharacterLocomotion.MotorThrottle = Vector3.zero;
    this.m_CharacterLocomotion.AbilityMotor = (Vector3.MoveTowards(this.m_Transform.position, this.m_Rideable.RideLocation.position, this.m_MoveSpeed) - this.m_Transform.position) / (this.m_CharacterLocomotion.TimeScaleSquared * Time.timeScale * TimeUtility.FramerateDeltaTime);
  }

  public override void WillTryStopAbility()
  {
    if (this.m_RideState != Ride.RideState.Ride || !this.m_Rideable.CanDismount(ref this.m_LeftMount))
      return;
    if (this.m_CharacterLocomotion.ItemEquipVerifierAbility != null)
    {
      if (this.m_CharacterLocomotion.ItemEquipVerifierAbility.IsActive)
        return;
      if (this.m_CharacterLocomotion.ItemEquipVerifierAbility.TryToggleItem((Ability) this, true))
      {
        this.m_RideState = Ride.RideState.WaitForItemUnequip;
        return;
      }
    }
    this.StartDismount();
  }

  private void StartDismount()
  {
    this.m_RideState = Ride.RideState.Dismount;
    this.m_CharacterLocomotion.AbilityMotor = Vector3.zero;
    this.m_CharacterLocomotion.ForceRootMotionPosition = true;
    this.m_CharacterLocomotion.AllowRootMotionPosition = true;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_Rideable.CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_Rideable.StartDismount();
    this.m_CharacterLocomotion.GetAbility<Aim>()?.StopAbility();
    if (this.m_DismountEvent.WaitForAnimationEvent)
      return;
    this.m_MountDismountEvent = SchedulerBase.Schedule(this.m_DismountEvent.Duration, new Action(this.OnDismount));
  }

  private void OnDismount()
  {
    this.m_RideState = Ride.RideState.DismountComplete;
    this.m_Rideable.Dismounted();
    this.m_Rideable = (Rideable) null;
    this.m_CharacterLocomotion.SetPlatform((Transform) null);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
    this.StopAbility();
  }

  public override bool CanStopAbility()
  {
    return this.m_RideState == Ride.RideState.DismountComplete && (double) Vector3.Dot(this.m_Transform.rotation * Vector3.up, -this.m_CharacterLocomotion.GravityDirection) >= (double) this.m_Epsilon;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_MountDismountEvent != null)
    {
      SchedulerBase.Cancel(this.m_MountDismountEvent);
      this.m_MountDismountEvent = (ScheduledEventBase) null;
    }
    if (this.m_RideState == Ride.RideState.DismountComplete)
      return;
    this.m_Rideable.StartDismount();
    this.m_Rideable.Dismounted();
    this.m_Rideable = (Rideable) null;
    this.m_CharacterLocomotion.SetPlatform((Transform) null);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterForceIndependentLook", false);
  }

  public void ItemToggled()
  {
    if (this.m_RideState != Ride.RideState.WaitForItemUnequip)
      return;
    this.StartDismount();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorRideMount", new Action(this.OnMount));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorRideDismount", new Action(this.OnDismount));
  }

  private enum RideState
  {
    Mount,
    Ride,
    WaitForItemUnequip,
    Dismount,
    DismountComplete,
  }
}
