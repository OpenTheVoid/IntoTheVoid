// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using CODEROR.Scripts.Utility;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.UltimateCharacterController.Game;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.UI;
using TPSFramework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace UI.ThreeDimensional;

[RequireComponent(typeof (RectTransform))]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public abstract class UIObject3DBase : MonoBehaviour
{
  [Header("Target")]
  [SerializeField]
  private Transform objectPrefab;
  [SerializeField]
  [Header("对应的尺寸类型")]
  public Object3DSizeType sizeType;
  [FormerlySerializedAs("_textureSize")]
  [SerializeField]
  [HideInInspector]
  private Vector2 textureSize;
  private float lerpTime = 0.5f;
  private RectTransform _rectTransform;
  protected RenderTexture _renderTexture;
  protected UIObjectData _uiData;
  [FormerlySerializedAs("UseTargetRotation")]
  public bool useTargetRotation = true;
  [FormerlySerializedAs("_TargetRotation")]
  [SerializeField]
  private Vector3 targetRotation = Vector3.zero;
  private Tweener tweener;
  [FormerlySerializedAs("_TargetOffsetX")]
  [SerializeField]
  [Range(-10f, 10f)]
  private float targetOffsetX;
  [FormerlySerializedAs("_TargetOffsetY")]
  [SerializeField]
  [Range(-10f, 10f)]
  private float targetOffsetY;
  [FormerlySerializedAs("_OverrideCalculatedTargetScale")]
  [SerializeField]
  [Tooltip("By default, the target object will be scaled automatically by UIObject3D to fit within the viewable area. This option allows you to override that behaviour and set the scaling value manually.")]
  private bool overrideCalculatedTargetScale;
  [FormerlySerializedAs("_CalculatedTargetScaleOverride")]
  [SerializeField]
  private float calculatedTargetScaleOverride = 1f;
  [FormerlySerializedAs("_CameraFOV")]
  [Header("Camera Settings")]
  [SerializeField]
  [Range(20f, 100f)]
  private float cameraFOV = 35f;
  [FormerlySerializedAs("CameraSetType")]
  [SerializeField]
  private CameraSetType cameraSetType;
  [FormerlySerializedAs("_CameraDistance")]
  [SerializeField]
  [Range(-10f, -1f)]
  private float cameraDistance = -3.5f;
  [FormerlySerializedAs("CameraPos")]
  [SerializeField]
  private Vector3 cameraLocalPos;
  [FormerlySerializedAs("CameraEuler")]
  [SerializeField]
  private Vector3 cameraEuler;
  [NonSerialized]
  public float minCameraDistance = -10f;
  [NonSerialized]
  public float maxCameraDis = 10f;
  public float minYMove = 0.5f;
  public float maxYMove = 3f;
  [FormerlySerializedAs("_AlwaysLookAtTarget")]
  [SerializeField]
  [Tooltip("If this property is set, and the target has an offset, then the camera will turn to face it.")]
  private bool alwaysLookAtTarget;
  [FormerlySerializedAs("_OpenPostProcessing")]
  [SerializeField]
  [Header("是否开启后处理")]
  private bool openPostProcessing = true;
  [FormerlySerializedAs("LimitFrameRate")]
  [Header("Performance")]
  [SerializeField]
  [Tooltip("Should this UIObject3D limit itself to a particular framerate?")]
  public bool limitFrameRate;
  [FormerlySerializedAs("FrameRateLimit")]
  [SerializeField]
  [Tooltip("Maximum number of frames to render per second.")]
  public float frameRateLimit = 30f;
  [FormerlySerializedAs("RenderConstantly")]
  [Tooltip("If this is enabled, then this UIObject3D will render every frame (optionally limited by FrameRateLimit) even if none of the UIObject3D properties change. This should only be enabled if your target has animations of its own which are not controlled by UIObject3D.")]
  public bool renderConstantly;
  protected float timeSinceLastRender;
  [Header("Lighting")]
  [SerializeField]
  private bool closeCameraLight;
  [FormerlySerializedAs("_LightRotation")]
  [SerializeField]
  private Vector3 lightRotation = Vector3.zero;
  [FormerlySerializedAs("_LightColor")]
  [SerializeField]
  private Color lightColor = Color.white;
  [Header("Volume")]
  [SerializeField]
  private bool loadVolume;
  [FormerlySerializedAs("_LightIntensity")]
  [SerializeField]
  [Range(0.0f, 8f)]
  private float lightIntensity = 1f;
  [FormerlySerializedAs("OnUpdateTarget")]
  [SerializeField]
  public UnityEvent onUpdateTarget = new UnityEvent();
  [NonSerialized]
  protected bool started;
  [NonSerialized]
  protected bool renderQueued;
  [NonSerialized]
  private Bounds targetBounds;
  private static int _objectLayer = -1;
  internal static int cullingMaskLayer = 1 << LayerManager.UIObject3D | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter | 1 << LayerManager.VisualEffect;
  private static Transform _parentContainer;
  protected Transform _container;
  private Transform _targetContainer;
  private Transform _target;
  private Transform _rotationCenter;
  private Animator _AnimatorControl;
  protected Camera _targetCamera;
  protected GameObject volumeObj;
  protected bool isRender = true;
  protected bool m_PauseRender;
  private Vector3 cacheLightEuler;
  private IObject3DLoad _currentCharacterData;
  private ShowCharacterManager _manager;
  private bool cameraPlayable = true;
  private bool waitCameraPlayableSet;
  private int _currentCameraAnimationID = -1;
  private UIObject3DCameraAnimationManager _cameraAniamtor;
  private Tween tweenerEvent;
  private float lastCameraFov;
  private float zoomCameraFov = 60f;
  public bool bZoomValid;

  public Vector2 TextureSize
  {
    get
    {
      if (this.textureSize != new Vector2())
        return this.textureSize;
      this.textureSize = this.CalculateTextureSize();
      return this.textureSize;
    }
  }

  private Vector2 CalculateTextureSize()
  {
    Vector2 rtSize = UGUITool.GetRTSize(this.rectTransform);
    if (this.sizeType == Object3DSizeType.Null)
      return rtSize;
    int sizeType = (int) this.sizeType;
    return rtSize;
  }

  protected RectTransform rectTransform
  {
    get
    {
      if ((UnityEngine.Object) this._rectTransform == (UnityEngine.Object) null)
        this._rectTransform = this.GetComponent<RectTransform>();
      return this._rectTransform;
    }
  }

  public RenderTexture renderTexture
  {
    get
    {
      if ((UnityEngine.Object) this._renderTexture == (UnityEngine.Object) null)
      {
        if (this.UseCacheObj())
        {
          this._renderTexture = this.uiData.mRT;
        }
        else
        {
          this._renderTexture = RenderUtility.CreateRenderTexture((int) this.TextureSize.x, (int) this.TextureSize.y, true, true, Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality());
          if (QualitySettings.anisotropicFiltering > AnisotropicFiltering.Disable)
            this._renderTexture.anisoLevel = (int) QualitySettings.anisotropicFiltering;
          this._renderTexture.filterMode = Singleton<QualityManager>.instance.GetTextureFilterMode();
          this._renderTexture.name = $"UIObject3DRes_RenderTexture_{this.sizeType}";
        }
      }
      return this._renderTexture;
    }
  }

  protected UIObjectData uiData
  {
    get
    {
      if (!this.UseCacheObj())
        LogManager.LogError("该类型无法使用缓存数据");
      if (this._uiData == null || !this._uiData.mValid)
        this._uiData = Singleton<UIResManager>.instance.Get3DUIData((int) this.sizeType);
      return this._uiData;
    }
  }

  public Transform ObjectPrefab => this.objectPrefab;

  public Vector3 TargetRotation
  {
    get => this.targetRotation;
    set
    {
      this.targetRotation = UIObject3DUtilities.NormalizeRotation(value);
      this.UpdateDisplay();
    }
  }

  public Vector2 TargetOffset
  {
    get => new Vector2(this.targetOffsetX, this.targetOffsetY);
    set
    {
      this.targetOffsetX = value.x;
      this.targetOffsetY = value.y;
      this.UpdateDisplay();
    }
  }

  public bool OverrideCalculatedTargetScale
  {
    get => this.overrideCalculatedTargetScale;
    set
    {
      this.overrideCalculatedTargetScale = value;
      this.UpdateDisplay();
    }
  }

  public float CalculatedTargetScaleOverride
  {
    get => this.calculatedTargetScaleOverride;
    set
    {
      this.calculatedTargetScaleOverride = value;
      this.UpdateDisplay();
    }
  }

  public float CameraFOV
  {
    get => this.cameraFOV;
    set
    {
      this.cameraFOV = value;
      this.UpdateDisplay();
    }
  }

  public float CameraDistance
  {
    get => this.cameraDistance;
    set
    {
      value = Mathf.Clamp(value, this.minCameraDistance, this.maxCameraDis);
      this.cameraDistance = value;
      this.UpdateDisplay();
    }
  }

  public bool AlwaysLookAtTarget
  {
    get => this.alwaysLookAtTarget;
    set
    {
      this.alwaysLookAtTarget = value;
      this.UpdateDisplay();
    }
  }

  internal float timeBetweenFrames
  {
    get
    {
      if (LuaCSharpBridgeUtil.LuaGetPlatformIsPC())
        this.frameRateLimit = Mathf.Max(60f, this.frameRateLimit);
      return 1f / this.frameRateLimit;
    }
  }

  public Color LightColor
  {
    get => this.lightColor;
    set
    {
      this.lightColor = value;
      this.UpdateDisplay();
    }
  }

  public float LightIntensity
  {
    get => this.lightIntensity;
    set
    {
      this.lightIntensity = value;
      this.UpdateDisplay();
    }
  }

  internal static int objectLayer
  {
    get
    {
      if (UIObject3DBase._objectLayer == -1)
        UIObject3DBase._objectLayer = LayerMask.NameToLayer("UIObject3D");
      return UIObject3DBase._objectLayer;
    }
  }

  private static Transform parentContainer
  {
    get
    {
      if ((UnityEngine.Object) UIObject3DBase._parentContainer == (UnityEngine.Object) null)
      {
        GameObject gameObject = GameObject.Find("UIObject3D Scenes");
        if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        {
          UIObject3DBase._parentContainer = gameObject.transform;
        }
        else
        {
          UIObject3DBase._parentContainer = new GameObject().transform;
          UIObject3DBase._parentContainer.name = "UIObject3D Scenes";
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) UIObject3DBase._parentContainer.gameObject);
        }
        if ((UnityEngine.Object) UIObject3DBase._parentContainer.GetComponent<UIObject3DSceneManager>() == (UnityEngine.Object) null)
          UIObject3DBase._parentContainer.gameObject.AddComponent<UIObject3DSceneManager>();
      }
      return UIObject3DBase._parentContainer;
    }
  }

  internal Transform container
  {
    get
    {
      if ((UnityEngine.Object) this._container == (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) this.ObjectPrefab == (UnityEngine.Object) null)
          return (Transform) null;
        this._container = new GameObject().transform;
        this._container.SetParent(UIObject3DBase.parentContainer);
        Transform container = this._container;
        Transform transform = UIObject3DBase._parentContainer.transform;
        Vector3 vector3_1 = new Vector3(999f, 0.0f, 0.0f);
        Vector3 vector3_2 = vector3_1;
        transform.position = vector3_2;
        Vector3 vector3_3 = vector3_1;
        container.position = vector3_3;
        this._container.localScale = Vector3.one;
        this._container.localRotation = Quaternion.identity;
        this._container.gameObject.layer = UIObject3DBase.objectLayer;
        this._container.localPosition = UIObject3DUtilities.GetTargetContainerPosition(this);
        this._container.gameObject.AddComponent<UIObject3DScene>().UIObject3D = this;
        UIObject3DUtilities.RegisterTargetContainerPosition(this, this._container.localPosition);
      }
      this._container.gameObject.CustomActive(true);
      return this._container;
    }
  }

  internal Transform targetContainer
  {
    get
    {
      if ((UnityEngine.Object) this._targetContainer == (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) this.container == (UnityEngine.Object) null)
          return (Transform) null;
        this._targetContainer = new GameObject().transform;
        this._targetContainer.SetParent(this.container);
        this._targetContainer.name = "Target Container";
        this._targetContainer.gameObject.layer = UIObject3DBase.objectLayer;
        this.InitialContainerPosition();
      }
      this._targetContainer.gameObject.CustomActive(true);
      return this._targetContainer;
    }
  }

  internal Transform GetTargetContainer() => this._targetContainer;

  private void InitialContainerPosition()
  {
    if (!((UnityEngine.Object) this._targetContainer != (UnityEngine.Object) null))
      return;
    this._targetContainer.localPosition = Vector3.zero;
    this._targetContainer.localScale = Vector3.one;
    this._targetContainer.localRotation = Quaternion.identity;
  }

  public Transform target
  {
    get
    {
      if ((UnityEngine.Object) this._target == (UnityEngine.Object) null && this.started)
        this.SetupTarget();
      return this._target;
    }
  }

  public Transform rotationCenter
  {
    get
    {
      this.InitRotationCenter();
      return this._rotationCenter;
    }
  }

  public Animator AnimatorControl
  {
    get
    {
      if ((bool) (UnityEngine.Object) this._AnimatorControl || !(bool) (UnityEngine.Object) this._target)
        return this._AnimatorControl;
      this._AnimatorControl = this._target.transform.GetComponentInChildren<Animator>();
      if ((bool) (UnityEngine.Object) this._AnimatorControl)
        this._AnimatorControl.speed = 1f;
      return this._AnimatorControl;
    }
  }

  public Camera targetCamera
  {
    get
    {
      if ((UnityEngine.Object) this._targetCamera == (UnityEngine.Object) null)
        this.SetupTargetCamera();
      return this._targetCamera;
    }
  }

  public bool PrefabIsModel => !this.ObjectPrefab.gameObject.scene.name.StringIsNull();

  private bool InTestModel => (UnityEngine.Object) GameEntry.Lua == (UnityEngine.Object) null;

  public bool PauseRender
  {
    get => this.m_PauseRender;
    set
    {
      this.m_PauseRender = value;
      if (value)
        this.Pause();
      else
        this.Resume();
    }
  }

  private void Pause()
  {
    if ((bool) (UnityEngine.Object) this._targetCamera)
      this._targetCamera.enabled = false;
    if ((bool) (UnityEngine.Object) this.AnimatorControl)
      this.AnimatorControl.speed = 0.0f;
    if (!(bool) (UnityEngine.Object) UIObject3DLight.directionalLight || !((UnityEngine.Object) UIObject3DLight.link3dObj == (UnityEngine.Object) this))
      return;
    this.RecordExistLightState();
    UIObject3DLight.CloseDirectionalLight(this);
  }

  private void Resume()
  {
    if ((bool) (UnityEngine.Object) this._targetCamera)
      this._targetCamera.enabled = true;
    if ((bool) (UnityEngine.Object) this.AnimatorControl)
      this.AnimatorControl.speed = 1f;
    if ((bool) (UnityEngine.Object) UIObject3DLight.directionalLight && (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) this)
      UIObject3DLight.link3dObj.RecordExistLightState();
    UIObject3DLight.SetLink3DObj(this);
    this.RefreshRTQuality();
    UIObject3DLight.ReactiveDirectionLight(this, this.cacheLightEuler);
  }

  private void Awake()
  {
    if (!this.InTestModel && !this.started)
      this.objectPrefab = (Transform) null;
    if (!Application.isPlaying)
      return;
    this._manager = new ShowCharacterManager();
  }

  private void OnEnable()
  {
    if (this.started && (UnityEngine.Object) this._container != (UnityEngine.Object) null)
    {
      this.SetupCameraLight();
      this._container.gameObject.gameObject.CustomActive(true);
    }
    else
      UIObject3DTimer.AtEndOfFrame((Action) (() => this.UpdateDisplay(true)), (MonoBehaviour) this);
  }

  protected void Start()
  {
    if (this.started)
      return;
    this.SetStarted();
    UIObject3DTimer.DelayedCall(0.01f, (Action) (() =>
    {
      this.Cleanup();
      this.UpdateDisplay();
    }), (MonoBehaviour) this, true);
  }

  private void OnDisable()
  {
    if (Application.isPlaying && (UnityEngine.Object) this._container != (UnityEngine.Object) null)
    {
      UIObject3DLight.CloseDirectionalLight(this);
      this._container.gameObject.gameObject.CustomActive(false);
    }
    else
      this.Cleanup();
  }

  private void OnDestroy() => this.Release();

  public abstract Graphic imgGraphic { get; }

  public abstract void UpdateDisplay(bool instantRender = false);

  internal abstract void Render(bool instant = false);

  protected virtual void DestroyResources() => this.ReleaseRenderTexture();

  private void ReleaseRenderTexture()
  {
    if ((UnityEngine.Object) this._targetCamera != (UnityEngine.Object) null)
      this._targetCamera.targetTexture = (RenderTexture) null;
    if ((bool) (UnityEngine.Object) this._renderTexture)
    {
      if (!this.UseCacheObj())
      {
        RenderTexture.ReleaseTemporary(this._renderTexture);
      }
      else
      {
        Singleton<UIResManager>.instance.Recycle3DUiData(this._uiData, (int) this.sizeType);
        this._uiData = (UIObjectData) null;
      }
    }
    this._renderTexture = (RenderTexture) null;
    this.textureSize = new Vector2();
  }

  protected bool UseCacheObj() => false;

  public void HardUpdateDisplay()
  {
    this.DestroyResources();
    this.Cleanup();
    UIObject3DTimer.AtEndOfFrame((Action) (() => this.UpdateDisplay()), (MonoBehaviour) this);
  }

  public void SetStarted()
  {
    if ((bool) (UnityEngine.Object) this.imgGraphic)
      this.imgGraphic.SetAlpha(0.0f);
    this.started = true;
  }

  private void SetupTarget()
  {
    if ((UnityEngine.Object) this._target == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.ObjectPrefab == (UnityEngine.Object) null)
      {
        int num = Application.isPlaying ? 1 : 0;
        return;
      }
      if (Application.isPlaying)
      {
        if (this.InTestModel)
        {
          this._target = UnityEngine.Object.Instantiate<Transform>(this.ObjectPrefab)?.transform;
        }
        else
        {
          if (!this.PrefabIsModel)
            LogManager.LogError("UIObject3d  Prefab 非动态加载 name=" + this.name);
          this._target = this.ObjectPrefab;
        }
      }
      else
        this._target = UnityEngine.Object.Instantiate<Transform>(this.ObjectPrefab)?.transform;
    }
    this.UpdateTargetPositioningAndScale();
  }

  private void InitRotationCenter()
  {
    if (!((UnityEngine.Object) this._target != (UnityEngine.Object) null))
      return;
    this._rotationCenter = this._target.FindChildByName("Bip001");
  }

  private void OnCharacterLoadError(string error)
  {
  }

  private void OnCharacterLoadedBefore()
  {
    this.started = true;
    if (this._currentCharacterData == null)
      return;
    this._manager?.UnmarkCharacterAsDisplayed(this._currentCharacterData.ResID);
    this._currentCharacterData.Recycle();
    this._currentCharacterData = (IObject3DLoad) null;
  }

  private void OnCharacterLoaded(IObject3DLoad showObject)
  {
    this._currentCharacterData = showObject;
    this._manager?.MarkCharacterAsDisplayed(this._currentCharacterData.ResID);
  }

  public void SetObjectByID(
    int resID,
    Vector3? angle = null,
    IUIObject3DAnimInter animData = null,
    I3DOtherLoadInfo otherLoadInfo = null,
    Action<GameObject> callBack = null)
  {
    string resPath;
    if (this.GetPath(resID, callBack, out resPath))
      return;
    if (string.IsNullOrEmpty(resPath))
    {
      LogManager.LogError($"Invalid resID: {resID}");
    }
    else
    {
      this.waitCameraPlayableSet = false;
      if (animData != null)
      {
        this.cameraPlayable = animData.AnimationMode == AnimationMode.MixPlayableAPI || animData.AnimationMode == AnimationMode.PlayableAPI;
        if (this.cameraPlayable && this.cameraSetType == CameraSetType.ByAnimator)
          this.waitCameraPlayableSet = true;
      }
      if (this._manager == null)
        this._manager = new ShowCharacterManager();
      this._manager.LoadCharacterByID(resID, resPath, angle, this, animData, otherLoadInfo, callBack, new Action(this.OnCharacterLoadedBefore), new Action<IObject3DLoad>(this.OnCharacterLoaded), new Action<string>(this.OnCharacterLoadError));
    }
  }

  public MixCharacterPlayable SharedCameraMixCharacterPlayable
  {
    get
    {
      return this._currentCameraAnimationID > 0 && this._cameraAniamtor.IsUsingMixPlayableMode() ? this._cameraAniamtor.GetSharedCameraMixCharacterPlayable() : (MixCharacterPlayable) null;
    }
  }

  public void AddCameraAnimator(int resID, Action<Animator> callBack = null)
  {
    if (resID <= 0)
      return;
    AnimationMode mode = this.cameraPlayable ? AnimationMode.MixPlayableAPI : AnimationMode.AnimatorController;
    if (this._cameraAniamtor == null)
      this._cameraAniamtor = new UIObject3DCameraAnimationManager();
    this._cameraAniamtor.RegisterCameraAnimation(resID, mode, this.targetCamera, (Action) (() =>
    {
      this.waitCameraPlayableSet = false;
      this._cameraAniamtor.OnReset();
      this._cameraAniamtor.SwitchCameraAnimation(resID, new Action(this.AnimationSetEnd));
      this._currentCameraAnimationID = resID;
      this.ResetCameraFov2();
      Action<Animator> action = callBack;
      if (action == null)
        return;
      action(this.targetCamera.GetComponent<Animator>());
    }));
  }

  private void AnimationSetEnd() => this.ResetCameraCullingMask();

  public void SetCameraAnimationParameter(string paramName, object value)
  {
    if (this._currentCameraAnimationID <= 0)
      return;
    this._cameraAniamtor.SetCameraParameter(paramName, value);
  }

  public void SetCameraAnimationState(string stateName, bool immediate = false)
  {
    if (this._currentCameraAnimationID <= 0)
      return;
    this._cameraAniamtor.SetCameraState(stateName, immediate);
  }

  private bool GetPath(int entityResID, Action<GameObject> cbFun, out string resPath)
  {
    resPath = "";
    ResourceSheetMananger.GetPath(entityResID, ref resPath);
    if (!string.IsNullOrEmpty(resPath))
      return false;
    LogManager.LogError($"resID={entityResID} 的资源路径不存在");
    if (cbFun != null)
      cbFun((GameObject) null);
    return true;
  }

  public void LoadAssetEnd(IObject3DLoad data) => this.ShowNewObjectWithCharacterData(data);

  private void ShowNewObjectWithCharacterData(IObject3DLoad characterData)
  {
    CommonEntityObject entityObj = characterData.GetBeObject;
    entityObj.gameObject.CustomActive(true);
    if (characterData.rot.HasValue)
      this.targetRotation = characterData.rot.Value;
    Animator componentInChildren = entityObj.GetComponentInChildren<Animator>();
    if ((bool) (UnityEngine.Object) componentInChildren)
      componentInChildren.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    this._AnimatorControl = componentInChildren;
    if ((bool) (UnityEngine.Object) this._AnimatorControl)
      this._AnimatorControl.speed = 1f;
    this.KillTweener();
    this.imgGraphic.SetAlpha(0.0f);
    this.isRender = false;
    this.targetBounds = new Bounds();
    Transform transform = entityObj.transform;
    this._target = transform;
    this.objectPrefab = transform;
    IObject3DLoad data = characterData;
    UIObject3DTimer.AtEndOfFrame((Action) (() =>
    {
      this.isRender = true;
      this.UpdateDisplay(true);
      UIObject3DTimer.AtEndOfFrame((Action) (() => this.SetAlphaTween(0.2f)), (MonoBehaviour) this, true);
      Action<GameObject> cbFun = data.cbFun;
      if (cbFun != null)
        cbFun(entityObj.gameObject);
      data.UpdateAnimatorParam();
    }), (MonoBehaviour) this, true);
  }

  public void SetAlphaTween(float dur)
  {
    this.tweener = (Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(this.imgGraphic.DOFade(1f, dur), Ease.InCirc), false);
  }

  public void SetAnimatorParam(int hashID, AnimatorControllerParameterType pType)
  {
    if (!((UnityEngine.Object) this.AnimatorControl != (UnityEngine.Object) null))
      return;
    this.AnimatorControl.SetParameter(hashID, pType);
  }

  public virtual void UpdateCamera() => this._cameraAniamtor?.Update();

  public virtual void Update()
  {
  }

  public virtual void Cleanup()
  {
    if ((bool) (UnityEngine.Object) this._container)
    {
      UIObject3DUtilities.UnRegisterTargetContainer(this);
      if (Application.isPlaying)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) this._container.gameObject);
        this._target = (Transform) null;
        this.targetBounds = new Bounds();
      }
      else
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this._container.gameObject);
      this._container = (Transform) null;
    }
    if (this._currentCameraAnimationID > 0)
    {
      this._cameraAniamtor.UnregisterCameraAnimation(this._currentCameraAnimationID);
      this._cameraAniamtor.OnDestroy();
      this._cameraAniamtor = (UIObject3DCameraAnimationManager) null;
      this._currentCameraAnimationID = -1;
    }
    this.DestroyResources();
    this.textureSize = new Vector2();
    this._target = (Transform) null;
    this._targetContainer = (Transform) null;
    this.targetBounds = new Bounds();
    this._renderTexture = (RenderTexture) null;
  }

  public void Reset(float targetDis = 0.0f)
  {
    this.CameraDistance = targetDis;
    if (!((UnityEngine.Object) this._targetContainer != (UnityEngine.Object) null))
      return;
    this._targetContainer.localPosition = Vector3.zero;
  }

  public void RefreshRTQuality()
  {
    if (!this.IsResetRT())
      return;
    this.ReleaseRenderTexture();
    this.Render(true);
  }

  private bool IsResetRT()
  {
    if ((UnityEngine.Object) this._renderTexture == (UnityEngine.Object) null)
      return false;
    return !this.CalculateTextureSize().Equals(this.textureSize) || this._renderTexture.antiAliasing != Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality();
  }

  private void ResetRTAliasing()
  {
    if ((UnityEngine.Object) this._renderTexture == (UnityEngine.Object) null)
      return;
    Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality();
  }

  private void ClearObjectLayer()
  {
    if (!this.started)
      return;
    int objectLayer = UIObject3DBase.objectLayer;
  }

  public void SetObjectActive(bool bShow)
  {
    if (!(bool) (UnityEngine.Object) this.target)
      return;
    this.target.gameObject.CustomActive(bShow);
  }

  public void Release()
  {
    if (this._currentCharacterData != null)
    {
      this._manager.UnmarkCharacterAsDisplayed(this._currentCharacterData.ResID);
      this._currentCharacterData.Recycle();
      this._currentCharacterData = (IObject3DLoad) null;
    }
    this._manager?.ClearAll();
    if (!this.started)
      return;
    if ((UnityEngine.Object) this._AnimatorControl != (UnityEngine.Object) null)
      this._AnimatorControl.speed = 1f;
    this.KillTweener();
    this.started = false;
    UIObject3DUtilities.UnRegisterTargetContainer(this);
    this.DestroyResources();
    this.Cleanup();
    this.objectPrefab = (Transform) null;
    this.m_PauseRender = false;
  }

  private void KillTweener()
  {
    if (this.tweener != null && TweenExtensions.IsActive((Tween) this.tweener))
      TweenExtensions.Kill((Tween) this.tweener);
    this.tweener = (Tweener) null;
  }

  private bool SetScale2One()
  {
    ShowCharacterManager manager = this._manager;
    return (manager != null ? (manager.IsPetManager() ? 1 : 0) : 0) == 0;
  }

  protected void UpdateTargetPositioningAndScale()
  {
    if ((UnityEngine.Object) this._target == (UnityEngine.Object) null)
      return;
    UnityEngine.Renderer componentInChildren = this._target.GetComponentInChildren<UnityEngine.Renderer>();
    if (!this._target.name.Contains("Target"))
      this._target.name = StringUtility.UnsafeStringConcat("Target_", this._target.name);
    bool flag1 = this.targetBounds == new Bounds();
    if (flag1)
    {
      this._target.transform.SetParent(this.targetContainer);
      if (this.PrefabIsModel)
      {
        Transform transform = this._target.transform;
        transform.localPosition = Vector3.zero;
        if (this.SetScale2One())
          transform.localScale = Vector3.one;
        this._target.localRotation = Quaternion.identity;
      }
      else
      {
        Transform transform = this._target.transform;
        transform.localPosition = this.ObjectPrefab.localPosition;
        transform.localScale = this.ObjectPrefab.localScale;
        transform.localRotation = this.ObjectPrefab.localRotation;
      }
    }
    if ((bool) (UnityEngine.Object) componentInChildren)
    {
      if (flag1)
      {
        Transform transform = this._target.transform;
        Vector3 localPosition = transform.localPosition;
        transform.position = Vector3.zero;
        Bounds bounds = componentInChildren.bounds;
        this.targetBounds = new Bounds(bounds.center, bounds.size);
        transform.localPosition = localPosition;
      }
      if (!this.OverrideCalculatedTargetScale)
      {
        double num1 = 4.0 * Math.Tan((double) this.targetCamera.fieldOfView * 0.5 * (Math.PI / 180.0));
        double num2 = num1 * (double) this.targetCamera.aspect;
        double num3 = 1.0 / (double) Math.Max(this.targetBounds.size.x, this.targetBounds.size.y);
        int num4 = (double) this.targetBounds.size.x > (double) this.targetBounds.size.y ? 1 : 0;
        bool flag2 = (double) this.targetBounds.size.y > (double) this.targetBounds.size.x;
        if (num4 != 0)
          num3 = num2 / (double) this.targetBounds.size.x;
        else if (flag2)
          num3 = num1 / (double) this.targetBounds.size.y;
        double num5 = (double) this.targetBounds.size.y * num3;
        int num6 = (double) this.targetBounds.size.x * num3 > num2 ? 1 : 0;
        bool flag3 = num5 > num1;
        if (num6 != 0)
          num3 = num2 / (double) this.targetBounds.size.x;
        if (flag3)
          num3 = num1 / (double) this.targetBounds.size.y;
        this.targetContainer.transform.localScale = Vector3.one * (float) num3;
        this.calculatedTargetScaleOverride = (float) num3;
      }
      else
        this.targetContainer.transform.localScale = Vector3.one * this.CalculatedTargetScaleOverride;
    }
    this.targetContainer.transform.localPosition = new Vector3(this.TargetOffset.x, this.TargetOffset.y, 0.0f);
    if (!this.useTargetRotation)
      return;
    this.targetContainer.transform.localEulerAngles = this.TargetRotation;
  }

  protected void SetupTargetCamera()
  {
    if ((UnityEngine.Object) this._targetCamera == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.ObjectPrefab == (UnityEngine.Object) null)
        return;
      GameObject gameObject = new GameObject();
      gameObject.transform.SetParent(this.container);
      this._targetCamera = gameObject.AddComponent<Camera>();
      this._targetCamera.allowHDR = true;
      gameObject.AddComponent<UIObject3DCamera>();
      gameObject.SafeAddComponent<TextureQualityController>().uiCamera = true;
      this.SetVolume();
    }
    this.UpdateTargetCameraPositioningEtc();
  }

  private void SetVolume()
  {
    if (!this.loadVolume || (bool) (UnityEngine.Object) this.volumeObj)
      return;
    UnityEngine.Object ui3dVolume = Singleton<UIResManager>.instance.ui3dVolume;
    if (!(bool) ui3dVolume)
      return;
    this.volumeObj = UnityEngine.Object.Instantiate(ui3dVolume, this._targetCamera.transform, true) as GameObject;
    if (!((UnityEngine.Object) this.volumeObj != (UnityEngine.Object) null))
      return;
    this.volumeObj.transform.localPosition = Vector3.zero;
  }

  protected void UpdateTargetCameraPositioningEtc()
  {
    if ((UnityEngine.Object) this._targetCamera == (UnityEngine.Object) null)
      return;
    if (this.cameraSetType != CameraSetType.ByAnimator)
    {
      if (this.cameraSetType == CameraSetType.ByDistance)
      {
        this._targetCamera.transform.localPosition = Vector3.zero + new Vector3(0.0f, 0.0f, this.CameraDistance);
        if (this.AlwaysLookAtTarget)
          this._targetCamera.transform.LookAt(this._target);
        else
          this._targetCamera.transform.rotation = Quaternion.identity;
      }
      else if (this.cameraSetType == CameraSetType.ByPosWithRot)
      {
        this._targetCamera.transform.localPosition = this.cameraLocalPos;
        this._targetCamera.transform.localEulerAngles = this.cameraEuler;
      }
    }
    this._targetCamera.name = "Camera";
    this._targetCamera.targetTexture = this.renderTexture;
    this._targetCamera.clearFlags = CameraClearFlags.Color;
    this._targetCamera.backgroundColor = Color.clear;
    this._targetCamera.nearClipPlane = 0.1f;
    this._targetCamera.farClipPlane = 50f;
    this._targetCamera.fieldOfView = this.CameraFOV;
    this._targetCamera.gameObject.layer = UIObject3DBase.objectLayer;
    this.ResetCameraCullingMask();
    UniversalAdditionalCameraData additionalCameraData = this._targetCamera.gameObject.SafeAddComponent<UniversalAdditionalCameraData>();
    if ((bool) (UnityEngine.Object) additionalCameraData)
    {
      additionalCameraData.renderPostProcessing = true;
      Singleton<QualityManager>.instance.SetCameraAA(this._targetCamera, Singleton<QualityManager>.instance.antiAliasingType);
      additionalCameraData.renderShadows = false;
    }
    this.SetupCameraLight();
  }

  private void ResetCameraCullingMask()
  {
    if (!(bool) (UnityEngine.Object) this._targetCamera)
      return;
    this._targetCamera.cullingMask = this.waitCameraPlayableSet ? 0 : UIObject3DBase.cullingMaskLayer;
  }

  private void SetupCameraLight()
  {
    if ((UnityEngine.Object) this.targetCamera == (UnityEngine.Object) null)
      return;
    UIObject3DLight.SetLink3DObj(this);
    if (!this.closeCameraLight)
      UIObject3DLight.SetDirectionalLight(this, this.targetCamera.transform.position, this.targetCamera.transform.TransformDirection(this.lightRotation), this.LightColor, this.LightIntensity);
    else
      UIObject3DLight.CloseDirectionalLight(this);
  }

  public void SetLightRot(float x, float y, float z)
  {
    if ((bool) (UnityEngine.Object) UIObject3DLight.directionalLight && (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) this)
      UIObject3DLight.link3dObj.RecordExistLightState();
    UIObject3DLight.SetLink3DObj(this);
    UIObject3DLight.SetLightRot(this, new Vector3(x, y, z));
  }

  public void SetLightRot(int frameID, int index)
  {
    CharacterUIConfigAsset charaUiConfigAsset = Singleton<CharacterFrameColorMgr>.instance.charaUIConfigAsset;
    if (!(bool) (UnityEngine.Object) charaUiConfigAsset)
    {
      LogManager.LogError("CharacterUIConfigAsset == null");
    }
    else
    {
      Vector3 rot;
      if (!charaUiConfigAsset.GetConfigLightRotData(frameID, index, out rot))
        return;
      if ((bool) (UnityEngine.Object) UIObject3DLight.directionalLight && (bool) (UnityEngine.Object) UIObject3DLight.link3dObj && (UnityEngine.Object) UIObject3DLight.link3dObj != (UnityEngine.Object) this)
        UIObject3DLight.link3dObj.RecordExistLightState();
      UIObject3DLight.SetLink3DObj(this);
      UIObject3DLight.SetLightRot(this, rot);
    }
  }

  public void SetZoomState(bool bValid)
  {
    if ((UnityEngine.Object) this._targetCamera == (UnityEngine.Object) null)
      return;
    this.bZoomValid = bValid;
    if (bValid)
      return;
    this.InitialContainerPosition();
    this.ResetCameraFov();
  }

  private void ResetCameraFov()
  {
    if (this.tweenerEvent != null)
    {
      TweenExtensions.Kill(this.tweenerEvent);
      this.tweenerEvent = (Tween) null;
    }
    this.tweenerEvent = (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFieldOfView(this._targetCamera, this.cameraFOV, 0.5f), Ease.InOutSine);
  }

  public void ResetCameraFov2()
  {
    if (!((UnityEngine.Object) this.targetCamera != (UnityEngine.Object) null))
      return;
    this.targetCamera.fieldOfView = this.CameraFOV;
  }

  public void SetYOffset(float offset, bool isReset = false)
  {
    this.TargetOffset = new Vector2(this.TargetOffset.x, Mathf.Clamp(isReset ? offset : this.targetContainer.transform.localPosition.y + offset, this.minYMove, this.maxYMove));
  }

  public void RecordExistLightState()
  {
    this.cacheLightEuler = UIObject3DLight.directionalLight.transform.eulerAngles;
  }
}
