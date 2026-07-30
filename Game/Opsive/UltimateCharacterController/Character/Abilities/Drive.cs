// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Drive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("Action")]
[DefaultState("Drive")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonToggle)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.True)]
[DefaultUseGravity(Ability.AbilityBoolOverride.False)]
[DefaultDetectHorizontalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultDetectVerticalCollisions(Ability.AbilityBoolOverride.False)]
[DefaultAbilityIndex(14)]
[DefaultEquippedSlots(0)]
public class Drive : DetectObjectAbilityBase
{
  [Tooltip("Should the character teleport for the enter and exit animations?")]
  [SerializeField]
  protected bool m_TeleportEnterExit;
  [Tooltip("Can the Drive ability aim?")]
  [SerializeField]
  protected bool m_CanAim;
  [Tooltip("The speed at which the character moves towards the seat location.")]
  [SerializeField]
  protected float m_MoveSpeed = 0.2f;
  [Tooltip("The speed at which the character rotates towards the seat location.")]
  [SerializeField]
  protected float m_RotationSpeed = 2f;
  private IDriveSource m_DriveSource;
  private Transform m_OriginalParent;
  private Collider[] m_VehicleColliders;
  private Drive.DriveState m_DriveState;
  private Collider[] m_OverlapColliders;
  private KinematicObjectManager.UpdateLocation m_StartUpdateLocation;
  private float m_Epsilon = 1f - Mathf.Epsilon;

  public bool TeleportEnterExit
  {
    get => this.m_TeleportEnterExit;
    set => this.m_TeleportEnterExit = value;
  }

  public bool CanAim
  {
    get => this.m_CanAim;
    set => this.m_CanAim = value;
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

  public override int AbilityIntData => (int) (this.m_DriveSource.AnimatorID + this.m_DriveState);

  public override float AbilityFloatData => this.m_CharacterLocomotion.RawInputVector.x;

  public override void Awake()
  {
    base.Awake();
    this.m_OverlapColliders = new Collider[1];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorEnteredVehicle", new Action(this.OnEnteredVehicle));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorExitedVehicle", new Action(this.OnExitedVehicle));
  }

  protected override bool ValidateObject(GameObject obj, RaycastHit? raycastHit)
  {
    if (!base.ValidateObject(obj, raycastHit))
      return false;
    this.m_DriveSource = GameObjectExtensions.GetCachedParentComponent<IDriveSource>(obj);
    return this.m_DriveSource != null;
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && (UnityEngine.Object) this.GetValidStartLocation(true) != (UnityEngine.Object) null;
  }

