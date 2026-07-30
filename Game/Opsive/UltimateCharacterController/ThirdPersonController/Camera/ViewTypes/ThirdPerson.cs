// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes.ThirdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.ThirdPartyPlugins.Opsive.UltimateCharacterController.Scripts.ThirdPersonController.Camera;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameFramework;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Motion;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSFramework;
using UniRx.Async;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;

public abstract class ThirdPerson : ViewType
{
  [Tooltip("The distance that the character should look ahead.")]
  [SerializeField]
  protected float m_LookDirectionDistance = 100f;
  [Tooltip("The offset between the anchor and the camera.")]
  [SerializeField]
  protected Vector3 m_LookOffset = new Vector3(0.5f, 0.0f, -2.5f);
  [Tooltip("The amount of smoothing to apply to the look offset. Can be zero.")]
  [SerializeField]
  protected float m_LookOffsetSmoothing = 0.05f;
  [Tooltip("The forward axis that the camera should adjust towards.")]
  [SerializeField]
  protected Vector3 m_ForwardAxis = Vector3.forward;
  [Tooltip("The field of view of the main camera.")]
  [SerializeField]
  protected float m_FieldOfView = 70f;
  protected float m_FieldOfViewOverride;
  [Tooltip("The damping time of the field of view angle when changed.")]
  [SerializeField]
  protected float m_FieldOfViewDamping = 0.25f;
  [Tooltip("The radius of the camera's collision sphere to prevent it from clipping with other objects.")]
  [SerializeField]
  protected float m_CollisionRadius = 0.05f;
  [Tooltip("The offset from the anchor position when determining if there is a collision.")]
  [SerializeField]
  protected Vector3 m_CollisionAnchorOffset;
  [Tooltip("The amount of smoothing to apply to the position. Can be zero.")]
  [SerializeField]
  protected float m_PositionSmoothing;
  [Tooltip("The amount of smoothing to apply to the position when an object is obstructing the target position. Can be zero.")]
  [SerializeField]
  protected float m_ObstructionPositionSmoothing = 0.04f;
  [Tooltip("The minimum pitch angle (in degrees).")]
  [SerializeField]
  protected float m_MinPitchLimit = -72f;
  [Tooltip("The maximum pitch angle (in degrees).")]
  [SerializeField]
  protected float m_MaxPitchLimit = 72f;
  [Tooltip("The positional spring used for regular movement.")]
  [SerializeField]
  protected Spring m_PositionSpring = new Spring();
  [Tooltip("The rotational spring used for regular movement.")]
  [SerializeField]
  protected Spring m_RotationSpring = new Spring();
  [Tooltip("The positional spring which returns to equilibrium after a small amount of time (for recoil).")]
  [SerializeField]
  protected Spring m_SecondaryPositionSpring = new Spring();
  [Tooltip("The rotational spring which returns to equilibrium after a small amount of time (for recoil).")]
  [SerializeField]
  protected Spring m_SecondaryRotationSpring = new Spring();
  [Tooltip("The name of the step zoom input mapping.")]
  [SerializeField]
  protected string m_StepZoomInputName = "Mouse ScrollWheel";
  [Tooltip("Specifies how quickly the camera zooms when step zooming.")]
  [SerializeField]
  protected float m_StepZoomSensitivity;
  [Tooltip("The minimum distance that the step zoom can zoom.")]
  [SerializeField]
  protected float m_MinStepZoom;
  [Tooltip("The maximum distance that the step zoom can zoom.")]
  [SerializeField]
  protected float m_MaxStepZoom = 1f;
  [Tooltip("是否对齐重力")]
  [SerializeField]
  protected bool m_AlignToGravity = true;
  [Tooltip("相机碰撞忽略层级")]
  [SerializeField]
  protected MyLayerMask m_ImpactLayers = (MyLayerMask) LayerManager.Default;
  private UnityEngine.Camera m_Camera;
  private Transform m_CrosshairsTransform;
  protected Opsive.UltimateCharacterController.Camera.AimAssist m_AimAssist;
  protected float m_Pitch;
  protected float m_Yaw;
  protected Quaternion m_CharacterRotation;
  private Quaternion m_CharacterPlatformRotationOffset = Quaternion.identity;
  private Quaternion m_PlatformRotation = Quaternion.identity;
  private bool m_AppendingZoomState;
  private Vector3 m_CrosshairsLocalPosition;
  private Quaternion m_CrosshairsDeltaRotation;
  private Vector3 m_CurrentLookOffset;
  private RaycastHit m_RaycastHit;
  private Vector3 m_SmoothPositionVelocity;
  private Vector3 m_ObstructionSmoothPositionVelocity;
  private Vector3 m_SmoothLookOffsetVelocity;
  private float m_FieldOfViewChangeTime;
  private Vector3 m_PrevPositionSpringValue;
  private Vector3 m_PrevPositionSpringVelocity;
  private Vector3 m_PrevRotationSpringValue;
  private Vector3 m_PrevRotationSpringVelocity;
  private float m_PrevFieldOfViewDamping;
  private float m_PrevPositionSmoothing;
  private int m_StateChangeFrame = -1;
  private CameraPredictMover m_predictMover;
  private float obstructionPositionSmoothingTime;
  private float obstructionPositionSmoothingTimeInterp;
  private bool isInObstruction;
  protected Vector3 m_LookOffset2 = Vector3.zero;
  protected Vector3 m_LookOffset3 = Vector3.zero;
  private PriorityDataStructure<PriorityVector3> m_LookOffsetManager;
  private Dictionary<int, PriorityVector3> m_LookOffsetDic;
  private Sequence _lookOffsetSeq;
  private bool isLookOffsetTween;
  private readonly Vector3 _defaultPosInfluence = new Vector3(0.15f, 0.15f, 0.15f);
  private readonly Vector3 _defaultRotInfluence = new Vector3(1f, 1f, 1f);
  private Vector3 _posAddShake;
  private Vector3 _rotAddShake;
  private readonly List<CameraShakeInstance> _cameraShakeInstances = new List<CameraShakeInstance>();
  protected float m_FieldOfView2;
  protected float m_FieldOfView3;
  private PriorityDataStructure<PriorityFloat> m_FieldOfViewManager;
  private Dictionary<int, PriorityFloat> m_FieldOfViewDic;
  private Sequence _fovSeq;
  private bool isFovTween;
  private float m_StepZoom;
  private float m_StepZoom2;
  private PriorityDataStructure<PriorityFloat> m_StepZoomManager;
  protected CameraControllerHandler m_Handler;
  private ActiveInputEvent m_StepZoomInputEvent;
  private bool forceSetImmediateUpdateLookOffset;
  private Tween resetStepZoomTween;

  public override float LookDirectionDistance => this.m_LookDirectionDistance;

  public Vector3 ForwardAxis
  {
    get => this.m_ForwardAxis;
    set => this.m_ForwardAxis = value;
  }

  public Vector3 LookOffset
  {
    get => this.m_LookOffset;
    set => this.m_LookOffset = value;
  }

  public float LookOffsetSmoothing
  {
    get => this.m_LookOffsetSmoothing;
    set => this.m_LookOffsetSmoothing = value;
  }

  public float FieldOfView
  {
    get => this.m_FieldOfView;
    set => this.m_FieldOfView = value;
  }

  public float FieldOfViewOverride
  {
    get => this.m_FieldOfViewOverride;
    set => this.m_FieldOfViewOverride = value;
  }

  public float FieldOfViewDamping
  {
    get => this.m_FieldOfViewDamping;
    set => this.m_FieldOfViewDamping = value;
  }

