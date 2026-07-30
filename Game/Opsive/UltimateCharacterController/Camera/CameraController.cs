// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.CameraController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Camera;

public class CameraController : StateBehavior, ILookSource
{
  [Tooltip("Should the character be initialized on awake?")]
  [SerializeField]
  protected bool m_InitCharacterOnAwake = true;
  [Tooltip("The character that the camera should follow.")]
  [SerializeField]
  protected GameObject m_Character;
  [Tooltip("The transform of the object to attach the camera relative to.")]
  [SerializeField]
  protected Transform m_Anchor;
  [Tooltip("Should the anchor be assigned automatically based on the humanoid bone?")]
  [SerializeField]
  protected bool m_AutoAnchor;
  [Tooltip("The bone that the anchor will be assigned to if AutoAnchor is enabled.")]
  [SerializeField]
  protected HumanBodyBones m_AutoAnchorBone = HumanBodyBones.Head;
  [Tooltip("The offset between the anchor and the camera.")]
  [SerializeField]
  protected Vector3 m_AnchorOffset = new Vector3(0.0f, 1.8f, 0.0f);
  [Tooltip("The name of the active ViewType.")]
  [SerializeField]
  protected string m_ViewTypeFullName;
  [Tooltip("The name of the active first person ViewType.")]
  [SerializeField]
  protected string m_FirstPersonViewTypeFullName;
  [Tooltip("The name of the active third person ViewType.")]
  [SerializeField]
  protected string m_ThirdPersonViewTypeFullName;
  [Tooltip("The serialization data for the ViewTypes.")]
  [SerializeField]
  protected Opsive.Shared.Utility.Serialization[] m_ViewTypeData;
  [Tooltip("Can the camera change perspectives?")]
  [SerializeField]
  protected bool m_CanChangePerspectives = true;
  [Tooltip("Can the camera zoom?")]
  [SerializeField]
  protected bool m_CanZoom = true;
  [Tooltip("The state that should be activated when zoomed.")]
  [SerializeField]
  protected string m_ZoomState = "Zoom";
  [Tooltip("Should the ItemIdentifier name be appened to the name of the state name?")]
  [FormerlySerializedAs("m_StateAppendItemIdentifierName")]
  [HideInInspector]
  [SerializeField]
  protected bool m_StateAppendItemIdentifierName;
  [Tooltip("Unity event invoked when an view type has been started or stopped.")]
  [SerializeField]
  protected UnityViewTypeBoolEvent m_OnChangeViewTypesEvent;
  [Tooltip("Unity event invoked when the camera changes perspectives.")]
  [SerializeField]
  protected UnityBoolEvent m_OnChangePerspectivesEvent;
  [Tooltip("Unity event invoked when the camera changes zoom states.")]
  [SerializeField]
  protected UnityBoolEvent m_OnZoomEvent;
  [SerializeField]
  private bool m_bFreezeZ;
  [SerializeField]
  private bool bReset;
  private int m_KinematicObjectIndex = -1;
  private ViewType[] m_ViewTypes;
  private ViewType m_ViewType;
  private Dictionary<string, int> m_ViewTypeNameMap = new Dictionary<string, int>();
  private ViewType m_FirstPersonViewType;
  private ViewType m_ThirdPersonViewType;
  private Transition m_Transitioner;
  private bool m_ZoomInput;
  private bool m_Zoom;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private Transform m_CharacterTransform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private InventoryBase m_CharacterInventory;
  private bool m_LockMove;
  private bool m_LockRotate;
  private static readonly string[] BONE_HEAD_PATHS = new string[1]
  {
    "Bip001 Head"
  };
  private static readonly string[] HEAD_SLOT_PATHS = new string[8]
  {
    "ModelSlot/Head",
    "ModelSlot/Head_01",
    "ModelSlot/Head_02",
    "ModelSlot/Head_0102",
    "ModelSlot/Head_0202",
    "ModelSlot/Head_03",
    "ModelSlot/Head_04",
    "ModelSlot/Head_05"
  };
  private static readonly string[] COLLIDER_HEAD_PATHS = new string[2]
  {
    "Colliders/Head",
    "Colliders/head"
  };

