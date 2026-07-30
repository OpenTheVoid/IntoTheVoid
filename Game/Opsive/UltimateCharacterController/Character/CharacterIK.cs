// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CharacterIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class CharacterIK : CharacterIKBase
{
  [Tooltip("The index of the base layer within the Animator Controller.")]
  [SerializeField]
  protected int m_BaseLayerIndex;
  [Tooltip("The index of the upper body layer within the Animator Controller.")]
  [SerializeField]
  protected int m_UpperBodyLayerIndex = 4;
  [Tooltip("The layers that the component should use when determining the objects to test against.")]
  [SerializeField]
  protected LayerMask m_LayerMask = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.Overlay | 1 << LayerManager.Water | 1 << LayerManager.UI | 1 << LayerManager.VisualEffect | 1 << LayerManager.SubCharacter | 1 << LayerManager.Character);
  [Tooltip("An offset to apply to the look at direction for the body and arms.")]
  [SerializeField]
  protected Vector3 m_LookAtOffset;
  [InspectorFoldout("Body")]
  [Tooltip("Determines how much weight is applied to the body when looking at the target. (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_LookAtBodyWeight = 0.05f;
  [Tooltip("Determines how much weight is applied to the head when looking at the target. (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_LookAtHeadWeight = 0.425f;
  [Tooltip("Determines how much weight is applied to the eyes when looking at the target. (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_LookAtEyesWeight = 1f;
  [Tooltip("A value of 0 means the character is completely unrestrained in motion, 1 means the character motion completely clamped (look at becomes impossible) (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_LookAtClampWeight = 0.35f;
  [Tooltip("The speed at which the look at weight should adjust.")]
  [SerializeField]
  protected float m_LookAtAdjustmentSpeed = 0.2f;
  [Tooltip("The speed at which the hips position should adjust to using IK and not using IK.")]
  [SerializeField]
  protected float m_HipsPositionAdjustmentSpeed = 4f;
  [InspectorFoldout("Feet")]
  [Tooltip("The offset of the foot between the foot bone and the base of the foot.")]
  [SerializeField]
  protected float m_FootOffsetAdjustment = 0.005f;
  [Tooltip("The speed at which the foot weight should adjust to when foot IK is active.")]
  [SerializeField]
  protected float m_FootWeightActiveAdjustmentSpeed = 10f;
  [Tooltip("The speed at which the foot weight should adjust to when foot IK is inactive.")]
  [SerializeField]
  protected float m_FootWeightInactiveAdjustmentSpeed = 2f;
  [InspectorFoldout("Upper Arm")]
  [Tooltip("Determines how much weight is applied to the upper arms when looking at the target (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_UpperArmWeight = 1f;
  [Tooltip("The speed at which the upper arm rotation should adjust to using IK and not using IK.")]
  [SerializeField]
  protected float m_UpperArmAdjustmentSpeed = 10f;
  [InspectorFoldout("Hands")]
  [Tooltip("Determines how much weight is applied to the hands when looking at the target (0-1).")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_HandWeight = 1f;
  [Tooltip("The speed at which the hand position/rotation should adjust to using IK and not using IK.")]
  [SerializeField]
  protected float m_HandAdjustmentSpeed = 10f;
  [Tooltip("Specifies a local offset to add to the position of the hands.")]
  [SerializeField]
  protected Vector3 m_HandPositionOffset;
  [Tooltip("The left hand positional spring used for IK movement.")]
  [SerializeField]
  protected Spring m_LeftHandPositionSpring = new Spring();
  [Tooltip("The left hand rotational spring used for IK movement.")]
  [SerializeField]
  protected Spring m_LeftHandRotationSpring = new Spring(0.2f, 0.05f);
  [Tooltip("The right hand positional spring used for IK movement.")]
  [SerializeField]
  protected Spring m_RightHandPositionSpring = new Spring();
  [Tooltip("The right hand rotational spring used for IK movement.")]
  [SerializeField]
  protected Spring m_RightHandRotationSpring = new Spring(0.2f, 0.05f);
  private GameObject m_GameObject;
  private Transform m_Transform;
  private Animator m_Animator;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private ILookSource m_LookSource;
  private InventoryBase m_Inventory;
  private RaycastHit m_RaycastHit;
  private Transform m_Head;
  private Transform m_Hips;
  private Transform m_LeftFoot;
  private Transform m_RightFoot;
  private Transform m_LeftToes;
  private Transform m_RightToes;
  private Transform m_LeftLowerLeg;
  private Transform m_RightLowerLeg;
  private Transform m_LeftHand;
  private Transform m_RightHand;
  private Transform m_LeftUpperArm;
  private Transform m_RightUpperArm;
  private bool m_ImmediatePosition;
  private bool m_Aiming;
  private bool m_ItemInUse;
  private float m_LookAtBodyIKWeight;
  private float m_LookAtHeadIKWeight;
  private float m_LookAtEyesIKWeight;
  private Vector3 m_HipsPosition;
  private float m_HipsOffset;
  private float[] m_FootOffset = new float[2];
  private float[] m_FootIKWeight = new float[2];
  private float[] m_MaxLegLength = new float[2];
  private float[] m_RaycastDistance = new float[2];
  private float[] m_GroundDistance = new float[2];
  private Vector3[] m_GroundPoint = new Vector3[2];
  private Vector3[] m_GroundNormal = new Vector3[2];
  private float[] m_HandRotationIKWeight = new float[2];
  private float[] m_HandPositionIKWeight = new float[2];
  private int[] m_HandSlotID = new int[2];
  private Transform m_DominantHand;
  private Transform m_NonDominantHand;
  private float m_DominantUpperArmWeight;
  private Transform m_DominantUpperArm;
  private Vector3 m_DominantHandPosition;
  private Vector3 m_NonDominantHandOffset;
  private Vector3 m_NonDominantHandPosition;
  private int m_DominantSlotID;
  private Vector3 m_HandOffset;
  private bool m_Unequipping;
  private Transform m_LeftHandItemIKTarget;
  private Transform m_RightHandItemIKTarget;
  private Transform m_LeftHandItemIKHintTarget;
  private Transform m_RightHandItemIKHintTarget;
  private Transform[] m_IKTarget;
  private Transform[] m_AbilityIKTarget;
  private Transform[] m_InterpolationTarget;
  private float[] m_StartInterpolation;
  private float[] m_InterpolationDuration;
  private bool m_InterpolateIKTargets;
  private bool m_RequireSecondHandPositioning;
  private Vector3 m_PrevLeftHandPositionSpringValue;
  private Vector3 m_PrevLeftHandPositionSpringVelocity;
  private Vector3 m_PrevLeftHandRotationSpringValue;
  private Vector3 m_PrevLeftHandRotationSpringVelocity;
  private Vector3 m_PrevRightHandPositionSpringValue;
  private Vector3 m_PrevRightHandPositionSpringVelocity;
  private Vector3 m_PrevRightHandRotationSpringValue;
  private Vector3 m_PrevRightHandRotationSpringVelocity;
  private bool m_Enable;

  public LayerMask LayerMask
  {
    get => this.m_LayerMask;
    set => this.m_LayerMask = value;
  }

  public Vector3 LookAtOffset
  {
    get => this.m_LookAtOffset;
    set => this.m_LookAtOffset = value;
  }

  public float LookAtBodyWeight
  {
    get => this.m_LookAtBodyWeight;
    set => this.m_LookAtBodyWeight = value;
  }

  public float LookAtHeadWeight
  {
    get => this.m_LookAtHeadWeight;
    set => this.m_LookAtHeadWeight = value;
  }

  public float LookAtEyesWeight
  {
    get => this.m_LookAtEyesWeight;
    set => this.m_LookAtEyesWeight = value;
  }

  public float LookAtClampWeight
  {
    get => this.m_LookAtClampWeight;
    set => this.m_LookAtClampWeight = value;
  }

  public float LookAtAdjustmentSpeed
  {
    get => this.m_LookAtAdjustmentSpeed;
    set => this.m_LookAtAdjustmentSpeed = value;
  }

  public float HipsPositionAdjustmentSpeed
  {
    get => this.m_HipsPositionAdjustmentSpeed;
    set
    {
      this.m_HipsPositionAdjustmentSpeed = value;
      if ((double) this.m_HipsPositionAdjustmentSpeed != 0.0)
        return;
      this.m_HipsOffset = 0.0f;
    }
  }

  public float FootOffsetAdjustment
  {
    get => this.m_FootOffsetAdjustment;
    set => this.m_FootOffsetAdjustment = value;
  }

  public float FootWeightActiveAdjustmentSpeed
  {
    get => this.m_FootWeightActiveAdjustmentSpeed;
    set => this.m_FootWeightActiveAdjustmentSpeed = value;
  }

  public float FootWeightInactiveAdjustmentSpeed
  {
    get => this.m_FootWeightInactiveAdjustmentSpeed;
    set => this.m_FootWeightInactiveAdjustmentSpeed = value;
  }

  public float UpperArmWeight
  {
    get => this.m_UpperArmWeight;
    set => this.m_UpperArmWeight = value;
  }

  public float UpperArmAdjustmentSpeed
  {
    get => this.m_UpperArmAdjustmentSpeed;
    set => this.m_UpperArmAdjustmentSpeed = value;
  }

  public float HandWeight
  {
    get => this.m_HandWeight;
    set => this.m_HandWeight = value;
  }

  public float HandAdjustmentSpeed
  {
    get => this.m_HandAdjustmentSpeed;
    set => this.m_HandAdjustmentSpeed = value;
  }

  public Vector3 HandPositionOffset
  {
    get => this.m_HandPositionOffset;
    set => this.m_HandPositionOffset = value;
  }

  public Spring LeftHandPositionSpring
  {
    get => this.m_LeftHandPositionSpring;
    set
    {
      this.m_LeftHandPositionSpring = value;
      if (this.m_LeftHandPositionSpring == null)
        return;
      this.m_LeftHandPositionSpring.Initialize(false, true);
    }
  }

  public Spring LeftHandRotationSpring
  {
    get => this.m_LeftHandRotationSpring;
    set
    {
      this.m_LeftHandRotationSpring = value;
      if (this.m_LeftHandRotationSpring == null)
        return;
      this.m_LeftHandRotationSpring.Initialize(true, true);
    }
  }

  public Spring RightHandPositionSpring
  {
    get => this.m_RightHandPositionSpring;
    set
    {
      this.m_RightHandPositionSpring = value;
      if (this.m_RightHandPositionSpring == null)
        return;
      this.m_RightHandPositionSpring.Initialize(false, true);
    }
  }

  public Spring RightHandRotationSpring
  {
    get => this.m_RightHandPositionSpring;
    set
    {
      this.m_RightHandPositionSpring = value;
      if (this.m_RightHandPositionSpring == null)
        return;
      this.m_RightHandPositionSpring.Initialize(true, true);
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_Animator = GameObjectExtensions.GetCachedComponent<Animator>(this.m_GameObject);
    if (!this.m_Animator.isHuman)
    {
      Debug.LogError((object) "Error: The CharacterIK component only works with humanoid models.");
      this.m_Enable = this.enabled = false;
    }
    else
    {
      this.m_Head = this.m_Animator.GetBoneTransform(HumanBodyBones.Head);
      if ((UnityEngine.Object) this.m_Head == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: The Head bone is not assigned to the character {this.m_GameObject.name}.");
        this.m_Enable = this.enabled = false;
      }
      else
      {
        this.m_Hips = this.m_Animator.GetBoneTransform(HumanBodyBones.Hips);
        this.m_LeftFoot = this.m_Animator.GetBoneTransform(HumanBodyBones.LeftFoot);
        this.m_RightFoot = this.m_Animator.GetBoneTransform(HumanBodyBones.RightFoot);
        if ((UnityEngine.Object) this.m_LeftFoot == (UnityEngine.Object) null || (UnityEngine.Object) this.m_RightFoot == (UnityEngine.Object) null)
        {
          Debug.LogError((object) $"Error: The Left or Right foot bone is not assigned to the character {this.m_GameObject.name}.");
          this.m_Enable = this.enabled = false;
        }
        else
        {
          this.m_LeftToes = this.m_Animator.GetBoneTransform(HumanBodyBones.LeftToes);
          this.m_RightToes = this.m_Animator.GetBoneTransform(HumanBodyBones.RightToes);
          this.m_LeftLowerLeg = this.m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
          this.m_RightLowerLeg = this.m_Animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
          this.m_LeftHand = this.m_Animator.GetBoneTransform(HumanBodyBones.LeftHand);
          this.m_RightHand = this.m_Animator.GetBoneTransform(HumanBodyBones.RightHand);
          if ((UnityEngine.Object) this.m_LeftHand == (UnityEngine.Object) null || (UnityEngine.Object) this.m_RightHand == (UnityEngine.Object) null)
          {
            Debug.LogError((object) $"Error: The Left or Right hand bone is not assigned to the character {this.m_GameObject.name}.");
            this.m_Enable = this.enabled = false;
          }
          else
          {
            this.m_LeftUpperArm = this.m_Animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            this.m_RightUpperArm = this.m_Animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
            this.m_ImmediatePosition = true;
            for (int index = 0; index < 2; ++index)
            {
              Transform transform = index == 0 ? this.m_LeftFoot : this.m_RightFoot;
              this.m_FootOffset[index] = this.m_Transform.InverseTransformPoint(transform.position).y - this.m_FootOffsetAdjustment;
              this.m_MaxLegLength[index] = this.m_Transform.InverseTransformPoint(index == 0 ? this.m_LeftLowerLeg.position : this.m_RightLowerLeg.position).y - this.m_FootOffsetAdjustment;
            }
            this.m_HipsPosition = this.m_Transform.InverseTransformPoint(this.m_Hips.position);
            ItemSlot componentInChildren1 = this.m_LeftHand.GetComponentInChildren<ItemSlot>();
            if ((UnityEngine.Object) componentInChildren1 != (UnityEngine.Object) null)
              this.m_HandSlotID[0] = componentInChildren1.ID;
            ItemSlot componentInChildren2 = this.m_RightHand.GetComponentInChildren<ItemSlot>();
            if ((UnityEngine.Object) componentInChildren2 != (UnityEngine.Object) null)
              this.m_HandSlotID[1] = componentInChildren2.ID;
            int length = 8;
            this.m_IKTarget = new Transform[length];
            this.m_AbilityIKTarget = new Transform[length];
            this.m_InterpolationTarget = new Transform[length];
            this.m_StartInterpolation = new float[length];
            this.m_InterpolationDuration = new float[length];
            for (int index = 0; index < this.m_StartInterpolation.Length; ++index)
              this.m_StartInterpolation[index] = -1f;
            this.m_LeftHandPositionSpring.Initialize(false, true);
            this.m_LeftHandRotationSpring.Initialize(true, true);
            this.m_RightHandPositionSpring.Initialize(false, true);
            this.m_RightHandRotationSpring.Initialize(true, true);
            Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
            Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
            Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
            Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
            Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAim));
            Opsive.Shared.Events.EventHandler.RegisterEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", new Action<bool, Use>(this.OnUseStart));
            Opsive.Shared.Events.EventHandler.RegisterEvent<int, Vector3, Vector3, bool>((object) this.m_GameObject, "OnAddSecondaryForce", new Action<int, Vector3, Vector3, bool>(this.OnAddForce));
            Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorWillSnap", new Action(this.ImmediatePosition));
            Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
            Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
            Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
            this.m_Enable = this.enabled;
            this.enabled = false;
          }
        }
      }
    }
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    bool enabled = this.enabled;
    this.m_LookSource = lookSource;
    this.enabled = this.m_Enable && this.m_LookSource != null;
    if (!this.enabled || enabled)
      return;
    this.m_Animator.Update(0.0f);
  }

  public override void SetItemIKTargets(
    Transform itemTransform,
    Transform itemHand,
    Transform nonDominantHandTarget,
    Transform nonDominantHandElbowTarget)
  {
    if ((UnityEngine.Object) itemHand == (UnityEngine.Object) this.m_RightHand)
    {
      this.m_LeftHandItemIKTarget = nonDominantHandTarget;
      this.m_LeftHandItemIKHintTarget = nonDominantHandElbowTarget;
    }
    else
    {
      this.m_RightHandItemIKTarget = nonDominantHandTarget;
      this.m_RightHandItemIKHintTarget = nonDominantHandElbowTarget;
    }
    this.UpdateIKTargets();
  }

  public override void SetAbilityIKTarget(
    Transform target,
    CharacterIKBase.IKGoal ikGoal,
    float duration)
  {
    if ((UnityEngine.Object) this.m_InterpolationTarget[(int) ikGoal] == (UnityEngine.Object) null)
    {
      GameObject gameObject = new GameObject("IK Interpolation " + ikGoal.ToString());
      this.m_InterpolationTarget[(int) ikGoal] = gameObject.transform;
      this.m_InterpolationTarget[(int) ikGoal].SetParentOrigin(this.m_Transform);
    }
    this.m_StartInterpolation[(int) ikGoal] = Time.time;
    this.m_InterpolationDuration[(int) ikGoal] = duration;
    this.SetAbilityIKTarget(target, ikGoal);
  }

  private void SetAbilityIKTarget(Transform target, CharacterIKBase.IKGoal ikGoal)
  {
    this.m_AbilityIKTarget[(int) ikGoal] = target;
    this.m_InterpolateIKTargets = true;
    this.UpdateIKTargets();
  }

  private void UpdateIKTargets()
  {
    this.m_IKTarget[0] = (double) this.m_StartInterpolation[0] != -1.0 ? this.m_InterpolationTarget[0] : ((UnityEngine.Object) this.m_AbilityIKTarget[0] != (UnityEngine.Object) null ? this.m_AbilityIKTarget[0] : this.m_LeftHandItemIKTarget);
    this.m_IKTarget[1] = (double) this.m_StartInterpolation[1] != -1.0 ? this.m_InterpolationTarget[1] : ((UnityEngine.Object) this.m_AbilityIKTarget[1] != (UnityEngine.Object) null ? this.m_AbilityIKTarget[1] : this.m_LeftHandItemIKHintTarget);
    this.m_IKTarget[2] = (double) this.m_StartInterpolation[2] != -1.0 ? this.m_InterpolationTarget[2] : ((UnityEngine.Object) this.m_AbilityIKTarget[2] != (UnityEngine.Object) null ? this.m_AbilityIKTarget[2] : this.m_RightHandItemIKTarget);
    this.m_IKTarget[3] = (double) this.m_StartInterpolation[3] != -1.0 ? this.m_InterpolationTarget[3] : ((UnityEngine.Object) this.m_AbilityIKTarget[3] != (UnityEngine.Object) null ? this.m_AbilityIKTarget[3] : this.m_RightHandItemIKHintTarget);
    for (int index = 0; index < 4; ++index)
    {
      this.m_RequireSecondHandPositioning = (UnityEngine.Object) this.m_IKTarget[index] != (UnityEngine.Object) null;
      if (this.m_RequireSecondHandPositioning)
        break;
    }
    for (int index = 4; index < 8; ++index)
      this.m_IKTarget[index] = (double) this.m_StartInterpolation[index] != -1.0 ? this.m_InterpolationTarget[index] : this.m_AbilityIKTarget[index];
  }

  private void OnEquipItem(Item item, int slotID) => this.DetermineDominantHand();

  private void OnUnequipItem(Item item, int slotID) => this.DetermineDominantHand();

  private void DetermineDominantHand()
  {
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
    {
      this.m_Unequipping = true;
      if ((double) this.m_DominantUpperArmWeight != 0.0)
        return;
      this.m_DominantHand = (Transform) null;
      this.m_NonDominantHand = (Transform) null;
      this.m_DominantUpperArm = (Transform) null;
      this.m_DominantSlotID = -1;
    }
    else
    {
      this.m_Unequipping = false;
      if (obj.SlotID == this.m_HandSlotID[0])
      {
        this.m_DominantHand = this.m_LeftHand;
        this.m_NonDominantHand = this.m_RightHand;
        this.m_DominantUpperArm = this.m_LeftUpperArm;
        this.m_DominantSlotID = obj.SlotID;
      }
      else
      {
        if (obj.SlotID != this.m_HandSlotID[1])
          return;
        this.m_DominantHand = this.m_RightHand;
        this.m_NonDominantHand = this.m_LeftHand;
        this.m_DominantUpperArm = this.m_RightUpperArm;
        this.m_DominantSlotID = obj.SlotID;
      }
    }
  }

  private void OnAim(bool aim) => this.m_Aiming = aim;

  private void OnUseStart(bool start, Use useAbility)
  {
    if (useAbility.SlotID != -1 && useAbility.SlotID != this.m_DominantSlotID)
      return;
    this.m_ItemInUse = start;
  }

  private void OnAddForce(
    int slotID,
    Vector3 positionalForce,
    Vector3 rotationalForce,
    bool globalForce)
  {
    if (globalForce || slotID == this.m_HandSlotID[0])
    {
      this.m_LeftHandPositionSpring.AddForce(positionalForce);
      this.m_LeftHandRotationSpring.AddForce(rotationalForce);
    }
    if (!globalForce && slotID != this.m_HandSlotID[1])
      return;
    this.m_RightHandPositionSpring.AddForce(positionalForce);
    this.m_RightHandRotationSpring.AddForce(rotationalForce);
  }

  public override void Move(bool fixedUpdate)
  {
    this.m_Hips.position = this.m_Transform.TransformPoint(this.m_HipsPosition);
    if (!this.m_ImmediatePosition)
      return;
    this.m_ImmediatePosition = false;
  }

  private void OnAnimatorIK(int layerIndex)
  {
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    if (layerIndex == this.m_BaseLayerIndex)
    {
      this.UpdateTargetInterpolations();
      this.PositionLowerBody();
      this.LookAtTarget();
    }
    else if (layerIndex == this.m_UpperBodyLayerIndex)
    {
      this.RotateHands();
      this.RotateUpperArms();
      this.PositionHands();
    }
    else if (this.m_RequireSecondHandPositioning)
      this.PositionHands();
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
  }

  private void PositionLowerBody()
  {
    float b = this.m_CharacterLocomotion.ColliderSpacing;
    if (this.m_CharacterLocomotion.Grounded && this.m_CharacterLocomotion.UsingVerticalCollisionDetection)
    {
      for (int index = 0; index < 2; ++index)
      {
        if ((UnityEngine.Object) this.m_IKTarget[index == 0 ? 4 : 6] != (UnityEngine.Object) null)
        {
          this.m_GroundDistance[index] = float.MaxValue;
        }
        else
        {
          Transform targetTransform1 = index == 0 ? this.m_LeftFoot : this.m_RightFoot;
          Transform lowerLeg = index == 0 ? this.m_LeftLowerLeg : this.m_RightLowerLeg;
          float distance;
          if (Physics.Raycast(this.GetFootRaycastPosition(targetTransform1, lowerLeg, out distance), -this.m_CharacterLocomotion.Up, out this.m_RaycastHit, distance + this.m_FootOffset[index] + this.m_MaxLegLength[index], (int) this.m_LayerMask, QueryTriggerInteraction.Ignore) && (double) this.m_Transform.InverseTransformPoint(this.m_RaycastHit.point).y < (double) this.m_CharacterLocomotion.MaxStepHeight)
          {
            this.m_RaycastDistance[index] = distance * this.m_Transform.lossyScale.y;
            this.m_GroundDistance[index] = this.m_RaycastHit.distance;
            this.m_GroundPoint[index] = this.m_RaycastHit.point;
            this.m_GroundNormal[index] = this.m_RaycastHit.normal;
          }
          else
            this.m_GroundDistance[index] = float.MaxValue;
          Transform targetTransform2 = index == 0 ? this.m_LeftToes : this.m_RightToes;
          if ((UnityEngine.Object) targetTransform2 != (UnityEngine.Object) null && Physics.Raycast(this.GetFootRaycastPosition(targetTransform2, lowerLeg, out distance), -this.m_CharacterLocomotion.Up, out this.m_RaycastHit, distance + this.m_FootOffset[index] + this.m_MaxLegLength[index], (int) this.m_LayerMask, QueryTriggerInteraction.Ignore) && (double) this.m_Transform.InverseTransformPoint(this.m_RaycastHit.point).y < (double) this.m_CharacterLocomotion.MaxStepHeight && (double) this.m_RaycastHit.distance + (double) this.m_CharacterLocomotion.ColliderSpacing < (double) this.m_GroundDistance[index] && this.m_RaycastHit.normal == this.m_CharacterLocomotion.Up)
          {
            this.m_RaycastDistance[index] = distance * this.m_Transform.lossyScale.y;
            this.m_GroundDistance[index] = this.m_RaycastHit.distance;
            this.m_GroundPoint[index] = this.m_RaycastHit.point;
            this.m_GroundNormal[index] = this.m_RaycastHit.normal;
          }
          if ((double) this.m_GroundDistance[index] != 3.4028234663852886E+38)
          {
            Transform transform = index == 0 ? this.m_LeftFoot : this.m_RightFoot;
            float num;
            if ((double) (num = this.m_GroundDistance[index] - this.m_RaycastDistance[index] - this.m_Transform.InverseTransformPoint(transform.position).y) > (double) b)
              b = num;
          }
        }
      }
    }
    this.m_HipsOffset = this.m_ImmediatePosition ? b : Mathf.Lerp(this.m_HipsOffset, b, this.m_HipsPositionAdjustmentSpeed * Time.deltaTime);
    this.m_HipsPosition = this.m_Transform.InverseTransformPoint(this.m_Hips.position);
    this.m_HipsPosition.y -= this.m_HipsOffset;
    for (int index1 = 0; index1 < 2; ++index1)
    {
      AvatarIKGoal goal = index1 == 0 ? AvatarIKGoal.LeftFoot : AvatarIKGoal.RightFoot;
      Vector3 vector3 = this.m_Animator.GetIKPosition(goal);
      Quaternion goalRotation = this.m_Animator.GetIKRotation(goal);
      float target = 0.0f;
      float num = this.m_FootWeightInactiveAdjustmentSpeed;
      Transform[] ikTarget = this.m_IKTarget;
      int index2 = index1 == 0 ? 4 : 6;
      Transform transform;
      if ((UnityEngine.Object) (transform = ikTarget[index2]) != (UnityEngine.Object) null)
      {
        vector3 = transform.position;
        goalRotation = transform.rotation;
        target = 1f;
        num = this.m_FootWeightActiveAdjustmentSpeed;
      }
      else if (this.m_CharacterLocomotion.Grounded && (double) this.m_GroundDistance[index1] != 3.4028234663852886E+38 && (double) this.m_GroundDistance[index1] > 0.0 && (double) this.m_Transform.InverseTransformDirection(vector3 - this.m_GroundPoint[index1]).y - (double) this.m_FootOffset[index1] - (double) this.m_HipsOffset < 0.0)
      {
        vector3 = this.m_Transform.TransformPoint(this.m_Transform.InverseTransformPoint(vector3) with
        {
          y = this.m_Transform.InverseTransformPoint(this.m_GroundPoint[index1]).y
        }) + this.m_CharacterLocomotion.Up * (this.m_FootOffset[index1] + this.m_HipsOffset);
        goalRotation = Quaternion.LookRotation(Vector3.Cross(this.m_GroundNormal[index1], goalRotation * -Vector3.right), this.m_CharacterLocomotion.Up);
        target = 1f;
        num = this.m_FootWeightActiveAdjustmentSpeed;
      }
      this.m_FootIKWeight[index1] = (double) num != 0.0 ? Mathf.Clamp01(this.m_ImmediatePosition ? target : Mathf.MoveTowards(this.m_FootIKWeight[index1], target, num * Time.deltaTime)) : 0.0f;
      if (this.m_OnUpdateIKPosition != null)
        vector3 = this.m_OnUpdateIKPosition(index1 == 0 ? CharacterIKBase.IKGoal.LeftFoot : CharacterIKBase.IKGoal.RightFoot, vector3, goalRotation);
      if (this.m_OnUpdateIKRotation != null)
        goalRotation = this.m_OnUpdateIKRotation(index1 == 0 ? CharacterIKBase.IKGoal.LeftFoot : CharacterIKBase.IKGoal.RightFoot, goalRotation, vector3);
      this.m_Animator.SetIKPosition(goal, vector3);
      this.m_Animator.SetIKRotation(goal, goalRotation);
      this.m_Animator.SetIKPositionWeight(goal, this.m_FootIKWeight[index1]);
      this.m_Animator.SetIKRotationWeight(goal, this.m_FootIKWeight[index1]);
    }
    if ((UnityEngine.Object) this.m_IKTarget[5] != (UnityEngine.Object) null)
    {
      this.m_Animator.SetIKHintPosition(AvatarIKHint.LeftKnee, this.m_IKTarget[5].position);
      this.m_Animator.SetIKHintPositionWeight(AvatarIKHint.LeftKnee, this.m_FootIKWeight[0]);
    }
    if (!((UnityEngine.Object) this.m_IKTarget[7] != (UnityEngine.Object) null))
      return;
    this.m_Animator.SetIKHintPosition(AvatarIKHint.RightKnee, this.m_IKTarget[7].position);
    this.m_Animator.SetIKHintPositionWeight(AvatarIKHint.RightKnee, this.m_FootIKWeight[1]);
  }

  private Vector3 GetFootRaycastPosition(
    Transform targetTransform,
    Transform lowerLeg,
    out float distance)
  {
    Vector3 position = this.m_Transform.InverseTransformPoint(targetTransform.position);
    Vector3 vector3 = this.m_Transform.InverseTransformPoint(lowerLeg.position);
    distance = vector3.y - position.y;
    position.y = vector3.y;
    return this.m_Transform.TransformPoint(position);
  }

  private void LookAtTarget()
  {
    Vector3 forward = this.m_LookSource.LookDirection(this.m_Head.position, false, 0, true);
    Vector3 localPosition = this.m_LookAtOffset * this.m_LookSource.LookDirectionDistance;
    localPosition.z += this.m_LookSource.LookDirectionDistance;
    this.m_Animator.SetLookAtPosition(MathUtility.TransformPoint(this.m_Head.position, Quaternion.LookRotation(forward), localPosition));
    this.m_LookAtBodyIKWeight = this.m_ImmediatePosition ? this.m_LookAtBodyWeight : Mathf.Lerp(this.m_LookAtBodyIKWeight, this.m_LookAtBodyWeight, this.m_LookAtAdjustmentSpeed);
    this.m_LookAtHeadIKWeight = this.m_ImmediatePosition ? this.m_LookAtHeadWeight : Mathf.Lerp(this.m_LookAtHeadIKWeight, this.m_LookAtHeadWeight, this.m_LookAtAdjustmentSpeed);
    this.m_LookAtEyesIKWeight = this.m_ImmediatePosition ? this.m_LookAtHeadWeight : Mathf.Lerp(this.m_LookAtEyesIKWeight, this.m_LookAtHeadWeight, this.m_LookAtAdjustmentSpeed);
    this.m_Animator.SetLookAtWeight(1f, this.m_LookAtBodyIKWeight, this.m_LookAtHeadIKWeight, this.m_LookAtEyesIKWeight, this.m_LookAtClampWeight);
  }

  private void RotateHands()
  {
    AvatarIKGoal goal1 = (UnityEngine.Object) this.m_DominantHand == (UnityEngine.Object) this.m_RightHand ? AvatarIKGoal.RightHand : AvatarIKGoal.LeftHand;
    AvatarIKGoal goal2 = (UnityEngine.Object) this.m_DominantHand == (UnityEngine.Object) this.m_RightHand ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
    this.m_NonDominantHandOffset = MathUtility.InverseTransformPoint(this.m_Animator.GetIKPosition(goal1), this.m_Animator.GetIKRotation(goal1), this.m_Animator.GetIKPosition(goal2));
    Transform transform1 = (Transform) null;
    for (int index = 0; index < 2; ++index)
    {
      AvatarIKGoal goal3 = index == 0 ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
      Transform transform2 = index == 0 ? this.m_IKTarget[0] : this.m_IKTarget[2];
      float target = 0.0f;
      if ((double) this.m_HandWeight > 0.0 && ((UnityEngine.Object) transform2 != (UnityEngine.Object) null || this.m_Aiming || this.m_ItemInUse || this.m_CharacterLocomotion.FirstPersonPerspective || this.m_OnUpdateIKRotation != null))
        target = this.m_HandWeight;
      this.m_HandRotationIKWeight[index] = Mathf.Clamp01(this.m_ImmediatePosition ? target : Mathf.MoveTowards(this.m_HandRotationIKWeight[index], target, this.m_HandAdjustmentSpeed * Time.deltaTime));
      Quaternion goalRotation = this.m_Animator.GetIKRotation(goal3);
      if ((double) this.m_HandRotationIKWeight[index] > 0.0)
      {
        if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
        {
          goalRotation = this.m_Transform.rotation * this.m_IKTarget[index == 0 ? 0 : 2].localRotation;
        }
        else
        {
          if ((UnityEngine.Object) transform1 == (UnityEngine.Object) null)
            transform1 = (double) this.m_Transform.InverseTransformPoint(this.m_RightHand.position).z >= (double) this.m_Transform.InverseTransformPoint(this.m_LeftHand.position).z ? this.m_RightHand : this.m_LeftHand;
          goalRotation = Quaternion.LookRotation((this.m_LookSource.LookDirection(transform1.position, false, 0, true) + this.m_Transform.TransformDirection(this.m_LookAtOffset)).normalized, this.m_CharacterLocomotion.Up) * Quaternion.Inverse(this.m_Transform.rotation) * Quaternion.Euler(this.m_Transform.TransformDirection(index == 0 ? this.m_LeftHandRotationSpring.Value : this.m_RightHandRotationSpring.Value)) * goalRotation;
        }
      }
      float num = this.m_HandRotationIKWeight[index];
      if (this.m_OnUpdateIKRotation != null)
      {
        num = 1f;
        goalRotation = this.m_OnUpdateIKRotation(index == 0 ? CharacterIKBase.IKGoal.LeftHand : CharacterIKBase.IKGoal.RightHand, goalRotation, this.m_Animator.GetIKPosition(goal3));
      }
      this.m_Animator.SetIKRotation(goal3, goalRotation);
      this.m_Animator.SetIKRotationWeight(goal3, num);
    }
  }

  private void RotateUpperArms()
  {
    float target = 0.0f;
    if ((UnityEngine.Object) this.m_DominantUpperArm != (UnityEngine.Object) null && (double) this.m_UpperArmWeight > 0.0 && !this.m_Unequipping)
      target = this.m_UpperArmWeight;
    double dominantUpperArmWeight = (double) this.m_DominantUpperArmWeight;
    this.m_DominantUpperArmWeight = Mathf.Clamp01(this.m_ImmediatePosition ? target : Mathf.MoveTowards(this.m_DominantUpperArmWeight, target, this.m_UpperArmAdjustmentSpeed * Time.deltaTime));
    if (dominantUpperArmWeight > 0.0 && (double) this.m_DominantUpperArmWeight == 0.0)
      this.DetermineDominantHand();
    if (!((UnityEngine.Object) this.m_DominantUpperArm != (UnityEngine.Object) null))
      return;
    if ((double) this.m_DominantUpperArmWeight > 0.0)
    {
      Vector3 vector3_1 = this.m_Transform.InverseTransformDirection(this.m_LookSource.LookDirection(this.m_DominantUpperArm.position, false, 0, true));
      Vector3 vector3_2 = this.m_Transform.TransformDirection(this.m_Transform.InverseTransformDirection(this.m_Transform.forward) with
      {
        y = vector3_1.y
      }).normalized;
      if ((double) vector3_1.y < 0.0)
        vector3_2 = Vector3.Lerp(this.m_Transform.forward, vector3_2, 1f - Mathf.Abs(vector3_1.y));
      Quaternion rotation = Quaternion.Slerp(this.m_DominantUpperArm.rotation, Quaternion.FromToRotation(this.m_Transform.forward, vector3_2) * this.m_DominantUpperArm.rotation, this.m_DominantUpperArmWeight);
      Vector3 localPosition1 = Vector3.Scale(this.m_DominantUpperArm.InverseTransformPoint(this.m_DominantHand.position), this.m_DominantHand.lossyScale);
      this.m_DominantHandPosition = MathUtility.TransformPoint(this.m_DominantUpperArm.position, rotation, localPosition1);
      if ((double) this.m_HandRotationIKWeight[(UnityEngine.Object) this.m_DominantHand == (UnityEngine.Object) this.m_RightHand ? 0 : 1] > 0.0)
      {
        this.m_NonDominantHandPosition = MathUtility.TransformPoint(this.m_DominantHandPosition, this.m_Animator.GetIKRotation((UnityEngine.Object) this.m_DominantHand == (UnityEngine.Object) this.m_RightHand ? AvatarIKGoal.RightHand : AvatarIKGoal.LeftHand), this.m_NonDominantHandOffset);
      }
      else
      {
        Vector3 localPosition2 = Vector3.Scale(this.m_DominantUpperArm.InverseTransformPoint(this.m_NonDominantHand.position), this.m_NonDominantHand.lossyScale);
        this.m_NonDominantHandPosition = MathUtility.TransformPoint(this.m_DominantUpperArm.position, rotation, localPosition2);
      }
    }
    else
    {
      if (!((UnityEngine.Object) this.m_DominantHand != (UnityEngine.Object) null))
        return;
      this.m_HandOffset = Vector3.Scale(this.m_DominantHand.InverseTransformPoint(this.m_NonDominantHand.position), this.m_NonDominantHand.lossyScale);
    }
  }

  private void UpdateTargetInterpolations()
  {
    if (!this.m_InterpolateIKTargets)
      return;
    this.m_InterpolateIKTargets = false;
    bool flag = false;
    for (int index = 0; index < 8; ++index)
    {
      if ((double) this.m_StartInterpolation[index] != -1.0)
      {
        Quaternion quaternion = Quaternion.identity;
        Vector3 vector3;
        switch (index)
        {
          case 0:
            vector3 = this.m_Animator.GetIKPosition(AvatarIKGoal.LeftHand);
            quaternion = this.m_Animator.GetIKRotation(AvatarIKGoal.LeftHand);
            break;
          case 1:
            vector3 = this.m_Animator.GetIKHintPosition(AvatarIKHint.LeftElbow);
            break;
          case 2:
            vector3 = this.m_Animator.GetIKPosition(AvatarIKGoal.RightHand);
            quaternion = this.m_Animator.GetIKRotation(AvatarIKGoal.RightHand);
            break;
          case 3:
            vector3 = this.m_Animator.GetIKHintPosition(AvatarIKHint.RightElbow);
            break;
          case 4:
            vector3 = this.m_Animator.GetIKPosition(AvatarIKGoal.LeftFoot);
            quaternion = this.m_Animator.GetIKRotation(AvatarIKGoal.LeftFoot);
            break;
          case 5:
            vector3 = this.m_Animator.GetIKHintPosition(AvatarIKHint.LeftKnee);
            break;
          case 6:
            vector3 = this.m_Animator.GetIKPosition(AvatarIKGoal.RightFoot);
            quaternion = this.m_Animator.GetIKRotation(AvatarIKGoal.RightFoot);
            break;
          default:
            vector3 = this.m_Animator.GetIKHintPosition(AvatarIKHint.RightKnee);
            break;
        }
        float t = (double) this.m_InterpolationDuration[index] > 0.0 ? Mathf.Clamp01((Time.time - this.m_StartInterpolation[index]) / this.m_InterpolationDuration[index]) : 1f;
        if ((UnityEngine.Object) this.m_AbilityIKTarget[index] == (UnityEngine.Object) null)
        {
          this.m_InterpolationTarget[index].SetPositionAndRotation(Vector3.Lerp(this.m_InterpolationTarget[index].position, vector3, t), Quaternion.Slerp(this.m_InterpolationTarget[index].rotation, quaternion, t));
          if ((double) t == 1.0)
          {
            this.m_StartInterpolation[index] = -1f;
            flag = true;
          }
        }
        else
          this.m_InterpolationTarget[index].SetPositionAndRotation(Vector3.Lerp(vector3, this.m_AbilityIKTarget[index].position, t), Quaternion.Slerp(quaternion, this.m_AbilityIKTarget[index].rotation, t));
        this.m_InterpolateIKTargets = true;
      }
    }
    if (!flag)
      return;
    this.UpdateIKTargets();
  }

  private void PositionHands()
  {
    for (int index = 0; index < 2; ++index)
    {
      AvatarIKGoal goal = index == 0 ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
      float target = 0.0f;
      Transform transform1 = index == 0 ? this.m_LeftHand : this.m_RightHand;
      Transform transform2 = index == 0 ? this.m_IKTarget[0] : this.m_IKTarget[2];
      Transform transform3 = index == 0 ? this.m_IKTarget[1] : this.m_IKTarget[3];
      AvatarIKHint hint = index == 0 ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;
      if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null || this.m_Aiming || this.m_ItemInUse || this.m_CharacterLocomotion.FirstPersonPerspective || (double) this.m_UpperArmWeight > 0.0 || this.m_OnUpdateIKPosition != null)
        target = this.m_HandWeight;
      this.m_HandPositionIKWeight[index] = Mathf.Clamp01(this.m_ImmediatePosition ? target : Mathf.MoveTowards(this.m_HandPositionIKWeight[index], target, this.m_HandAdjustmentSpeed * Time.deltaTime));
      Vector3 goalPosition = this.m_Animator.GetIKPosition(goal);
      if ((double) this.m_HandPositionIKWeight[index] > 0.0)
      {
        if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
        {
          goalPosition = this.m_IKTarget[index == 0 ? 0 : 2].position;
          if ((UnityEngine.Object) transform3 != (UnityEngine.Object) null)
            this.m_Animator.SetIKHintPosition(hint, transform3.position);
        }
        else
          goalPosition = ((double) this.m_DominantUpperArmWeight <= 0.0 ? ((UnityEngine.Object) transform1 == (UnityEngine.Object) this.m_DominantHand || (UnityEngine.Object) this.m_DominantHand == (UnityEngine.Object) null ? transform1.position : this.m_DominantHand.TransformPoint(this.m_HandOffset)) : ((UnityEngine.Object) transform1 == (UnityEngine.Object) this.m_DominantHand ? this.m_DominantHandPosition : this.m_NonDominantHandPosition)) + this.m_Transform.TransformDirection(index == 0 ? this.m_LeftHandPositionSpring.Value : this.m_RightHandPositionSpring.Value) + this.m_Transform.TransformDirection(this.m_HandPositionOffset);
      }
      float num = this.m_HandPositionIKWeight[index];
      if (this.m_OnUpdateIKPosition != null)
      {
        num = 1f;
        goalPosition = this.m_OnUpdateIKPosition(index == 0 ? CharacterIKBase.IKGoal.LeftHand : CharacterIKBase.IKGoal.RightHand, goalPosition, this.m_Animator.GetIKRotation(goal));
      }
      this.m_Animator.SetIKPosition(goal, goalPosition);
      this.m_Animator.SetIKPositionWeight(goal, num);
      this.m_Animator.SetIKHintPositionWeight(hint, (UnityEngine.Object) transform3 != (UnityEngine.Object) null ? this.m_HandPositionIKWeight[index] : 0.0f);
    }
  }

  private void ImmediatePosition() => this.m_ImmediatePosition = true;

  private void AnimatorSnapped()
  {
    if (!this.enabled)
      return;
    this.Move(true);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_Enable = this.enabled;
    this.enabled = false;
  }

  private void OnRespawn()
  {
    this.enabled = this.m_Enable;
    this.m_ImmediatePosition = true;
  }

  public override void StateWillChange()
  {
    this.m_PrevLeftHandPositionSpringValue = this.m_LeftHandPositionSpring.Value;
    this.m_PrevLeftHandPositionSpringVelocity = this.m_LeftHandPositionSpring.Velocity;
    this.m_PrevLeftHandRotationSpringValue = this.m_LeftHandRotationSpring.Value;
    this.m_PrevLeftHandRotationSpringVelocity = this.m_LeftHandRotationSpring.Velocity;
    this.m_PrevRightHandPositionSpringValue = this.m_RightHandPositionSpring.Value;
    this.m_PrevRightHandPositionSpringVelocity = this.m_RightHandPositionSpring.Velocity;
    this.m_PrevRightHandRotationSpringValue = this.m_RightHandRotationSpring.Value;
    this.m_PrevRightHandRotationSpringVelocity = this.m_RightHandRotationSpring.Velocity;
  }

  public override void StateChange()
  {
    this.m_LeftHandPositionSpring.Value = this.m_PrevLeftHandPositionSpringValue;
    this.m_LeftHandPositionSpring.Velocity = this.m_PrevLeftHandPositionSpringVelocity;
    this.m_LeftHandRotationSpring.Value = this.m_PrevLeftHandRotationSpringValue;
    this.m_LeftHandRotationSpring.Velocity = this.m_PrevLeftHandRotationSpringVelocity;
    this.m_RightHandPositionSpring.Value = this.m_PrevRightHandPositionSpringValue;
    this.m_RightHandPositionSpring.Velocity = this.m_PrevRightHandPositionSpringVelocity;
    this.m_RightHandRotationSpring.Value = this.m_PrevRightHandRotationSpringValue;
    this.m_RightHandRotationSpring.Velocity = this.m_PrevRightHandRotationSpringVelocity;
  }

  private void OnDestroy()
  {
    this.m_LeftHandPositionSpring.Destroy();
    this.m_LeftHandRotationSpring.Destroy();
    this.m_RightHandPositionSpring.Destroy();
    this.m_RightHandRotationSpring.Destroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, Use>((object) this.m_GameObject, "OnUseAbilityStart", new Action<bool, Use>(this.OnUseStart));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, Vector3, Vector3, bool>((object) this.m_GameObject, "OnAddSecondaryForce", new Action<int, Vector3, Vector3, bool>(this.OnAddForce));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorWillSnap", new Action(this.ImmediatePosition));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