  private MoveTowardsLocation GetValidStartLocation(bool groundCheck)
  {
    MoveTowardsLocation[] componentsInChildren = this.m_DriveSource.GameObject.GetComponentsInChildren<MoveTowardsLocation>();
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!groundCheck || Physics.Raycast(componentsInChildren[index].transform.TransformPoint(0.0f, 0.1f, 0.0f), -componentsInChildren[index].transform.up, 0.2f, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
      {
        Collider cachedComponent = GameObjectExtensions.GetCachedComponent<Collider>(componentsInChildren[index].gameObject);
        if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null || !this.ColliderOverlap(cachedComponent))
          return componentsInChildren[index];
      }
    }
    return (MoveTowardsLocation) null;
  }

  private bool ColliderOverlap(Collider collider)
  {
    if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
      return true;
    int num;
    switch (collider)
    {
      case CapsuleCollider _:
        CapsuleCollider capsuleCollider = collider as CapsuleCollider;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(capsuleCollider, collider.transform.TransformPoint(capsuleCollider.center), collider.transform.rotation, out firstEndCap, out secondEndCap);
        num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, capsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider), this.m_OverlapColliders, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore);
        break;
      case BoxCollider _:
        BoxCollider boxCollider = collider as BoxCollider;
        num = Physics.OverlapBoxNonAlloc(collider.transform.TransformPoint(boxCollider.center), Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale) / 2f, this.m_OverlapColliders, collider.transform.rotation, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore);
        break;
      default:
        SphereCollider sphereCollider = collider as SphereCollider;
        num = Physics.OverlapSphereNonAlloc(collider.transform.TransformPoint(sphereCollider.center), sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider), this.m_OverlapColliders, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore);
        break;
    }
    return num > 0;
  }

  public override MoveTowardsLocation[] GetMoveTowardsLocations()
  {
    return this.m_TeleportEnterExit ? (MoveTowardsLocation[]) null : this.m_DriveSource.GameObject.GetComponentsInChildren<MoveTowardsLocation>();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_OriginalParent = this.m_Transform.parent;
    this.m_VehicleColliders = this.m_DriveSource.GameObject.GetComponentsInChildren<Collider>();
    for (int index1 = 0; index1 < this.m_VehicleColliders.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.m_CharacterLocomotion.ColliderCount; ++index2)
        Physics.IgnoreCollision(this.m_VehicleColliders[index1], this.m_CharacterLocomotion.Colliders[index2], true);
    }
    this.m_CharacterLocomotion.AddIgnoredColliders(this.m_VehicleColliders);
    this.m_CharacterLocomotion.AlignToGravity = true;
    this.m_StartUpdateLocation = this.m_CharacterLocomotion.UpdateLocation;
    this.m_CharacterLocomotion.UpdateLocation = KinematicObjectManager.UpdateLocation.FixedUpdate;
    this.m_CharacterLocomotion.SetPlatform(this.m_DriveSource.Transform);
    this.m_Transform.parent = this.m_DriveSource.Transform;
    this.m_DriveState = Drive.DriveState.Enter;
    this.m_DriveSource.EnterVehicle(this.m_GameObject);
    if (!this.m_TeleportEnterExit)
      return;
    this.OnEnteredVehicle();
    this.m_CharacterLocomotion.InputVector = Vector2.zero;
    this.m_CharacterLocomotion.SetPositionAndRotation(this.m_DriveSource.DriverLocation.position, this.m_DriveSource.DriverLocation.rotation, true, false);
  }

  private void OnEnteredVehicle()
  {
    this.m_DriveSource.EnteredVehicle(this.m_GameObject);
    this.m_DriveState = Drive.DriveState.Drive;
    this.m_CharacterLocomotion.ForceRootMotionRotation = false;
    this.m_CharacterLocomotion.ForceRootMotionPosition = false;
    this.m_CharacterLocomotion.AllowRootMotionRotation = false;
    this.m_CharacterLocomotion.AllowRootMotionPosition = false;
    this.m_CharacterLocomotion.UpdateLocation = this.m_StartUpdateLocation;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return this.m_AllowEquippedSlotsMask == 0 && startingAbility is ItemAbility || !this.m_CanAim && startingAbility is Aim || startingAbility is HeightChange;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    if (this.m_AllowEquippedSlotsMask == 0 && activeAbility is ItemAbility)
      return true;
    return !this.m_CanAim && activeAbility is Aim;
  }

  public override void Update()
  {
    if (this.m_DriveState != Drive.DriveState.ExitComplete || this.m_TeleportEnterExit)
      return;
    this.StopAbility();
  }

  public override void UpdateAnimator()
  {
    this.SetAbilityFloatDataParameter(this.m_CharacterLocomotion.RawInputVector.x, Time.deltaTime);
  }

  public override void UpdateRotation()
  {
    Quaternion quaternion1 = Quaternion.identity;
    Quaternion rotation = this.m_Transform.rotation;
    if (this.m_DriveState != Drive.DriveState.Drive)
    {
      if (this.m_TeleportEnterExit)
        return;
      Vector3 vector3 = this.m_DriveState == Drive.DriveState.Enter ? this.m_DriveSource.Transform.up : -this.m_CharacterLocomotion.GravityDirection;
      Vector3 forward = rotation * Vector3.forward - Vector3.Dot(rotation * Vector3.forward, vector3) * vector3;
      if ((double) forward.sqrMagnitude > 9.9999997473787516E-05)
      {
        float t = (float) ((double) this.m_RotationSpeed * (double) this.m_CharacterLocomotion.TimeScale * (double) Time.timeScale * (double) Time.deltaTime * (this.m_DriveState == Drive.DriveState.ExitComplete ? 100.0 : 1.0));
        Quaternion quaternion2 = Quaternion.Slerp(rotation, Quaternion.LookRotation(forward, vector3), t);
        quaternion1 *= Quaternion.Inverse(rotation) * quaternion2;
      }
    }
    else if ((UnityEngine.Object) this.m_DriveSource.DriverLocation != (UnityEngine.Object) null)
      quaternion1 = MathUtility.InverseTransformQuaternion(this.m_Transform.rotation, this.m_DriveSource.DriverLocation.rotation);
    this.m_CharacterLocomotion.DeltaRotation = quaternion1.eulerAngles;
  }

  public override void UpdatePosition()
  {
    if (this.m_DriveState != Drive.DriveState.Drive || this.m_TeleportEnterExit || (UnityEngine.Object) this.m_DriveSource.DriverLocation == (UnityEngine.Object) null)
      return;
    this.m_CharacterLocomotion.MotorThrottle = Vector3.zero;
    this.m_CharacterLocomotion.AbilityMotor = (Vector3.MoveTowards(this.m_Transform.position, this.m_DriveSource.DriverLocation.position, this.m_MoveSpeed) - this.m_Transform.position) / (this.m_CharacterLocomotion.TimeScaleSquared * Time.timeScale * TimeUtility.FramerateDeltaTime);
  }

  public override void WillTryStopAbility()
  {
    MoveTowardsLocation validStartLocation;
    if (this.m_DriveState != Drive.DriveState.Drive || (UnityEngine.Object) (validStartLocation = this.GetValidStartLocation(false)) == (UnityEngine.Object) null)
      return;
    this.m_DriveSource.ExitVehicle(this.m_GameObject);
    this.m_DriveState = Drive.DriveState.Exit;
    this.m_CharacterLocomotion.AbilityMotor = Vector3.zero;
    this.m_CharacterLocomotion.ForceRootMotionRotation = true;
    this.m_CharacterLocomotion.ForceRootMotionPosition = true;
    this.m_CharacterLocomotion.AllowRootMotionRotation = true;
    this.m_CharacterLocomotion.AllowRootMotionPosition = true;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    if (!this.m_TeleportEnterExit)
      return;
    this.OnExitedVehicle();
    Vector3 forward = Vector3.ProjectOnPlane(validStartLocation.transform.forward, -this.m_CharacterLocomotion.GravityDirection);
    this.m_CharacterLocomotion.SetPositionAndRotation(validStartLocation.transform.position, Quaternion.LookRotation(forward, -this.m_CharacterLocomotion.GravityDirection), true, false);
  }

  private void OnExitedVehicle()
  {
    this.m_DriveSource.ExitedVehicle(this.m_GameObject);
    this.m_DriveState = Drive.DriveState.ExitComplete;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    this.m_Transform.parent = this.m_OriginalParent;
    this.m_CharacterLocomotion.SetPlatform((Transform) null);
    this.m_CharacterLocomotion.AlignToGravity = false;
    this.m_CharacterLocomotion.ForceRootMotionRotation = false;
  }

  public override bool CanStopAbility()
  {
    if (this.m_DriveState != Drive.DriveState.ExitComplete)
      return false;
    return this.m_TeleportEnterExit || (double) Vector3.Dot(this.m_Transform.rotation * Vector3.up, -this.m_CharacterLocomotion.GravityDirection) >= (double) this.m_Epsilon;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_DriveState != Drive.DriveState.ExitComplete)
    {
      this.m_DriveSource.ExitVehicle(this.m_GameObject);
      this.m_CharacterLocomotion.AbilityMotor = Vector3.zero;
      this.m_CharacterLocomotion.UpdateLocation = this.m_StartUpdateLocation;
      this.OnExitedVehicle();
    }
    this.m_CharacterLocomotion.RemoveIgnoredColliders(this.m_VehicleColliders);
    for (int index1 = 0; index1 < this.m_VehicleColliders.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.m_CharacterLocomotion.ColliderCount; ++index2)
        Physics.IgnoreCollision(this.m_VehicleColliders[index1], this.m_CharacterLocomotion.Colliders[index2], false);
    }
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorEnteredVehicle", new Action(this.OnEnteredVehicle));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorExitedVehicle", new Action(this.OnExitedVehicle));
  }

  private enum DriveState
  {
    Enter,
    Drive,
    Exit,
    ExitComplete,
  }
}