  public float CollisionRadius
  {
    get => this.m_CollisionRadius;
    set => this.m_CollisionRadius = value;
  }

  public MyLayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public Vector3 CollisionAnchorOffset
  {
    get => this.m_CollisionAnchorOffset;
    set => this.m_CollisionAnchorOffset = value;
  }

  public float PositionSmoothing
  {
    get => this.m_PositionSmoothing;
    set => this.m_PositionSmoothing = value;
  }

  public float ObstructionPositionSmoothing
  {
    get => this.m_ObstructionPositionSmoothing;
    set => this.m_ObstructionPositionSmoothing = value;
  }

  public float MinPitchLimit
  {
    get => this.m_MinPitchLimit;
    set => this.m_MinPitchLimit = value;
  }

  public float MaxPitchLimit
  {
    get => this.m_MaxPitchLimit;
    set => this.m_MaxPitchLimit = value;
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

  public Spring SecondaryPositionSpring
  {
    get => this.m_SecondaryPositionSpring;
    set
    {
      this.m_SecondaryPositionSpring = value;
      if (this.m_SecondaryPositionSpring == null)
        return;
      this.m_SecondaryPositionSpring.Initialize(false, true);
    }
  }

  public Spring SecondaryRotationSpring
  {
    get => this.m_SecondaryRotationSpring;
    set
    {
      this.m_SecondaryRotationSpring = value;
      if (this.m_SecondaryRotationSpring == null)
        return;
      this.m_SecondaryRotationSpring.Initialize(true, true);
    }
  }

  public string StepZoomInputName
  {
    get => this.m_StepZoomInputName;
    set => this.m_StepZoomInputName = value;
  }

  public float StepZoomSensitivity
  {
    get => this.m_StepZoomSensitivity;
    set => this.m_StepZoomSensitivity = value;
  }

  public float MinStepZoom
  {
    get => this.m_MinStepZoom;
    set => this.m_MinStepZoom = value;
  }

  public float MaxStepZoom
  {
    get => this.m_MaxStepZoom;
    set => this.m_MaxStepZoom = value;
  }

  public bool AlignToGravity
  {
    get => this.m_AlignToGravity;
    set => this.m_AlignToGravity = value;
  }

  public override float Pitch => this.m_Pitch;

  public override float Yaw => this.m_Yaw;

  public override Quaternion CharacterRotation => this.m_CharacterRotation;

  public override bool FirstPersonPerspective => false;

  private void TickObstructionPositionSmoothingTime()
  {
    this.obstructionPositionSmoothingTimeInterp += Time.deltaTime * 12f;
    if ((double) this.obstructionPositionSmoothingTimeInterp > 1.0)
      this.obstructionPositionSmoothingTimeInterp = 1f;
    this.obstructionPositionSmoothingTime = Mathf.Lerp(this.obstructionPositionSmoothingTime, 0.0f, this.obstructionPositionSmoothingTimeInterp);
  }

  private void ResetObstructionSmoothingTime()
  {
    this.obstructionPositionSmoothingTime = 0.1f;
    this.obstructionPositionSmoothingTimeInterp = 0.0f;
  }

  public Vector3 LookOffset2
  {
    get => this.m_LookOffset2;
    set => this.m_LookOffset2 = value;
  }

  public void AddLookOffset2(int skillID, PriorityVector3 data)
  {
    this.m_LookOffsetManager?.Add(data);
    if (this.m_LookOffsetDic == null)
      return;
    PriorityVector3 data1;
    if (this.m_LookOffsetDic.TryGetValue(skillID, out data1))
      this.m_LookOffsetManager?.Remove(data1);
    this.m_LookOffsetDic[skillID] = data;
  }

  public void RemoveLookOffset2(PriorityVector3 data)
  {
    this.m_LookOffsetManager?.Remove(data);
    foreach (KeyValuePair<int, PriorityVector3> keyValuePair in this.m_LookOffsetDic)
    {
      int num;
      PriorityVector3 priorityVector3;
      keyValuePair.Deconstruct(out num, out priorityVector3);
      int key = num;
      if (priorityVector3 == data)
      {
        Dictionary<int, PriorityVector3> lookOffsetDic = this.m_LookOffsetDic;
        // ISSUE: explicit non-virtual call
        lookOffsetDic?.Remove(key);
        break;
      }
    }
  }

  public void ResetLookOffset2()
  {
    this.m_LookOffsetManager.Reset();
    PriorityDataStructure<PriorityVector3> lookOffsetManager = this.m_LookOffsetManager;
    PriorityVector3 data = new PriorityVector3();
    data.priority = 0;
    data.value = Vector3.zero;
    lookOffsetManager.Add(data);
    this.KillLookOffset2Tween();
  }

  public Vector3 UpdateLookOffset2()
  {
    return this.m_LookOffsetManager?.GetTopPriorityData()?.value ?? Vector3.zero;
  }

  public void KillLookOffset2Tween()
  {
    if (this._lookOffsetSeq != null && TweenExtensions.IsActive((Tween) this._lookOffsetSeq) && this._lookOffsetSeq.target == this)
      TweenExtensions.Kill((Tween) this._lookOffsetSeq);
    this._lookOffsetSeq = (Sequence) null;
    this.isLookOffsetTween = false;
  }

  public void ResetLookOffset2Tween()
  {
    this.isLookOffsetTween = true;
    if (this._lookOffsetSeq != null && TweenExtensions.IsActive((Tween) this._lookOffsetSeq) && this._lookOffsetSeq.target == this)
    {
      TweenExtensions.Restart((Tween) this._lookOffsetSeq);
    }
    else
    {
      this._lookOffsetSeq = TweenSettingsExtensions.SetTarget<Sequence>(TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false), (object) this);
      TweenSettingsExtensions.OnComplete<Sequence>(TweenSettingsExtensions.Insert(this._lookOffsetSeq, 0.25f, (Tween) DOTween.To((DOGetter<Vector3>) (() => this.m_LookOffset2), (DOSetter<Vector3>) (x => this.m_LookOffset2 = x), Vector3.zero, 0.5f)), (TweenCallback) (() => this.isLookOffsetTween = false));
    }
  }

  public void SetLookOffset3(bool isAdd, Vector3 offset)
  {
    this.m_LookOffset3 = isAdd ? offset : offset - this.m_LookOffset - this.m_LookOffset2;
  }

  public void ResetLookOffset3() => this.m_LookOffset3 = Vector3.zero;

  public List<CameraShakeInstance> PosShakeInstances
  {
    get
    {
      return new List<CameraShakeInstance>((IEnumerable<CameraShakeInstance>) this._cameraShakeInstances);
    }
  }

  public bool CanShaker
  {
    get
    {
      return ((UnityEngine.Object) GlobalConfig.instance == (UnityEngine.Object) null || GlobalConfig.instance.bCameraShaker) && this.UseCameraShake;
    }
  }

  private bool UseCameraShake { get; set; }

  public float FieldOfView2
  {
    get => this.m_FieldOfView2;
    set => this.m_FieldOfView2 = value;
  }

  public void AddFieldOfView2(int skillID, PriorityFloat data)
  {
    this.m_FieldOfViewManager?.Add(data);
    if (this.m_FieldOfViewDic == null)
      return;
    PriorityFloat data1;
    if (this.m_FieldOfViewDic.TryGetValue(skillID, out data1))
      this.m_FieldOfViewManager?.Remove(data1);
    this.m_FieldOfViewDic[skillID] = data;
  }