  [@NonSerialized]
  public bool InitCharacterOnAwake
  {
    get => this.m_InitCharacterOnAwake;
    set => this.m_InitCharacterOnAwake = value;
  }

  [@NonSerialized]
  public GameObject Character
  {
    get => this.m_Character;
    set => this.InitializeCharacter(value);
  }

  [@NonSerialized]
  public Transform Anchor
  {
    get => this.m_Anchor;
    set
    {
      this.m_Anchor = value;
      if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
        return;
      this.InitializeAnchor();
    }
  }

  public Vector3 AnchorOffset
  {
    get => this.m_AnchorOffset;
    set
    {
      this.m_AnchorOffset = value;
      if (!Application.isPlaying)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnAnchorOffsetUpdated");
    }
  }

  public bool CanChangePerspectives
  {
    get => this.m_CanChangePerspectives;
    set => this.m_CanChangePerspectives = value;
  }

  public bool CanZoom
  {
    get => this.m_CanZoom;
    set
    {
      this.m_CanZoom = value;
      if (this.m_CanZoom && this.m_ZoomInput && !this.m_Zoom)
      {
        this.SetZoom(true);
      }
      else
      {
        if (this.m_CanZoom || !this.m_Zoom)
          return;
        this.SetZoom(false);
      }
    }
  }

  public string ZoomState
  {
    get => this.m_ZoomState;
    set => this.m_ZoomState = value;
  }

  public UnityViewTypeBoolEvent OnChangeViewTypesEvent
  {
    get => this.m_OnChangeViewTypesEvent;
    set => this.m_OnChangeViewTypesEvent = value;
  }

  public UnityBoolEvent OnChangePerspectivesEvent
  {
    get => this.m_OnChangePerspectivesEvent;
    set => this.m_OnChangePerspectivesEvent = value;
  }

  public UnityBoolEvent OnZoomEvent
  {
    get => this.m_OnZoomEvent;
    set => this.m_OnZoomEvent = value;
  }

  public bool BFreezeZ
  {
    get => this.m_bFreezeZ;
    set => this.m_bFreezeZ = value;
  }

  [@NonSerialized]
  public int KinematicObjectIndex
  {
    get => this.m_KinematicObjectIndex;
    set => this.m_KinematicObjectIndex = value;
  }

  public bool ZoomInput => this.m_ZoomInput;

  public GameObject GameObject => this.m_ViewType.GameObject;

  public Transform Transform => this.m_ViewType.Transform;

  public GameObject CameraGameObject => this.m_ViewType.CameraGameObject;

  public Transform CameraTransform => this.m_ViewType.CameraTransform;

  public bool Reset
  {
    get => this.bReset;
    set => this.bReset = value;
  }

  public Transform m_CharacterHead { private set; get; }

  public ViewType[] ViewTypes
  {
    get => this.m_ViewTypes;
    set
    {
      this.m_ViewTypes = value;
      this.m_ViewTypeNameMap.Clear();
      if (this.m_ViewTypes == null)
        return;
      for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      {
        if (this.m_ViewTypes[index] != null)
          this.m_ViewTypeNameMap.Add(this.m_ViewTypes[index].GetType().FullName, index);
      }
    }
  }

  public Opsive.Shared.Utility.Serialization[] ViewTypeData
  {
    get => this.m_ViewTypeData;
    set => this.m_ViewTypeData = value;
  }

  [@NonSerialized]
  public string ViewTypeFullName
  {
    get => this.m_ViewTypeFullName;
    set => this.SetViewType(value);
  }

  public ViewType ActiveViewType => this.m_ViewType;

  public string FirstPersonViewTypeFullName
  {
    get => this.m_FirstPersonViewTypeFullName;
    set
    {
      this.m_FirstPersonViewTypeFullName = value;
      if (!Application.isPlaying)
        return;
      if (this.m_ViewType != null && this.m_ViewType.FirstPersonPerspective)
      {
        this.SetViewType(this.m_FirstPersonViewTypeFullName);
      }
      else
      {
        System.Type type = UnityEngineUtility.GetType(this.m_FirstPersonViewTypeFullName);
        int index;
        if (!(type != (System.Type) null) || !this.m_ViewTypeNameMap.TryGetValue(type.FullName, out index))
          return;
        this.m_FirstPersonViewType = this.m_ViewTypes[index];
      }
    }
  }

