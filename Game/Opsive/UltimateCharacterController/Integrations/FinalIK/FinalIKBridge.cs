// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Integrations.FinalIK.FinalIKBridge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.Utility;
using RootMotion.FinalIK;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Integrations.FinalIK;

public class FinalIKBridge : CharacterIKBase
{
  [Tooltip("The character's head. This field will be filled in automatically if the character is using the FullBodyBipedIK component.")]
  [SerializeField]
  protected Transform m_Head;
  [Tooltip("An offset to apply to the look at direction for the body and arms.")]
  [SerializeField]
  protected Vector3 m_LookAtOffset;
  [Tooltip("The positional spring used for IK movement.")]
  [SerializeField]
  protected Spring m_PositionSpring = new Spring();
  [Tooltip("The rotational spring used for IK movement.")]
  [SerializeField]
  protected Spring m_RotationSpring = new Spring(0.2f, 0.05f);
  [Tooltip("The direction of the animated weapon aiming in character space. Tweak this value to adjust the aiming.")]
  public Vector3 m_AnimatedAimDirection = Vector3.forward;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private InventoryBase m_Inventory;
  private ILookSource m_LookSource;
  private FullBodyBipedIK m_FullBodyBipedIK;
  private LookAtIK m_LookAtIK;
  private AimIK m_AimIK;
  private InteractionSystem m_InteractionSystem;
  private bool m_Moved;
  private Transform m_Target;
  private Transform m_AimTarget;
  private bool m_Aiming;
  private bool m_ItemInUse;
  private int m_DominantSlotID;

  public Vector3 LookAtOffset
  {
    get => this.m_LookAtOffset;
    set => this.m_LookAtOffset = value;
  }

  public Spring PositionSpring
  {
    get => this.m_PositionSpring;
    set
    {
      this.m_PositionSpring = value;
      if (this.m_PositionSpring == null)
        return;
      this.m_PositionSpring.Initialize(false, true);
    }
  }

  public Spring RotationSpring
  {
    get => this.m_RotationSpring;
    set
    {
      this.m_RotationSpring = value;
      if (this.m_RotationSpring == null)
        return;
      this.m_RotationSpring.Initialize(true, true);
    }
  }

  public void SetWeaponAimTarget(Transform target) => this.m_AimTarget = target;

  protected override void Awake()
  {
    base.Awake();
    this.enabled = false;
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_FullBodyBipedIK = this.GetComponent<FullBodyBipedIK>();
    this.m_LookAtIK = this.GetComponent<LookAtIK>();
    this.m_AimIK = this.GetComponent<AimIK>();
    this.m_InteractionSystem = this.GetComponent<InteractionSystem>();
    if ((UnityEngine.Object) this.m_FullBodyBipedIK != (UnityEngine.Object) null)
    {
      this.m_FullBodyBipedIK.enabled = false;
      if ((UnityEngine.Object) this.m_Head == (UnityEngine.Object) null)
        this.m_Head = this.m_FullBodyBipedIK.references.head;
    }
    if ((UnityEngine.Object) this.m_AimIK != (UnityEngine.Object) null || (UnityEngine.Object) this.m_LookAtIK != (UnityEngine.Object) null)
    {
      this.m_Target = new GameObject(this.gameObject.name + " IK Target").transform;
      if ((UnityEngine.Object) this.m_LookAtIK != (UnityEngine.Object) null)
      {
        this.m_LookAtIK.solver.target = this.m_Target;
        this.m_LookAtIK.enabled = false;
      }
      if ((UnityEngine.Object) this.m_AimIK != (UnityEngine.Object) null)
      {
        this.m_AimIK.solver.target = this.m_Target;
        this.m_AimIK.enabled = false;
      }
      if ((UnityEngine.Object) this.m_Head == (UnityEngine.Object) null)
      {
        Debug.LogError((object) "Error: No head is specified.");
        this.enabled = false;
        return;
      }
    }
    this.m_PositionSpring.Initialize(false, true);
    this.m_RotationSpring.Initialize(true, true);
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    this.m_LookSource = lookSource;
    this.enabled = this.m_LookSource != null;
  }