  public void RemoveFieldOfView2(PriorityFloat data)
  {
    this.m_FieldOfViewManager?.Remove(data);
    foreach (KeyValuePair<int, PriorityFloat> keyValuePair in this.m_FieldOfViewDic)
    {
      int num;
      PriorityFloat priorityFloat;
      keyValuePair.Deconstruct(out num, out priorityFloat);
      int key = num;
      if (priorityFloat == data)
      {
        Dictionary<int, PriorityFloat> fieldOfViewDic = this.m_FieldOfViewDic;
        // ISSUE: explicit non-virtual call
        fieldOfViewDic?.Remove(key);
        break;
      }
    }
  }

  public void ResetFieldOfView2()
  {
    this.m_FieldOfViewManager.Reset();
    PriorityDataStructure<PriorityFloat> fieldOfViewManager = this.m_FieldOfViewManager;
    PriorityFloat data = new PriorityFloat();
    data.priority = 0;
    data.value = 0.0f;
    fieldOfViewManager.Add(data);
    this.KillFieldOfView2Tween();
  }

  private float UpdateFieldOfView2()
  {
    return this.m_FieldOfViewManager?.GetTopPriorityData()?.value ?? default;
  }

  public void KillFieldOfView2Tween()
  {
    if (this._fovSeq != null && TweenExtensions.IsActive((Tween) this._fovSeq) && this._fovSeq.target == this)
      TweenExtensions.Kill((Tween) this._fovSeq);
    this._fovSeq = (Sequence) null;
    this.isFovTween = false;
  }