  public string ThirdPersonViewTypeFullName
  {
    get => this.m_ThirdPersonViewTypeFullName;
    set
    {
      this.m_ThirdPersonViewTypeFullName = value;
      if (!Application.isPlaying)
        return;
      if (this.m_ViewType != null && !this.m_ViewType.FirstPersonPerspective)
      {
        this.SetViewType(this.m_ThirdPersonViewTypeFullName);
      }
      else
      {
        System.Type type = UnityEngineUtility.GetType(this.m_ThirdPersonViewTypeFullName);
        int index;
        if (!(type != (System.Type) null) || !this.m_ViewTypeNameMap.TryGetValue(type.FullName, out index))
          return;
        this.m_ThirdPersonViewType = this.m_ViewTypes[index];
      }
    }
  }

  public float LookDirectionDistance => this.m_ViewType.LookDirectionDistance;

  public float Pitch => this.m_ViewType.Pitch;

  public bool LockMove
  {
    get => this.m_LockMove;
    set => this.m_LockMove = value;
  }

  public bool LockRotate
  {
    get => this.m_LockRotate;
    set => this.m_LockRotate = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_ViewType = (ViewType) null;
    this.DeserializeViewTypes(true);
    int index1;
    if (this.m_FirstPersonViewType == null && !string.IsNullOrEmpty(this.m_FirstPersonViewTypeFullName) && this.m_ViewTypeNameMap.TryGetValue(this.m_FirstPersonViewTypeFullName, out index1))
      this.m_FirstPersonViewType = this.m_ViewTypes[index1];
    int index2;
    if (this.m_ThirdPersonViewType == null && !string.IsNullOrEmpty(this.m_ThirdPersonViewTypeFullName) && this.m_ViewTypeNameMap.TryGetValue(this.m_ThirdPersonViewTypeFullName, out index2))
      this.m_ThirdPersonViewType = this.m_ViewTypes[index2];
    if (this.m_ViewTypes != null)
    {
      for (int index3 = 0; index3 < this.m_ViewTypes.Length; ++index3)
        this.m_ViewTypes[index3].Awake();
    }
    if (this.m_InitCharacterOnAwake)
    {
      if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) "Warning: No character has been assigned to the Camera Controller. It will automatically be assigned to the GameObject with the Player tag.");
        this.m_Character = GameObject.FindGameObjectWithTag("Player");
        if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
          Debug.LogError((object) "Error: Unable to find the character with the Player tag. The camera will be disabled.");
      }
    }
    else
      this.m_Character = (GameObject) null;
    if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    UltimateCharacterLocomotion cachedComponent = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"Error: the character {this.m_Character?.ToString()} doesn't have the Ultimate Character Locomotion component.");
      this.m_Character = (GameObject) null;
    }
    else
      cachedComponent.FirstPersonPerspective = this.m_ViewType.FirstPersonPerspective;
  }

  public bool DeserializeViewTypes() => this.DeserializeViewTypes(false);

  public bool DeserializeViewTypes(bool forceDeserialization)
  {
    if (this.m_ViewTypes != null && !forceDeserialization)
      return false;
    bool flag = false;
    if (this.m_ViewTypeData != null && this.m_ViewTypeData.Length != 0)
    {
      this.m_ViewTypes = new ViewType[this.m_ViewTypeData.Length];
      this.m_ViewTypeNameMap.Clear();
      for (int index = 0; index < this.m_ViewTypeData.Length; ++index)
      {
        this.m_ViewTypes[index] = this.m_ViewTypeData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as ViewType;
        if (this.m_ViewTypes[index] == null)
        {
          flag = true;
        }
        else
        {
          if (this.m_ViewTypes[index] is Transition)
            this.m_Transitioner = this.m_ViewTypes[index] as Transition;
          else
            this.m_ViewTypeNameMap.Add(this.m_ViewTypes[index].GetType().FullName, index);
          if (Application.isPlaying)
            this.m_ViewTypes[index].Initialize(this);
        }
      }
    }
    if (UnityEngineUtility.GetType(this.m_ViewTypeFullName) != (System.Type) null)
      this.SetViewType(this.m_ViewTypeFullName);
    else
      this.SetViewType(this.m_ViewTypes[0].GetType(), false);
    return flag;
  }

  private void SetViewType(string typeName)
  {
    this.SetViewType(UnityEngineUtility.GetType(typeName), false);
  }

  public void SetViewType(System.Type type, bool immediateTransition)
  {
    if (this.m_ViewType != null && this.m_ViewType.GetType() == type || type == (System.Type) null)
      return;
    if (this.m_ViewTypeNameMap.Count == 0)
      this.DeserializeViewTypes();
    int index;
    if (!this.m_ViewTypeNameMap.TryGetValue(type.FullName, out index))
    {
      Debug.LogError((object) ("Error: Unable to find the view type with name " + type.FullName));
    }
    else
    {
      float pitch = 0.0f;
      float yaw = 0.0f;
      Quaternion characterRotation = Quaternion.identity;
      if (this.m_ViewType != null && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null && Application.isPlaying)
      {
        pitch = this.m_ViewType.Pitch;
        yaw = this.m_ViewType.Yaw;
        characterRotation = this.m_ViewType.CharacterRotation;
        this.m_ViewType.ChangeViewType(false, 0.0f, yaw, characterRotation);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<ViewType, bool>((object) this.m_GameObject, "OnCameraChangeViewTypes", this.m_ViewType, false);
        if (this.m_OnChangeViewTypesEvent != null)
          this.m_OnChangeViewTypesEvent.Invoke(this.m_ViewType, false);
      }
      ViewType viewType = this.m_ViewType;
      this.m_ViewTypeFullName = type.FullName;
      this.m_ViewType = this.m_ViewTypes[index];
      if (this.m_ViewType.FirstPersonPerspective)
      {
        this.m_FirstPersonViewTypeFullName = this.m_ViewTypeFullName;
        this.m_FirstPersonViewType = this.m_ViewType;
      }
      else
      {
        this.m_ThirdPersonViewTypeFullName = this.m_ViewTypeFullName;
        this.m_ThirdPersonViewType = this.m_ViewType;
      }
      if (viewType == null || !((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null) || !Application.isPlaying)
        return;
      this.m_ViewType.ChangeViewType(true, pitch, yaw, characterRotation);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<ViewType, bool>((object) this.m_GameObject, "OnChangeViewType", this.m_ViewType, true);
      if (viewType.FirstPersonPerspective != this.m_ViewType.FirstPersonPerspective)
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraWillChangePerspectives", this.m_ViewType.FirstPersonPerspective);
      if (!immediateTransition && this.m_Transitioner != null)
      {
        if (this.m_Transitioner.StartTransition(viewType, this.m_ViewType))
          return;
        if (this.m_Transitioner.IsTransitioning)
          this.m_Transitioner.StopTransition(false);
      }
      else if (this.m_ViewType.RotatePriority)
      {
        KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
        KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
      }
      else
      {
        KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
        KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
      }
      if (viewType.FirstPersonPerspective == this.m_ViewType.FirstPersonPerspective)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", this.m_ViewType.FirstPersonPerspective);
      if (this.m_OnChangePerspectivesEvent == null)
        return;
      this.m_OnChangePerspectivesEvent.Invoke(this.m_ViewType.FirstPersonPerspective);
    }
  }

  public ViewType[] GetSerializedViewTypes()
  {
    if (this.m_ViewTypeData != null && this.m_ViewTypeData.Length != 0 && (this.m_ViewTypes == null || this.m_ViewTypes.Length == 0))
      this.DeserializeViewTypes();
    return this.m_ViewTypes;
  }

  private void OnEnable()
  {
    this.m_KinematicObjectIndex = KinematicObjectManager.RegisterCamera(this);
  }

  private void Start()
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      if (!this.m_InitCharacterOnAwake)
        return;
      GameObject character = this.m_Character;
      this.InitializeCharacter((GameObject) null);
      this.InitializeCharacter(character);
    }
    else
      this.enabled = false;
  }

  private void InitializeCharacter(GameObject character)
  {
    if ((UnityEngine.Object) character == (UnityEngine.Object) this.m_Character)
      return;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<CameraController>((object) this.m_Character, "OnCharacterAttachCamera", (CameraController) null);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", (ILookSource) null);
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3>((object) this.m_Character, "OnCameraPositionalForce", new Action<Vector3>(this.AddPositionalForce));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3>((object) this.m_Character, "OnCameraRotationalForce", new Action<Vector3>(this.AddRotationalForce));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, float>((object) this.m_Character, "OnAddSecondaryCameraForce", new Action<Vector3, Vector3, float>(this.OnAddSecondaryForce));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorSnapped", new Action(this.PositionImmediately));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_Character, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
      StateManager.LinkGameObjects(this.m_Character, this.m_GameObject, false);
    }
    if (this.m_Zoom && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      this.SetZoom(false);
    if (this.enabled = (UnityEngine.Object) character != (UnityEngine.Object) null)
    {
      this.m_Character = character;
      this.m_CharacterTransform = this.m_Character.transform;
      this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
      this.m_CharacterInventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(character);
      this.InitFindHead4Cam();
      this.InitializeAnchor();
    }
    else
    {
      this.m_Character = (GameObject) null;
      this.m_CharacterTransform = (Transform) null;
      this.m_CharacterLocomotion = (UltimateCharacterLocomotion) null;
      this.m_CharacterInventory = (InventoryBase) null;
      this.m_CharacterHead = (Transform) null;
    }
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].AttachCharacter(this.m_Character);
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      if (this.Reset)
        this.m_ViewType.ChangeViewType(true, 0.0f, 0.0f, this.m_CharacterTransform.rotation);
      if (this.m_ViewType.RotatePriority)
      {
        if (this.Reset)
        {
          KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
          KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
        }
      }
      else
      {
        KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
        KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
      }
      if (this.Reset)
        this.m_ViewType.UpdateFieldOfView(true);
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3>((object) this.m_Character, "OnCameraPositionalForce", new Action<Vector3>(this.AddPositionalForce));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3>((object) this.m_Character, "OnCameraRotationalForce", new Action<Vector3>(this.AddRotationalForce));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, float>((object) this.m_Character, "OnAddSecondaryCameraForce", new Action<Vector3, Vector3, float>(this.OnAddSecondaryForce));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterImmediateTransformChange", new Action<bool>(this.OnImmediateTransformChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorSnapped", new Action(this.PositionImmediately));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
      Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_Character, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject>((object) this.m_GameObject, "OnCameraAttachCharacter", character);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<CameraController>((object) this.m_Character, "OnCharacterAttachCamera", this);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", (ILookSource) this);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraWillChangePerspectives", this.m_ViewType.FirstPersonPerspective);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", this.m_ViewType.FirstPersonPerspective);
      StateManager.LinkGameObjects(this.m_Character, this.m_GameObject, true);
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject>((object) this.m_GameObject, "OnCameraAttachCharacter", character);
  }

  private void InitializeAnchor()
  {
    Transform boneTransform;
    if (this.m_AutoAnchor && (UnityEngine.Object) (boneTransform = this.m_Character.GetComponent<Animator>().GetBoneTransform(this.m_AutoAnchorBone)) != (UnityEngine.Object) null)
      this.m_Anchor = boneTransform;
    else if ((UnityEngine.Object) this.m_Anchor != (UnityEngine.Object) null && !this.m_Anchor.IsChildOf(this.m_Character.transform))
      this.m_Anchor = (Transform) null;
    if (!((UnityEngine.Object) this.m_Anchor == (UnityEngine.Object) null))
      return;
    this.m_Anchor = this.m_CharacterTransform;
  }

  public void Rotate(float horizontalMovement, float verticalMovement, bool isRefuseTime = false)
  {
    if (!FightDataManager.GameIsFight())
      return;
    if (!isRefuseTime && ((double) this.m_CharacterLocomotion.TimeScale == 0.0 || (double) Time.fixedDeltaTime == 0.0 || !this.m_CharacterLocomotion.AllowCameraRotatelInput))
    {
      this.ClearShake();
    }
    else
    {
      Quaternion quaternion = new Quaternion();
      if (this.m_Transitioner != null && this.m_Transitioner.IsTransitioning)
        quaternion = this.m_Transitioner.Rotate(horizontalMovement, verticalMovement, false);
      else if (this.m_ViewType.RotatePriority)
        quaternion = this.m_LockRotate ? this.m_ViewType.Rotate(0.0f, 0.0f, false) : this.m_ViewType.Rotate(horizontalMovement, verticalMovement, false);
      if (this.m_bFreezeZ)
        quaternion = Quaternion.Euler(quaternion.eulerAngles.WithZ(0.0f));
      this.m_Transform.rotation = quaternion;
    }
  }

  public void Move(float horizontalMovement, float verticalMovement, bool isRefuseTime = false)
  {
    if (!isRefuseTime && ((double) this.m_CharacterLocomotion.TimeScale == 0.0 || (double) Time.fixedDeltaTime == 0.0))
      return;
    this.m_ViewType.UpdateFieldOfView(false);
    if (this.m_Transitioner != null && this.m_Transitioner.IsTransitioning)
      this.m_Transform.position = this.m_Transitioner.Move(false);
    else if (this.m_ViewType.RotatePriority)
    {
      if (this.m_LockMove)
        return;
      this.m_Transform.position = this.m_ViewType.Move(false);
    }
    else
    {
      if (!this.m_LockMove)
        this.m_Transform.position = this.m_ViewType.Move(false);
      if (this.m_LockRotate)
        return;
      this.m_Transform.rotation = this.m_ViewType.Rotate(horizontalMovement, verticalMovement, false);
    }
  }

  public void AddPositionalForce(Vector3 force)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].AddPositionalForce(force);
  }

  public void AddRotationalForce(Vector3 force)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].AddRotationalForce(force);
  }

  private void OnAddSecondaryForce(
    Vector3 positionalForce,
    Vector3 rotationalForce,
    float restAccumulation)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
    {
      this.m_ViewTypes[index].AddSecondaryPositionalForce(positionalForce, restAccumulation);
      this.m_ViewTypes[index].AddSecondaryRotationalForce(rotationalForce, restAccumulation);
    }
  }

  public void AddSecondaryPositionalForce(Vector3 force, float restAccumulation)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].AddSecondaryPositionalForce(force, restAccumulation);
  }

  public void AddSecondaryRotationalForce(Vector3 force, float restAccumulation)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].AddSecondaryRotationalForce(force, restAccumulation);
  }

  public void TryZoom(bool zoom)
  {
  }

  private void SetZoom(bool zoom)
  {
    if (zoom == this.m_Zoom)
      return;
    this.m_Zoom = zoom;
    if (!string.IsNullOrEmpty(this.m_ZoomState))
    {
      StateManager.SetState(this.m_GameObject, this.m_ZoomState, this.m_Zoom);
      StateManager.SetState(this.m_Character, this.m_ZoomState, this.m_Zoom);
      if ((UnityEngine.Object) this.m_CharacterInventory != (UnityEngine.Object) null && this.m_StateAppendItemIdentifierName)
      {
        for (int slotID = 0; slotID < this.m_CharacterInventory.SlotCount; ++slotID)
        {
          Item activeItem = this.m_CharacterInventory.GetActiveItem(slotID);
          if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null && activeItem.IsActive())
          {
            string stateName = this.m_ZoomState + ((UnityEngine.Object) activeItem.ItemDefinition).name;
            StateManager.SetState(this.m_GameObject, stateName, this.m_Zoom);
            StateManager.SetState(this.m_Character, stateName, this.m_Zoom);
          }
        }
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Character, "OnCameraZoom", this.m_Zoom);
    if (this.m_OnZoomEvent == null)
      return;
    this.m_OnZoomEvent.Invoke(this.m_Zoom);
  }

  public void SetCrossHairs(Transform crosshairs)
  {
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].SetCrossHairs(crosshairs);
  }

  public Quaternion GetCrossHairsDeltaRotation() => this.m_ViewType.GetCrossHairsDeltaRotation();

  public Quaternion GetCrossHairDirection(float radius)
  {
    return this.m_ViewType.GetCrossHairDirection(radius);
  }

  public void SetPerspective(bool firstPersonPerspective)
  {
    this.SetPerspective(firstPersonPerspective, false);
  }

  public void SetPerspective(bool firstPersonPerspective, bool immediateTransition)
  {
    ViewType viewType = firstPersonPerspective ? this.m_FirstPersonViewType : this.m_ThirdPersonViewType;
    if (viewType == null)
      return;
    this.SetViewType(viewType.GetType(), immediateTransition);
  }

  public T GetViewType<T>() where T : ViewType
  {
    System.Type type = typeof (T);
    if (this.m_ViewTypes != null)
    {
      for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      {
        if (type == this.m_ViewTypes[index].GetType())
          return this.m_ViewTypes[index] as T;
      }
    }
    return default (T);
  }

  private void OnAbilityActive(Ability ability, bool active) => this.TryZoom(this.m_ZoomInput);

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    this.TryZoom(this.m_ZoomInput);
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    if (!this.m_ZoomInput)
      return;
    this.TryZoom(this.m_ZoomInput);
  }

  public Vector3 LookPosition()
  {
    return this.m_Transitioner != null && this.m_Transitioner.IsTransitioning ? this.m_Transitioner.LookPosition() : this.m_ViewType.LookPosition();
  }

  public Vector3 LookDirection(bool characterLookDirection)
  {
    return this.m_Transitioner != null && this.m_Transitioner.IsTransitioning ? this.m_Transitioner.LookDirection(characterLookDirection) : this.m_ViewType.LookDirection(characterLookDirection);
  }

  public Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil)
  {
    return this.m_Transitioner != null && this.m_Transitioner.IsTransitioning ? this.m_Transitioner.LookDirection(lookPosition, characterLookDirection, layerMask, useRecoil) : this.m_ViewType.LookDirection(lookPosition, characterLookDirection, layerMask, useRecoil);
  }

  public void PositionImmediately() => this.PositionImmediately(true);

  public void PositionImmediately(bool resetViewTypes)
  {
    if (this.m_Transitioner != null && this.m_Transitioner.IsTransitioning)
      this.m_Transitioner.StopTransition(false);
    if (resetViewTypes)
    {
      for (int index = 0; index < this.m_ViewTypes.Length; ++index)
        this.m_ViewTypes[index].Reset(this.m_CharacterTransform.rotation);
    }
    this.m_ViewType.UpdateFieldOfView(true);
    if (this.m_ViewType.RotatePriority)
    {
      KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
      KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
    }
    else
    {
      KinematicObjectManager.SetCameraPosition(this.m_KinematicObjectIndex, this.m_ViewType.Move(true));
      KinematicObjectManager.SetCameraRotation(this.m_KinematicObjectIndex, this.m_ViewType.Rotate(0.0f, 0.0f, true));
    }
  }

  private void OnImmediateTransformChange(bool snapAnimator)
  {
    this.PositionImmediately(snapAnimator);
  }

  private void OnDisable()
  {
    KinematicObjectManager.UnregisterCamera(this.m_KinematicObjectIndex);
    this.m_KinematicObjectIndex = -1;
  }

  private void OnDestroy()
  {
    this.InitializeCharacter((GameObject) null);
    for (int index = 0; index < this.m_ViewTypes.Length; ++index)
      this.m_ViewTypes[index].OnDestroy();
  }

  public CameraShakeInstance ShakeOnce(
    float magnitude,
    float roughness,
    float fadeInTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    return this.ActiveViewType is ThirdPerson activeViewType ? activeViewType.ShakeOnce(magnitude, roughness, fadeInTime, fadeOutTime, usePerlinNoise) : (CameraShakeInstance) null;
  }

  public CameraShakeInstance ShakeOnce(
    float magnitude,
    float roughness,
    float fadeInTime,
    float sustainTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    return this.ActiveViewType is ThirdPerson activeViewType ? activeViewType.ShakeOnce(magnitude, roughness, fadeInTime, sustainTime, fadeOutTime, usePerlinNoise) : (CameraShakeInstance) null;
  }

  public CameraShakeInstance StartShake(float magnitude, float roughness, float fadeInTime)
  {
    return this.ActiveViewType is ThirdPerson activeViewType ? activeViewType.StartShake(magnitude, roughness, fadeInTime) : (CameraShakeInstance) null;
  }

  public void ClearShake()
  {
    if (!(this.ActiveViewType is ThirdPerson activeViewType))
      return;
    activeViewType.ClearCameraShake();
  }

  public List<CameraShakeInstance> ShakeInstances()
  {
    return this.ActiveViewType is ThirdPerson activeViewType ? activeViewType.PosShakeInstances : (List<CameraShakeInstance>) null;
  }

  public void InitFindHead4Cam()
  {
    if ((UnityEngine.Object) this.m_Character?.transform == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "[CameraController] Character transform is null, cannot initialize head for camera collision.");
      Debug.Log((object) "[CameraController] Character transform is null, cannot initialize head for camera collision.");
      Debug.LogWarning((object) "[CameraController] Character transform is null, cannot initialize head for camera collision.");
    }
    else
    {
      if (this.TryFindHeadFromAnimator() || this.TryFindBoneHead() || this.TryFindHeadFromModelSlot())
        return;
      this.TryFindHeadFromColliders();
    }
  }

  private bool TryFindHeadFromAnimator()
  {
    return (bool) (UnityEngine.Object) this.m_Character.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
  }

  private bool TryFindBoneHead()
  {
    try
    {
      Transform transformRecursive = this.FindTransformRecursive(this.m_Character.transform, "Bip001 Head");
      if (!((UnityEngine.Object) transformRecursive != (UnityEngine.Object) null))
        return false;
      this.m_CharacterHead = transformRecursive;
      return true;
    }
    catch (Exception ex)
    {
      LogManager.LogError("[CameraController] Error finding bone head: " + ex.Message);
      return false;
    }
  }

  private Transform FindTransformRecursive(Transform parent, string name)
  {
    if (parent.name == name)
      return parent;
    for (int index = 0; index < parent.childCount; ++index)
    {
      Transform transformRecursive = this.FindTransformRecursive(parent.GetChild(index), name);
      if ((UnityEngine.Object) transformRecursive != (UnityEngine.Object) null)
        return transformRecursive;
    }
    return (Transform) null;
  }

  private bool TryFindHeadFromModelSlot()
  {
    try
    {
      CameraController.HeadFinder headFinder = new CameraController.HeadFinder(this.m_Character.transform);
      foreach (string name in CameraController.HEAD_SLOT_PATHS)
        headFinder.Or(name);
      bool found = false;
      headFinder.IfFind((Action<Transform>) (headSlot =>
      {
        SkinnedMeshRenderer component = headSlot.GetComponent<SkinnedMeshRenderer>();
        if (component?.bones == null || component.bones.Length == 0)
          return;
        this.m_CharacterHead = component.bones[0];
        found = true;
      }));
      return found;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("[CameraController] Error finding head from ModelSlot: " + ex.Message));
      return false;
    }
  }

  private bool TryFindHeadFromColliders()
  {
    try
    {
      CameraController.HeadFinder headFinder = new CameraController.HeadFinder(this.m_Character.transform);
      foreach (string name in CameraController.COLLIDER_HEAD_PATHS)
        headFinder.Or(name);
      this.m_CharacterHead = headFinder.Result();
      return (UnityEngine.Object) this.m_CharacterHead != (UnityEngine.Object) null;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("[CameraController] Error finding head from Colliders: " + ex.Message));
      return false;
    }
  }

  private class HeadFinder
  {
    private Transform tran;
    private bool _found;
    private Transform result;

    public HeadFinder(Transform trans) => this.tran = trans;

    public CameraController.HeadFinder Or(string name)
    {
      if (this._found)
        return this;
      this.result = this.tran.Find(name);
      this._found = (UnityEngine.Object) this.result != (UnityEngine.Object) null;
      return this;
    }

    public Transform Result() => this.result;

    public CameraController.HeadFinder IfFind(Action<Transform> action)
    {
      if (this._found)
        action(this.result);
      return this;
    }

    public CameraController.HeadFinder IfNot(Action action)
    {
      if (!this._found)
        action();
      return this;
    }
  }
}
