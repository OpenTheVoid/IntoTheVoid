// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.UltimateCharacterLocomotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Character;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class UltimateCharacterLocomotion : CharacterLocomotion
{
  [Tooltip("Specifies the location that the object should be updated.")]
  [SerializeField]
  protected KinematicObjectManager.UpdateLocation m_UpdateLocation = KinematicObjectManager.UpdateLocation.FixedUpdate;
  [Tooltip("The name of the state that should be activated when the character is in a first person perspective.")]
  [SerializeField]
  protected string m_FirstPersonStateName = "FirstPerson";
  [Tooltip("The name of the state that should be activated when the character is in a third person perspective.")]
  [SerializeField]
  protected string m_ThirdPersonStateName = "ThirdPerson";
  [Tooltip("The name of the state that should be activated when the character is moving.")]
  [SerializeField]
  protected string m_MovingStateName = nameof (Moving);
  [Tooltip("The name of the state that should be activated when the character is airborne.")]
  [SerializeField]
  protected string m_AirborneStateName = "Airborne";
  [Tooltip("The full name of the active movement type.")]
  [SerializeField]
  protected string m_MovementTypeFullName;
  [Tooltip("The name of the active first person movement type.")]
  [SerializeField]
  protected string m_FirstPersonMovementTypeFullName;
  [Tooltip("The name of the active third person movement type.")]
  [SerializeField]
  protected string m_ThirdPersonMovementTypeFullName;
  [Tooltip("Specifies how much to multiply the yaw parameter by when turning in place.")]
  [SerializeField]
  protected float m_YawMultiplier = 7f;
  [Tooltip("Specifies the value of the Speed Parameter when the character is moving.")]
  [SerializeField]
  protected float m_MovingSpeedParameterValue = 1f;
  [Tooltip("The serialization data for the MovementTypes.")]
  [SerializeField]
  protected Serialization[] m_MovementTypeData;
  [Tooltip("The serialization data for the Abilities.")]
  [SerializeField]
  protected Serialization[] m_AbilityData;
  [Tooltip("The serialization data for the Item Abilities.")]
  [SerializeField]
  protected Serialization[] m_ItemAbilityData;
  [Tooltip("The serialization data for the Effects.")]
  [SerializeField]
  protected Serialization[] m_EffectData;
  [Tooltip("Unity event invoked when an ability has been started or stopped.")]
  [SerializeField]
  protected UnityMovementTypeBoolEvent m_OnMovementTypeActiveEvent;
  [Tooltip("Unity event invoked when an movement type has been started or stopped.")]
  [SerializeField]
  protected UnityAbilityBoolEvent m_OnAbilityActiveEvent;
  [Tooltip("Unity event invoked when an item ability has been started or stopped.")]
  [SerializeField]
  protected UnityItemAbilityBoolEvent m_OnItemAbilityActiveEvent;
  [Tooltip("Unity event invoked when the character has changed grounded state.")]
  [SerializeField]
  protected UnityBoolEvent m_OnGroundedEvent;
  [Tooltip("Unity event invoked when the character has landed on the ground.")]
  [SerializeField]
  protected UnityFloatEvent m_OnLandEvent;
  [Tooltip("Unity event invoked when the time scale has changed.")]
  [SerializeField]
  protected UnityFloatEvent m_OnChangeTimeScaleEvent;
  [Tooltip("Unity event invoked when the moving platforms have changed.")]
  [SerializeField]
  protected UnityTransformEvent m_OnChangeMovingPlatformsEvent;
  private int backMargin = 30;
  private int curFaceDir;
  private GameObject m_GameObject;
  private Animator m_Animator;
  private int m_KinematicObjectIndex = -1;
  private float m_MaxHeight;
  private Vector3 m_MaxHeightPosition;
  private float m_YawAngle;
  private Vector2 m_RawInputVector;
  private bool m_Moving;
  private bool m_MovingParameter;
  private bool m_SpeedParameterOverride;
  private ILookSource m_LookSource;
  private MovementType[] m_MovementTypes;
  private Ability[] m_Abilities;
  private Ability[] m_ActiveAbilities;
  private int m_ActiveAbilityCount;
  private bool m_DirtyAbilityParameter;
  private MoveTowards m_MoveTowardsAbility;
  private ItemEquipVerifier m_ItemEquipVerifierAbility;
  private ItemAbility[] m_ItemAbilities;
  private ItemAbility[] m_ActiveItemAbilities;
  private int m_ActiveItemAbilityCount;
  private bool m_DirtyItemAbilityParameter;
  private Opsive.UltimateCharacterController.Character.Effects.Effect[] m_Effects;
  private Opsive.UltimateCharacterController.Character.Effects.Effect[] m_ActiveEffects;
  private int m_ActiveEffectCount;
  private Dictionary<string, int> m_MovementTypeNameMap = new Dictionary<string, int>();
  private MovementType m_MovementType;
  private bool m_FirstPersonPerspective;
  private bool m_Alive;
  private bool m_Aiming;
  private Vector3 m_AbilityMotor;
  private bool m_AllowPositionalInput = true;
  private bool m_AllowRotationalInput = true;
  private bool m_AllowCameraRotateInput = true;
  private int[] m_ItemSlotStateIndex;
  private int[] m_ItemSlotSubstateIndex;

  public bool LockedMovement { get; set; }

  public float LockHorizontalMovement { get; set; }

  public float LockForwardMovement { get; set; }

  public int BackMargin
  {
    get => this.backMargin;
    set => this.backMargin = value;
  }

  public int CurrentFaceDirection
  {
    get => this.curFaceDir;
    set => this.curFaceDir = value;
  }

  public string FirstPersonStateName
  {
    get => this.m_FirstPersonStateName;
    set => this.m_FirstPersonStateName = value;
  }

  public string ThirdPersonStateName
  {
    get => this.m_ThirdPersonStateName;
    set => this.m_ThirdPersonStateName = value;
  }

  public string MovingStateName
  {
    get => this.m_MovingStateName;
    set => this.m_MovingStateName = value;
  }

  public string AirborneStateName
  {
    get => this.m_AirborneStateName;
    set => this.m_AirborneStateName = value;
  }

  public string MovementTypeFullName
  {
    get => this.m_MovementTypeFullName;
    set => this.SetMovementType(value);
  }

  public string FirstPersonMovementTypeFullName
  {
    get => this.m_FirstPersonMovementTypeFullName;
    set
    {
      if (!(this.m_FirstPersonMovementTypeFullName != value))
        return;
      if (!string.IsNullOrEmpty(value) && Application.isPlaying && this.m_FirstPersonPerspective)
        this.SetMovementType(value);
      else
        this.m_FirstPersonMovementTypeFullName = value;
    }
  }

  public string ThirdPersonMovementTypeFullName
  {
    get => this.m_ThirdPersonMovementTypeFullName;
    set
    {
      if (!(this.m_ThirdPersonMovementTypeFullName != value))
        return;
      if (!string.IsNullOrEmpty(value) && Application.isPlaying && !this.m_FirstPersonPerspective)
        this.SetMovementType(value);
      else
        this.m_ThirdPersonMovementTypeFullName = value;
    }
  }

  public float YawMultiplier
  {
    get => this.m_YawMultiplier;
    set => this.m_YawMultiplier = value;
  }

  public float MovingSpeedParameterValue
  {
    get => this.m_MovingSpeedParameterValue;
    set => this.m_MovingSpeedParameterValue = value;
  }

  public float YawAngle => this.m_YawAngle;

  public bool AllowPositionalInput
  {
    get => this.m_AllowPositionalInput;
    set => this.m_AllowPositionalInput = value;
  }

  public bool AllowRotationalInput
  {
    get => this.m_AllowRotationalInput;
    set => this.m_AllowRotationalInput = value;
  }

  public bool AllowCameraRotatelInput
  {
    get => this.m_AllowCameraRotateInput;
    set => this.m_AllowCameraRotateInput = value;
  }

  public UnityMovementTypeBoolEvent OnMovementTypeActiveEvent
  {
    get => this.m_OnMovementTypeActiveEvent;
    set => this.m_OnMovementTypeActiveEvent = value;
  }

  public UnityAbilityBoolEvent OnAbilityActiveEvent
  {
    get => this.m_OnAbilityActiveEvent;
    set => this.m_OnAbilityActiveEvent = value;
  }

  public UnityItemAbilityBoolEvent OnItemAbilityActiveEvent
  {
    get => this.m_OnItemAbilityActiveEvent;
    set => this.m_OnItemAbilityActiveEvent = value;
  }

  public UnityBoolEvent OnGroundedEvent
  {
    get => this.m_OnGroundedEvent;
    set => this.m_OnGroundedEvent = value;
  }

  public UnityFloatEvent OnLandEvent
  {
    get => this.m_OnLandEvent;
    set => this.m_OnLandEvent = value;
  }

  public UnityFloatEvent OnChangeTimeScaleEvent
  {
    get => this.m_OnChangeTimeScaleEvent;
    set => this.m_OnChangeTimeScaleEvent = value;
  }

  public UnityTransformEvent OnChangeMovingPlatformsEvent
  {
    get => this.m_OnChangeMovingPlatformsEvent;
    set => this.m_OnChangeMovingPlatformsEvent = value;
  }

  public GameObject GameObject => this.gameObject;

  [@NonSerialized]
  public int KinematicObjectIndex
  {
    get => this.m_KinematicObjectIndex;
    set => this.m_KinematicObjectIndex = value;
  }

  public KinematicObjectManager.UpdateLocation UpdateLocation
  {
    get => this.m_UpdateLocation;
    set
    {
      if (this.m_UpdateLocation == value)
        return;
      this.m_UpdateLocation = value;
      InputManager.InputUpdate = this.m_UpdateLocation == KinematicObjectManager.UpdateLocation.Update;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterChangeUpdateLocation", this.m_UpdateLocation == KinematicObjectManager.UpdateLocation.FixedUpdate);
    }
  }

  public ILookSource LookSource => this.m_LookSource;

  public MovementType[] MovementTypes
  {
    get => this.m_MovementTypes;
    set
    {
      this.m_MovementTypes = value;
      this.m_MovementTypeNameMap.Clear();
      for (int index = 0; index < this.m_MovementTypes.Length; ++index)
        this.m_MovementTypeNameMap.Add(this.m_MovementTypes[index].GetType().FullName, index);
    }
  }

  public Serialization[] MovementTypeData
  {
    get => this.m_MovementTypeData;
    set => this.m_MovementTypeData = value;
  }

  public Ability[] Abilities
  {
    get => this.m_Abilities;
    set
    {
      this.m_Abilities = value;
      if (!Application.isPlaying || this.m_Abilities == null)
        return;
      if (this.m_ActiveAbilities == null)
        this.m_ActiveAbilities = new Ability[this.m_Abilities.Length];
      else
        Array.Resize<Ability>(ref this.m_ActiveAbilities, this.m_Abilities.Length);
      for (int index = 0; index < this.m_Abilities.Length; ++index)
      {
        if (this.m_Abilities[index].Index == -1)
        {
          this.m_Abilities[index].Initialize(this, index);
          this.m_Abilities[index].OnBeObjectInit();
          this.m_Abilities[index].Awake();
          if (this.m_Abilities[index] is MoveTowards)
            this.m_MoveTowardsAbility = this.m_Abilities[index] as MoveTowards;
          else if (this.m_Abilities[index] is ItemEquipVerifier)
            this.m_ItemEquipVerifierAbility = this.m_Abilities[index] as ItemEquipVerifier;
        }
      }
    }
  }

  public Serialization[] AbilityData
  {
    get => this.m_AbilityData;
    set => this.m_AbilityData = value;
  }

  public ItemAbility[] ItemAbilities
  {
    get => this.m_ItemAbilities;
    set
    {
      this.m_ItemAbilities = value;
      if (!Application.isPlaying || this.m_ItemAbilities == null)
        return;
      if (this.m_ActiveItemAbilities == null)
        this.m_ActiveItemAbilities = new ItemAbility[this.m_ItemAbilities.Length];
      else
        Array.Resize<ItemAbility>(ref this.m_ActiveItemAbilities, this.m_ItemAbilities.Length);
      for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
      {
        if (this.m_ItemAbilities[index].Index == -1)
        {
          this.m_ItemAbilities[index].Initialize(this, index);
          this.m_ItemAbilities[index].Awake();
        }
      }
    }
  }

  public Serialization[] ItemAbilityData
  {
    get => this.m_ItemAbilityData;
    set => this.m_ItemAbilityData = value;
  }

  [Snapshot]
  public Ability[] ActiveAbilities
  {
    get => this.m_ActiveAbilities;
    protected set => this.m_ActiveAbilities = value;
  }

  [Snapshot]
  public int ActiveAbilityCount
  {
    get => this.m_ActiveAbilityCount;
    protected set => this.m_ActiveAbilityCount = value;
  }

  [Snapshot]
  public bool DirtyAbilityParameter
  {
    get => this.m_DirtyAbilityParameter;
    protected set => this.m_DirtyAbilityParameter = value;
  }

  [Snapshot]
  public ItemAbility[] ActiveItemAbilities
  {
    get => this.m_ActiveItemAbilities;
    protected set => this.m_ActiveItemAbilities = value;
  }

  [Snapshot]
  public int ActiveItemAbilityCount
  {
    get => this.m_ActiveItemAbilityCount;
    protected set => this.m_ActiveItemAbilityCount = value;
  }

  [Snapshot]
  public bool DirtyItemAbilityParameter
  {
    get => this.m_DirtyItemAbilityParameter;
    protected set => this.m_DirtyItemAbilityParameter = value;
  }

  public Opsive.UltimateCharacterController.Character.Effects.Effect[] Effects
  {
    get => this.m_Effects;
    set => this.m_Effects = value;
  }

  public Serialization[] EffectData
  {
    get => this.m_EffectData;
    set => this.m_EffectData = value;
  }

  public MovementType ActiveMovementType => this.m_MovementType;

  public MoveTowards MoveTowardsAbility => this.m_MoveTowardsAbility;

  public ItemEquipVerifier ItemEquipVerifierAbility => this.m_ItemEquipVerifierAbility;

  public override float TimeScale
  {
    get => base.TimeScale;
    set
    {
      if ((double) base.TimeScale != (double) value)
      {
        if ((double) base.TimeScale == 0.0 && (double) value != 0.0)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", true);
        else if ((double) base.TimeScale != 0.0 && (double) value == 0.0)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnEnableGameplayInput", false);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnCharacterChangeTimeScale", value);
        if (this.m_OnChangeTimeScaleEvent != null)
          this.m_OnChangeTimeScaleEvent.Invoke(value);
      }
      base.TimeScale = value;
    }
  }

  [@NonSerialized]
  public Vector2 RawInputVector
  {
    get => this.m_RawInputVector;
    set => this.m_RawInputVector = value;
  }

  [@NonSerialized]
  public Vector2 InputVector
  {
    get => this.m_InputVector;
    set => this.m_InputVector = value;
  }

  [@NonSerialized]
  public Vector3 DeltaRotation
  {
    get => this.m_DeltaRotation;
    set => this.m_DeltaRotation = value;
  }

  [@NonSerialized]
  public bool Moving
  {
    get => this.m_Moving || (double) this.m_InputVector.sqrMagnitude > 1.0 / 1000.0;
    set
    {
      if (this.m_Moving == value)
        return;
      this.m_Moving = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", this.m_Moving);
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnCharacterMoving");
      if (string.IsNullOrEmpty(this.m_MovingStateName))
        return;
      StateManager.SetState(this.m_GameObject, this.m_MovingStateName, this.m_Moving);
    }
  }

  [@NonSerialized]
  public bool SpeedParameterOverride
  {
    get => this.m_SpeedParameterOverride;
    set => this.m_SpeedParameterOverride = value;
  }

  [@NonSerialized]
  public float SpeedParameterValue => !this.Moving ? 0.0f : this.m_MovingSpeedParameterValue;

  [@NonSerialized]
  public Vector3 AbilityMotor
  {
    get => this.m_AbilityMotor;
    set => this.m_AbilityMotor = value;
  }

  [@NonSerialized]
  public bool FirstPersonPerspective
  {
    get => this.m_FirstPersonPerspective;
    set => this.m_FirstPersonPerspective = value;
  }

  public bool Alive => this.m_Alive;

  protected override void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Animator = GameObjectExtensions.GetCachedComponent<Animator>(this.m_GameObject);
    this.DeserializeEffects(true);
    this.DeserializeAbilities(true);
    this.DeserializeItemAbilities(true);
    this.DeserializeMovementTypes(true);
    base.Awake();
    this.m_MaxHeight = float.NegativeInfinity;
    this.m_MaxHeightPosition = this.m_Transform.position;
    Vector3 vector3 = this.m_Transform.rotation * this.m_Transform.forward;
    this.m_YawAngle = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
    this.m_Alive = true;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAiming));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
    if (this.m_MovementTypes != null)
    {
      for (int index = 0; index < this.m_MovementTypes.Length; ++index)
        this.m_MovementTypes[index].Awake();
    }
    if (this.m_Abilities != null)
    {
      this.m_ActiveAbilities = new Ability[this.m_Abilities.Length];
      for (int index = 0; index < this.m_Abilities.Length; ++index)
        this.m_Abilities[index].Awake();
    }
    if (this.m_ItemAbilities != null)
    {
      this.m_ActiveItemAbilities = new ItemAbility[this.m_ItemAbilities.Length];
      for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
        this.m_ItemAbilities[index].Awake();
    }
    if (this.m_Effects != null)
    {
      this.m_ActiveEffects = new Opsive.UltimateCharacterController.Character.Effects.Effect[this.m_Effects.Length];
      for (int index = 0; index < this.m_Effects.Length; ++index)
        this.m_Effects[index].Awake();
    }
    this.SetMovementType(this.m_MovementTypeFullName);
    if (this.m_MovementType == null)
      return;
    this.m_FirstPersonPerspective = this.m_MovementType.FirstPersonPerspective;
  }

  public bool DeserializeMovementTypes() => this.DeserializeMovementTypes(false);

  public bool DeserializeMovementTypes(bool forceDeserialization)
  {
    if (this.m_MovementTypes != null && !forceDeserialization)
      return false;
    bool flag = false;
    if (this.m_MovementTypeData != null && this.m_MovementTypeData.Length != 0)
    {
      this.m_MovementTypes = new MovementType[this.m_MovementTypeData.Length];
      this.m_MovementTypeNameMap.Clear();
      for (int index = 0; index < this.m_MovementTypes.Length; ++index)
      {
        this.m_MovementTypes[index] = this.m_MovementTypeData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as MovementType;
        if (this.m_MovementTypes[index] == null)
        {
          flag = true;
        }
        else
        {
          this.m_MovementTypeNameMap.Add(this.m_MovementTypes[index].GetType().FullName, index);
          if (Application.isPlaying)
            this.m_MovementTypes[index].Initialize(this);
        }
      }
    }
    return flag;
  }

  public bool DeserializeAbilities() => this.DeserializeAbilities(false);

  public bool DeserializeAbilities(bool forceDeserialization)
  {
    if (this.m_Abilities != null && !forceDeserialization)
      return false;
    bool flag = false;
    if (this.m_AbilityData != null && this.m_AbilityData.Length != 0)
    {
      this.m_Abilities = new Ability[this.m_AbilityData.Length];
      for (int index = 0; index < this.m_AbilityData.Length; ++index)
      {
        this.m_Abilities[index] = this.m_AbilityData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as Ability;
        if (this.m_Abilities[index] == null)
        {
          flag = true;
        }
        else
        {
          if (Application.isPlaying)
            this.m_Abilities[index].Initialize(this, index);
          if (this.m_Abilities[index] is MoveTowards)
            this.m_MoveTowardsAbility = this.m_Abilities[index] as MoveTowards;
          else if (this.m_Abilities[index] is ItemEquipVerifier)
            this.m_ItemEquipVerifierAbility = this.m_Abilities[index] as ItemEquipVerifier;
        }
      }
    }
    return flag;
  }

  public bool DeserializeItemAbilities() => this.DeserializeItemAbilities(false);

  public bool DeserializeItemAbilities(bool forceDeserialization)
  {
    if (this.m_ItemAbilities != null && !forceDeserialization)
      return false;
    bool flag = false;
    if (this.m_ItemAbilityData != null && this.m_ItemAbilityData.Length != 0)
    {
      this.m_ItemAbilities = new ItemAbility[this.m_ItemAbilityData.Length];
      for (int index = 0; index < this.m_ItemAbilityData.Length; ++index)
      {
        this.m_ItemAbilities[index] = this.m_ItemAbilityData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as ItemAbility;
        if (this.m_ItemAbilities[index] == null)
          flag = true;
        else if (Application.isPlaying)
          this.m_ItemAbilities[index].Initialize(this, index);
      }
    }
    return flag;
  }

  public bool DeserializeEffects() => this.DeserializeEffects(false);

  public bool DeserializeEffects(bool forceDeserialization)
  {
    if (this.m_Effects != null && !forceDeserialization)
      return false;
    bool flag = false;
    if (this.m_EffectData != null && this.m_EffectData.Length != 0)
    {
      this.m_Effects = new Opsive.UltimateCharacterController.Character.Effects.Effect[this.m_EffectData.Length];
      for (int index = 0; index < this.m_EffectData.Length; ++index)
      {
        this.m_Effects[index] = this.m_EffectData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as Opsive.UltimateCharacterController.Character.Effects.Effect;
        if (this.m_Effects[index] == null)
          flag = true;
        else if (Application.isPlaying)
          this.m_Effects[index].Initialize(this, index);
      }
    }
    return flag;
  }

  public MovementType[] GetSerializedMovementTypes()
  {
    if (this.m_MovementTypeData != null && this.m_MovementTypeData.Length != 0 && (this.m_MovementTypes == null || this.m_MovementTypes.Length == 0))
      this.DeserializeMovementTypes();
    return this.m_MovementTypes;
  }

  public Ability[] GetSerializedAbilities()
  {
    if (this.m_AbilityData != null && this.m_AbilityData.Length != 0 && (this.m_Abilities == null || this.m_Abilities.Length == 0))
      this.DeserializeAbilities();
    return this.m_Abilities;
  }

  public ItemAbility[] GetSerializedItemAbilities()
  {
    if (this.m_ItemAbilityData != null && this.m_ItemAbilityData.Length != 0 && (this.m_ItemAbilities == null || this.m_ItemAbilities.Length == 0))
      this.DeserializeItemAbilities();
    return this.m_ItemAbilities;
  }

  public Opsive.UltimateCharacterController.Character.Effects.Effect[] GetSerializedEffects()
  {
    if (this.m_EffectData != null && this.m_EffectData.Length != 0 && (this.m_Effects == null || this.m_Effects.Length == 0))
      this.DeserializeEffects();
    return this.m_Effects;
  }

  private void SetMovementType(string typeName)
  {
    this.SetMovementType(TypeUtility.GetType(typeName));
  }

  public void SetMovementType(System.Type type)
  {
    if (type == (System.Type) null || this.m_MovementType != null && this.m_MovementType.GetType() == type)
      return;
    if (this.m_MovementTypeNameMap.Count == 0)
      this.DeserializeMovementTypes();
    int index;
    if (!this.m_MovementTypeNameMap.TryGetValue(type.FullName, out index))
    {
      Debug.LogError((object) $"Error: Unable to find the movement type with name {type.FullName}.", (UnityEngine.Object) this);
    }
    else
    {
      if (this.m_MovementType != null && Application.isPlaying)
      {
        this.m_MovementType.ChangeMovementType(false);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<MovementType, bool>((object) this.m_GameObject, "OnCharacterChangeMovementType", this.m_MovementType, false);
        if (this.m_OnMovementTypeActiveEvent != null)
          this.m_OnMovementTypeActiveEvent.Invoke(this.m_MovementType, false);
      }
      this.m_MovementTypeFullName = type.FullName;
      this.m_MovementType = this.m_MovementTypes[index];
      if (!Application.isPlaying)
        return;
      if (this.m_MovementType.FirstPersonPerspective)
        this.m_FirstPersonMovementTypeFullName = this.m_MovementTypeFullName;
      else
        this.m_ThirdPersonMovementTypeFullName = this.m_MovementTypeFullName;
      this.m_MovementType.ChangeMovementType(true);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<MovementType, bool>((object) this.m_GameObject, "OnCharacterChangeMovementType", this.m_MovementType, true);
      if (this.m_OnMovementTypeActiveEvent == null)
        return;
      this.m_OnMovementTypeActiveEvent.Invoke(this.m_MovementType, true);
    }
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    this.m_LookSource = lookSource;
    if (this.m_LookSource != null && this.m_KinematicObjectIndex == -1 && this.enabled)
    {
      int kinematicObjectIndex = this.m_KinematicObjectIndex;
      this.m_KinematicObjectIndex = KinematicObjectManager.RegisterCharacter(this);
      if (kinematicObjectIndex != -1)
      {
        this.UpdateAbilities(this.m_Abilities);
        this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
        this.UpdateDirtyAbilityAnimatorParameters();
      }
    }
    if ((UnityEngine.Object) this.m_GameObject.GetComponent<PerspectiveMonitor>() != (UnityEngine.Object) null)
      return;
    if (lookSource != null)
    {
      Opsive.UltimateCharacterController.Camera.CameraController cameraController = lookSource as Opsive.UltimateCharacterController.Camera.CameraController;
      this.m_FirstPersonPerspective = (UnityEngine.Object) cameraController != (UnityEngine.Object) null && cameraController.ActiveViewType.FirstPersonPerspective;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", this.m_FirstPersonPerspective);
  }

  protected override void OnEnable()
  {
    if (this.m_LookSource != null && this.m_KinematicObjectIndex == -1)
    {
      int kinematicObjectIndex = this.m_KinematicObjectIndex;
      this.m_KinematicObjectIndex = KinematicObjectManager.RegisterCharacter(this);
      if (kinematicObjectIndex != -1)
      {
        this.UpdateAbilities(this.m_Abilities);
        this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
        this.UpdateDirtyAbilityAnimatorParameters();
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", true);
    base.OnEnable();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterActivate", true);
  }

  public override void Move(
    float horizontalMovement,
    float forwardMovement,
    float deltaYawRotation)
  {
    horizontalMovement = this.m_AllowPositionalInput ? horizontalMovement : 0.0f;
    forwardMovement = this.m_AllowPositionalInput ? forwardMovement : 0.0f;
    deltaYawRotation = this.m_AllowRotationalInput ? deltaYawRotation : 0.0f;
    base.Move(horizontalMovement, forwardMovement, deltaYawRotation);
  }

  public override void Start()
  {
    base.Start();
    InventoryBase cachedComponent = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_GameObject);
    if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
    {
      int slotCount = cachedComponent.SlotCount;
      this.m_ItemSlotStateIndex = new int[slotCount];
      this.m_ItemSlotSubstateIndex = new int[slotCount];
    }
    if (this.m_Abilities != null)
    {
      for (int index = 0; index < this.m_Abilities.Length; ++index)
        this.m_Abilities[index].Start();
    }
    if (this.m_ItemAbilities != null)
    {
      for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
        this.m_ItemAbilities[index].Start();
    }
    if (this.m_Effects != null)
    {
      for (int index = 0; index < this.m_Effects.Length; ++index)
        this.m_Effects[index].Start();
    }
    this.UpdateAbilities(this.m_Abilities);
    this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
    this.UpdateDirtyAbilityAnimatorParameters();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterSnapAnimator");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", false);
    if ((double) this.m_TimeScale == 1.0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnCharacterChangeTimeScale", this.m_TimeScale);
    if (this.m_OnChangeTimeScaleEvent == null)
      return;
    this.m_OnChangeTimeScaleEvent.Invoke(this.m_TimeScale);
  }

  protected override void UpdateUltimateLocomotion()
  {
    this.m_RawInputVector = this.m_InputVector;
    bool allowPositionalInput;
    bool allowRotationalInput;
    this.AbilitiesAllowInput(out allowPositionalInput, out allowRotationalInput);
    if (allowPositionalInput && this.m_AllowPositionalInput)
      this.m_InputVector = this.m_MovementType.GetInputVector(this.m_InputVector, this.m_AnimatorMonitor);
    else
      this.m_InputVector = Vector2.zero;
    if (!allowRotationalInput || !this.m_AllowRotationalInput)
      this.m_DeltaRotation = Vector3.zero;
    this.UpdateAbilities(this.m_Abilities);
    this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
    for (int index = 0; index < this.m_ActiveEffectCount; ++index)
      this.m_ActiveEffects[index].Update();
    this.m_MovingParameter = this.Moving;
    if (this.m_Moving == (double) this.m_InputVector.sqrMagnitude > 1.0 / 1000.0)
      return;
    this.Moving = !this.m_Moving;
  }

  private void AbilitiesAllowInput(out bool allowPositionalInput, out bool allowRotationalInput)
  {
    allowPositionalInput = allowRotationalInput = true;
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
    {
      if (!this.m_ActiveAbilities[index].AllowPositionalInput)
        allowPositionalInput = false;
      if (!this.m_ActiveAbilities[index].AllowRotationalInput)
        allowRotationalInput = false;
    }
    if (!allowPositionalInput && !allowRotationalInput)
      return;
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
    {
      if (!this.m_ActiveItemAbilities[index].AllowPositionalInput)
        allowPositionalInput = false;
      if (!this.m_ActiveItemAbilities[index].AllowRotationalInput)
        allowRotationalInput = false;
    }
  }

  private void UpdateAbilities(Ability[] abilities)
  {
    if (abilities == null)
      return;
    for (int index = 0; index < abilities.Length; ++index)
    {
      if (!abilities[index].IsActive)
      {
        if (abilities[index].StartType == Ability.AbilityStartType.Automatic)
          this.TryStartAbility(abilities[index]);
        else if (abilities[index].StartType != Ability.AbilityStartType.Manual && abilities[index].CheckForAbilityMessage && (this.m_MoveTowardsAbility == null || !this.m_MoveTowardsAbility.IsActive))
          abilities[index].AbilityMessageCanStart = abilities[index].Enabled && abilities[index].CanStartAbility();
      }
      if (abilities[index].IsActive && abilities[index].StopType == Ability.AbilityStopType.Automatic)
        this.TryStopAbility(abilities[index]);
      if (abilities[index].IsActive)
        abilities[index].Update();
      else if (abilities[index].Enabled)
        abilities[index].InactiveUpdate();
    }
  }

  protected override void UpdateAnimator()
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].UpdateAnimator();
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      this.m_ActiveItemAbilities[index].UpdateAnimator();
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].SetMovementParameter();
    if (this.m_LookSource != null)
      this.m_AnimatorMonitor.SetPitchParameter(this.m_LookSource.Pitch, this.m_TimeScale, 0.0f);
    this.m_AnimatorMonitor.SetYawParameter(this.m_YawAngle * this.m_YawMultiplier, this.m_TimeScale);
    this.m_AnimatorMonitor.SetDeltaYRot(this.m_DeltaRotation.y);
    this.UpdateDirtyAbilityAnimatorParameters();
  }

  protected override void UpdatePositionAndRotation() => this.UpdatePositionAndRotation(false);

  private void UpdatePositionAndRotation(bool isRefuseTime)
  {
    KinematicObjectManager.BeginCharacterMovement(this.m_KinematicObjectIndex, isRefuseTime);
    base.UpdatePositionAndRotation();
    this.LateUpdateUltimateLocomotion();
    KinematicObjectManager.EndCharacterMovement(this.m_KinematicObjectIndex, isRefuseTime);
  }

  public void ForceUpdatePositionAndRotation() => this.UpdatePositionAndRotation(true);

  protected override bool UpdateGroundState(bool grounded, bool sendEvents)
  {
    int num1 = base.UpdateGroundState(grounded, sendEvents) ? 1 : 0;
    if (num1 != 0)
    {
      if (sendEvents)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", this.m_Grounded);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, GameObject>("OnCharacterGrounded", this.m_Grounded, this.m_GameObject);
        if (this.m_OnGroundedEvent != null)
          this.m_OnGroundedEvent.Invoke(this.m_Grounded);
      }
      if (this.m_Grounded)
      {
        if (sendEvents && !float.IsNegativeInfinity(this.m_MaxHeight))
        {
          float num2 = this.m_MaxHeight - this.m_Transform.InverseTransformDirection(this.m_Transform.position - this.m_MaxHeightPosition).y;
          Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnCharacterLand", num2);
          if (this.m_OnLandEvent != null)
            this.m_OnLandEvent.Invoke(num2);
        }
      }
      else
      {
        this.m_MaxHeightPosition = this.m_Transform.position;
        this.m_MaxHeight = float.NegativeInfinity;
      }
    }
    else if (!this.m_Grounded && this.UsingGravity)
    {
      float y = this.m_Transform.InverseTransformDirection(this.m_Transform.position - this.m_MaxHeightPosition).y;
      if ((double) y > (double) this.m_MaxHeight)
      {
        this.m_MaxHeightPosition = this.m_Transform.position;
        this.m_MaxHeight = y;
      }
    }
    if (num1 == 0 && sendEvents)
      return num1 != 0;
    if (string.IsNullOrEmpty(this.m_AirborneStateName))
      return num1 != 0;
    StateManager.SetState(this.m_GameObject, this.m_AirborneStateName, !this.m_Grounded);
    return num1 != 0;
  }

  protected override void UpdateRotation()
  {
    if (this.UsingRootMotionRotation)
      this.m_DeltaRotation = Vector3.zero;
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].UpdateRotation();
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      this.m_ActiveItemAbilities[index].UpdateRotation();
    base.UpdateRotation();
  }

  protected override void ApplyRotation()
  {
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].ApplyRotation();
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      this.m_ActiveItemAbilities[index].ApplyRotation();
    this.m_YawAngle = 0.0f;
    if ((UnityEngine.Object) this.m_Platform == (UnityEngine.Object) null)
    {
      if ((double) Mathf.Abs(this.m_Torque.eulerAngles.y) > 0.10000000149011612)
        this.m_YawAngle = this.LeftRightSwitchMode ? this.m_Torque.eulerAngles.y : MathUtility.ClampInnerAngle(this.m_Torque.eulerAngles.y);
    }
    else
    {
      Quaternion quaternion = this.m_Torque * Quaternion.Inverse(this.m_PlatformTorque);
      if ((double) Mathf.Abs(quaternion.eulerAngles.y) > 0.10000000149011612)
        this.m_YawAngle = this.LeftRightSwitchMode ? quaternion.eulerAngles.y : MathUtility.ClampInnerAngle(quaternion.eulerAngles.y);
    }
    base.ApplyRotation();
  }

  public override bool SetPlatform(Transform platform, bool platformOverride)
  {
    int num = base.SetPlatform(platform, platformOverride) ? 1 : 0;
    if (num == 0)
      return num != 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Transform>((object) this.m_GameObject, "OnCharacterChangeMovingPlatforms", this.m_Platform);
    if (this.m_OnChangeMovingPlatformsEvent == null)
      return num != 0;
    this.m_OnChangeMovingPlatformsEvent.Invoke(this.m_Platform);
    return num != 0;
  }

  protected override void UpdatePosition()
  {
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].UpdatePosition();
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      this.m_ActiveItemAbilities[index].UpdatePosition();
    base.UpdatePosition();
  }

  protected override void UpdateMotorThrottle()
  {
    base.UpdateMotorThrottle();
    this.MotorThrottle = this.MotorThrottle + this.m_AbilityMotor;
  }

  protected override void ApplyPosition()
  {
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      this.m_ActiveAbilities[index].ApplyPosition();
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      this.m_ActiveItemAbilities[index].ApplyPosition();
    base.ApplyPosition();
  }

  private void UpdateDirtyAbilityAnimatorParameters()
  {
    if (this.m_DirtyAbilityParameter)
      this.UpdateAbilityAnimatorParameters(true);
    if (!this.m_DirtyItemAbilityParameter)
      return;
    this.UpdateItemAbilityAnimatorParameters(true);
  }

  private void LateUpdateUltimateLocomotion()
  {
    bool collisionLayerEnabled = this.CollisionLayerEnabled;
    this.EnableColliderCollisionLayer(false);
    this.LateUpdateActiveAbilities(this.m_ActiveAbilities, ref this.m_ActiveAbilityCount);
    this.LateUpdateActiveAbilities((Ability[]) this.m_ActiveItemAbilities, ref this.m_ActiveItemAbilityCount);
    this.EnableColliderCollisionLayer(collisionLayerEnabled);
  }

  private void LateUpdateActiveAbilities(Ability[] abilities, ref int abilityCount)
  {
    if (abilities == null)
      return;
    for (int index = 0; index < abilityCount; ++index)
      abilities[index].LateUpdate();
  }

  public bool TryStartAbility(Ability ability) => this.TryStartAbility(ability, false);

  public bool TryStartAbility(Ability ability, bool ignorePriority)
  {
    return this.TryStartAbility(ability, ignorePriority, false);
  }

  public bool TryStartAbility(Ability ability, bool ignorePriority, bool ignoreCanStartCheck)
  {
    if (ability == null)
      return false;
    if (ability is ItemAbility)
      return this.TryStartAbility(ability as ItemAbility, ignoreCanStartCheck);
    ability.TryStartAbilityLog();
    if (ability.IsActive && !ability.CanReceiveMultipleStarts || !ability.Enabled || !ignoreCanStartCheck && !ability.CanStartAbility())
      return false;
    int index1;
    if (!ability.IsActive)
    {
      if (!ignorePriority)
      {
        if (!ability.IsConcurrent)
        {
          for (int index2 = 0; index2 < this.m_ActiveAbilityCount; ++index2)
          {
            bool flag = this.m_ActiveAbilities[index2].IgnorePriority && ability.IgnorePriority;
            if (this.m_ActiveAbilities[index2].IsConcurrent)
            {
              if (((flag ? 0 : (this.m_ActiveAbilities[index2].Index < ability.Index ? 1 : 0)) | (flag ? 1 : 0)) != 0 && this.m_ActiveAbilities[index2].ShouldBlockAbilityStart(ability))
                return false;
            }
            else
            {
              if (this.m_ActiveAbilities[index2].Index < ability.Index && !flag || this.m_ActiveAbilities[index2].ShouldBlockAbilityStart(ability))
                return false;
              this.TryStopAbility(this.m_ActiveAbilities[index2], true);
            }
          }
        }
        for (int index3 = 0; index3 < this.m_ActiveAbilityCount; ++index3)
        {
          if (this.m_ActiveAbilities[index3].ShouldBlockAbilityStart(ability))
            return false;
        }
        for (int index4 = 0; index4 < this.m_ActiveItemAbilityCount; ++index4)
        {
          if (this.m_ActiveItemAbilities[index4].ShouldBlockAbilityStart(ability))
            return false;
        }
      }
      for (int index5 = this.m_ActiveAbilityCount - 1; index5 >= 0; --index5)
      {
        if (ability.ShouldStopActiveAbility(this.m_ActiveAbilities[index5]))
        {
          this.m_ActiveAbilities[index5].WillBeStopByOtherAbility(ability);
          this.TryStopAbility(this.m_ActiveAbilities[index5], true);
        }
        if (this.m_ActiveAbilities[index5] != null && this.m_ActiveAbilities[index5].ShouldBeInterruptedByActiveAbility(ability))
          this.TryStopAbility(this.m_ActiveAbilities[index5], true);
      }
      for (int index6 = this.m_ActiveItemAbilityCount - 1; index6 >= 0; --index6)
      {
        if (ability.ShouldStopActiveAbility((Ability) this.m_ActiveItemAbilities[index6]))
        {
          this.m_ActiveAbilities[index6].WillBeStopByOtherAbility(ability);
          this.TryStopAbility((Ability) this.m_ActiveItemAbilities[index6], true);
        }
      }
      if (!ability.AbilityWillStart())
        return false;
      bool flag1 = false;
      if (!(ability is MoveTowards) && this.m_MoveTowardsAbility != null && this.m_MoveTowardsAbility.StartMoving(ability.GetMoveTowardsLocations(), ability))
        flag1 = true;
      if (!(ability is ItemEquipVerifier) && this.m_ItemEquipVerifierAbility != null && this.m_ItemEquipVerifierAbility.TryToggleItem(ability, true) && !ability.ImmediateStartItemVerifier)
        flag1 = true;
      if (flag1)
        return true;
      index1 = this.m_ActiveAbilityCount;
      for (int index7 = 0; index7 < this.m_ActiveAbilityCount; ++index7)
      {
        if (this.m_ActiveAbilities[index7].Index > ability.Index)
        {
          index1 = index7;
          break;
        }
      }
      for (int activeAbilityCount = this.m_ActiveAbilityCount; activeAbilityCount > index1; --activeAbilityCount)
      {
        this.m_ActiveAbilities[activeAbilityCount] = this.m_ActiveAbilities[activeAbilityCount - 1];
        this.m_ActiveAbilities[activeAbilityCount].ActiveIndex = activeAbilityCount;
      }
      this.m_ActiveAbilities[index1] = ability;
      ++this.m_ActiveAbilityCount;
    }
    else
      index1 = ability.ActiveIndex;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", ability, true);
    if (this.m_OnAbilityActiveEvent != null)
      this.m_OnAbilityActiveEvent.Invoke(ability, true);
    ability.StartAbility(index1);
    this.m_DirtyAbilityParameter = true;
    return true;
  }

  public bool TryStartAbility(ItemAbility itemAbility) => this.TryStartAbility(itemAbility, false);

  public bool TryStartAbility(ItemAbility itemAbility, bool ignoreCanStartCheck)
  {
    if (itemAbility == null || itemAbility.IsActive && !itemAbility.CanReceiveMultipleStarts || !itemAbility.Enabled || !ignoreCanStartCheck && !itemAbility.CanStartAbility())
      return false;
    for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
    {
      if (this.m_ActiveItemAbilities[index].ShouldBlockAbilityStart((Ability) itemAbility))
        return false;
    }
    for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
    {
      if (this.m_ActiveAbilities[index].ShouldBlockAbilityStart((Ability) itemAbility))
        return false;
    }
    for (int index = this.m_ActiveItemAbilityCount - 1; index >= 0; --index)
    {
      if (itemAbility.ShouldStopActiveAbility((Ability) this.m_ActiveItemAbilities[index]))
        this.TryStopAbility((Ability) this.m_ActiveItemAbilities[index], true);
    }
    for (int index = this.m_ActiveAbilityCount - 1; index >= 0; --index)
    {
      if (itemAbility.ShouldStopActiveAbility(this.m_ActiveAbilities[index]))
        this.TryStopAbility(this.m_ActiveAbilities[index], true);
    }
    int index1;
    if (!itemAbility.IsActive)
    {
      if (!itemAbility.AbilityWillStart())
        return false;
      index1 = this.m_ActiveItemAbilityCount;
      for (int index2 = 0; index2 < this.m_ActiveItemAbilityCount; ++index2)
      {
        if (this.m_ActiveItemAbilities[index2].Index > itemAbility.Index)
        {
          index1 = index2;
          break;
        }
      }
      for (int itemAbilityCount = this.m_ActiveItemAbilityCount; itemAbilityCount > index1; --itemAbilityCount)
      {
        this.m_ActiveItemAbilities[itemAbilityCount] = this.m_ActiveItemAbilities[itemAbilityCount - 1];
        this.m_ActiveItemAbilities[itemAbilityCount].ActiveIndex = itemAbilityCount;
      }
      this.m_ActiveItemAbilities[index1] = itemAbility;
      ++this.m_ActiveItemAbilityCount;
    }
    else
      index1 = itemAbility.ActiveIndex;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", itemAbility, true);
    if (this.m_OnItemAbilityActiveEvent != null)
      this.m_OnItemAbilityActiveEvent.Invoke(itemAbility, true);
    itemAbility.StartAbility(index1);
    this.m_DirtyItemAbilityParameter = true;
    return true;
  }

  public void UpdateAbilityAnimatorParameters() => this.UpdateAbilityAnimatorParameters(false);

  public void UpdateAbilityAnimatorParameters(bool immediateUpdate)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    if (!immediateUpdate)
    {
      this.m_DirtyAbilityParameter = true;
    }
    else
    {
      this.m_DirtyAbilityParameter = false;
      int num1 = 0;
      int num2 = 0;
      float num3 = 0.0f;
      bool flag1 = true;
      bool flag2 = true;
      bool flag3 = true;
      for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
      {
        if (flag1 && this.m_ActiveAbilities[index].AbilityIndexParameter != -1)
        {
          num1 = this.m_ActiveAbilities[index].AbilityIndexParameter;
          flag1 = false;
        }
        if (flag2 && this.m_ActiveAbilities[index].AbilityIntData != -1)
        {
          num2 = this.m_ActiveAbilities[index].AbilityIntData;
          flag2 = false;
        }
        if (flag3 && (double) this.m_ActiveAbilities[index].AbilityFloatData != -1.0)
        {
          num3 = this.m_ActiveAbilities[index].AbilityFloatData;
          flag3 = false;
        }
      }
      this.m_AnimatorMonitor.SetAbilityIndexParameter(num1);
      this.m_AnimatorMonitor.SetAbilityIntDataParameter(num2);
      this.m_AnimatorMonitor.SetAbilityFloatDataParameter(num3, this.m_TimeScale);
    }
  }

  public void UpdateItemAbilityAnimatorParameters()
  {
    this.UpdateItemAbilityAnimatorParameters(false);
  }

  public void UpdateItemAbilityAnimatorParameters(bool immediateUpdate)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null || this.m_ItemSlotStateIndex == null)
      return;
    if (!immediateUpdate)
    {
      this.m_DirtyItemAbilityParameter = true;
    }
    else
    {
      this.m_DirtyItemAbilityParameter = false;
      for (int index = 0; index < this.m_ItemSlotStateIndex.Length; ++index)
      {
        this.m_ItemSlotStateIndex[index] = -1;
        this.m_ItemSlotSubstateIndex[index] = -1;
      }
      for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
      {
        for (int slotID = 0; slotID < this.m_ItemSlotSubstateIndex.Length; ++slotID)
        {
          int itemStateIndex;
          if (this.m_ItemSlotStateIndex[slotID] == -1 && (itemStateIndex = this.m_ActiveItemAbilities[index].GetItemStateIndex(slotID)) != -1)
            this.m_ItemSlotStateIndex[slotID] = itemStateIndex;
          int itemSubstateIndex;
          if (this.m_ItemSlotSubstateIndex[slotID] == -1 && (itemSubstateIndex = this.m_ActiveItemAbilities[index].GetItemSubstateIndex(slotID)) != -1)
            this.m_ItemSlotSubstateIndex[slotID] = itemSubstateIndex;
        }
      }
      for (int index = 0; index < this.m_ItemSlotStateIndex.Length; ++index)
      {
        if (this.m_ItemSlotStateIndex[index] == -1)
          this.m_ItemSlotStateIndex[index] = 0;
        if (this.m_ItemSlotSubstateIndex[index] == -1)
          this.m_ItemSlotSubstateIndex[index] = 0;
      }
    }
  }

  public bool TryStopAbility(Ability ability) => this.TryStopAbility(ability, false);

  public bool TryStopAbility(Ability ability, bool force)
  {
    if (ability == null || !ability.IsActive)
      return false;
    ability.WillTryStopAbility();
    if (!force && !ability.CanStopAbility() || force && !ability.CanForceStopAbility())
      return false;
    if (ability is ItemAbility)
    {
      for (int activeIndex = ability.ActiveIndex; activeIndex < this.m_ActiveItemAbilityCount - 1; ++activeIndex)
      {
        this.m_ActiveItemAbilities[activeIndex] = this.m_ActiveItemAbilities[activeIndex + 1];
        this.m_ActiveItemAbilities[activeIndex].ActiveIndex = activeIndex;
      }
      --this.m_ActiveItemAbilityCount;
      this.m_ActiveItemAbilities[this.m_ActiveItemAbilityCount] = (ItemAbility) null;
      ability.StopAbility(force, true);
      ItemAbility itemAbility = ability as ItemAbility;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", itemAbility, false);
      if (this.m_OnItemAbilityActiveEvent != null)
        this.m_OnItemAbilityActiveEvent.Invoke(itemAbility, false);
      this.m_DirtyItemAbilityParameter = true;
    }
    else
    {
      for (int activeIndex = ability.ActiveIndex; activeIndex < this.m_ActiveAbilityCount - 1; ++activeIndex)
      {
        this.m_ActiveAbilities[activeIndex] = this.m_ActiveAbilities[activeIndex + 1];
        this.m_ActiveAbilities[activeIndex].ActiveIndex = activeIndex;
      }
      --this.m_ActiveAbilityCount;
      this.m_ActiveAbilities[this.m_ActiveAbilityCount] = (Ability) null;
      ability.StopAbility(force, true);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Ability, bool>((object) this.m_GameObject, "OnCharacterAbilityActive", ability, false);
      if (this.m_OnAbilityActiveEvent != null)
        this.m_OnAbilityActiveEvent.Invoke(ability, false);
      this.m_DirtyAbilityParameter = true;
      if (!(ability is ItemEquipVerifier) && !(ability is MoveTowards) && this.m_ItemEquipVerifierAbility != null)
        this.m_ItemEquipVerifierAbility.TryToggleItem(ability, false);
    }
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null && this.m_AnimatorMonitor.enabled)
      this.UpdateDirtyAbilityAnimatorParameters();
    return true;
  }

  public T GetAbility<T>() where T : Ability => this.GetAbility<T>(-1);

  public T GetAbility<T>(SkillIndex skillType) where T : SkillAbility
  {
    for (int index = 0; index < this.m_Abilities.Length; ++index)
    {
      if (this.m_Abilities[index] is SkillAbility ability && ability.m_SkillIndex == skillType)
        return (T) ability;
    }
    return default (T);
  }

  public T GetAbility<T>(int index) where T : Ability
  {
    System.Type c = typeof (T);
    Ability[] abilityArray = typeof (ItemAbility).IsAssignableFrom(c) ? (Ability[]) this.m_ItemAbilities : this.m_Abilities;
    if (abilityArray != null)
    {
      for (int index1 = 0; index1 < abilityArray.Length; ++index1)
      {
        if (c.IsInstanceOfType((object) abilityArray[index1]) && (index == -1 || index == abilityArray[index1].Index))
          return abilityArray[index1] as T;
      }
    }
    return default (T);
  }

  public T[] GetAbilitiesFast<T>() where T : Ability => this.GetAbilitiesFast<T>(-1);

  public T[] GetAbilitiesFast<T>(int index) where T : Ability
  {
    if (this.m_Abilities == null)
      this.DeserializeAbilities();
    Ability[] abilities = this.m_Abilities;
    int length = 0;
    if (abilities != null)
    {
      for (int index1 = 0; index1 < abilities.Length; ++index1)
      {
        if (abilities[index1] is T && (index == -1 || index == abilities[index1].Index))
          ++length;
      }
      if (length > 0)
      {
        T[] abilitiesFast = new T[length];
        int index2 = 0;
        for (int index3 = 0; index3 < abilities.Length; ++index3)
        {
          if (abilities[index3] is T && (index == -1 || index == abilities[index3].Index))
          {
            abilitiesFast[index2] = abilities[index3] as T;
            ++index2;
            if (index2 == abilitiesFast.Length)
              break;
          }
        }
        return abilitiesFast;
      }
    }
    return (T[]) null;
  }

  public T[] GetAbilities<T>() where T : Ability => this.GetAbilities<T>(-1);

  public T[] GetAbilities<T>(int index) where T : Ability
  {
    if (this.m_Abilities == null)
      this.DeserializeAbilities();
    if (this.m_ItemAbilities == null)
      this.DeserializeItemAbilities();
    Ability[] abilityArray = typeof (ItemAbility).IsAssignableFrom(typeof (T)) ? (Ability[]) this.m_ItemAbilities : this.m_Abilities;
    int length = 0;
    if (abilityArray != null)
    {
      for (int index1 = 0; index1 < abilityArray.Length; ++index1)
      {
        if (abilityArray[index1] is T && (index == -1 || index == abilityArray[index1].Index))
          ++length;
      }
      if (length > 0)
      {
        T[] abilities = new T[length];
        int index2 = 0;
        for (int index3 = 0; index3 < abilityArray.Length; ++index3)
        {
          if (abilityArray[index3] is T && (index == -1 || index == abilityArray[index3].Index))
          {
            abilities[index2] = abilityArray[index3] as T;
            ++index2;
            if (index2 == abilities.Length)
              break;
          }
        }
        return abilities;
      }
    }
    return (T[]) null;
  }

  public Ability[] GetAbilities(System.Type type) => this.GetAbilities(type, -1);

  public Ability[] GetAbilities(System.Type type, int index)
  {
    if (type == (System.Type) null)
      return (Ability[]) null;
    if (this.m_Abilities == null)
      this.DeserializeAbilities();
    if (this.m_ItemAbilities == null)
      this.DeserializeItemAbilities();
    Ability[] abilityArray = typeof (ItemAbility).IsAssignableFrom(type) ? (Ability[]) this.m_ItemAbilities : this.m_Abilities;
    int length = 0;
    if (abilityArray != null)
    {
      for (int index1 = 0; index1 < abilityArray.Length; ++index1)
      {
        if (type.IsInstanceOfType((object) abilityArray[index1]) && (index == -1 || index == abilityArray[index1].Index))
          ++length;
      }
      if (length > 0)
      {
        Ability[] abilities = new Ability[length];
        int index2 = 0;
        for (int index3 = 0; index3 < abilityArray.Length; ++index3)
        {
          if (type.IsInstanceOfType((object) abilityArray[index3]) && (index == -1 || index == abilityArray[index3].Index))
          {
            abilities[index2] = abilityArray[index3];
            ++index2;
            if (index2 == abilities.Length)
              break;
          }
        }
        return abilities;
      }
    }
    return (Ability[]) null;
  }

  public bool IsAbilityTypeActive<T>() where T : Ability
  {
    int num1 = typeof (ItemAbility).IsAssignableFrom(typeof (T)) ? 1 : 0;
    Ability[] abilityArray = num1 != 0 ? (Ability[]) this.m_ActiveItemAbilities : this.m_ActiveAbilities;
    int num2 = num1 != 0 ? this.m_ActiveItemAbilityCount : this.m_ActiveAbilityCount;
    if (abilityArray != null)
    {
      for (int index = 0; index < num2; ++index)
      {
        if (typeof (T).IsInstanceOfType((object) abilityArray[index]))
          return true;
      }
    }
    return false;
  }

  public bool TryStartEffect(Opsive.UltimateCharacterController.Character.Effects.Effect effect)
  {
    if (effect.IsActive || !effect.Enabled || !effect.CanStartEffect())
      return false;
    this.m_ActiveEffects[this.m_ActiveEffectCount] = effect;
    ++this.m_ActiveEffectCount;
    effect.StartEffect(this.m_ActiveEffectCount);
    return true;
  }

  public bool TryStopEffect(Opsive.UltimateCharacterController.Character.Effects.Effect effect)
  {
    if (!effect.IsActive)
      return false;
    int activeIndex = effect.ActiveIndex;
    effect.StopEffect(true);
    for (int index = activeIndex; index < this.m_ActiveEffectCount - 1; ++index)
      this.m_ActiveEffects[index] = this.m_ActiveEffects[index + 1];
    --this.m_ActiveEffectCount;
    this.m_ActiveEffects[this.m_ActiveEffectCount] = (Opsive.UltimateCharacterController.Character.Effects.Effect) null;
    return true;
  }

  public T GetEffect<T>() where T : Opsive.UltimateCharacterController.Character.Effects.Effect
  {
    return this.GetEffect<T>(-1);
  }

  public T GetEffect<T>(int index) where T : Opsive.UltimateCharacterController.Character.Effects.Effect
  {
    if (this.m_Effects == null)
      this.DeserializeEffects();
    if (this.m_Effects != null)
    {
      System.Type type = typeof (T);
      for (int index1 = 0; index1 < this.m_Effects.Length; ++index1)
      {
        if (type.IsInstanceOfType((object) this.m_Effects[index1]) && (index == -1 || index == this.m_Effects[index1].Index))
          return this.m_Effects[index1] as T;
      }
    }
    return default (T);
  }

  public Opsive.UltimateCharacterController.Character.Effects.Effect GetEffect(System.Type type)
  {
    return this.GetEffect(type, -1);
  }

  public Opsive.UltimateCharacterController.Character.Effects.Effect GetEffect(System.Type type, int index)
  {
    if (type == (System.Type) null)
      return (Opsive.UltimateCharacterController.Character.Effects.Effect) null;
    if (this.m_Effects == null)
      this.DeserializeEffects();
    if (this.m_Effects != null)
    {
      for (int index1 = 0; index1 < this.m_Effects.Length; ++index1)
      {
        if (type.IsInstanceOfType((object) this.m_Effects[index1]) && (index == -1 || index == this.m_Effects[index1].Index))
          return this.m_Effects[index1];
      }
    }
    return (Opsive.UltimateCharacterController.Character.Effects.Effect) null;
  }

  protected override void OnAnimatorMove()
  {
    if (this.UsingRootMotionPosition)
    {
      this.m_AnimatorDeltaPosition = this.m_AnimatorDeltaPosition + this.m_Animator.deltaPosition;
    }
    else
    {
      for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
        this.m_ActiveAbilities[index].OnAnimatorMove(true);
      for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
        this.m_ActiveItemAbilities[index].OnAnimatorMove(true);
    }
    if (this.UsingRootMotionRotation)
    {
      this.m_AnimatorDeltaRotation = this.m_AnimatorDeltaRotation * this.m_Animator.deltaRotation;
    }
    else
    {
      for (int index = 0; index < this.m_ActiveAbilityCount; ++index)
        this.m_ActiveAbilities[index].OnAnimatorMove(false);
      for (int index = 0; index < this.m_ActiveItemAbilityCount; ++index)
        this.m_ActiveItemAbilities[index].OnAnimatorMove(false);
    }
    base.OnAnimatorMove();
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.m_FirstPersonPerspective = firstPersonPerspective;
    if (firstPersonPerspective)
    {
      if (!string.IsNullOrEmpty(this.m_ThirdPersonStateName))
        StateManager.SetState(this.m_GameObject, this.m_ThirdPersonStateName, false);
      if (!string.IsNullOrEmpty(this.m_FirstPersonStateName))
        StateManager.SetState(this.m_GameObject, this.m_FirstPersonStateName, true);
      if (!string.IsNullOrEmpty(this.m_FirstPersonMovementTypeFullName))
        this.SetMovementType(this.m_FirstPersonMovementTypeFullName);
    }
    else
    {
      if (!string.IsNullOrEmpty(this.m_FirstPersonStateName))
        StateManager.SetState(this.m_GameObject, this.m_FirstPersonStateName, false);
      if (!string.IsNullOrEmpty(this.m_ThirdPersonStateName))
        StateManager.SetState(this.m_GameObject, this.m_ThirdPersonStateName, true);
      if (!string.IsNullOrEmpty(this.m_ThirdPersonMovementTypeFullName))
        this.SetMovementType(this.m_ThirdPersonMovementTypeFullName);
    }
    if (this.m_MovementType != null)
      return;
    this.SetMovementType(this.m_MovementTypeFullName);
  }

  public override void SetRotation(Quaternion rotation) => this.SetRotation(rotation, true);

  public void SetRotation(
    Quaternion rotation,
    bool snapAnimator,
    bool onCharacterImmediateTransformChange = true)
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
    {
      this.transform.rotation = rotation;
    }
    else
    {
      base.SetRotation(rotation);
      if (snapAnimator)
        this.StopAllAbilities(false);
      if (this.m_KinematicObjectIndex == -1)
        return;
      KinematicObjectManager.SetCharacterRotation(this.m_KinematicObjectIndex, rotation);
      if (!onCharacterImmediateTransformChange)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", snapAnimator);
    }
  }

  public override void SetPosition(Vector3 position) => this.SetPosition(position, true);

  public void SetPosition(Vector3 position, bool snapAnimator)
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
    {
      this.transform.position = position;
    }
    else
    {
      this.m_MaxHeight = float.NegativeInfinity;
      this.m_MaxHeightPosition = position;
      base.SetPosition(position);
      if (snapAnimator)
        this.StopAllAbilities(false);
      if (this.m_KinematicObjectIndex == -1)
        return;
      KinematicObjectManager.SetCharacterPosition(this.m_KinematicObjectIndex, position);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", snapAnimator);
    }
  }

  public override void ResetRotationPosition()
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      return;
    base.ResetRotationPosition();
    this.Moving = false;
    this.m_MaxHeight = float.NegativeInfinity;
    this.m_MaxHeightPosition = this.m_Transform.position;
    this.m_AnimatorDeltaPosition = Vector3.zero;
    this.m_AnimatorDeltaRotation = Quaternion.identity;
    if (this.m_KinematicObjectIndex == -1)
      return;
    KinematicObjectManager.SetCharacterRotation(this.m_KinematicObjectIndex, this.m_Transform.rotation);
    KinematicObjectManager.SetCharacterPosition(this.m_KinematicObjectIndex, this.m_Transform.position);
  }

  public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
  {
    this.SetPositionAndRotation(position, rotation, true, true);
  }

  public void SetPositionAndRotation(Vector3 position, Quaternion rotation, bool snapAnimator)
  {
    this.SetPositionAndRotation(position, rotation, snapAnimator, true);
  }

  public void SetPositionAndRotation(
    Vector3 position,
    Quaternion rotation,
    bool snapAnimator,
    bool stopAllAbilities)
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      return;
    if (stopAllAbilities)
      this.StopAllAbilities(false);
    this.m_MaxHeight = float.NegativeInfinity;
    this.m_MaxHeightPosition = position;
    this.m_AnimatorDeltaPosition = Vector3.zero;
    this.m_AnimatorDeltaRotation = Quaternion.identity;
    base.SetRotation(rotation);
    base.SetPosition(position);
    if (this.m_KinematicObjectIndex == -1)
      return;
    KinematicObjectManager.SetCharacterRotation(this.m_KinematicObjectIndex, rotation);
    KinematicObjectManager.SetCharacterPosition(this.m_KinematicObjectIndex, position);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnAnimatorSnapped");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", snapAnimator);
  }

  public void ResetCharacter()
  {
    this.ResetRotationPosition();
    this.SetPlatform((Transform) null);
    this.StopAllAbilities(false);
  }

  [Obsolete("SetActive has been deprecated. Use GameObject.SetActive instead.")]
  public void SetActive(bool active) => this.SetActive(active, false);

  [Obsolete("SetActive has been deprecated. Use GameObject.SetActive instead.")]
  public void SetActive(bool active, bool uiEvent)
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      this.m_GameObject = this.gameObject;
    this.m_GameObject.SetActive(active);
  }

  public bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit result,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    for (int index = 0; index < this.m_ColliderCount; ++index)
    {
      if (this.m_Colliders[index] is CapsuleCollider)
      {
        CapsuleCollider collider = this.m_Colliders[index] as CapsuleCollider;
        Transform transform = collider.transform;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(collider, transform.position, transform.rotation, out firstEndCap, out secondEndCap);
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.ColliderSpacing;
        if (Physics.CapsuleCast(firstEndCap + offset, secondEndCap + offset, radius, direction.normalized, out result, direction.magnitude + this.ColliderSpacing, layers, QueryTriggerInteraction.Ignore))
          return true;
      }
      else
      {
        SphereCollider collider = this.m_Colliders[index] as SphereCollider;
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.ColliderSpacing;
        if (Physics.SphereCast(collider.transform.TransformPoint(collider.center) + offset, radius, direction.normalized, out result, direction.magnitude + this.ColliderSpacing, layers, QueryTriggerInteraction.Ignore))
          return true;
      }
    }
    return false;
  }

  public int Cast(
    Vector3 direction,
    Vector3 offset,
    ref RaycastHit[] combinedRaycastHits,
    ref Dictionary<RaycastHit, int> colliderIndexMap)
  {
    if (this.m_ColliderCount > 1)
    {
      if (combinedRaycastHits == null)
      {
        combinedRaycastHits = new RaycastHit[this.m_ColliderCount * this.m_RaycastHits.Length];
        colliderIndexMap = new Dictionary<RaycastHit, int>();
      }
      colliderIndexMap.Clear();
    }
    int num1 = 0;
    for (int index1 = 0; index1 < this.m_ColliderCount; ++index1)
    {
      int num2;
      if (this.m_Colliders[index1] is CapsuleCollider)
      {
        CapsuleCollider collider = this.m_Colliders[index1] as CapsuleCollider;
        Transform transform = collider.transform;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(collider, transform.position + offset, transform.rotation, out firstEndCap, out secondEndCap);
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.ColliderSpacing;
        num2 = Physics.CapsuleCastNonAlloc(firstEndCap, secondEndCap, radius, direction.normalized, this.m_RaycastHits, direction.magnitude + this.ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
      }
      else
      {
        SphereCollider collider = this.m_Colliders[index1] as SphereCollider;
        float radius = collider.radius * MathUtility.ColliderRadiusMultiplier((Collider) collider) - this.ColliderSpacing;
        num2 = Physics.SphereCastNonAlloc(collider.transform.TransformPoint(collider.center) + offset, radius, direction.normalized, this.m_RaycastHits, direction.magnitude + this.ColliderSpacing, (int) this.m_CharacterLayerManager.SolidObjectLayers, QueryTriggerInteraction.Ignore);
      }
      if (num2 > 0)
      {
        if (this.m_ColliderCount > 1)
        {
          int num3 = 0;
          for (int index2 = 0; index2 < num2; ++index2)
          {
            if (!colliderIndexMap.ContainsKey(this.m_RaycastHits[index2]))
            {
              if (num1 + index2 >= combinedRaycastHits.Length)
              {
                Debug.LogWarning((object) "Warning: The maximum number of collisions has been reached. Consider increasing the CharacterLocomotion MaxCollisionCount value.");
              }
              else
              {
                colliderIndexMap.Add(this.m_RaycastHits[index2], index1);
                combinedRaycastHits[num1 + index2] = this.m_RaycastHits[index2];
                ++num3;
              }
            }
          }
          num1 += num3;
        }
        else
        {
          combinedRaycastHits = this.m_RaycastHits;
          num1 += num2;
        }
      }
    }
    return num1;
  }

  public int OverlapCount(Vector3 offset)
  {
    int num = 0;
    for (int index = 0; index < this.m_ColliderCount; ++index)
      num += this.OverlapCount(this.m_Colliders[index], offset);
    return num;
  }

  private void OnTriggerEnter(Collider other)
  {
    if (this.m_Abilities != null)
    {
      for (int index = 0; index < this.m_Abilities.Length; ++index)
      {
        if (this.m_Abilities[index].Enabled)
          this.m_Abilities[index].OnTriggerEnter(other);
      }
    }
    if (this.m_ItemAbilities == null)
      return;
    for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
    {
      if (this.m_ItemAbilities[index].Enabled)
        this.m_ItemAbilities[index].OnTriggerEnter(other);
    }
  }

  private void OnTriggerStay(Collider other)
  {
    if (this.m_Abilities != null)
    {
      for (int index = 0; index < this.m_Abilities.Length; ++index)
      {
        if (this.m_Abilities[index].Enabled)
          this.m_Abilities[index].OnTriggerStay(other);
      }
    }
    if (this.m_ItemAbilities == null)
      return;
    for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
    {
      if (this.m_ItemAbilities[index].Enabled)
        this.m_ItemAbilities[index].OnTriggerStay(other);
    }
  }

  private void OnTriggerExit(Collider other)
  {
    if (this.m_Abilities != null)
    {
      for (int index = 0; index < this.m_Abilities.Length; ++index)
      {
        if (this.m_Abilities[index].Enabled)
          this.m_Abilities[index].OnTriggerExit(other);
      }
    }
    if (this.m_ItemAbilities == null)
      return;
    for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
    {
      if (this.m_ItemAbilities[index].Enabled)
        this.m_ItemAbilities[index].OnTriggerExit(other);
    }
  }

  private void OnAiming(bool aiming) => this.m_Aiming = aiming;

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_Alive = false;
    this.StopAllAbilities(true);
    this.m_YawAngle = 0.0f;
    this.m_InputVector = (Vector2) Vector3.zero;
    this.Moving = false;
    if (this.m_KinematicObjectIndex == -1)
      return;
    KinematicObjectManager.SetCharacterMovementInput(this.m_KinematicObjectIndex, 0.0f, 0.0f);
    KinematicObjectManager.SetCharacterDeltaYawRotation(this.m_KinematicObjectIndex, 0.0f);
  }

  public void StopOtherActiveAbilities(System.Type[] curAbility)
  {
    for (int index = this.m_ActiveAbilityCount - 1; index >= 0; --index)
    {
      if (this.m_ActiveAbilities[index] != null && !((IEnumerable<System.Type>) curAbility).Contains<System.Type>(this.m_ActiveAbilities[index].GetType()))
        this.TryStopAbility(this.m_ActiveAbilities[index], true);
    }
  }

  private void StopAllAbilities(bool fromDeath)
  {
    for (int index = this.m_ActiveAbilityCount - 1; index >= 0; --index)
    {
      if (this.m_ActiveAbilities[index] != null && (!fromDeath || !this.m_ActiveAbilities[index].CanStayActivatedOnDeath))
        this.TryStopAbility(this.m_ActiveAbilities[index], true);
    }
    for (int index = this.m_ActiveItemAbilityCount - 1; index >= 0; --index)
    {
      if (this.m_ActiveItemAbilities[index] != null && (!fromDeath || !this.m_ActiveItemAbilities[index].CanStayActivatedOnDeath))
        this.TryStopAbility((Ability) this.m_ActiveItemAbilities[index], true);
    }
  }

  private void OnRespawn()
  {
    this.m_Alive = true;
    this.ResetRotationPosition();
    this.UpdateAbilities(this.m_Abilities);
    this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
    if (!((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null))
      return;
    if (this.m_LookSource != null)
      this.m_AnimatorMonitor.SetPitchParameter(this.m_LookSource.Pitch, 1f, 0.0f);
    this.m_AnimatorMonitor.SetYawParameter(this.m_YawAngle, 1f, 0.0f);
    this.m_AnimatorMonitor.SetHorizontalMovementParameter(this.m_InputVector.x, 1f, 0.0f);
    this.m_AnimatorMonitor.SetForwardMovementParameter(this.m_InputVector.y, 1f, 0.0f);
    this.m_AnimatorMonitor.SetMovingParameter(this.m_Moving);
    this.UpdateDirtyAbilityAnimatorParameters();
  }

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    this.UpdateAbilities(this.m_Abilities);
    this.UpdateAbilities((Ability[]) this.m_ItemAbilities);
    this.UpdateAbilityAnimatorParameters(true);
    this.UpdateItemAbilityAnimatorParameters(true);
    if (!snapAnimator)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterSnapAnimator");
  }

  private void AnimatorSnapped() => this.ResetRotationPosition();

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterActivate", false);
    KinematicObjectManager.UnregisterCharacter(this.m_KinematicObjectIndex);
    this.m_KinematicObjectIndex = -1;
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnAimAbilityAim", new Action<bool>(this.OnAiming));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorSnapped", new Action(this.AnimatorSnapped));
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterDestroyed");
    if (this.m_MovementType != null)
      this.m_MovementType.ChangeMovementType(false);
    if (this.m_Abilities != null)
    {
      for (int index = 0; index < this.m_Abilities.Length; ++index)
        this.m_Abilities[index].OnDestroy();
    }
    if (this.m_ItemAbilities != null)
    {
      for (int index = 0; index < this.m_ItemAbilities.Length; ++index)
        this.m_ItemAbilities[index].OnDestroy();
    }
    if (this.m_Effects == null)
      return;
    for (int index = 0; index < this.m_Effects.Length; ++index)
      this.m_Effects[index].OnDestroy();
  }

  public virtual void OnDrawGizmos()
  {
  }

  public virtual void OnDrawGizmosSelected()
  {
  }

  public void OnBeObjectInit()
  {
    if (this.m_Abilities == null)
      return;
    this.m_ActiveAbilities = new Ability[this.m_Abilities.Length];
    for (int index = 0; index < this.m_Abilities.Length; ++index)
      this.m_Abilities[index].OnBeObjectInit();
  }
}
