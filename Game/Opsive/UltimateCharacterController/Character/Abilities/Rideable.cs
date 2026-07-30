// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Rideable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultAbilityIndex(12)]
[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
public class Rideable : Ability
{
  [Tooltip("The Transform that the character should be located to after mounting on the object.")]
  [SerializeField]
  protected Transform m_RideLocation;
  [Tooltip("The collider area that should be checked to determine if the character can dismount on the left side.")]
  [SerializeField]
  protected Collider m_LeftDismountCollider;
  [Tooltip("The collider area that should be checked to determine if the character can dismount on the right side.")]
  [SerializeField]
  protected Collider m_RightDismountCollider;
  private Collider[] m_OriginalColliders;
  private Transform m_PreviousParent;
  private Ride m_Ride;
  private Collider[] m_OverlapColliders;

  public Transform RideLocation => this.m_RideLocation;

  [@NonSerialized]
  public Collider LeftDismountCollider
  {
    get => this.m_LeftDismountCollider;
    set => this.m_LeftDismountCollider = value;
  }

  [@NonSerialized]
  public Collider RightDismountCollider
  {
    get => this.m_RightDismountCollider;
    set => this.m_RightDismountCollider = value;
  }

  public override int AbilityIntData => this.m_Ride.AbilityIntData;

  public override bool IsConcurrent => true;

  public UltimateCharacterLocomotion CharacterLocomotion => this.m_CharacterLocomotion;

  public GameObject GameObject => this.m_GameObject;

  public Transform Transform => this.m_Transform;

  public override void Awake()
  {
    base.Awake();
    if ((UnityEngine.Object) this.m_RideLocation == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) "Warning: The RidePLocation is null. This should be set to the Transform that the Ride character is parented to.");
      this.m_RideLocation = this.m_Transform;
    }
    this.m_OverlapColliders = new Collider[1];
    if ((UnityEngine.Object) this.m_LeftDismountCollider != (UnityEngine.Object) null)
      this.m_LeftDismountCollider.enabled = false;
    if (!((UnityEngine.Object) this.m_RightDismountCollider != (UnityEngine.Object) null))
      return;
    this.m_RightDismountCollider.enabled = false;
  }

  public override void Start()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", false);
  }

  public void Mount(Ride ride)
  {
    this.m_Ride = ride;
    this.m_Ride.CharacterLocomotion.ManualMove = true;
    this.StartAbility();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    UltimateCharacterLocomotion characterLocomotion = this.m_Ride.CharacterLocomotion;
    this.m_PreviousParent = characterLocomotion.transform.parent;
    characterLocomotion.transform.parent = this.m_RideLocation;
    if (this.m_OriginalColliders == null)
      this.m_OriginalColliders = new Collider[this.m_CharacterLocomotion.ColliderCount];
    else if (this.m_OriginalColliders.Length < this.m_CharacterLocomotion.ColliderCount)
      Array.Resize<Collider>(ref this.m_OriginalColliders, this.m_CharacterLocomotion.ColliderCount);
    for (int index = 0; index < this.m_CharacterLocomotion.ColliderCount; ++index)
      this.m_OriginalColliders[index] = this.m_CharacterLocomotion.Colliders[index];
    this.m_CharacterLocomotion.AddColliders(characterLocomotion.Colliders);
    this.m_CharacterLocomotion.AddIgnoredColliders(characterLocomotion.IgnoredColliders);
    characterLocomotion.AddIgnoredColliders(this.m_OriginalColliders);
  }

  public void OnCharacterMount()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", true);
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
  }

  public override void LateUpdate()
  {
    KinematicObjectManager.CharacterMove(this.m_Ride.CharacterLocomotion.KinematicObjectIndex);
  }

  public bool CanDismount(ref bool leftDismount)
  {
    if (!this.DismountColliderOverlap(leftDismount ? this.m_LeftDismountCollider : this.m_RightDismountCollider))
      return true;
    if (this.DismountColliderOverlap(leftDismount ? this.m_RightDismountCollider : this.m_LeftDismountCollider))
      return false;
    leftDismount = !leftDismount;
    return true;
  }

  private bool DismountColliderOverlap(Collider dismountCollider)
  {
    if ((UnityEngine.Object) dismountCollider == (UnityEngine.Object) null)
      return true;
    int num;
    switch (dismountCollider)
    {
      case CapsuleCollider _:
        CapsuleCollider capsuleCollider = dismountCollider as CapsuleCollider;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(capsuleCollider, dismountCollider.transform.TransformPoint(capsuleCollider.center), dismountCollider.transform.rotation, out firstEndCap, out secondEndCap);
        num = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, capsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider), this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
        break;
      case BoxCollider _:
        BoxCollider boxCollider = dismountCollider as BoxCollider;
        num = Physics.OverlapBoxNonAlloc(dismountCollider.transform.TransformPoint(boxCollider.center), Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale) / 2f, this.m_OverlapColliders, dismountCollider.transform.rotation, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
        break;
      default:
        SphereCollider sphereCollider = dismountCollider as SphereCollider;
        num = Physics.OverlapSphereNonAlloc(dismountCollider.transform.TransformPoint(sphereCollider.center), sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider), this.m_OverlapColliders, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
        break;
    }
    return num > 0;
  }

  public void StartDismount()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", false);
  }

  public void Dismounted() => this.StopAbility();

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    UltimateCharacterLocomotion characterLocomotion = this.m_Ride.CharacterLocomotion;
    characterLocomotion.transform.parent = this.m_PreviousParent;
    characterLocomotion.RemoveIgnoredColliders(this.m_OriginalColliders);
    this.m_CharacterLocomotion.RemoveColliders(characterLocomotion.Colliders);
    this.m_CharacterLocomotion.RemoveIgnoredColliders(characterLocomotion.IgnoredColliders);
    this.m_Ride.CharacterLocomotion.ManualMove = false;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", false);
  }
}
