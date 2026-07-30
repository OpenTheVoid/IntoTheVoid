// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Ability
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character.Abilities.Starters;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Scripting;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[Preserve]
[Serializable]
public abstract class Ability : StateObject
{
  [Tooltip("Can the ability be activated?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_Enabled = true;
  [Tooltip("Specifies how the ability can be started.")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityStartType m_StartType;
  [Tooltip("Specifies how the ability can be stopped.")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityStopType m_StopType = Ability.AbilityStopType.Manual;
  [Tooltip("The button name(s) that can start or stop the ability.")]
  [HideInInspector]
  [SerializeField]
  protected string[] m_InputNames;
  [Tooltip("Specifies how long the button should be pressed down until the ability starts/stops. Only used when the ability has a start/stop type of LongPress.")]
  [HideInInspector]
  [SerializeField]
  protected float m_LongPressDuration = 0.5f;
  [Tooltip("Should the long press wait to be activated until the button has been released?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_WaitForLongPressRelease;
  [Tooltip("A custom object that determines when the ability can start.")]
  [HideInInspector]
  [ForceSerialized]
  [SerializeField]
  protected Serialization m_StarterData;
  [Tooltip("Optionally specify an attribute that the ability should affect when active.")]
  [HideInInspector]
  [SerializeField]
  protected AttributeModifier m_AttributeModifier = new AttributeModifier();
  [Tooltip("Specifies the name of the state that the ability should use when active.")]
  [HideInInspector]
  [SerializeField]
  protected string m_State;
  [Tooltip("Should the ItemIdentifier name be appened to the name of the state name?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_StateAppendItemIdentifierName;
  [Tooltip("Specifies the value to set the Ability Index parameter to. -1 will not set the parameter.")]
  [HideInInspector]
  [SerializeField]
  protected int m_AbilityIndexParameter = -1;
  [Tooltip("Does the ability allow positional input?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_AllowPositionalInput = true;
  [Tooltip("Does the ability allow rotational input?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_AllowRotationalInput = true;
  [Tooltip("Should the character use gravity while the ability is active?")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityBoolOverride m_UseGravity;
  [Tooltip("Can the character use root motion for positioning?")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityBoolOverride m_UseRootMotionPosition;
  [Tooltip("Can the character use root motion for rotation?")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityBoolOverride m_UseRootMotionRotation;
  [Tooltip("Should the character detect horizontal collisions while the ability is active?")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityBoolOverride m_DetectHorizontalCollisions;
  [Tooltip("Should the character detect vertical collisions while the ability is active?")]
  [HideInInspector]
  [SerializeField]
  protected Ability.AbilityBoolOverride m_DetectVerticalCollisions;
  [Tooltip("A reference to the AnimatorMotion that the ability uses.")]
  [HideInInspector]
  [SerializeField]
  protected AnimatorMotion m_AnimatorMotion;
  [Tooltip("The effect that should be started when the ability starts.")]
  [HideInInspector]
  [SerializeField]
  protected string m_StartEffectName;
  [Tooltip("The index of the effect that should be started when the ability starts.")]
  [HideInInspector]
  [SerializeField]
  protected int m_StartEffectIndex = -1;
  [Tooltip("A mask specifying which slots can have the item equipped when the ability is active.")]
  [HideInInspector]
  [SerializeField]
  protected int m_AllowEquippedSlotsMask = -1;
  [Tooltip("An array of ItemDefinitions that are allowed to be equipped when the ability starts. Any item can be equipped if no ItemDefinitions are specified.")]
  [HideInInspector]
  [SerializeField]
  protected ItemDefinitionBase[] m_AllowItemDefinitions;
  [Tooltip("Should the items be unequipped immediately?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_ImmediateUnequip;
  [Tooltip("Should the ability equip the slots that were unequipped when the ability started?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_ReequipSlots = true;
  [Tooltip("The text that should be shown by the message monitor when the ability can start.")]
  [HideInInspector]
  [SerializeField]
  protected string m_AbilityMessageText;
  [Tooltip("The sprite that should be drawn by the message monitor when the ability can start.")]
  [HideInInspector]
  [SerializeField]
  protected Sprite m_AbilityMessageIcon;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  protected AnimatorMonitor m_AnimatorMonitor;
  protected CharacterLayerManager m_CharacterLayerManager;
  protected InventoryBase m_Inventory;
  protected bool[] m_ButtonUp;
  private bool m_CheckForAbilityMessage;
  private bool m_AbilityMessageCanStart;
  private int m_Index = -1;
  private int m_ActiveIndex = -1;
  private int m_InputIndex = -1;
  private float m_InputAxisValue;
  private bool[] m_ActiveInput;
  private float m_StartTime = -1f;
  private int m_ActiveCount;
  private Opsive.UltimateCharacterController.Character.Effects.Effect m_StartEffect;
  protected AbilityStarter m_Starter;
  private AudioSource m_StartAudioSource;
  protected CharacterObject m_characterObject;

  public virtual bool Enabled
  {
    get => this.m_Enabled;
    set
    {
      this.m_Enabled = value;
      if (this.m_Enabled || !this.IsActive)
        return;
      this.StopAbility(true, false);
    }
  }

  public Ability.AbilityStartType StartType
  {
    get => this.m_StartType;
    set
    {
      if ((UnityEngine.Object) this.m_CharacterLocomotion != (UnityEngine.Object) null && this.m_StartType == Ability.AbilityStartType.Automatic && value != Ability.AbilityStartType.Automatic && value != Ability.AbilityStartType.Manual)
      {
        bool flag = true;
        if (this.m_ActiveInput != null)
        {
          for (int index = 0; index < this.m_ActiveInput.Length; ++index)
          {
            if (this.m_ActiveInput[index])
            {
              flag = false;
              break;
            }
          }
        }
        if (flag)
          this.StopAbility();
      }
      this.m_StartType = value;
    }
  }

  public Ability.AbilityStopType StopType
  {
    get => this.m_StopType;
    set => this.m_StopType = value;
  }

  public string[] InputNames
  {
    get => this.m_InputNames;
    set => this.m_InputNames = value;
  }

  public float LongPressDuration
  {
    get => this.m_LongPressDuration;
    set => this.m_LongPressDuration = value;
  }

  public bool WaitForLongPressRelease
  {
    get => this.m_WaitForLongPressRelease;
    set => this.m_WaitForLongPressRelease = value;
  }

  public Serialization StarterData
  {
    get => this.m_StarterData;
    set
    {
      this.m_StarterData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeAbilityStarter();
    }
  }

  [@NonSerialized]
  public AttributeModifier AttributeModifier
  {
    get => this.m_AttributeModifier;
    set => this.m_AttributeModifier = value;
  }

  public string State
  {
    get => this.m_State;
    set => this.m_State = value;
  }

  public virtual int AbilityIndexParameter
  {
    get => this.m_AbilityIndexParameter;
    set => this.m_AbilityIndexParameter = value;
  }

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

  public Ability.AbilityBoolOverride UseGravity
  {
    get => this.m_UseGravity;
    set => this.m_UseGravity = value;
  }

  public Ability.AbilityBoolOverride UseRootMotionPosition
  {
    get => this.m_UseRootMotionPosition;
    set => this.m_UseRootMotionPosition = value;
  }

  public Ability.AbilityBoolOverride UseRootMotionRotation
  {
    get => this.m_UseRootMotionRotation;
    set => this.m_UseRootMotionRotation = value;
  }

  public Ability.AbilityBoolOverride DetectHorizontalCollisions
  {
    get => this.m_DetectHorizontalCollisions;
    set => this.m_DetectHorizontalCollisions = value;
  }

  public Ability.AbilityBoolOverride DetectVerticalCollisions
  {
    get => this.m_DetectVerticalCollisions;
    set => this.m_DetectVerticalCollisions = value;
  }

  public AnimatorMotion AnimatorMotion
  {
    get => this.m_AnimatorMotion;
    set => this.m_AnimatorMotion = value;
  }

  public string StartEffectName
  {
    get => this.m_StartEffectName;
    set => this.m_StartEffectName = value;
  }

  public int StartEffectIndex
  {
    get => this.m_StartEffectIndex;
    set => this.m_StartEffectIndex = value;
  }

  public int AllowEquippedSlotsMask
  {
    get => this.m_AllowEquippedSlotsMask;
    set => this.m_AllowEquippedSlotsMask = value;
  }

  public ItemDefinitionBase[] AllowItemDefinitions
  {
    get => this.m_AllowItemDefinitions;
    set => this.m_AllowItemDefinitions = value;
  }

  public bool ImmediateUnequip
  {
    get => this.m_ImmediateUnequip;
    set => this.m_ImmediateUnequip = value;
  }

  public bool ReequipSlots
  {
    get => this.m_ReequipSlots;
    set => this.m_ReequipSlots = value;
  }

  public virtual string AbilityMessageText
  {
    get => this.m_AbilityMessageText;
    set
    {
      this.m_AbilityMessageText = value;
      this.m_CheckForAbilityMessage = !string.IsNullOrEmpty(this.m_AbilityMessageText) || (UnityEngine.Object) this.m_AbilityMessageIcon != (UnityEngine.Object) null;
    }
  }

  public Sprite AbilityMessageIcon
  {
    get => this.m_AbilityMessageIcon;
    set
    {
      this.m_AbilityMessageIcon = value;
      this.m_CheckForAbilityMessage = !string.IsNullOrEmpty(this.m_AbilityMessageText) || (UnityEngine.Object) this.m_AbilityMessageIcon != (UnityEngine.Object) null;
    }
  }

  public bool IsActive => this.m_ActiveIndex != -1;

  [@NonSerialized]
  public int Index
  {
    get => this.m_Index;
    set => this.m_Index = value;
  }

  [@NonSerialized]
  public int ActiveIndex
  {
    get => this.m_ActiveIndex;
    set => this.m_ActiveIndex = value;
  }

  [@NonSerialized]
  [Snapshot]
  public int InputIndex
  {
    get => this.m_InputIndex;
    set => this.m_InputIndex = value;
  }

  [@NonSerialized]
  [Snapshot]
  public float InputAxisValue
  {
    get => this.m_InputAxisValue;
    set => this.m_InputAxisValue = value;
  }

  public float StartTime => this.m_StartTime;

  public bool CheckForAbilityMessage => this.m_CheckForAbilityMessage;

  public bool AbilityMessageCanStart
  {
    set
    {
      if (this.m_AbilityMessageCanStart == value)
        return;
      this.m_AbilityMessageCanStart = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Ability, bool>((object) this.m_GameObject, "OnAbilityMessageCanStart", this, value);
    }
  }

  public virtual bool IsConcurrent => false;

  public virtual bool IgnorePriority => false;

  public virtual bool CanReceiveMultipleStarts => false;

  public virtual bool CanStayActivatedOnDeath => false;

  public virtual bool ImmediateStartItemVerifier => false;

  [@NonSerialized]
  public virtual int AbilityIntData
  {
    get => -1;
    set
    {
    }
  }

  public virtual float AbilityFloatData => -1f;

  protected bool AllowRootMotionPosition
  {
    set => this.m_CharacterLocomotion.AllowRootMotionPosition = value;
  }

  protected bool AllowRootMotionRotation
  {
    set => this.m_CharacterLocomotion.AllowRootMotionRotation = value;
  }

  public AbilityStarter Starter
  {
    get
    {
      if (!Application.isPlaying && this.m_Starter == null)
        this.DeserializeAbilityStarter();
      return this.m_Starter;
    }
  }

  public void Initialize(UltimateCharacterLocomotion characterLocomotion, int index)
  {
    this.m_CharacterLocomotion = characterLocomotion;
    this.m_GameObject = characterLocomotion.gameObject;
    this.m_Transform = characterLocomotion.transform;
    this.m_AnimatorMonitor = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this.m_GameObject);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.m_GameObject);
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_GameObject);
    this.m_Index = index;
    this.m_CheckForAbilityMessage = !string.IsNullOrEmpty(this.m_AbilityMessageText) || (UnityEngine.Object) this.m_AbilityMessageIcon != (UnityEngine.Object) null;
    if (this.m_InputNames != null && this.m_InputNames.Length != 0)
    {
      this.m_ButtonUp = new bool[this.m_InputNames.Length];
      for (int index1 = 0; index1 < this.m_InputNames.Length; ++index1)
        this.m_ButtonUp[index1] = true;
      this.m_ActiveInput = new bool[this.m_InputNames.Length];
    }
    if (this.m_AttributeModifier != null)
      this.m_AttributeModifier.Initialize(this.m_GameObject);
    if (!string.IsNullOrEmpty(this.m_StartEffectName))
      this.m_StartEffect = this.m_CharacterLocomotion.GetEffect(UnityEngineUtility.GetType(this.m_StartEffectName), this.m_StartEffectIndex);
    this.DeserializeAbilityStarter();
    this.Initialize(this.m_GameObject);
  }

  public virtual void OnBeObjectInit()
  {
    this.m_characterObject = this.m_GameObject.GetComponent<CharacterObject>();
  }

  private void DeserializeAbilityStarter()
  {
    if (this.m_StarterData == null)
      return;
    this.m_Starter = this.m_StarterData.DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as AbilityStarter;
    if (this.m_Starter == null || !Application.isPlaying)
      return;
    this.m_Starter.Initialize(this);
  }

  public virtual bool CanInputStartAbility(PlayerInput playerInput)
  {
    if (this.m_StartType == Ability.AbilityStartType.Custom && this.m_Starter != null)
      return this.m_Starter.CanInputStartAbility(playerInput);
    if (this.m_InputNames != null && this.m_InputNames.Length != 0)
    {
      for (int index = 0; index < this.m_InputNames.Length; ++index)
      {
        if (!this.m_ActiveInput[index] || this.CanReceiveMultipleStarts)
        {
          if (!this.m_ButtonUp[index] && (this.m_StartType == Ability.AbilityStartType.ButtonDown || this.m_StartType == Ability.AbilityStartType.DoublePress || this.m_StartType == Ability.AbilityStartType.ButtonDownContinuous || this.m_StartType == Ability.AbilityStartType.LongPress || this.m_StartType == Ability.AbilityStartType.Tap))
            this.m_ButtonUp[index] = !playerInput.GetButton(this.m_InputNames[index]);
          if (this.m_ButtonUp[index] && this.m_StartType == Ability.AbilityStartType.ButtonDown && playerInput.GetButtonDown(this.m_InputNames[index]) || this.m_StartType == Ability.AbilityStartType.ButtonDownContinuous && playerInput.GetButton(this.m_InputNames[index]) || this.m_StartType == Ability.AbilityStartType.DoublePress && playerInput.GetDoublePress(this.m_InputNames[index]) || this.m_StartType == Ability.AbilityStartType.LongPress && playerInput.GetLongPress(this.m_InputNames[index], this.m_LongPressDuration, this.m_WaitForLongPressRelease) || this.m_StartType == Ability.AbilityStartType.Tap && playerInput.GetTap(this.m_InputNames[index]))
          {
            this.m_InputIndex = index;
            return true;
          }
          float axisRaw;
          if (this.m_StartType == Ability.AbilityStartType.Axis && (double) Mathf.Abs(axisRaw = playerInput.GetAxisRaw(this.m_InputNames[index])) > 9.9999997473787516E-06)
          {
            this.m_InputIndex = index;
            this.m_InputAxisValue = axisRaw;
            return true;
          }
          if (this.m_StartType == Ability.AbilityStartType.ButtonUp)
            return playerInput.GetButtonUp(this.m_InputNames[index]);
        }
      }
    }
    return false;
  }

  public virtual bool CanInputStopAbility(PlayerInput playerInput)
  {
    if (this.m_InputNames != null && this.m_InputNames.Length != 0)
    {
      for (int index = 0; index < this.m_InputNames.Length; ++index)
      {
        if (this.m_ActiveInput[index])
        {
          if (this.m_StopType == Ability.AbilityStopType.ButtonToggle)
          {
            bool button = playerInput.GetButton(this.m_InputNames[index]);
            if (this.m_ButtonUp[index] & button)
            {
              this.m_ButtonUp[index] = false;
              this.m_InputIndex = index;
              return true;
            }
            if (!this.m_ButtonUp[index] && !button)
              this.m_ButtonUp[index] = true;
          }
          else
          {
            if (this.m_StopType == Ability.AbilityStopType.ButtonUp && !playerInput.GetButton(this.m_InputNames[index]) || this.m_StopType == Ability.AbilityStopType.ButtonDown && playerInput.GetButton(this.m_InputNames[index]) || this.m_StopType == Ability.AbilityStopType.LongPress && playerInput.GetLongPress(this.m_InputNames[index], this.m_LongPressDuration, this.m_WaitForLongPressRelease))
            {
              this.m_InputIndex = index;
              return true;
            }
            if (this.m_StopType == Ability.AbilityStopType.Axis && (double) Mathf.Abs(playerInput.GetAxisRaw(this.m_InputNames[index])) <= 9.9999997473787516E-06)
            {
              this.m_InputIndex = index;
              return true;
            }
          }
        }
      }
    }
    return false;
  }

  public virtual void Awake()
  {
  }

  public virtual void Start()
  {
  }

  public virtual bool CanStartAbility()
  {
    return (this.m_AttributeModifier == null || this.m_AttributeModifier.IsValid()) && (this.m_CharacterLocomotion.Alive || this.CanStayActivatedOnDeath) && !((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null) && !LuaCSharpBridgeUtil.PlayerIsStopAbility(this.m_characterObject.beUnit);
  }

  public virtual void TryStartAbilityLog()
  {
  }

  public virtual MoveTowardsLocation[] GetMoveTowardsLocations() => (MoveTowardsLocation[]) null;

  public virtual bool ShouldBlockAbilityStart(Ability startingAbility) => false;

  public virtual bool ShouldStopActiveAbility(Ability activeAbility) => false;

  public virtual bool ShouldBeInterruptedByActiveAbility(Ability activeAbility) => false;

  public virtual bool AbilityWillStart() => true;

  public bool StartAbility() => this.m_CharacterLocomotion.TryStartAbility(this);

  public void StartAbility(int index)
  {
    this.m_ActiveIndex = index;
    this.AbilityStarted();
  }

  protected virtual void AbilityStarted() => this.AbilityStarted(true);

  protected void AbilityStarted(bool enableAttributeModifier)
  {
    this.AbilityMessageCanStart = false;
    if (this.m_InputIndex != -1)
    {
      this.m_ActiveInput[this.m_InputIndex] = true;
      if (this.m_StartType == Ability.AbilityStartType.ButtonDown || this.m_StartType == Ability.AbilityStartType.ButtonDownContinuous || this.m_StartType == Ability.AbilityStartType.DoublePress || this.m_StartType == Ability.AbilityStartType.LongPress || this.m_StartType == Ability.AbilityStartType.Tap)
        this.m_ButtonUp[this.m_InputIndex] = false;
    }
    else if (this.m_StopType != Ability.AbilityStopType.Automatic && this.m_StopType != Ability.AbilityStopType.Manual)
    {
      for (int index = 0; index < this.m_ActiveInput.Length; ++index)
        this.m_ActiveInput[index] = true;
    }
    this.m_InputIndex = -1;
    if (this.m_StartEffect != null)
      this.m_CharacterLocomotion.TryStartEffect(this.m_StartEffect);
    if (this.m_Starter != null)
      this.m_Starter.AbilityStarted();
    if (this.m_UseGravity == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceUseGravity = true;
    else if (this.m_UseGravity == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowUseGravity = false;
    if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceRootMotionPosition = true;
    else if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowRootMotionPosition = false;
    if (this.m_UseRootMotionRotation == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceRootMotionRotation = true;
    else if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowRootMotionRotation = false;
    if (this.m_DetectHorizontalCollisions == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceHorizontalCollisionDetection = true;
    else if (this.m_DetectHorizontalCollisions == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = false;
    if (this.m_DetectVerticalCollisions == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceVerticalCollisionDetection = true;
    else if (this.m_DetectVerticalCollisions == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowVerticalCollisionDetection = false;
    this.m_StartTime = Time.time;
    ++this.m_ActiveCount;
    this.SetState(true);
    if (enableAttributeModifier && this.m_AttributeModifier != null)
      this.m_AttributeModifier.EnableModifier(true);
    if (!((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null))
      return;
    int activeCount = this.m_ActiveCount;
  }

  protected void SetState(bool active)
  {
    if (string.IsNullOrEmpty(this.m_State))
      return;
    StateManager.SetState(this.m_GameObject, this.m_State, active);
    if (!((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null) || !this.m_StateAppendItemIdentifierName)
      return;
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_Inventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && activeItem.IsActive())
        StateManager.SetState(this.m_GameObject, this.m_State + ((UnityEngine.Object) activeItem.ItemDefinition).name, active);
    }
  }

  private void OnEquipItem(Item item, int slotID)
  {
    if (!this.IsActive || string.IsNullOrEmpty(this.m_State))
      return;
    StateManager.SetState(this.m_GameObject, this.m_State + ((UnityEngine.Object) item.ItemDefinition).name, true);
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    if (!this.IsActive || string.IsNullOrEmpty(this.m_State))
      return;
    StateManager.SetState(this.m_GameObject, this.m_State + ((UnityEngine.Object) item.ItemDefinition).name, false);
  }

  public virtual void InactiveUpdate()
  {
  }

  public virtual void Update()
  {
    if (this.m_AttributeModifier == null || this.m_AttributeModifier.IsValid())
      return;
    this.StopAbility();
  }

  public virtual void UpdateAnimator()
  {
  }

  public virtual void SetMovementParameter()
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || (UnityEngine.Object) this.m_characterObject.CharacterLocomotionHandler == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetHorizontalMovementParameter(this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement);
    this.m_AnimatorMonitor.SetForwardMovementParameter(this.m_characterObject.CharacterLocomotionHandler.ForwardMovement);
    this.m_AnimatorMonitor.SetDeltaYRot(this.m_characterObject.CharacterLocomotionHandler.GetDeltaYawRotation());
    ILookSource lookSource = this.m_characterObject.CharacterLocomotion.LookSource;
    if (lookSource == null || (UnityEngine.Object) lookSource.Transform == (UnityEngine.Object) null)
      this.m_AnimatorMonitor.AnimYawMagnitude = new Vector2(this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement, this.m_characterObject.CharacterLocomotionHandler.ForwardMovement).magnitude;
    else if (this.m_CharacterLocomotion.LeftRightSwitchMode)
    {
      this.m_AnimatorMonitor.CurrentFaceDirection = (AnimatorMonitor.FaceDirection) this.m_CharacterLocomotion.CurrentFaceDirection;
      this.m_AnimatorMonitor.AnimYaw = MathUtility.InverseTransformQuaternion(lookSource.Transform.rotation.normalized, this.m_Transform.rotation).eulerAngles.y;
      this.m_AnimatorMonitor.AnimYawMagnitude = new Vector2(this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement, this.m_characterObject.CharacterLocomotionHandler.ForwardMovement).magnitude;
    }
    else
    {
      Quaternion quaternion = lookSource.Transform.rotation;
      quaternion = MathUtility.InverseTransformQuaternion(quaternion.normalized, this.m_Transform.rotation);
      this.m_AnimatorMonitor.AnimYaw = quaternion.eulerAngles.y;
      this.m_AnimatorMonitor.AnimYawMagnitude = new Vector2(this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement, this.m_characterObject.CharacterLocomotionHandler.ForwardMovement).magnitude;
    }
  }

  public virtual void UpdateRotation()
  {
  }

  public virtual void ApplyRotation()
  {
  }

  public virtual void UpdatePosition()
  {
  }

  public virtual void ApplyPosition()
  {
  }

  public virtual void LateUpdate()
  {
  }

  public virtual void WillBeStopByOtherAbility(Ability interruptAbility)
  {
  }

  public virtual void WillTryStopAbility()
  {
  }

  public virtual bool CanStopAbility() => true;

  public virtual bool CanForceStopAbility() => true;

  public bool StopAbility() => this.StopAbility(false, false);

  public bool StopAbility(bool force) => this.StopAbility(force, false);

  public bool StopAbility(bool force, bool fromController)
  {
    if (!fromController)
      return this.m_CharacterLocomotion.TryStopAbility(this, force);
    this.m_ActiveIndex = -1;
    this.AbilityStopped(force);
    return true;
  }

  protected virtual void AbilityStopped(bool force)
  {
    this.m_InputIndex = -1;
    if ((UnityEngine.Object) this.m_StartAudioSource != (UnityEngine.Object) null && this.m_StartAudioSource.isPlaying)
      this.m_StartAudioSource.Stop();
    this.ResetInput(force);
    if (this.m_Starter != null)
      this.m_Starter.AbilityStopped();
    if (this.m_UseGravity == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceUseGravity = false;
    else if (this.m_UseGravity == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowUseGravity = true;
    if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceRootMotionPosition = false;
    else if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowRootMotionPosition = true;
    if (this.m_UseRootMotionRotation == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceRootMotionRotation = false;
    else if (this.m_UseRootMotionPosition == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowRootMotionRotation = true;
    if (this.m_DetectHorizontalCollisions == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceHorizontalCollisionDetection = false;
    else if (this.m_DetectHorizontalCollisions == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowHorizontalCollisionDetection = true;
    if (this.m_DetectVerticalCollisions == Ability.AbilityBoolOverride.True)
      this.m_CharacterLocomotion.ForceVerticalCollisionDetection = false;
    else if (this.m_DetectVerticalCollisions == Ability.AbilityBoolOverride.False)
      this.m_CharacterLocomotion.AllowVerticalCollisionDetection = true;
    this.m_StartTime = -1f;
    --this.m_ActiveCount;
    this.SetState(false);
    if (this.m_AttributeModifier != null)
      this.m_AttributeModifier.EnableModifier(false);
    if (this.m_ActiveCount != 0)
      return;
    int num = (UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null ? 1 : 0;
  }

  protected void ResetInput(bool force)
  {
    if (this.m_ActiveInput == null)
      return;
    for (int index = 0; index < this.m_ActiveInput.Length; ++index)
    {
      this.m_ActiveInput[index] = false;
      if (force && (this.m_StartType == Ability.AbilityStartType.ButtonDown || this.m_StartType == Ability.AbilityStartType.ButtonDownContinuous || this.m_StartType == Ability.AbilityStartType.DoublePress || this.m_StartType == Ability.AbilityStartType.LongPress || this.m_StartType == Ability.AbilityStartType.Tap))
        this.m_ButtonUp[index] = true;
    }
  }

  public virtual void CheckInput(PlayerInput playerInput)
  {
    if (this.m_ButtonUp == null)
      return;
    bool flag = this.m_StartType == Ability.AbilityStartType.Automatic || this.m_StartType == Ability.AbilityStartType.Axis || this.m_StartType == Ability.AbilityStartType.Manual || !this.ShouldCheckInput();
    for (int index = 0; index < this.m_ButtonUp.Length; ++index)
      this.m_ButtonUp[index] = flag || !playerInput.GetButton(this.m_InputNames[index]);
  }

  protected virtual bool ShouldCheckInput() => true;

  public void OnAnimatorMove(bool updatePosition)
  {
    if ((UnityEngine.Object) this.m_AnimatorMotion == (UnityEngine.Object) null)
      return;
    if (updatePosition)
    {
      Vector3 animatorDeltaPosition = this.m_CharacterLocomotion.AnimatorDeltaPosition;
      this.m_AnimatorMotion.EvaluatePosition(Time.time - this.m_StartTime, ref animatorDeltaPosition);
      UltimateCharacterLocomotion characterLocomotion = this.m_CharacterLocomotion;
      characterLocomotion.AnimatorDeltaPosition = characterLocomotion.AnimatorDeltaPosition + this.m_Transform.TransformDirection(animatorDeltaPosition);
    }
    else
    {
      Quaternion animatorDeltaRotation = this.m_CharacterLocomotion.AnimatorDeltaRotation;
      this.m_AnimatorMotion.EvaluateRotation(Time.time - this.m_StartTime, ref animatorDeltaRotation);
      UltimateCharacterLocomotion characterLocomotion = this.m_CharacterLocomotion;
      characterLocomotion.AnimatorDeltaRotation = characterLocomotion.AnimatorDeltaRotation * animatorDeltaRotation;
    }
  }

  public virtual void OnTriggerEnter(Collider other)
  {
  }

  public virtual void OnTriggerExit(Collider other)
  {
  }

  public virtual void OnTriggerStay(Collider other)
  {
  }

  public virtual void OnDestroy()
  {
    if (this.m_Starter == null)
      return;
    this.m_Starter.OnDestroy();
  }

  protected T GetComponent<T>() => this.m_GameObject.GetComponent<T>();

  protected T GetAbility<T>() where T : Ability => this.m_CharacterLocomotion.GetAbility<T>();

  protected T GetAbility<T>(int index) where T : Ability
  {
    return this.m_CharacterLocomotion.GetAbility<T>(index);
  }

  protected T[] GetAbilities<T>() where T : Ability => this.m_CharacterLocomotion.GetAbilities<T>();

  protected T[] GetAbilities<T>(int index) where T : Ability
  {
    return this.m_CharacterLocomotion.GetAbilities<T>(index);
  }

  protected T GetEffect<T>() where T : Opsive.UltimateCharacterController.Character.Effects.Effect
  {
    return this.m_CharacterLocomotion.GetEffect<T>();
  }

  protected void AddForce(Vector3 force) => this.m_CharacterLocomotion.AddForce(force);

  protected void AddForce(Vector3 force, int frames)
  {
    this.m_CharacterLocomotion.AddForce(force, frames);
  }

  protected void AddForce(Vector3 force, int frames, bool scaleByMass, bool scaleByTime)
  {
    this.m_CharacterLocomotion.AddForce(force, frames, scaleByMass, scaleByTime);
  }

  protected void AddRelativeForce(Vector3 force)
  {
    this.m_CharacterLocomotion.AddRelativeForce(force);
  }

  protected void AddRelativeForce(Vector3 force, int frames)
  {
    this.m_CharacterLocomotion.AddRelativeForce(force, frames);
  }

  protected void AddRelativeForce(Vector3 force, int frames, bool scaleByMass, bool scaleByTime)
  {
    this.m_CharacterLocomotion.AddRelativeForce(force, frames, scaleByMass, scaleByTime);
  }

  protected void SetAbilityIndexParameter(int value)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetAbilityIndexParameter(value);
  }

  protected void SetAbilityIntDataParameter(int value)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetAbilityIntDataParameter(value);
  }

  protected void SetAbilityFloatDataParameter(float value)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetAbilityFloatDataParameter(value, this.m_CharacterLocomotion.TimeScale);
  }

  protected void SetAbilityFloatDataParameter(float value, float dampingTime)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetAbilityFloatDataParameter(value, this.m_CharacterLocomotion.TimeScale, dampingTime);
  }

  protected void SetSpeedParameter(float value)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetSpeedParameter(value, this.m_CharacterLocomotion.TimeScale);
  }

  protected void SetHeightParameter(int value)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor == (UnityEngine.Object) null)
      return;
    this.m_AnimatorMonitor.SetHeightParameter(value);
  }

  public virtual bool CanCameraZoom() => true;

  protected void RefreshBindBtn(SkillConfig.CustomKeyboardType keyboardType)
  {
    GameSettingKeyboard.KeyboardSetData data;
    if (!Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(keyboardType, out data) || !data.canSetStartType)
      return;
    switch (data.startType)
    {
      case GameSettingKeyboard.MyStartType.ButtonDown:
        this.m_StartType = Ability.AbilityStartType.ButtonDown;
        break;
      case GameSettingKeyboard.MyStartType.ButtonUp:
        this.m_StartType = Ability.AbilityStartType.ButtonUp;
        break;
      case GameSettingKeyboard.MyStartType.ButtonDownContinuous:
        this.m_StartType = Ability.AbilityStartType.ButtonDownContinuous;
        break;
    }
  }

  public enum AbilityStartType
  {
    Automatic,
    Manual,
    ButtonDown,
    ButtonUp,
    ButtonDownContinuous,
    DoublePress,
    LongPress,
    Tap,
    Axis,
    Custom,
  }

  public enum AbilityStopType
  {
    Automatic,
    Manual,
    ButtonUp,
    ButtonDown,
    ButtonToggle,
    LongPress,
    Axis,
    Custom,
  }

  public enum AbilityBoolOverride
  {
    NoOverride,
    True,
    False,
  }
}