  public void ResetFieldOfView2Tween()
  {
    this.isFovTween = true;
    if (this._fovSeq != null && TweenExtensions.IsActive((Tween) this._fovSeq) && this._fovSeq.target == this)
    {
      TweenExtensions.Restart((Tween) this._fovSeq);
    }
    else
    {
      this._fovSeq = TweenSettingsExtensions.SetTarget<Sequence>(TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false), (object) this);
      TweenSettingsExtensions.OnComplete<Sequence>(TweenSettingsExtensions.Insert(this._fovSeq, 0.25f, (Tween) DOTween.To((DOGetter<float>) (() => this.m_FieldOfView2), (DOSetter<float>) (x => this.m_FieldOfView2 = x), 0.0f, 0.5f)), (TweenCallback) (() => this.isFovTween = false));
    }
  }

  public void SetFov3(bool isAdd, float fov)
  {
    this.m_FieldOfView3 = isAdd ? fov : fov - this.m_FieldOfView - this.m_FieldOfView2;
  }

  public void ResetFov3() => this.m_FieldOfView3 = 0.0f;

  public float StepZoom
  {
    get => this.m_StepZoom;
    set => this.m_StepZoom = value;
  }

  public void AddStepZoom(PriorityFloat data) => this.m_StepZoomManager?.Add(data);

  public void RemoveStepZoom(PriorityFloat data) => this.m_StepZoomManager?.Remove(data);

  private float UpdateStepZoom()
  {
    return this.m_StepZoomManager?.GetTopPriorityData()?.value ?? default;
  }

  public override void Awake()
  {
    base.Awake();
    this.m_Camera = GameObjectExtensions.GetCachedComponent<UnityEngine.Camera>(this.m_GameObject);
    this.m_AimAssist = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Camera.AimAssist>(this.m_GameObject);
    this.m_Handler = GameObjectExtensions.GetCachedComponent<CameraControllerHandler>(this.m_GameObject);
    this.m_CurrentLookOffset = this.m_LookOffset;
    this.m_MinStepZoom = -1f;
    this.m_MaxStepZoom = 1.5f;
    this.m_StepZoomSensitivity = 3f;
    this.m_StepZoomManager = new PriorityDataStructure<PriorityFloat>();
    PriorityDataStructure<PriorityFloat> stepZoomManager = this.m_StepZoomManager;
    PriorityFloat data1 = new PriorityFloat();
    data1.priority = 0;
    data1.value = 0.0f;
    stepZoomManager.Add(data1);
    this.m_LookOffsetManager = new PriorityDataStructure<PriorityVector3>();
    PriorityDataStructure<PriorityVector3> lookOffsetManager = this.m_LookOffsetManager;
    PriorityVector3 data2 = new PriorityVector3();
    data2.priority = 0;
    data2.value = Vector3.zero;
    lookOffsetManager.Add(data2);
    this.m_FieldOfViewManager = new PriorityDataStructure<PriorityFloat>();
    PriorityDataStructure<PriorityFloat> fieldOfViewManager = this.m_FieldOfViewManager;
    PriorityFloat data3 = new PriorityFloat();
    data3.priority = 0;
    data3.value = 0.0f;
    fieldOfViewManager.Add(data3);
    this.m_LookOffsetDic = IDictionaryPool<int, PriorityVector3>.Get();
    this.m_FieldOfViewDic = IDictionaryPool<int, PriorityFloat>.Get();
    this.m_PositionSpring.Initialize(false, true);
    this.m_RotationSpring.Initialize(true, true);
    this.m_SecondaryPositionSpring.Initialize(false, true);
    this.m_SecondaryRotationSpring.Initialize(true, true);
    this.m_SecondaryRotationSpring.DelayEventCB += new CallBack(this.AbsorbSecondSpring);
    this.SetForceImmediateUpdateLookOffset();
    GameSettingGraphicsData graphicsSettingData = Singleton<GameSettingManager>.GetInstance().GetGraphicsSettingData();
    if (graphicsSettingData != null)
      this.UseCameraShake = graphicsSettingData.GameSettingGraphicsCustom.ScreenJitter;
    GlobalEvent.AddEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
    System.Type type = typeof (SchedulerBase);
    PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.NonPublic);
    if (!(property != (PropertyInfo) null))
      return;
    SchedulerBase schedulerBase = (SchedulerBase) property.GetGetMethod(true).Invoke((object) null, (object[]) null);
    FieldInfo field = type.GetField("m_MaxEventCount", BindingFlags.Instance | BindingFlags.NonPublic);
    if (!(field != (FieldInfo) null))
      return;
    field.SetValue((object) schedulerBase, (object) 400);
  }

  private void OnGraphicChange(object[] args)
  {
    if (!(args[0] is SettingGraphicType.ScreenJitter) || !(args[1] is bool flag))
      return;
    this.UseCameraShake = flag;
  }

  private void AbsorbSecondSpring()
  {
    this.m_Pitch += this.m_SecondaryRotationSpring.Value.x;
    this.m_SecondaryRotationSpring.Reset();
    this.m_SecondaryRotationSpring.ClearDelayEvent();
  }

  public override void AttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Transform>((object) this.m_Character, "OnCharacterChangeMovingPlatforms", new Action<Transform>(this.OnCharacterChangeMovingPlatforms));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterMoving", new Action<bool>(this.OnStartMove));
    }
    base.AttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<Transform>((object) this.m_Character, "OnCharacterChangeMovingPlatforms", new Action<Transform>(this.OnCharacterChangeMovingPlatforms));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterMoving", new Action<bool>(this.OnStartMove));
    }
    this.m_predictMover = new CameraPredictMover(this.m_Camera, this.m_CharacterLayerManager);
  }

  public override void ChangeViewType(
    bool activate,
    float pitch,
    float yaw,
    Quaternion characterRotation)
  {
    if (activate)
    {
      this.m_Pitch = pitch;
      this.m_Yaw = yaw;
      this.m_CharacterRotation = characterRotation;
      if ((UnityEngine.Object) this.m_CharacterLocomotion.Platform != (UnityEngine.Object) null)
        this.UpdatePlatformRotationOffset(this.m_CharacterLocomotion.Platform);
      if ((double) this.m_Camera.fieldOfView != (double) this.GetFov())
        this.m_FieldOfViewChangeTime = Time.time + this.m_FieldOfViewDamping / this.m_CharacterLocomotion.TimeScale;
      if ((double) this.m_StepZoomSensitivity <= 0.0)
        return;
      if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
      {
        this.m_StepZoomInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_StepZoomInputEvent.Initialize(ActiveInputEvent.Type.Axis, this.m_StepZoomInputName, "OnThirdPersonViewTypeStepZoom");
        this.m_Handler.RegisterInputEvent(this.m_StepZoomInputEvent);
      }
      Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_GameObject, "OnThirdPersonViewTypeStepZoom", new Action<float>(this.OnStepZoom));
    }
    else
    {
      if ((double) this.m_StepZoomSensitivity <= 0.0)
        return;
      if ((UnityEngine.Object) this.m_Handler != (UnityEngine.Object) null)
      {
        this.m_StepZoomInputEvent = GenericObjectPool.Get<ActiveInputEvent>();
        this.m_Handler.UnregisterAbilityInputEvent(this.m_StepZoomInputEvent);
        GenericObjectPool.Return<ActiveInputEvent>(this.m_StepZoomInputEvent);
      }
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_GameObject, "OnThirdPersonViewTypeStepZoom", new Action<float>(this.OnStepZoom));
    }
  }

  public override void Reset(Quaternion characterRotation)
  {
    this.m_Pitch = 0.0f;
    this.m_Yaw = 0.0f;
    this.m_CharacterRotation = characterRotation;
    if ((UnityEngine.Object) this.m_CharacterLocomotion.Platform != (UnityEngine.Object) null)
      this.UpdatePlatformRotationOffset(this.m_CharacterLocomotion.Platform);
    this.m_PositionSpring.Reset();
    this.m_RotationSpring.Reset();
    this.m_SecondaryPositionSpring.Reset();
    this.m_SecondaryRotationSpring.Reset();
    this.m_SecondaryRotationSpring.DelayEventCB -= new CallBack(this.AbsorbSecondSpring);
    this.m_ObstructionSmoothPositionVelocity = this.m_SmoothPositionVelocity = Vector3.zero;
    if (this.resetStepZoomTween != null && TweenExtensions.IsActive(this.resetStepZoomTween))
      TweenExtensions.Kill(this.resetStepZoomTween);
    this.resetStepZoomTween = (Tween) null;
    this.m_StepZoomManager.Reset();
    PriorityDataStructure<PriorityFloat> stepZoomManager = this.m_StepZoomManager;
    PriorityFloat data = new PriorityFloat();
    data.priority = 0;
    data.value = 0.0f;
    stepZoomManager.Add(data);
    this.ResetLookOffset2();
  }

  public override void SetCrossHairs(Transform crosshairs)
  {
    this.m_CrosshairsTransform = crosshairs;
    if (!((UnityEngine.Object) this.m_CrosshairsTransform != (UnityEngine.Object) null))
      return;
    this.m_CrosshairsDeltaRotation = Quaternion.LookRotation(this.m_Camera.ScreenPointToRay((Vector3) RectTransformUtility.WorldToScreenPoint((UnityEngine.Camera) null, this.m_CrosshairsTransform.position)).direction, this.m_Transform.up) * Quaternion.Inverse(this.m_Transform.rotation);
    this.m_CrosshairsLocalPosition = this.m_CrosshairsTransform.localPosition;
  }

  public override Quaternion GetCrossHairsDeltaRotation()
  {
    if ((UnityEngine.Object) this.m_CrosshairsTransform == (UnityEngine.Object) null)
      return Quaternion.identity;
    if (this.m_CrosshairsLocalPosition != this.m_CrosshairsTransform.localPosition)
    {
      this.m_CrosshairsDeltaRotation = Quaternion.LookRotation(this.m_Camera.ScreenPointToRay((Vector3) RectTransformUtility.WorldToScreenPoint((UnityEngine.Camera) null, this.m_CrosshairsTransform.position)).direction, this.m_Transform.up) * Quaternion.Inverse(this.m_Transform.rotation);
      this.m_CrosshairsLocalPosition = this.m_CrosshairsTransform.localPosition;
    }
    return this.m_CrosshairsDeltaRotation;
  }

  public override Quaternion GetCrossHairDirection(float radius)
  {
    if ((UnityEngine.Object) this.m_CrosshairsTransform == (UnityEngine.Object) null)
      return Quaternion.identity;
    Vector3 position = this.m_CrosshairsTransform.position;
    if ((double) radius != -1.0)
    {
      float f = UnityEngine.Random.Range(0.0f, 360f) * ((float) Math.PI / 180f);
      float num = UnityEngine.Random.Range(0.0f, radius);
      position += new Vector3(Mathf.Cos(f) * num, Mathf.Sin(f) * num, 0.0f);
    }
    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint((UnityEngine.Camera) null, position);
    screenPoint.x = Mathf.Clamp(screenPoint.x, 0.0f, (float) Screen.width);
    screenPoint.y = Mathf.Clamp(screenPoint.y, 0.0f, (float) Screen.height);
    this.m_CrosshairsDeltaRotation = Quaternion.LookRotation(this.m_Camera.ScreenPointToRay((Vector3) screenPoint).direction, this.m_Transform.up);
    return this.m_CrosshairsDeltaRotation;
  }

  private void OnCharacterChangeMovingPlatforms(Transform movingPlatform)
  {
    if ((UnityEngine.Object) movingPlatform != (UnityEngine.Object) null)
    {
      this.UpdatePlatformRotationOffset(movingPlatform);
    }
    else
    {
      this.m_PlatformRotation = Quaternion.identity;
      this.m_CharacterPlatformRotationOffset = Quaternion.identity;
    }
  }

  private void UpdatePlatformRotationOffset(Transform platform)
  {
    this.m_CharacterPlatformRotationOffset = this.m_CharacterRotation * Quaternion.Inverse(platform.rotation);
    if (this.m_CharacterLocomotion.AlignToGravity)
      return;
    Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, this.m_CharacterPlatformRotationOffset).eulerAngles;
    eulerAngles.x = eulerAngles.z = 0.0f;
    this.m_CharacterPlatformRotationOffset = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(eulerAngles));
  }

  public override void UpdateFieldOfView(bool immediateUpdate)
  {
    if (!this.isFovTween)
      this.m_FieldOfView2 = this.UpdateFieldOfView2();
    float fov = this.GetFov();
    if ((double) this.m_Camera.fieldOfView == (double) fov)
      return;
    float t = immediateUpdate || (double) this.m_FieldOfViewDamping == 0.0 ? 1f : (float) (((double) Time.time - (double) this.m_FieldOfViewChangeTime) / ((double) this.m_FieldOfViewDamping / (double) this.m_CharacterLocomotion.TimeScale));
    this.m_Camera.fieldOfView = Mathf.SmoothStep(this.m_Camera.fieldOfView, fov, t);
  }

  public override Quaternion Rotate(
    float horizontalMovement,
    float verticalMovement,
    bool immediateUpdate)
  {
    Singleton<CameraManager>.instance.UpdateRotateRatio();
    Quaternion quaternion;
    if ((UnityEngine.Object) this.m_CharacterLocomotion.Platform != (UnityEngine.Object) null && this.m_CharacterLocomotion.SynchronousRot)
    {
      this.m_PlatformRotation = MathUtility.InverseTransformQuaternion(this.m_CharacterLocomotion.Platform.rotation, this.m_CharacterPlatformRotationOffset) * Quaternion.Inverse(MathUtility.InverseTransformQuaternion(this.m_CharacterLocomotion.Platform.rotation, this.m_CharacterRotation * Quaternion.Inverse(this.m_CharacterLocomotion.Platform.rotation)));
      if (!this.m_CharacterLocomotion.AlignToGravity)
      {
        quaternion = MathUtility.InverseTransformQuaternion(this.m_CharacterTransform.rotation, this.m_PlatformRotation);
        Vector3 eulerAngles = quaternion.eulerAngles;
        eulerAngles.x = eulerAngles.z = 0.0f;
        this.m_PlatformRotation = MathUtility.TransformQuaternion(this.m_CharacterTransform.rotation, Quaternion.Euler(eulerAngles));
      }
      this.m_CharacterRotation *= this.m_PlatformRotation;
    }
    this.m_CharacterRotation *= this.m_CharacterLocomotion.ExtraTorque;
    this.m_CharacterLocomotion.ExtraTorque = Quaternion.identity;
    if (this.m_CharacterLocomotion.AlignToGravity)
    {
      quaternion = MathUtility.InverseTransformQuaternion(this.m_CharacterTransform.rotation, this.m_CharacterRotation);
      Vector3 eulerAngles = quaternion.eulerAngles;
      if (this.m_AlignToGravity)
        eulerAngles.x = eulerAngles.z = 0.0f;
      this.m_CharacterRotation = MathUtility.TransformQuaternion(this.m_CharacterTransform.rotation, Quaternion.Euler(eulerAngles));
    }
    if ((UnityEngine.Object) this.m_CharacterLocomotion.Platform != (UnityEngine.Object) null)
      this.UpdatePlatformRotationOffset(this.m_CharacterLocomotion.Platform);
    if ((double) Mathf.Abs(this.m_MinPitchLimit - this.m_MaxPitchLimit) < 180.0)
      this.m_Pitch = MathUtility.ClampAngle(this.m_Pitch, -verticalMovement, this.m_MinPitchLimit, this.m_MaxPitchLimit);
    else
      this.m_Pitch -= verticalMovement;
    this.m_Pitch = MathUtility.ClampInnerAngle(this.m_Pitch);
    this.m_Yaw = MathUtility.ClampInnerAngle(this.m_Yaw);
    this.UpdateAimAssist(horizontalMovement, verticalMovement);
    this.UpdateCameraShake();
    this.CameraShake_Rotate();
    if (this.m_SecondaryRotationSpring.CheckBreakForce(Mathf.Abs(horizontalMovement), Mathf.Abs(verticalMovement)) && (double) this.m_SecondaryRotationSpring.Value.x != 0.0)
    {
      this.AbsorbSecondSpring();
      this.m_SecondaryRotationSpring.useDelayEventCB = true;
    }
    return MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f)) * Quaternion.LookRotation(this.m_ForwardAxis) * Quaternion.Euler(this.m_RotationSpring.Value) * Quaternion.Euler(this.m_SecondaryRotationSpring.Value);
  }

  public Vector3 GetLookPosition()
  {
    this.m_StepZoom = this.UpdateStepZoom();
    return this.GetAnchorPosition() + this.m_CurrentLookOffset.x * this.m_Transform.right + this.m_CurrentLookOffset.y * this.m_CharacterTransform.up + (this.m_CurrentLookOffset.z + this.m_StepZoom + this.m_StepZoom2) * this.m_Transform.forward;
  }

  private Vector3 GetObstructionPos(Vector3 anchorPosition)
  {
    Vector3 obstructionPos = anchorPosition + this.m_CollisionAnchorOffset;
    if ((UnityEngine.Object) this.m_CameraController.m_CharacterHead != (UnityEngine.Object) null)
    {
      Vector3 position = this.m_Character.transform.position;
      Vector3 vector = this.m_CameraController.m_CharacterHead.position - position;
      obstructionPos = vector - Vector3.Project(vector, this.m_Character.transform.forward) + position;
    }
    return obstructionPos;
  }

  private void UpdateAimAssist(float horizontalMovement, float verticalMovement)
  {
    if ((UnityEngine.Object) this.m_AimAssist == (UnityEngine.Object) null)
      return;
    this.AimAssist(horizontalMovement, verticalMovement);
    this.ChangeShoulderShooting();
    this.AimAssistAdsorb();
    this.SmartAimAssistAdsorb();
  }

  private void AimAssist(float horizontalMovement, float verticalMovement)
  {
    if (!this.m_AimAssist.HasTarget())
      return;
    if ((double) Mathf.Abs(horizontalMovement) + (double) Mathf.Abs(verticalMovement) > 0.0)
      this.m_AimAssist.RefreshFollowTimer();
    Quaternion quaternion = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f));
    Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, quaternion * MathUtility.InverseTransformQuaternion(quaternion, this.m_AimAssist.TargetRotation(quaternion))).eulerAngles;
    this.m_Pitch = MathUtility.ClampInnerAngle(eulerAngles.x);
    this.m_Yaw = MathUtility.ClampInnerAngle(eulerAngles.y);
  }

  private void ChangeShoulderShooting()
  {
    if (!Singleton<CameraManager>.GetInstance().shoulderShootingAimHelper.changeShoulderShootingFlag)
      return;
    if (this.m_AimAssist.HasAdsorbTarget() || this.m_AimAssist.HasSmartAdsorbTarget() || this.m_RotationSpring.Value != Vector3.zero || this.m_SecondaryRotationSpring.Value != Vector3.zero)
    {
      Singleton<CameraManager>.GetInstance().shoulderShootingAimHelper.Cancel();
    }
    else
    {
      Quaternion quaternion = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f));
      Quaternion targetRot = Singleton<CameraManager>.GetInstance().shoulderShootingAimHelper.GetTargetRot(quaternion);
      if ((double) Quaternion.Angle(quaternion, targetRot) > 0.5)
      {
        Singleton<CameraManager>.GetInstance().shoulderShootingAimHelper.Cancel();
      }
      else
      {
        Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, quaternion * MathUtility.InverseTransformQuaternion(quaternion, targetRot)).eulerAngles;
        this.m_Pitch = MathUtility.ClampInnerAngle(eulerAngles.x);
        this.m_Yaw = MathUtility.ClampInnerAngle(eulerAngles.y);
      }
    }
  }

  private void AimAssistAdsorb()
  {
    if (!this.m_AimAssist.HasAdsorbTarget())
      return;
    Quaternion quaternion = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f));
    this.m_Yaw = MathUtility.ClampInnerAngle(MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, quaternion * MathUtility.InverseTransformQuaternion(quaternion, this.m_AimAssist.FireAdsorbTargetRotation(quaternion))).eulerAngles.y);
  }

  private void SmartAimAssistAdsorb()
  {
    if (!this.m_AimAssist.HasSmartAdsorbTarget())
      return;
    Quaternion quaternion = MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f));
    Vector3 eulerAngles = MathUtility.InverseTransformQuaternion(this.m_CharacterRotation, quaternion * MathUtility.InverseTransformQuaternion(quaternion, this.m_AimAssist.FireSmartAdsorbTargetRotation(quaternion))).eulerAngles;
    this.m_Pitch = MathUtility.ClampInnerAngle(eulerAngles.x);
    this.m_Yaw = MathUtility.ClampInnerAngle(eulerAngles.y);
  }

  private async void SetForceImmediateUpdateLookOffset()
  {
    this.forceSetImmediateUpdateLookOffset = true;
    int num = await UniTask.DelayFrame(200);
    this.forceSetImmediateUpdateLookOffset = false;
  }

  public override Vector3 Move(bool immediateUpdate)
  {
    immediateUpdate = immediateUpdate || this.forceSetImmediateUpdateLookOffset;
    Vector3 anchorPosition = this.GetAnchorPosition();
    if (!this.isLookOffsetTween)
      this.m_LookOffset2 = this.UpdateLookOffset2();
    this.m_StepZoom = this.UpdateStepZoom();
    bool flag = false;
    if ((UnityEngine.Object) this.m_CharacterTransform == (UnityEngine.Object) null)
    {
      LogManager.LogError("m_CharacterTransform为空");
      flag = true;
    }
    if (this.m_predictMover == null)
    {
      LogManager.LogError("m_predictMover为空");
      flag = true;
    }
    if ((UnityEngine.Object) this.m_CameraController == (UnityEngine.Object) null)
    {
      LogManager.LogError("m_CameraController为空");
      flag = true;
    }
    if ((UnityEngine.Object) this.m_Camera == (UnityEngine.Object) null)
    {
      LogManager.LogError("m_Camera为空");
      flag = true;
    }
    if (this.m_PositionSpring == null)
    {
      LogManager.LogError("m_PositionSpring为空");
      flag = true;
    }
    if (this.m_SecondaryPositionSpring == null)
    {
      LogManager.LogError("m_SecondaryPositionSpring为空");
      flag = true;
    }
    if ((UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null)
    {
      LogManager.LogError("m_CharacterLocomotion为空");
      flag = true;
    }
    if ((UnityEngine.Object) this.m_CharacterLayerManager == (UnityEngine.Object) null)
    {
      LogManager.LogError("m_CharacterLayerManager为空");
      flag = true;
    }
    if (flag)
      return Vector3.zero;
    Vector3 target1 = this.m_LookOffset + this.m_LookOffset2 + this.m_LookOffset3;
    Vector3 lookPositionOrigin = anchorPosition + target1.x * this.m_Transform.right + target1.y * this.m_CharacterTransform.up + (target1.z + this.m_StepZoom + this.m_StepZoom2) * this.m_Transform.forward;
    this.m_CurrentLookOffset = immediateUpdate ? target1 : Vector3.SmoothDamp(this.m_CurrentLookOffset, target1, ref this.m_SmoothLookOffsetVelocity, this.m_LookOffsetSmoothing);
    Vector3 obstructionPos = this.GetObstructionPos(anchorPosition);
    this.m_predictMover.UpdateData(this.m_Character.transform, obstructionPos, this.m_Camera.transform.position, (UnityEngine.Object) this.m_CameraController.m_CharacterHead != (UnityEngine.Object) null, lookPositionOrigin);
    this.m_predictMover.PreMove();
    switch (this.m_predictMover.status)
    {
      case CameraPredictMover.Status.Fixing:
      case CameraPredictMover.Status.Obstruction:
      case CameraPredictMover.Status.SmoothBack:
        Vector3 curRrate = this.m_predictMover.GetCurRRate();
        this.m_CurrentLookOffset.x = target1.x * curRrate.x;
        this.m_CurrentLookOffset.y = target1.y * curRrate.y;
        this.m_CurrentLookOffset.z = target1.z * curRrate.z;
        break;
    }
    Vector3 vector3_1 = anchorPosition + this.m_CurrentLookOffset.x * this.m_Transform.right + this.m_CurrentLookOffset.y * this.m_CharacterTransform.up + (this.m_CurrentLookOffset.z + this.m_StepZoom + this.m_StepZoom2) * this.m_Transform.forward;
    if (this.m_predictMover.IsUpRayHitTrans && (double) vector3_1.y > (double) this.m_predictMover.camYWhenUpRayHit)
      vector3_1.y = this.m_predictMover.camYWhenUpRayHit;
    this.CameraShake_Move();
    Vector3 vector3_2 = vector3_1 + this.m_Transform.TransformDirection(this.m_PositionSpring.Value + this.m_SecondaryPositionSpring.Value);
    this.TickObstructionPositionSmoothingTime();
    this.obstructionPositionSmoothingTime = 0.0f;
    Vector3 targetPos = !immediateUpdate ? Vector3.SmoothDamp(this.m_Transform.position, vector3_2, ref this.m_SmoothPositionVelocity, this.m_PositionSmoothing) : vector3_2;
    bool collisionLayerEnabled = this.m_CharacterLocomotion.CollisionLayerEnabled;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    Vector3 direction = vector3_2 - obstructionPos;
    Vector3 normalized1 = direction.normalized;
    float magnitude1 = direction.magnitude;
    bool isInObstruction = this.isInObstruction;
    int layerMask = (this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers | 1 << LayerManager.InteractiveObject) & ~((int) GameLayerManager.ToLayer(LayerEnum.BeUnitObstacle | LayerEnum.AirWall) | this.ImpactLayers.value);
    if (this.m_predictMover.AllowSphere && UnityEngine.Physics.SphereCast(obstructionPos - normalized1 * this.m_CollisionRadius, this.m_CollisionRadius, normalized1, out this.m_RaycastHit, magnitude1, layerMask, QueryTriggerInteraction.Ignore))
    {
      this.isInObstruction = true;
      this.m_predictMover.rRate = Vector3.Lerp(this.m_predictMover.rRate, Vector3.one, 0.25f);
      this.m_predictMover.targetRRate = this.m_predictMover.rRate;
      this.m_predictMover.IsObstruction = true;
      if (!isInObstruction)
        this.ResetObstructionSmoothingTime();
      targetPos = this.m_RaycastHit.point + this.m_RaycastHit.normal * this.m_CollisionRadius;
      if ((double) this.m_CharacterTransform.TransformDirection(direction).y > 0.0)
      {
        Vector3 target2 = MathUtility.TransformPoint(this.m_CharacterTransform.position, this.m_CharacterRotation, MathUtility.InverseTransformPoint(this.m_CharacterTransform.position, this.m_CharacterRotation, targetPos) with
        {
          y = MathUtility.InverseTransformPoint(this.m_CharacterTransform.position, this.m_CharacterRotation, vector3_2).y
        });
        direction = target2 - (anchorPosition + this.m_CollisionAnchorOffset);
        if (!UnityEngine.Physics.SphereCast(obstructionPos - normalized1 * this.m_CollisionRadius, this.m_CollisionRadius, normalized1, out this.m_RaycastHit, magnitude1 - this.m_CollisionRadius, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
          targetPos = Vector3.SmoothDamp(this.m_Transform.position, target2, ref this.m_ObstructionSmoothPositionVelocity, this.obstructionPositionSmoothingTime);
      }
    }
    else
    {
      this.isInObstruction = false;
      this.m_predictMover.IsObstruction = false;
      if (isInObstruction)
        this.ResetObstructionSmoothingTime();
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(collisionLayerEnabled);
    Collider collider;
    if ((UnityEngine.Object) (collider = this.m_CharacterLocomotion.BoundsCountains(targetPos)) != (UnityEngine.Object) null)
      targetPos = collider.ClosestPointOnBounds(targetPos);
    Vector3 position = this.m_CharacterTransform.InverseTransformPoint(targetPos);
    if ((double) position.y < 0.0)
    {
      position.y = 0.0f;
      targetPos = this.m_CharacterTransform.TransformPoint(position);
    }
    this.m_predictMover.Move(ref targetPos);
    if (this.m_predictMover.IsUpRayHitTrans && (double) targetPos.y > (double) this.m_predictMover.camYWhenUpRayHit)
      targetPos.y = this.m_predictMover.camYWhenUpRayHit;
    switch (this.m_predictMover.status)
    {
      case CameraPredictMover.Status.Fixing:
      case CameraPredictMover.Status.SmoothBack:
        direction = targetPos - obstructionPos;
        Vector3 normalized2 = direction.normalized;
        float magnitude2 = direction.magnitude;
        if (UnityEngine.Physics.SphereCast(obstructionPos - normalized2 * this.m_CollisionRadius, this.m_CollisionRadius, normalized2, out this.m_RaycastHit, magnitude2, layerMask, QueryTriggerInteraction.Ignore))
        {
          targetPos = this.m_RaycastHit.point + this.m_RaycastHit.normal * this.m_CollisionRadius;
          this.m_predictMover.EnterObstruction();
          break;
        }
        break;
    }
    return targetPos;
  }

  public CameraShakeInstance ShakeOnce(
    float magnitude,
    float roughness,
    float fadeInTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    CameraShakeInstance cameraShakeInstance = ReferencePool.Acquire<CameraShakeInstance>();
    cameraShakeInstance.Init(magnitude, roughness, fadeInTime, fadeOutTime, usePerlinNoise);
    cameraShakeInstance.PositionInfluence = this._defaultPosInfluence;
    cameraShakeInstance.RotationInfluence = this._defaultRotInfluence;
    this._cameraShakeInstances.Add(cameraShakeInstance);
    return cameraShakeInstance;
  }

  public CameraShakeInstance ShakeOnce(
    float magnitude,
    float roughness,
    float fadeInTime,
    float sustainTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    CameraShakeInstance cameraShakeInstance = ReferencePool.Acquire<CameraShakeInstance>();
    cameraShakeInstance.Init(magnitude, roughness, fadeInTime, sustainTime, fadeOutTime, usePerlinNoise);
    cameraShakeInstance.PositionInfluence = this._defaultPosInfluence;
    cameraShakeInstance.RotationInfluence = this._defaultRotInfluence;
    this._cameraShakeInstances.Add(cameraShakeInstance);
    return cameraShakeInstance;
  }

  public CameraShakeInstance StartShake(float magnitude, float roughness, float fadeInTime)
  {
    CameraShakeInstance cameraShakeInstance = ReferencePool.Acquire<CameraShakeInstance>();
    cameraShakeInstance.Init(magnitude, roughness);
    cameraShakeInstance.PositionInfluence = this._defaultPosInfluence;
    cameraShakeInstance.RotationInfluence = this._defaultRotInfluence;
    cameraShakeInstance.StartFadeIn(fadeInTime);
    this._cameraShakeInstances.Add(cameraShakeInstance);
    return cameraShakeInstance;
  }

  public void ClearCameraShake()
  {
    for (int index = 0; index < this._cameraShakeInstances.Count; ++index)
    {
      CameraShakeInstance cameraShakeInstance = this._cameraShakeInstances[index];
      if (cameraShakeInstance != null)
        ((IReference) cameraShakeInstance).Release();
    }
    this._cameraShakeInstances.Clear();
  }

  private void UpdateCameraShake()
  {
    if (!this.CanShaker)
    {
      for (int index = 0; index < this._cameraShakeInstances.Count; ++index)
      {
        CameraShakeInstance cameraShakeInstance = this._cameraShakeInstances[index];
        if (cameraShakeInstance != null)
          ((IReference) cameraShakeInstance).Release();
      }
      this._cameraShakeInstances.Clear();
    }
    else
    {
      this._posAddShake = Vector3.zero;
      this._rotAddShake = Vector3.zero;
      for (int index = 0; index < this._cameraShakeInstances.Count && index < this._cameraShakeInstances.Count; ++index)
      {
        CameraShakeInstance cameraShakeInstance = this._cameraShakeInstances[index];
        CameraShakeState currentState = cameraShakeInstance.CurrentState;
        if (currentState == CameraShakeState.Inactive && cameraShakeInstance.DeleteOnInactive)
        {
          ((IReference) cameraShakeInstance).Release();
          this._cameraShakeInstances.RemoveAt(index);
          --index;
        }
        else if (currentState != CameraShakeState.Inactive)
        {
          Vector3 v = cameraShakeInstance.UpdateShake();
          this._posAddShake += CameraUtilities.MultiplyVectors(v, cameraShakeInstance.PositionInfluence);
          this._rotAddShake += CameraUtilities.MultiplyVectors(v, cameraShakeInstance.RotationInfluence);
        }
      }
    }
  }

  private void CameraShake_Rotate()
  {
    if (!this.CanShaker || this._rotAddShake.IsNaN())
      return;
    this.m_RotationSpring.Value = this._rotAddShake;
  }

  private void CameraShake_Move()
  {
    if (!this.CanShaker || this._posAddShake.IsNaN())
      return;
    this.m_PositionSpring.Value = this._posAddShake;
  }

  public override Vector3 LookDirection(bool characterLookDirection)
  {
    return this.m_Transform.rotation * (characterLookDirection ? Quaternion.identity : this.GetCrossHairsDeltaRotation()) * Quaternion.Inverse(characterLookDirection ? this.m_PlatformRotation : Quaternion.identity) * Vector3.forward;
  }

  public override Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil)
  {
    bool collisionLayerEnabled = this.m_CharacterLocomotion.CollisionLayerEnabled;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    Quaternion quaternion = characterLookDirection ? Quaternion.identity : this.GetCrossHairsDeltaRotation();
    Quaternion rotation1 = characterLookDirection ? this.m_PlatformRotation : Quaternion.identity;
    Quaternion rotation2 = (useRecoil ? this.m_Transform.rotation : MathUtility.TransformQuaternion(this.m_CharacterRotation, Quaternion.Euler(this.m_Pitch, this.m_Yaw, 0.0f)) * Quaternion.LookRotation(this.m_ForwardAxis)) * quaternion * Quaternion.Inverse(rotation1);
    RaycastHit hitInfo;
    Vector3 vector3;
    if (UnityEngine.Physics.Raycast(this.m_Transform.position, rotation2 * Vector3.forward, out hitInfo, this.m_LookDirectionDistance, layerMask, QueryTriggerInteraction.Ignore))
    {
      vector3 = hitInfo.point;
    }
    else
    {
      Vector3 zero = Vector3.zero;
      zero.Set(0.0f, 0.0f, this.m_LookDirectionDistance);
      vector3 = MathUtility.TransformPoint(this.m_Transform.position, rotation2, zero);
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(collisionLayerEnabled);
    return (vector3 - lookPosition).normalized;
  }

  public override void AddPositionalForce(Vector3 force) => this.m_PositionSpring.AddForce(force);

  public void AddPositionalForce(Vector3 force, int frames)
  {
    this.m_PositionSpring.AddForce(force, frames);
  }

  public override void AddRotationalForce(Vector3 force) => this.m_RotationSpring.AddForce(force);

  public void AddRotationalForce(Vector3 force, int frames)
  {
    this.m_RotationSpring.AddForce(force, frames);
  }

  public override void AddSecondaryPositionalForce(Vector3 force, float restAccumulation)
  {
    if ((double) restAccumulation > 0.0 && ((UnityEngine.Object) this.m_AimAssist == (UnityEngine.Object) null || !this.m_AimAssist.HasTarget()))
      this.m_SecondaryPositionSpring.RestValue += force * restAccumulation;
    this.m_SecondaryPositionSpring.AddForce(force);
  }

  public void AddSecondaryPositionalForce(Vector3 force, int frames, float restAccumulation)
  {
    if ((double) restAccumulation > 0.0 && ((UnityEngine.Object) this.m_AimAssist == (UnityEngine.Object) null || !this.m_AimAssist.HasTarget()))
      this.m_SecondaryPositionSpring.RestValue += force * restAccumulation;
    this.m_SecondaryPositionSpring.AddForce(force, frames);
  }

  public void SetSecondaryPositionSpring(float stiffness, float damping)
  {
    this.m_SecondaryPositionSpring.Stiffness = stiffness;
    this.m_SecondaryPositionSpring.Damping = damping;
  }

  public override void AddSecondaryRotationalForce(Vector3 force, float restAccumulation)
  {
    if ((double) restAccumulation > 0.0 && ((UnityEngine.Object) this.m_AimAssist == (UnityEngine.Object) null || !this.m_AimAssist.HasTarget()))
    {
      this.m_Pitch += force.x * restAccumulation;
      this.m_Yaw += force.y * restAccumulation;
      Vector3 restValue = this.m_SecondaryRotationSpring.RestValue;
      restValue.z += force.z * restAccumulation;
      this.m_SecondaryRotationSpring.RestValue = restValue;
    }
    this.m_SecondaryRotationSpring.AddForce(force);
  }

  public void AddSecondaryRotationalForce(Vector3 force, int frames, float restAccumulation)
  {
    if ((double) restAccumulation > 0.0 && ((UnityEngine.Object) this.m_AimAssist == (UnityEngine.Object) null || !this.m_AimAssist.HasTarget()))
    {
      this.m_Pitch += force.x * restAccumulation;
      this.m_Yaw += force.y * restAccumulation;
      Vector3 restValue = this.m_SecondaryRotationSpring.RestValue;
      restValue.z += force.z * restAccumulation;
      this.m_SecondaryRotationSpring.RestValue = restValue;
    }
    this.m_SecondaryRotationSpring.AddForce(force, frames);
  }

  public void SetSecondaryRotationSpring(float stiffness, float damping)
  {
    this.m_SecondaryRotationSpring.Stiffness = stiffness;
    this.m_SecondaryRotationSpring.Damping = damping;
  }

  public void OnStepZoom(float amount)
  {
    switch (Singleton<CameraManager>.instance.CameraOffsetType)
    {
      case CameraOffsetType.Walk:
      case CameraOffsetType.Run:
      case CameraOffsetType.CityWalk:
        this.m_StepZoom2 = Mathf.Clamp(this.m_StepZoom2 + this.m_StepZoomSensitivity * amount * Time.deltaTime, this.m_MinStepZoom, this.m_MaxStepZoom);
        if (!(GameEntry.Procedure.CurrentProcedure is ProcedureCity) || this.resetStepZoomTween == null || !TweenExtensions.IsActive(this.resetStepZoomTween))
          break;
        TweenExtensions.Kill(this.resetStepZoomTween);
        this.resetStepZoomTween = (Tween) null;
        break;
    }
  }

  public void ResetStepZoom(float duration)
  {
    if (this.resetStepZoomTween != null && TweenExtensions.IsActive(this.resetStepZoomTween))
      TweenExtensions.Kill(this.resetStepZoomTween);
    this.resetStepZoomTween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => this.m_StepZoom2), (DOSetter<float>) (x => this.m_StepZoom2 = x), 0.0f, duration), false);
  }

  private void OnStartMove(bool move)
  {
    if (!move || !(GameEntry.Procedure.CurrentProcedure is ProcedureCity))
      return;
    this.ResetStepZoom(2f);
  }

  public override void StateWillChange()
  {
    this.m_PrevPositionSpringValue = this.m_PositionSpring.Value;
    this.m_PrevPositionSpringVelocity = this.m_PositionSpring.Velocity;
    this.m_PrevRotationSpringValue = this.m_RotationSpring.Value;
    this.m_PrevRotationSpringVelocity = this.m_RotationSpring.Velocity;
    if (this.m_StateChangeFrame != Time.frameCount)
    {
      this.m_PrevFieldOfViewDamping = this.m_FieldOfViewDamping;
      this.m_PrevPositionSmoothing = this.m_PositionSmoothing;
    }
    this.m_StateChangeFrame = Time.frameCount;
  }

  private float GetFov()
  {
    return (double) this.m_FieldOfViewOverride > 0.0 ? this.m_FieldOfViewOverride : this.m_FieldOfView + this.m_FieldOfView2 + this.m_FieldOfView3;
  }

  public override void StateChange()
  {
    if (!string.IsNullOrEmpty(this.m_CameraController.ZoomState) && !this.m_AppendingZoomState)
    {
      this.m_AppendingZoomState = true;
      for (int index = 0; index < this.m_States.Length; ++index)
        StateManager.SetState(this.m_GameObject, this.m_States[index].Name + this.m_CameraController.ZoomState, this.m_States[index].Active && this.m_CameraController.ZoomInput);
      this.m_AppendingZoomState = false;
    }
    float fov = this.GetFov();
    if ((double) this.m_Camera.fieldOfView != (double) fov)
    {
      this.m_FieldOfViewChangeTime = Time.time;
      if (this.m_CameraController.ActiveViewType == this)
      {
        if ((double) this.m_PrevFieldOfViewDamping == 0.0)
          this.m_Camera.fieldOfView = (float) (((double) this.m_Camera.fieldOfView + (double) fov) * 0.5);
        if ((double) this.m_PositionSmoothing == 0.0 || (double) this.m_PrevPositionSmoothing == 0.0 && (double) this.m_PositionSmoothing != (double) this.m_PrevPositionSmoothing)
          KinematicObjectManager.SetCameraPosition(this.m_CameraController.KinematicObjectIndex, (this.m_Transform.position + this.Move(true)) * 0.5f);
      }
    }
    this.m_PositionSpring.Value = this.m_PrevPositionSpringValue;
    this.m_PositionSpring.Velocity = this.m_PrevPositionSpringVelocity;
    this.m_RotationSpring.Value = this.m_PrevRotationSpringValue;
    this.m_RotationSpring.Velocity = this.m_PrevRotationSpringVelocity;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    GlobalEvent.RemoveEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
    this.m_PositionSpring.Destroy();
    this.m_RotationSpring.Destroy();
    this.m_SecondaryPositionSpring.Destroy();
    this.m_SecondaryRotationSpring.Destroy();
    this.m_StepZoomManager?.Clear();
    this.m_StepZoomManager = (PriorityDataStructure<PriorityFloat>) null;
    this.m_LookOffsetManager?.Clear();
    this.m_LookOffsetManager = (PriorityDataStructure<PriorityVector3>) null;
    this.m_FieldOfViewManager?.Clear();
    this.m_FieldOfViewManager = (PriorityDataStructure<PriorityFloat>) null;
    this.KillLookOffset2Tween();
    this.KillFieldOfView2Tween();
    if (this.m_LookOffsetDic != null)
      IDictionaryPool<int, PriorityVector3>.Release(this.m_LookOffsetDic);
    this.m_LookOffsetDic = (Dictionary<int, PriorityVector3>) null;
    if (this.m_FieldOfViewDic != null)
      IDictionaryPool<int, PriorityFloat>.Release(this.m_FieldOfViewDic);
    this.m_FieldOfViewDic = (Dictionary<int, PriorityFloat>) null;
  }
}
