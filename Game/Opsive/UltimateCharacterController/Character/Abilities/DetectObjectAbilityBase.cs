// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DetectObjectAbilityBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public abstract class DetectObjectAbilityBase : Ability
{
  [Tooltip("Mask which specifies how the ability should detect other objects.")]
  [HideInInspector]
  [SerializeField]
  protected DetectObjectAbilityBase.ObjectDetectionMode m_ObjectDetection = DetectObjectAbilityBase.ObjectDetectionMode.Charactercast;
  [Tooltip("The LayerMask of the object or trigger that should be detected.")]
  [HideInInspector]
  [SerializeField]
  protected LayerMask m_DetectLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.UI | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("Should the detection method use the look source position? If false the character position will be used.")]
  [HideInInspector]
  [SerializeField]
  protected bool m_UseLookPosition;
  [Tooltip("Should the detection method use the look source direction? If false the character direction will be used.")]
  [HideInInspector]
  [SerializeField]
  protected bool m_UseLookDirection = true;
  [Tooltip("The maximum angle that the character can be relative to the forward direction of the object.")]
  [Range(0.0f, 360f)]
  [HideInInspector]
  [SerializeField]
  protected float m_AngleThreshold = 360f;
  [Tooltip("The unique ID value of the Object Identifier component. A value of -1 indicates that this ID should not be used.")]
  [HideInInspector]
  [SerializeField]
  protected int m_ObjectID = -1;
  [Tooltip("The distance of the cast. Used if the Object Detection Mode uses anything other then a trigger detection mode.")]
  [HideInInspector]
  [SerializeField]
  protected float m_CastDistance = 1f;
  [Tooltip("The number of frames that should elapse before another cast is performed. A value of 0 will allow the cast to occur every frame.")]
  [HideInInspector]
  [SerializeField]
  protected int m_CastFrameInterval;
  [Tooltip("The offset to applied to the cast.")]
  [HideInInspector]
  [SerializeField]
  protected Vector3 m_CastOffset = new Vector3(0.0f, 1f, 0.0f);
  [Tooltip("Specifies if the cast should interact with triggers.")]
  [HideInInspector]
  [SerializeField]
  protected QueryTriggerInteraction m_TriggerInteraction = QueryTriggerInteraction.Ignore;
  [Tooltip("The radius of the spherecast.")]
  [HideInInspector]
  [SerializeField]
  protected float m_SpherecastRadius = 0.5f;
  [Tooltip("The maximum number of valid triggers that the ability can detect.")]
  [HideInInspector]
  [SerializeField]
  protected int m_MaxTriggerObjectCount = 1;
  private CoroutineHandle handle;
  protected ILookSource m_LookSource;
  protected Transform m_LookSourceTransform;
  protected RaycastHit m_RaycastResult;
  protected GameObject[] m_DetectedTriggerObjects;
  protected int m_DetectedTriggerObjectsCount;
  protected GameObject m_DetectedObject;
  protected List<GameObject> m_WaitDetectedTriggerObjects;
  private int m_LastCastFrame;
  private Collider _dropCollider;
  private Collider _mainCollider;
  private Dictionary<BeUnit, List<GameObject>> _beUnit2ObjDic;
  private int curIndex;
  private BeUnit _beUnit;

  public DetectObjectAbilityBase.ObjectDetectionMode ObjectDetection
  {
    get => this.m_ObjectDetection;
    set
    {
      this.m_ObjectDetection = value;
      if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) == (DetectObjectAbilityBase.ObjectDetectionMode) 0 || this.m_DetectedTriggerObjects != null)
        return;
      this.m_DetectedTriggerObjects = new GameObject[this.m_MaxTriggerObjectCount];
    }
  }

  public LayerMask DetectLayers
  {
    get => this.m_DetectLayers;
    set => this.m_DetectLayers = value;
  }

  public float DetectAngleThreshold
  {
    get => this.m_AngleThreshold;
    set => this.m_AngleThreshold = value;
  }

  public int ObjectID
  {
    get => this.m_ObjectID;
    set => this.m_ObjectID = value;
  }

  public bool UseLookPosition
  {
    get => this.m_UseLookPosition;
    set => this.m_UseLookPosition = value;
  }

  public bool UseLookDirection
  {
    get => this.m_UseLookDirection;
    set => this.m_UseLookDirection = value;
  }

  public float CastDistance
  {
    get => this.m_CastDistance;
    set => this.m_CastDistance = value;
  }

  public Vector3 CastOffset
  {
    get => this.m_CastOffset;
    set => this.m_CastOffset = value;
  }

  public QueryTriggerInteraction TriggerInteraction
  {
    get => this.m_TriggerInteraction;
    set => this.m_TriggerInteraction = value;
  }

  public float SpherecastRadius
  {
    get => this.m_SpherecastRadius;
    set => this.m_SpherecastRadius = value;
  }

  public int MaxTriggerObjectCount
  {
    get => this.m_MaxTriggerObjectCount;
    set => this.m_MaxTriggerObjectCount = value;
  }

  public override void Awake()
  {
    this.m_LastCastFrame = -this.m_CastFrameInterval;
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    if (this.m_LookSource != null)
      this.m_LookSourceTransform = this.m_LookSource.GameObject.transform;
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) != (DetectObjectAbilityBase.ObjectDetectionMode) 0)
    {
      this.m_DetectedTriggerObjects = new GameObject[this.m_MaxTriggerObjectCount];
      this.m_WaitDetectedTriggerObjects = new List<GameObject>();
    }
    this.m_DetectLayers = (LayerMask) ((int) this.m_DetectLayers | 1 << LayerManager.VisualEffect);
    this._beUnit2ObjDic = IDictionaryPool<BeUnit, List<GameObject>>.Get();
    this.curIndex = 0;
    Transform transform1 = this.m_GameObject.transform.Find("DroppingAbsorb");
    if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null)
      this._dropCollider = transform1.GetComponent<Collider>();
    Transform transform2 = this.m_GameObject.transform.Find("Colliders/HurtCollider");
    if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null)
      this._mainCollider = transform2.GetComponent<Collider>();
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnUpdate), MEC.Segment.LateUpdate);
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>("OnBeUnitDestroy", new Action<BeUnit>(this.OnOtherDestroy));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("ShiftInteractIndex", new Action<int, int>(this.ShiftInteractIndex));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityObject>("OnDropEntityCreate", new Action<EntityObject>(this.OnDropEntityCreate));
  }

  public override void OnBeObjectInit()
  {
    base.OnBeObjectInit();
    Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit, int, string, int>((object) this.m_characterObject, "AddInteractButton", new Action<EntityUnit, int, string, int>(this.AddButton));
  }

  private void OnUpdate()
  {
    this.UpdateZoom();
    this.SwapDetectedTriggerObjects();
  }

  private void UpdateZoom()
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || (UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj)
      return;
    UltimateCharacterLocomotionHandler locomotionHandler = this.m_characterObject.CharacterLocomotionHandler;
    if ((UnityEngine.Object) locomotionHandler == (UnityEngine.Object) null)
      return;
    float axis = locomotionHandler.getPlayerInput.GetAxis("Mouse ScrollWheel");
    if ((double) Mathf.Abs(axis) < 0.0099999997764825821)
      return;
    if (this.m_DetectedTriggerObjectsCount > 1)
    {
      if ((double) axis > 0.0)
      {
        --this.curIndex;
        this.curIndex = Mathf.Max(this.curIndex, 0);
        this.ShiftIndex(this.curIndex);
      }
      else
      {
        ++this.curIndex;
        this.curIndex = Mathf.Min(this.curIndex, this.m_DetectedTriggerObjectsCount - 1);
        this.ShiftIndex(this.curIndex);
      }
    }
    this.m_characterObject.CameraZoomAbility.Enabled = this.m_DetectedTriggerObjectsCount == 0;
  }

  private void SwapDetectedTriggerObjects()
  {
    if (this.m_DetectedTriggerObjects == null)
      return;
    for (int index1 = 0; index1 < this.m_DetectedTriggerObjectsCount; ++index1)
    {
      Interactable cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Interactable>(this.m_DetectedTriggerObjects[index1]);
      if (!cachedParentComponent.CanInteract(this.m_GameObject))
      {
        this.RemoveButton(cachedParentComponent.EntityObject.beUnit);
        if (this.curIndex == index1)
          this.ShiftIndex(0);
        else if (this.curIndex > index1)
        {
          --this.curIndex;
          this.curIndex = Mathf.Max(this.curIndex, 0);
          this.ShiftIndex(this.curIndex);
        }
        this.m_DetectedTriggerObjects[index1] = (GameObject) null;
        for (int index2 = index1; index2 < this.m_DetectedTriggerObjectsCount; ++index2)
          this.m_DetectedTriggerObjects[index2] = this.m_DetectedTriggerObjects[index2 + 1];
        --this.m_DetectedTriggerObjectsCount;
        this.m_DetectedObject = this.m_DetectedTriggerObjects[this.curIndex];
      }
    }
    if (this.m_WaitDetectedTriggerObjects == null)
      return;
    for (int index = this.m_WaitDetectedTriggerObjects.Count - 1; index >= 0; --index)
    {
      GameObject detectedTriggerObject = this.m_WaitDetectedTriggerObjects[index];
      if (GameObjectExtensions.GetCachedParentComponent<Interactable>(detectedTriggerObject).CanInteract(this.m_GameObject))
      {
        this.m_WaitDetectedTriggerObjects.Remove(detectedTriggerObject);
        this.SwitchAddButton(detectedTriggerObject);
      }
    }
  }

  private void SwitchAddButton(GameObject obj)
  {
    if (this.IsOtherPlayer())
      return;
    BeUnit beUnit = obj.TryGetBeUnit();
    if (!(beUnit is EntityUnit entityUnit) || !Singleton<GuildSceneManager>.instance.CheckGuildInteract(beUnit) || this.IsRoomOwnerEntity(entityUnit) && !Singleton<RoomManagerDemo>.instance.MyIsRoomOwner())
      return;
    if (entityUnit.EntitySht.IsCustomButton)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) obj, "RequestCustomInteractButton");
    else
      this.AddDefaultButton(entityUnit);
  }

  private void AddDefaultButton(EntityUnit entityUnit)
  {
    int interactIconResId;
    string text;
    if (entityUnit.OriginalCreator is InteractiveUnit && entityUnit.linkInteractiveUnit != null)
    {
      if (entityUnit.linkInteractiveUnit.Invalid())
        return;
      interactIconResId = entityUnit.linkInteractiveUnit.InteractionLevelSht.InteractIconResID;
      text = entityUnit.linkInteractiveUnit.InteractionLevelSht.InteractTextLanID;
    }
    else
    {
      interactIconResId = entityUnit.EntitySht.InteractIconResID;
      text = entityUnit.EntitySht.Describe;
    }
    this.AddButton(entityUnit, interactIconResId, text, 1);
  }

  private void AddButton(EntityUnit entityUnit, int iconResID, string text, int selectIndex)
  {
    this.m_DetectedTriggerObjects[this.m_DetectedTriggerObjectsCount] = entityUnit.beObject.gameObject;
    ++this.m_DetectedTriggerObjectsCount;
    Singleton<InteractButtonManager>.instance.CreateButton((BeUnit) entityUnit, iconResID, text, selectIndex);
  }

  private void RemoveButton(EntityUnit entityUnit)
  {
    Singleton<InteractButtonManager>.instance.RemoveButton((BeUnit) entityUnit);
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    this.m_LookSource = lookSource;
    if (this.m_LookSource != null)
      this.m_LookSourceTransform = this.m_LookSource.GameObject.transform;
    else
      this.m_LookSourceTransform = (Transform) null;
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || this.m_ObjectDetection == (DetectObjectAbilityBase.ObjectDetectionMode) 0)
      return false;
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) != (DetectObjectAbilityBase.ObjectDetectionMode) 0 && this.m_DetectedTriggerObjectsCount > 0 && this.ValidateObject(this.m_DetectedTriggerObjects[this.curIndex], new RaycastHit?()))
    {
      this.m_DetectedObject = this.m_DetectedTriggerObjects[this.curIndex];
      return true;
    }
    if (this.m_ObjectDetection == DetectObjectAbilityBase.ObjectDetectionMode.Trigger || this.m_UseLookDirection && this.m_LookSource == null)
      return false;
    if (this.m_LastCastFrame + this.m_CastFrameInterval > Time.frameCount)
      return (UnityEngine.Object) this.m_DetectedObject != (UnityEngine.Object) null;
    this.m_LastCastFrame = Time.frameCount;
    if (this.m_ObjectDetection == DetectObjectAbilityBase.ObjectDetectionMode.Customcast)
      return true;
    Transform transform = this.m_UseLookPosition ? this.m_LookSourceTransform : this.m_Transform;
    Vector3 direction = this.m_UseLookDirection ? this.m_LookSource.LookDirection(true) : this.m_Transform.forward;
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Charactercast) != (DetectObjectAbilityBase.ObjectDetectionMode) 0 && this.m_CharacterLocomotion.SingleCast(direction * this.m_CastDistance, transform.TransformDirection(this.m_CastOffset), (int) this.m_DetectLayers, ref this.m_RaycastResult))
    {
      GameObject gameObject = this.m_RaycastResult.collider.gameObject;
      if (this.ValidateObject(gameObject, new RaycastHit?(this.m_RaycastResult)))
      {
        this.m_DetectedObject = gameObject;
        return true;
      }
    }
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Raycast) != (DetectObjectAbilityBase.ObjectDetectionMode) 0 && Physics.Raycast(transform.TransformPoint(this.m_CastOffset), direction, out this.m_RaycastResult, this.m_CastDistance, (int) this.m_DetectLayers, this.m_TriggerInteraction))
    {
      GameObject gameObject = this.m_RaycastResult.collider.gameObject;
      if (this.ValidateObject(gameObject, new RaycastHit?(this.m_RaycastResult)))
      {
        this.m_DetectedObject = gameObject;
        return true;
      }
    }
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Spherecast) != (DetectObjectAbilityBase.ObjectDetectionMode) 0 && Physics.SphereCast(transform.TransformPoint(this.m_CastOffset) - transform.forward * this.m_SpherecastRadius, this.m_SpherecastRadius, direction, out this.m_RaycastResult, this.m_CastDistance, (int) this.m_DetectLayers, this.m_TriggerInteraction))
    {
      GameObject gameObject = this.m_RaycastResult.collider.gameObject;
      if (this.ValidateObject(gameObject, new RaycastHit?(this.m_RaycastResult)))
      {
        this.m_DetectedObject = gameObject;
        return true;
      }
    }
    this.m_DetectedObject = (GameObject) null;
    return false;
  }

  public override void OnTriggerEnter(Collider other)
  {
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) == (DetectObjectAbilityBase.ObjectDetectionMode) 0)
      return;
    GameObject gameObject = other.gameObject;
    if (!MathUtility.InLayerMask(gameObject.layer, (int) this.m_DetectLayers) || this.IsOnlineNotTrigger(gameObject) || this.ShouldIgnoreObject(other))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>((object) gameObject, "OnCharacterEnter", this.m_characterObject);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>((object) gameObject, "OnCharacterEnterImmediate", this.m_characterObject);
    for (int index = 0; index < this.m_DetectedTriggerObjectsCount; ++index)
    {
      if ((UnityEngine.Object) this.m_DetectedTriggerObjects[index] == (UnityEngine.Object) gameObject)
        return;
    }
    foreach (UnityEngine.Object detectedTriggerObject in this.m_WaitDetectedTriggerObjects)
    {
      if (detectedTriggerObject == (UnityEngine.Object) gameObject)
        return;
    }
    if (!this.ValidateObject(gameObject, new RaycastHit?()))
      return;
    if (this.m_DetectedTriggerObjects.Length == this.m_DetectedTriggerObjectsCount)
    {
      Debug.LogError((object) $"Error: The maximum number of trigger objects need to be increased on the {this.GetType().Name} ability.");
    }
    else
    {
      if (!(other.gameObject.TryGetBeUnit() is EntityUnit beUnit) || !beUnit.CanInteract)
        return;
      if (GameObjectExtensions.GetCachedParentComponent<Interactable>(other.gameObject).CanInteract(this.m_GameObject))
        this.SwitchAddButton(gameObject);
      else
        this.m_WaitDetectedTriggerObjects.Add(gameObject);
      this.SaveBeUnit2Objects(gameObject);
    }
  }

  private bool ShouldIgnoreObject(Collider other)
  {
    if ((UnityEngine.Object) other == (UnityEngine.Object) null)
      return true;
    return (UnityEngine.Object) this._mainCollider != (UnityEngine.Object) null ? !Physics.ComputePenetration(this._mainCollider, this._mainCollider.transform.position, this._mainCollider.transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 _, out float _) : this.CantDrop(other);
  }

  private bool CantDrop(Collider other)
  {
    if ((UnityEngine.Object) this._dropCollider != (UnityEngine.Object) null)
      return !Physics.ComputePenetration(this._dropCollider, this._dropCollider.transform.position, this._dropCollider.transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 _, out float _);
    LogManager.LogError($"[OnDropEntityCreate]{this.m_GameObject.name} 缺少DropCollider");
    return true;
  }

  public override void OnTriggerExit(Collider other)
  {
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) == (DetectObjectAbilityBase.ObjectDetectionMode) 0 || this.IsOnlineNotTrigger(other.gameObject))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>((object) other.gameObject, "OnCharacterExit", this.m_characterObject);
    this.TriggerExit(other.gameObject);
  }

  public override void OnTriggerStay(Collider other)
  {
    if ((this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) == (DetectObjectAbilityBase.ObjectDetectionMode) 0)
      return;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (!((UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj != (UnityEngine.Object) null) || !((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotion))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>((object) other.gameObject, "OnCharacterStay", this.m_characterObject);
    }
    else
      Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>((object) other.gameObject, "OnCharacterStay", this.m_characterObject);
  }

  protected virtual bool TriggerExit(GameObject other)
  {
    this.m_WaitDetectedTriggerObjects.Remove(other);
    bool flag = false;
    int index1 = this.curIndex;
    for (int index2 = this.m_DetectedTriggerObjectsCount - 1; index2 >= 0; --index2)
    {
      if ((UnityEngine.Object) other == (UnityEngine.Object) this.m_DetectedTriggerObjects[index2])
      {
        this.RemoveButton(other.TryGetBeUnit() as EntityUnit);
        if (index1 == index2)
          this.ShiftIndex(0);
        else if (index1 > index2)
        {
          index1 = Mathf.Max(index1 - 1, 0);
          this.ShiftIndex(index1);
        }
        this.RemoveBeUnit2Objects(other);
        this.m_DetectedTriggerObjects[index2] = (GameObject) null;
        for (int index3 = index2; index3 < this.m_DetectedTriggerObjectsCount; ++index3)
          this.m_DetectedTriggerObjects[index3] = this.m_DetectedTriggerObjects[index3 + 1];
        --this.m_DetectedTriggerObjectsCount;
        this.m_DetectedObject = this.m_DetectedTriggerObjects[this.curIndex];
        flag = true;
      }
    }
    return flag;
  }

  protected virtual bool ValidateObject(GameObject obj, RaycastHit? raycastHit)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null || !obj.activeInHierarchy)
      return false;
    if (this.m_ObjectID != -1)
    {
      ObjectIdentifier[] parentComponents = GameObjectExtensions.GetCachedParentComponents<ObjectIdentifier>(obj);
      if (parentComponents == null)
        return false;
      bool flag = false;
      for (int index = 0; index < parentComponents.Length; ++index)
      {
        if ((long) parentComponents[index].ID == (long) this.m_ObjectID)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        return false;
    }
    if (!raycastHit.HasValue)
      return true;
    Vector3 forward = this.m_UseLookDirection ? this.m_LookSource.LookDirection(true) : this.m_Transform.forward;
    ObjectForwardFaces cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<ObjectForwardFaces>(obj);
    float num1;
    if ((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null)
    {
      int num2 = 360 / cachedParentComponent.ForwardFaceCount;
      float num3 = Quaternion.Angle(Quaternion.LookRotation(forward, this.m_CharacterLocomotion.Up), Quaternion.LookRotation(-obj.transform.forward, this.m_CharacterLocomotion.Up));
      num1 = Mathf.Abs(MathUtility.ClampInnerAngle(num3 - (float) (num2 * Mathf.RoundToInt(num3 / (float) num2))));
    }
    else
      num1 = Quaternion.Angle(Quaternion.LookRotation(forward, this.m_CharacterLocomotion.Up), Quaternion.LookRotation(-raycastHit.Value.normal, this.m_CharacterLocomotion.Up));
    return (double) num1 <= (double) this.m_AngleThreshold;
  }

  protected override void AbilityStopped(bool force) => this.AbilityStopped(force, false);

  protected void AbilityStopped(bool force, bool triggerExit)
  {
    if (triggerExit && (UnityEngine.Object) this.m_DetectedObject != (UnityEngine.Object) null && (this.m_ObjectDetection & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) != (DetectObjectAbilityBase.ObjectDetectionMode) 0)
      this.TriggerExit(this.m_DetectedObject);
    base.AbilityStopped(force);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Timing.KillCoroutines(this.handle);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>("OnBeUnitDestroy", new Action<BeUnit>(this.OnOtherDestroy));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("ShiftInteractIndex", new Action<int, int>(this.ShiftInteractIndex));
    if ((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit, int, string, int>((object) this.m_characterObject, "AddInteractButton", new Action<EntityUnit, int, string, int>(this.AddButton));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityObject>("OnDropEntityCreate", new Action<EntityObject>(this.OnDropEntityCreate));
    if (this._beUnit2ObjDic == null)
      return;
    foreach (KeyValuePair<BeUnit, List<GameObject>> keyValuePair in this._beUnit2ObjDic)
    {
      BeUnit beUnit;
      List<GameObject> gameObjectList;
      keyValuePair.Deconstruct(out beUnit, out gameObjectList);
      gameObjectList?.Clear();
    }
    IDictionaryPool<BeUnit, List<GameObject>>.Release(this._beUnit2ObjDic);
    this._beUnit2ObjDic = (Dictionary<BeUnit, List<GameObject>>) null;
  }

  private void SaveBeUnit2Objects(GameObject other)
  {
    if (this._beUnit2ObjDic == null)
      return;
    BeUnit beUnit = other.TryGetBeUnit();
    if (beUnit == null)
      return;
    List<GameObject> gameObjectList;
    if (this._beUnit2ObjDic.TryGetValue(beUnit, out gameObjectList))
      gameObjectList.Add(other);
    else
      this._beUnit2ObjDic.Add(beUnit, new List<GameObject>()
      {
        other
      });
  }

  private void RemoveBeUnit2Objects(GameObject other)
  {
    if (this._beUnit2ObjDic == null)
      return;
    BeUnit beUnit = other.TryGetBeUnit();
    List<GameObject> gameObjectList;
    if (beUnit == null || !this._beUnit2ObjDic.TryGetValue(beUnit, out gameObjectList))
      return;
    gameObjectList.Remove(other);
    if (gameObjectList.Count != 0)
      return;
    this._beUnit2ObjDic.Remove(beUnit);
  }

  private void OnOtherDestroy(BeUnit beUnit)
  {
    List<GameObject> gameObjectList;
    if (this._beUnit2ObjDic == null || !this._beUnit2ObjDic.TryGetValue(beUnit, out gameObjectList))
      return;
    for (int index = gameObjectList.Count - 1; index >= 0; --index)
      this.TriggerExit(gameObjectList[index]);
  }

  private void OnDropEntityCreate(EntityObject entityObject)
  {
    if (this.CantDrop(entityObject.TriggerCollider))
      return;
    BeUnit beUnit = (BeUnit) this.m_characterObject?.beUnit;
    if (beUnit == null || beUnit.IsNetworkedPlayer() || beUnit != Singleton<CharacterManager>.GetInstance().Character)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) entityObject.gameObject, "OnDropTriggerEnter", beUnit);
  }

  protected int curSelectIndex { get; private set; }

  private void ShiftIndex(int index)
  {
    this.curIndex = index;
    Singleton<InteractButtonManager>.instance.ShiftInteractIndex(this.curIndex);
  }

  private bool IsOtherPlayer()
  {
    if (this._beUnit == null)
      this._beUnit = this.m_GameObject.TryGetBeUnit();
    return this._beUnit != null && this._beUnit.IsNetworkedPlayer();
  }

  private bool IsOnlineNotTrigger(GameObject other)
  {
    if ((bool) (UnityEngine.Object) other && this.IsOtherPlayer())
    {
      BeUnit beUnit = other.TryGetBeUnit();
      if (beUnit != null && ((IEnumerable<int>) GameConfigUtilities.OfflineLevelEntityList).Contains<int>(beUnit.ExcelID))
        return true;
    }
    return false;
  }

  private bool IsRoomOwnerEntity(EntityUnit entityUnit)
  {
    return Singleton<RoomManagerDemo>.instance.IsInTown && ((IEnumerable<int>) GameConfigUtilities.OnlineMainPlayerEntityList).Contains<int>(entityUnit.ExcelID);
  }

  private void ShiftInteractIndex(int index, int selectIndex)
  {
    this.curSelectIndex = selectIndex;
    this.ShiftIndex(index);
  }

  public enum ObjectDetectionMode
  {
    Trigger = 1,
    Charactercast = 2,
    Raycast = 4,
    Spherecast = 8,
    Customcast = 16, // 0x00000010
  }
}