  private void DetermineDominantHand()
  {
    if ((UnityEngine.Object) this.m_FullBodyBipedIK == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.m_Inventory == (UnityEngine.Object) null)
      this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_GameObject);
    Item obj = (Item) null;
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_Inventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && activeItem.DominantItem)
      {
        obj = activeItem;
        break;
      }
    }
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      this.m_DominantSlotID = -1;
    else
      this.m_DominantSlotID = obj.SlotID;
  }

  private void OnEquipItem(Item item, int slotID) => this.DetermineDominantHand();

  private void OnUnequipItem(Item item, int slotID) => this.DetermineDominantHand();

  private void OnAim(bool aim) => this.m_Aiming = aim;

  public void SetAiming(bool aiming) => this.m_Aiming = aiming;

  public void SetTarget(Transform target) => this.m_Target = target;

  private void OnUseStart(bool start, Use useAbility)
  {
    if (useAbility.SlotID != -1 && useAbility.SlotID != this.m_DominantSlotID)
      return;
    this.m_ItemInUse = start;
  }

  private void OnAddForce(int slotID, Vector3 positionalForce, Vector3 rotationalForce)
  {
    this.m_PositionSpring.AddForce(positionalForce);
    this.m_RotationSpring.AddForce(rotationalForce);
  }

  public override void SetItemIKTargets(
    Transform itemTransform,
    Transform itemHand,
    Transform nonDominantHandTarget,
    Transform nonDominantHandElbowTarget)
  {
    if ((UnityEngine.Object) this.m_AimIK != (UnityEngine.Object) null)
      this.m_AimIK.solver.transform = itemTransform;
    if (!((UnityEngine.Object) this.m_FullBodyBipedIK != (UnityEngine.Object) null))
      return;
    IKEffector ikEffector1;
    IKEffector shoulderEffector;
    if ((UnityEngine.Object) this.m_FullBodyBipedIK.references.rightHand == (UnityEngine.Object) itemHand)
    {
      ikEffector1 = this.m_FullBodyBipedIK.solver.leftHandEffector;
      shoulderEffector = this.m_FullBodyBipedIK.solver.leftShoulderEffector;
    }
    else
    {
      ikEffector1 = this.m_FullBodyBipedIK.solver.rightHandEffector;
      shoulderEffector = this.m_FullBodyBipedIK.solver.rightShoulderEffector;
    }
    ikEffector1.target = nonDominantHandTarget;
    IKEffector ikEffector2 = ikEffector1;
    IKEffector ikEffector3 = ikEffector1;
    int num1 = (UnityEngine.Object) ikEffector1.target != (UnityEngine.Object) null ? 1 : 0;
    double num2;
    float num3 = (float) (num2 = (double) num1);
    ikEffector3.rotationWeight = (float) num2;
    double num4 = (double) num3;
    ikEffector2.positionWeight = (float) num4;
    shoulderEffector.target = nonDominantHandElbowTarget;
    shoulderEffector.positionWeight = (UnityEngine.Object) shoulderEffector.target != (UnityEngine.Object) null ? 1f : 0.0f;
  }

  public override void SetAbilityIKTarget(
    Transform target,
    CharacterIKBase.IKGoal ikGoal,
    float duration)
  {
    if ((UnityEngine.Object) this.m_InteractionSystem == (UnityEngine.Object) null)
      Debug.LogError((object) "Error: The character must have the Interaction System component in order for the ability to set an IK target.");
    else if ((UnityEngine.Object) target == (UnityEngine.Object) null)
    {
      this.m_InteractionSystem.StopInteraction(this.IKGoalToEffector(ikGoal));
    }
    else
    {
      InteractionObject cachedComponent = GameObjectExtensions.GetCachedComponent<InteractionObject>(target.gameObject);
      if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
        Debug.LogError((object) $"Error: The target {target.name} must have the FinalIK Interaction Object attached.");
      else
        this.m_InteractionSystem.StartInteraction(this.IKGoalToEffector(ikGoal), cachedComponent, false);
    }
  }

  private FullBodyBipedEffector IKGoalToEffector(CharacterIKBase.IKGoal ikGoal)
  {
    switch (ikGoal)
    {
      case CharacterIKBase.IKGoal.LeftHand:
        return FullBodyBipedEffector.LeftHand;
      case CharacterIKBase.IKGoal.LeftElbow:
        return FullBodyBipedEffector.LeftShoulder;
      case CharacterIKBase.IKGoal.RightHand:
        return FullBodyBipedEffector.RightHand;
      case CharacterIKBase.IKGoal.RightElbow:
        return FullBodyBipedEffector.RightShoulder;
      case CharacterIKBase.IKGoal.LeftFoot:
        return FullBodyBipedEffector.LeftFoot;
      case CharacterIKBase.IKGoal.LeftKnee:
        return FullBodyBipedEffector.LeftThigh;
      case CharacterIKBase.IKGoal.RightFoot:
        return FullBodyBipedEffector.RightFoot;
      case CharacterIKBase.IKGoal.RightKnee:
        return FullBodyBipedEffector.RightThigh;
      default:
        return FullBodyBipedEffector.Body;
    }
  }

  public override void Move(bool fixedUpdate)
  {
    if (!fixedUpdate || this.m_CharacterLocomotion.UpdateLocation != KinematicObjectManager.UpdateLocation.FixedUpdate)
      return;
    this.m_Moved = true;
    this.UpdateIK();
  }

  public void Update()
  {
    if (!this.m_Moved || this.m_CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.Update)
      return;
    this.m_Moved = false;
    this.UpdateIK();
  }

  public void LateUpdate()
  {
    if (this.m_CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.FixedUpdate)
      return;
    this.UpdateIK();
  }

  private void UpdateIK()
  {
    if ((UnityEngine.Object) this.m_Target != (UnityEngine.Object) null)
    {
      Vector3 forward = this.m_LookSource.LookDirection(this.m_Head.position, false, 0, true);
      Vector3 localPosition = this.m_LookAtOffset * this.m_LookSource.LookDirectionDistance;
      localPosition.z += this.m_LookSource.LookDirectionDistance;
      this.m_Target.position = (UnityEngine.Object) this.m_AimTarget == (UnityEngine.Object) null ? MathUtility.TransformPoint(this.m_Head.position, Quaternion.LookRotation(forward), localPosition) : this.m_AimTarget.transform.position;
      if ((UnityEngine.Object) this.m_AimIK != (UnityEngine.Object) null && (UnityEngine.Object) this.m_AimIK.solver.transform != (UnityEngine.Object) null && (this.m_Aiming || this.m_ItemInUse))
      {
        this.m_AimIK.solver.axis = this.m_AimIK.solver.transform.InverseTransformVector(this.m_Transform.rotation * Quaternion.Euler(this.m_RotationSpring.Value) * this.m_AnimatedAimDirection);
        this.m_AimIK.solver.Update();
      }
      if ((UnityEngine.Object) this.m_LookAtIK != (UnityEngine.Object) null)
        this.m_LookAtIK.solver.Update();
    }
    if (!((UnityEngine.Object) this.m_FullBodyBipedIK != (UnityEngine.Object) null))
      return;
    this.m_FullBodyBipedIK.solver.leftHandEffector.positionOffset = this.m_FullBodyBipedIK.solver.rightHandEffector.positionOffset = this.m_PositionSpring.Value;
    if (this.m_OnUpdateIKPosition != null || this.m_OnUpdateIKRotation != null)
    {
      this.UpdateEffectorPositionRotation(CharacterIKBase.IKGoal.LeftHand, this.m_FullBodyBipedIK.solver.leftHandEffector);
      this.UpdateEffectorPositionRotation(CharacterIKBase.IKGoal.RightHand, this.m_FullBodyBipedIK.solver.rightHandEffector);
      this.UpdateEffectorPositionRotation(CharacterIKBase.IKGoal.LeftFoot, this.m_FullBodyBipedIK.solver.leftFootEffector);
      this.UpdateEffectorPositionRotation(CharacterIKBase.IKGoal.RightFoot, this.m_FullBodyBipedIK.solver.rightFootEffector);
    }
    this.m_FullBodyBipedIK.solver.Update();
  }

  private void UpdateEffectorPositionRotation(CharacterIKBase.IKGoal ikGoal, IKEffector effector)
  {
    if (this.m_OnUpdateIKPosition != null)
      effector.position = this.m_OnUpdateIKPosition(ikGoal, effector.position, effector.rotation);
    if (this.m_OnUpdateIKRotation == null)
      return;
    effector.rotation = this.m_OnUpdateIKRotation(ikGoal, effector.rotation, effector.position);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.enabled = false;
  }

  private void OnRespawn() => this.enabled = true;

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
