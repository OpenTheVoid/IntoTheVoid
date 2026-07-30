// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using ControlFreak2;
using DG.Tweening;
using DG.Tweening.Core;
using MEC;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraManager : BattleSingletonBase<CameraManager>
{
  private int _originalCullingMask = -1;
  private const string Path = "Assets/ABResources/Data/Scriptables/CameraAsset";
  public float distanceAcc_dis;
  private bool _allowMsaa;
  private CinemachineMixingCamera _cinemachineMixingCamera;
  private CinemachinePath _cinemachineSmoothPath;
  private Vector2 aimAssistRotateRatio;
  private Sequence cameraTween;
  private CinemachineVirtualCamera copyVirtualCamera;
  private CommonEntityData exitEffectData;
  private CoroutineHandle exitEffectHandle;
  private Vector2 playerRotateRatio;
  private Vector2 programRotateRatio;
  private Sequence seq;
  private Dictionary<int, CinemachineVirtualCamera> virtualCameraDic;
  public UnityEngine.Camera _MainCamera;
  private int lastCameraOffsetIndex;
  private CinemachineBrain _CinemachineBrain;
  private DOGetter<Vector3> thirdPersonForwardAxisGetter;
  private DOSetter<Vector3> thirdPersonForwardAxisSetter;
  private DOGetter<Vector3> thirdPersonForwardLookOffsetGetter;
  private DOSetter<Vector3> thirdPersonForwardLookOffsetSetter;
  private DOGetter<float> thirdPersonForwardFieldOfViewGetter;
  private DOSetter<float> thirdPersonForwardFieldOfViewSetter;
  private DOGetter<Vector3> anchorOffsetGetter;
  private DOSetter<Vector3> anchorOffsetSetter;
  private ScriptableObjectGroup<string, CameraShakeAsset> _cameraShakeGroup = new ScriptableObjectGroup<string, CameraShakeAsset>();
  private ScriptableObjectGroup<string, CameraAsset> _group = new ScriptableObjectGroup<string, CameraAsset>();
  private List<GameSettingManager.GameSettingFieldObserver> observers;
  private float verticalScale;
  private float cameraSensitive;
  private float cameraSensitiveFocus;
  private float cameraSensitiveSniperFocus2half;
  private float cameraSensitiveSniperFocus3;
  private float cameraSensitiveSniperFocus4;
  private float cameraSensitiveSniperFocus6;
  private float cameraSensitiveFire;
  private float cameraSensitiveFireFocus;
  private float cameraSensitiveSniperFireFocus2half;
  private float cameraSensitiveSniperFireFocus3;
  private float cameraSensitiveSniperFireFocus4;
  private float cameraSensitiveSniperFireFocus6;

  public CameraOffsetType CameraOffsetType { get; private set; }

  public UnityEngine.Camera MainCamera
  {
    get
    {
      if ((UnityEngine.Object) this._MainCamera == (UnityEngine.Object) null)
        this._MainCamera = UnityEngine.Camera.main;
      return this._MainCamera;
    }
    private set => this._MainCamera = value;
  }

  public CinemachineBrain CinemachineBrain
  {
    get
    {
      if ((UnityEngine.Object) this._CinemachineBrain == (UnityEngine.Object) null)
      {
        this._CinemachineBrain = this.MainCamera.gameObject.SafeAddComponent<CinemachineBrain>();
        ((Behaviour) this._CinemachineBrain).enabled = false;
      }
      return this._CinemachineBrain;
    }
    private set => this._CinemachineBrain = value;
  }

  public AimAssist AimAssist { get; private set; }

  public ShoulderShootingAimHelper shoulderShootingAimHelper { private set; get; }

  public Vector2 PlayerRotateRatio
  {
    get => this.playerRotateRatio;
    private set
    {
      if (this.playerRotateRatio == value)
        return;
      this.playerRotateRatio = value;
      this.UpdateAxisConfig();
    }
  }

  public Vector2 ProgramRotateRatio
  {
    get => this.programRotateRatio;
    set
    {
      if (this.programRotateRatio == value)
        return;
      this.programRotateRatio = value;
      this.UpdateAxisConfig();
    }
  }

  public Vector2 AimAssistRotateRatio
  {
    get => this.aimAssistRotateRatio;
    set
    {
      if (this.aimAssistRotateRatio == value)
        return;
      this.aimAssistRotateRatio = value;
      this.UpdateAxisConfig();
    }
  }

  public bool AllowMSAA
  {
    get => this._allowMsaa;
    set
    {
      this._allowMsaa = value;
      if (!((UnityEngine.Object) this.MainCamera != (UnityEngine.Object) null))
        return;
      this.MainCamera.allowMSAA = this._allowMsaa;
    }
  }

  public ILookSource LookSource => (ILookSource) this.CameraController;

  public Opsive.UltimateCharacterController.Camera.CameraController CameraController { get; private set; }

  public UniversalAdditionalCameraData _stackCamerUniversal { get; private set; }

  public override void OnEnter()
  {
    this.MainCamera = UnityEngine.Camera.main;
    if (this._originalCullingMask == -1)
      this._originalCullingMask = this.MainCamera.cullingMask;
    this.CameraController = this.MainCamera.gameObject.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>();
    if ((UnityEngine.Object) this.CameraController == (UnityEngine.Object) null)
      LogManager.LogError("未找到 CameraController !!!");
    this._stackCamerUniversal = this.MainCamera.GetComponent<UniversalAdditionalCameraData>();
    if ((UnityEngine.Object) this._stackCamerUniversal != (UnityEngine.Object) null)
      this._stackCamerUniversal.stopNaN = false;
    this.AimAssist = GameObjectExtensions.GetCachedComponent<AimAssist>(this.MainCamera.gameObject);
    this.virtualCameraDic = new Dictionary<int, CinemachineVirtualCamera>();
    this.shoulderShootingAimHelper = new ShoulderShootingAimHelper(this);
    this.thirdPersonForwardAxisGetter = (DOGetter<Vector3>) (() => !(this.CameraController.ActiveViewType is ThirdPerson activeViewType1) ? Vector3.zero : activeViewType1.ForwardAxis);
    this.thirdPersonForwardAxisSetter = (DOSetter<Vector3>) (x =>
    {
      if (!(this.CameraController.ActiveViewType is ThirdPerson activeViewType3))
        return;
      activeViewType3.ForwardAxis = x;
    });
    this.thirdPersonForwardLookOffsetGetter = (DOGetter<Vector3>) (() => !(this.CameraController.ActiveViewType is ThirdPerson activeViewType4) ? Vector3.zero : activeViewType4.LookOffset);
    this.thirdPersonForwardLookOffsetSetter = (DOSetter<Vector3>) (x =>
    {
      if (!(this.CameraController.ActiveViewType is ThirdPerson activeViewType6))
        return;
      activeViewType6.LookOffset = x;
    });
    this.thirdPersonForwardFieldOfViewGetter = (DOGetter<float>) (() => !(this.CameraController.ActiveViewType is ThirdPerson activeViewType7) ? 0.0f : activeViewType7.FieldOfView);
    this.thirdPersonForwardFieldOfViewSetter = (DOSetter<float>) (x =>
    {
      if (!(this.CameraController.ActiveViewType is ThirdPerson activeViewType9))
        return;
      activeViewType9.FieldOfView = x;
    });
    this.anchorOffsetGetter = (DOGetter<Vector3>) (() => this.CameraController.AnchorOffset);
    this.anchorOffsetSetter = (DOSetter<Vector3>) (x => this.CameraController.AnchorOffset = x);
    this.InitSettings();
  }

  public void SetMainCameraLayers(int layerMask)
  {
    if (!((UnityEngine.Object) this.MainCamera != (UnityEngine.Object) null))
      return;
    this.MainCamera.cullingMask = layerMask;
  }

  public int GetMainCameraLayers()
  {
    return !((UnityEngine.Object) this.MainCamera != (UnityEngine.Object) null) ? 0 : this.MainCamera.cullingMask;
  }

  public int GetOriginalCameraLayers() => this._originalCullingMask;

  public void ResetCameraLayersToOriginal()
  {
    if (!((UnityEngine.Object) this.MainCamera != (UnityEngine.Object) null) || this._originalCullingMask == -1)
      return;
    this.MainCamera.cullingMask = this._originalCullingMask;
    Debug.Log((object) $"已重置相机渲染层级为原始配置: {this._originalCullingMask}");
  }

  protected override void OnExit()
  {
    this.exitEffectData = (CommonEntityData) null;
    Timing.KillCoroutines(this.exitEffectHandle);
    if (this.cameraTween != null && TweenExtensions.IsActive((Tween) this.cameraTween))
      TweenExtensions.Kill((Tween) this.cameraTween);
    this.cameraTween = (Sequence) null;
    this.lastCameraOffsetIndex = -1;
    this.SetStackCameraBackgroundType(CameraClearFlags.Color);
    if ((bool) (UnityEngine.Object) this.MainCamera)
      this.MainCamera.cullingMask = 0;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.copyVirtualCamera);
    this.virtualCameraDic?.Clear();
    this.virtualCameraDic = (Dictionary<int, CinemachineVirtualCamera>) null;
    if (this.observers != null)
    {
      foreach (GameSettingManager.GameSettingFieldObserver observer in this.observers)
        observer?.Release();
      IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.observers);
      this.observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
    }
    this._group?.Unload();
    this._cameraShakeGroup?.Unload();
  }

  public void HideOnCamera() => this.MainCamera.gameObject.CustomActive(false);

  public void ShowCamera() => this.MainCamera.gameObject.CustomActive(true);

  public int GetCameraStackCount() => this._stackCamerUniversal.cameraStack.Count;

  public void AddCameraToStack(UnityEngine.Camera overCamera, int index = -1)
  {
    if ((UnityEngine.Object) this._stackCamerUniversal == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) overCamera || this._stackCamerUniversal.cameraStack.Contains(overCamera))
      return;
    CameraExtensions.GetUniversalAdditionalCameraData(overCamera).renderType = CameraRenderType.Overlay;
    if (index < 0 || index >= this._stackCamerUniversal.cameraStack.Count)
    {
      this._stackCamerUniversal.cameraStack.Add(overCamera);
    }
    else
    {
      lock (this._stackCamerUniversal.cameraStack)
        this._stackCamerUniversal.cameraStack.Insert(index, overCamera);
    }
  }

  public void RmvCameraToStack(UnityEngine.Camera overCamera)
  {
    if ((UnityEngine.Object) this._stackCamerUniversal == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) overCamera || this._stackCamerUniversal.renderType == CameraRenderType.Overlay || !this._stackCamerUniversal.cameraStack.Contains(overCamera))
      return;
    this._stackCamerUniversal.cameraStack.Remove(overCamera);
  }

  public void SetAimAssist(CharacterUnit beUnit)
  {
    if (!((UnityEngine.Object) this.AimAssist != (UnityEngine.Object) null))
      return;
    this.AimAssist.InitData(beUnit);
  }

  public void SetStackCameraBackgroundType(CameraClearFlags clearFlags)
  {
    if ((UnityEngine.Object) this.MainCamera == (UnityEngine.Object) null || this.MainCamera.clearFlags == clearFlags)
      return;
    this.MainCamera.clearFlags = clearFlags;
    if (clearFlags != CameraClearFlags.Color)
      return;
    this.MainCamera.backgroundColor = Color.black;
  }

  public void ResetCameraOffset()
  {
    ((ThirdPerson) this.CameraController.ActiveViewType)?.ResetLookOffset2();
  }

  public void ResetCameraFieldOfView()
  {
    ((ThirdPerson) this.CameraController.ActiveViewType)?.ResetFieldOfView2();
  }

  public void ResetCameraPos()
  {
    this.ResetCameraOffset();
    this.ResetCameraFieldOfView();
    ViewType activeViewType = this.CameraController.ActiveViewType;
    if (activeViewType == null)
      return;
    KinematicObjectManager.SetCameraPosition(0, activeViewType.Move(true));
  }

  public void CameraAnimationByIndex(int cameraDataIndex, CameraOffsetType cameraOffsetType)
  {
    if ((UnityEngine.Object) this.MainCamera == (UnityEngine.Object) null || cameraDataIndex == -1)
      return;
    this.CameraOffsetType = cameraOffsetType;
    if (cameraOffsetType != CameraOffsetType.Walk && cameraOffsetType != CameraOffsetType.Run && this.CameraController.ActiveViewType is ThirdPerson activeViewType)
      activeViewType.ResetStepZoom(0.3f);
    this.CameraAnimationByIndex(cameraDataIndex);
  }

  public void CameraAnimationByIndex(int cameraDataIndex)
  {
    if (cameraDataIndex == -1 || this.lastCameraOffsetIndex == cameraDataIndex)
      return;
    this.lastCameraOffsetIndex = cameraDataIndex;
    string cameraPath = CameraManager.GetCameraPath(cameraDataIndex);
    CameraAsset data = this.GetData(cameraPath);
    if ((UnityEngine.Object) data == (UnityEngine.Object) null)
    {
      CameraAsset cameraAsset = ResourceManager.LoadAssetSync<CameraAsset>(cameraPath);
      this.AddData(cameraPath, cameraAsset);
      this._CameraAnimation(cameraAsset);
    }
    else
      this._CameraAnimation(data);
  }

  private void _CameraAnimation(CameraAsset asset)
  {
    if (!(asset.cameraData is CharacterStateInfo cameraData))
      return;
    this.CameraAnimation(new CameraInfo()
    {
      lerpTimer = cameraData.lerpTimer,
      bScreenEffects = cameraData.bScreenEffects,
      forwardAxis = cameraData.forwardAxis,
      lookOffset = cameraData.lookOffset,
      fov = cameraData.fov,
      anchorOffset = cameraData.anchorOffset
    });
  }

  public CameraAsset GetData(string id) => this._group?.GetData(id);

  public void AddData(string id, CameraAsset data) => this._group?.AddData(id, data);

  public CameraShakeAsset GetShakeData(string id) => this._cameraShakeGroup?.GetData(id);

  public void AddShakeData(string id, CameraShakeAsset data)
  {
    this._cameraShakeGroup?.AddData(id, data);
  }

  private static string GetCameraPath(int cameraDataIndex)
  {
    return "Assets/ABResources/Data/Scriptables/CameraAsset" + $"/CameraAsset{cameraDataIndex}.asset";
  }

  public void SetCamFovOverride(float fov)
  {
    if (!(this.CameraController.ActiveViewType is ThirdPerson activeViewType))
      return;
    activeViewType.FieldOfViewOverride = fov;
  }

  public void CameraAnimationByData(CameraInfo cameraData)
  {
    this.lastCameraOffsetIndex = -1;
    this.CameraAnimation(cameraData);
  }

  public void CameraAnimation(CameraInfo cameraData)
  {
    if (this.cameraTween != null && TweenExtensions.IsActive((Tween) this.cameraTween))
      TweenExtensions.Kill((Tween) this.cameraTween);
    this.cameraTween = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    this.shoulderShootingAimHelper.TryLockCrossHairPos(cameraData, this.CameraOffsetType);
    if (this.CameraController.ActiveViewType is ThirdPerson)
    {
      this.CreateTween(this.thirdPersonForwardAxisGetter, this.thirdPersonForwardAxisSetter, cameraData.forwardAxis == Vector3.zero ? Vector3.forward : cameraData.forwardAxis, cameraData.lerpTimer);
      this.CreateTween(this.thirdPersonForwardLookOffsetGetter, this.thirdPersonForwardLookOffsetSetter, this.ApplyScaleLink(cameraData.lookOffset), cameraData.lerpTimer);
      this.CreateTween(this.thirdPersonForwardFieldOfViewGetter, this.thirdPersonForwardFieldOfViewSetter, cameraData.fov, cameraData.lerpTimer);
    }
    this.CreateTween(this.anchorOffsetGetter, this.anchorOffsetSetter, cameraData.anchorOffset, cameraData.lerpTimer);
    TweenExtensions.Play<Sequence>(this.cameraTween);
  }

  public Vector3 ApplyScaleLink(Vector3 lookOffset)
  {
    float num = 1f;
    try
    {
      SelfObject characterObj = Singleton<CharacterManager>.instance?.CharacterObj;
      if ((UnityEngine.Object) characterObj != (UnityEngine.Object) null)
        num = characterObj.transform.lossyScale.y;
    }
    catch
    {
    }
    return new Vector3(lookOffset.x, lookOffset.y * num, lookOffset.z);
  }

  private void CreateTween(
    DOGetter<float> getter,
    DOSetter<float> setter,
    float endValue,
    float duration)
  {
    TweenSettingsExtensions.Join(this.cameraTween, (Tween) DOTween.To(getter, setter, endValue, duration));
  }

  private void CreateTween(
    DOGetter<Vector3> getter,
    DOSetter<Vector3> setter,
    Vector3 endValue,
    float duration)
  {
    TweenSettingsExtensions.Join(this.cameraTween, (Tween) DOTween.To(getter, setter, endValue, duration));
  }

  public void ExitEffect(int resID, CallBack onLoadSuccess = null, CallBack onCompleteCB = null)
  {
    this.exitEffectData = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.transform.SetParent(this.MainCamera.transform);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localRotation = Quaternion.identity;
      Timing.KillCoroutines(this.exitEffectHandle);
      this.exitEffectHandle = Timing.CallDelayed(2.5f, (Action) (() =>
      {
        CallBack callBack = onCompleteCB;
        if (callBack != null)
          callBack();
        if (this.exitEffectData == null)
          return;
        EntityExtension.HideEntityWithLoading(this.exitEffectData.Id);
      }));
      CallBack callBack1 = onLoadSuccess;
      if (callBack1 == null)
        return;
      callBack1();
    }));
  }

  private void InitSettings()
  {
    this.programRotateRatio = Vector2.one;
    this.aimAssistRotateRatio = Vector2.one;
    this.UpdateAxisConfig();
    if (this.observers == null)
      this.observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 2, (Action<object>) (value => this.verticalScale = (float) (int) value * 0.01f)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 3, (Action<object>) (value => this.cameraSensitive = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 4, (Action<object>) (value => this.cameraSensitiveFocus = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 5, (Action<object>) (value => this.cameraSensitiveSniperFocus2half = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 6, (Action<object>) (value => this.cameraSensitiveSniperFocus3 = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 7, (Action<object>) (value => this.cameraSensitiveSniperFocus4 = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 8, (Action<object>) (value => this.cameraSensitiveSniperFocus6 = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 9, (Action<object>) (value => this.cameraSensitiveFire = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 10, (Action<object>) (value => this.cameraSensitiveFireFocus = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 11, (Action<object>) (value => this.cameraSensitiveSniperFireFocus2half = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 12, (Action<object>) (value => this.cameraSensitiveSniperFireFocus3 = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 13, (Action<object>) (value => this.cameraSensitiveSniperFireFocus4 = (float) (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 14, (Action<object>) (value => this.cameraSensitiveSniperFireFocus6 = (float) (int) value)));
  }

  public void UpdateRotateRatio()
  {
    Vector2 vector2 = this.GetSensitive() * Vector2.one;
    vector2.x *= Singleton<GameSettingManager>.GetInstance().settingAsset.HorizontalViewValueRatio;
    vector2.y *= Singleton<GameSettingManager>.GetInstance().settingAsset.VerticalViewValueRatio * this.verticalScale;
    this.PlayerRotateRatio = vector2;
  }

  private float GetSensitive()
  {
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (teamUnit == null)
      return this.cameraSensitive;
    bool flag1 = teamUnit.HasFlag(TeamStateFlag.FocusState);
    bool flag2 = teamUnit.HasFlag(TeamStateFlag.Fire);
    if (!flag2 && !flag1)
      return this.cameraSensitive;
    if (flag2 && !flag1)
      return this.cameraSensitiveFire;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if ((character != null ? (character.WeaponIsSniper ? 1 : 0) : 0) == 0)
      return !flag2 ? this.cameraSensitiveFocus : this.cameraSensitiveFireFocus;
    float attrValue = character.GetAttrValue(AttributeType.OpticalMagnification, AttributeStateType.Final, false);
    if ((double) attrValue <= 3.0)
    {
      if ((double) attrValue != 2.5)
      {
        if ((double) attrValue == 3.0)
          return !flag2 ? this.cameraSensitiveSniperFocus3 : this.cameraSensitiveSniperFireFocus3;
      }
      else
        return !flag2 ? this.cameraSensitiveSniperFocus2half : this.cameraSensitiveSniperFireFocus2half;
    }
    else if ((double) attrValue != 4.0)
    {
      if ((double) attrValue == 6.0)
        return !flag2 ? this.cameraSensitiveSniperFocus6 : this.cameraSensitiveSniperFireFocus6;
    }
    else
      return !flag2 ? this.cameraSensitiveSniperFocus4 : this.cameraSensitiveSniperFireFocus4;
    LogManager.LogError($"@策划 CameraManager：未实现倍镜类型 {attrValue}倍镜, weaponID{character.WeaponID}");
    return !flag2 ? this.cameraSensitiveSniperFocus4 : this.cameraSensitiveSniperFireFocus4;
  }

  public bool CameraIsBase()
  {
    return (bool) (UnityEngine.Object) this._stackCamerUniversal && this._stackCamerUniversal.gameObject.activeInHierarchy && this._stackCamerUniversal.renderType == CameraRenderType.Base;
  }

  public static bool EnterBattleCameraMode()
  {
    Singleton<UICameraManager>.GetInstance().EnterBattle();
    UniversalAdditionalCameraData additionalCameraData = Singleton<CameraManager>.instance._stackCamerUniversal;
    if (!(bool) (UnityEngine.Object) additionalCameraData && (UnityEngine.Object) UnityEngine.Camera.main != (UnityEngine.Object) null)
      additionalCameraData = UnityEngine.Camera.main.GetComponent<UniversalAdditionalCameraData>();
    if ((UnityEngine.Object) additionalCameraData == (UnityEngine.Object) null)
    {
      LogManager.LogError("Dont Find  MainCamera");
      return false;
    }
    additionalCameraData.renderType = CameraRenderType.Base;
    List<UnityEngine.Camera> cameraStack = additionalCameraData.cameraStack;
    if ((bool) (UnityEngine.Object) Singleton<UICameraManager>.instance.comicCamera && !cameraStack.Contains(Singleton<UICameraManager>.instance.comicCamera))
      additionalCameraData.cameraStack.Add(Singleton<UICameraManager>.instance.comicCamera);
    if (!cameraStack.Contains(Singleton<UICameraManager>.instance.d3Camera))
      additionalCameraData.cameraStack.Add(Singleton<UICameraManager>.instance.d3Camera);
    if (!cameraStack.Contains(Singleton<UICameraManager>.instance.uiCamera))
      additionalCameraData.cameraStack.Add(Singleton<UICameraManager>.instance.uiCamera);
    return true;
  }

  public void SetCameraPostEnable(bool enable)
  {
    if ((UnityEngine.Object) this._MainCamera == (UnityEngine.Object) null)
      return;
    UniversalAdditionalCameraData component = this._MainCamera.transform.GetComponent<UniversalAdditionalCameraData>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "PostProcessVolume component not found on main camera.");
    else
      component.renderPostProcessing = enable;
  }

  private void UpdateAxisConfig()
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null)
      return;
    CF2Input.activeRig.GetAxisConfig("Mouse X").scale = this.playerRotateRatio.x * this.programRotateRatio.x * this.aimAssistRotateRatio.x;
    CF2Input.activeRig.GetAxisConfig("Mouse Y").scale = this.playerRotateRatio.y * this.programRotateRatio.y * this.aimAssistRotateRatio.y;
  }

  public void RegisterVirtualCamera(CinemachineRegister virtualCamera)
  {
    if (this.virtualCameraDic == null)
      return;
    int index = virtualCamera.index;
    if (!this.virtualCameraDic.ContainsKey(index))
    {
      CinemachineVirtualCamera component = virtualCamera.GetComponent<CinemachineVirtualCamera>();
      this.virtualCameraDic.Add(index, component);
      ((Behaviour) component).enabled = false;
    }
    else
      LogManager.LogError($"虚拟相机{virtualCamera.name}和{((UnityEngine.Object) this.virtualCameraDic[index]).name}的编号{index}配置重复");
  }

  public bool TryGetVirtualCamera(int index, out CinemachineVirtualCamera virtualCamera)
  {
    virtualCamera = (CinemachineVirtualCamera) null;
    if (this.virtualCameraDic == null || !this.virtualCameraDic.TryGetValue(index, out virtualCamera))
      return false;
    ((CinemachineVirtualCameraBase) virtualCamera).m_Priority = 0;
    ((Behaviour) virtualCamera).enabled = true;
    return true;
  }

  public void HideVirtualCamera(int index)
  {
    CinemachineVirtualCamera cinemachineVirtualCamera;
    if (this.virtualCameraDic == null || !this.virtualCameraDic.TryGetValue(index, out cinemachineVirtualCamera))
      return;
    ((Behaviour) cinemachineVirtualCamera).enabled = false;
  }

  public CinemachineVirtualCamera GetCopyVirtualCamera()
  {
    if (!(bool) (UnityEngine.Object) this.copyVirtualCamera)
    {
      this.copyVirtualCamera = new GameObject("CopyVirtualCamera").AddComponent<CinemachineVirtualCamera>();
      this.copyVirtualCamera.AddCinemachineComponent<CinemachineHardLookAt>();
    }
    Transform transform = this.MainCamera.transform;
    ((Component) this.copyVirtualCamera).transform.SetPositionAndRotation(transform.position, transform.rotation);
    ((Component) this.copyVirtualCamera).transform.localScale = transform.localScale;
    this.copyVirtualCamera.m_Lens = LensSettings.FromCamera(this.MainCamera);
    ((CinemachineVirtualCameraBase) this.copyVirtualCamera).m_Priority = 0;
    ((Behaviour) this.copyVirtualCamera).enabled = true;
    return this.copyVirtualCamera;
  }

  public void SetNearClipPlane(float i)
  {
    if ((UnityEngine.Object) this.MainCamera == (UnityEngine.Object) null)
      return;
    this.MainCamera.nearClipPlane = i;
  }

  public void HideCopyAsVirtualCamera()
  {
    if (!(bool) (UnityEngine.Object) this.copyVirtualCamera)
      return;
    ((Behaviour) this.copyVirtualCamera).enabled = false;
  }

  public static void CameraShake(int shakeID)
  {
    if (shakeID == 0)
      return;
    CameraManager.CameraShake(AssetPathUtility.GetCameraShakeFullPath(shakeID));
  }

  public static void CameraShake(string resPath)
  {
    CameraShakeAsset shakeData = Singleton<CameraManager>.GetInstance().GetShakeData(resPath);
    if ((UnityEngine.Object) shakeData != (UnityEngine.Object) null)
      CameraManager._Shake(shakeData);
    else
      ResourceManager.LoadScriptObject<CameraShakeAsset>(resPath, (CallBack<CameraShakeAsset>) (assetConfig =>
      {
        Singleton<CameraManager>.GetInstance().AddShakeData(resPath, assetConfig);
        CameraManager._Shake(assetConfig);
      }));
  }

  private static void _Shake(CameraShakeAsset data)
  {
    CameraShakeInstance cameraShakeInstance = Singleton<CameraManager>.instance.CameraController.ShakeOnce(data._magnitude, data._roughness, data._fadeIn, data._fadeOut);
    if (cameraShakeInstance == null)
      return;
    cameraShakeInstance.PositionInfluence = data._positional;
    cameraShakeInstance.RotationInfluence = data._rotational;
  }

  public static void CameraShake(int resID, float magnitude)
  {
    string resPath = AssetPathUtility.GetCameraShakeFullPath(resID);
    CameraShakeAsset shakeData = Singleton<CameraManager>.GetInstance().GetShakeData(resPath);
    if ((UnityEngine.Object) shakeData != (UnityEngine.Object) null)
      CameraManager._shakeWithMagnitude(magnitude, shakeData);
    else
      ResourceManager.LoadScriptObject<CameraShakeAsset>(resPath, (CallBack<CameraShakeAsset>) (assetConfig =>
      {
        Singleton<CameraManager>.GetInstance().AddShakeData(resPath, assetConfig);
        CameraManager._shakeWithMagnitude(magnitude, assetConfig);
      }));
  }

  private static void _shakeWithMagnitude(float magnitude, CameraShakeAsset assetConfig)
  {
    if ((double) magnitude == 0.0)
      magnitude = assetConfig._magnitude;
    if ((double) assetConfig.sustainTime == 0.0)
    {
      CameraShakeInstance cameraShakeInstance = Singleton<CameraManager>.instance.CameraController.ShakeOnce(magnitude, assetConfig._roughness, assetConfig._fadeIn, assetConfig._fadeOut);
      if (cameraShakeInstance == null)
        return;
      cameraShakeInstance.PositionInfluence = assetConfig._positional;
      cameraShakeInstance.RotationInfluence = assetConfig._rotational;
    }
    else
    {
      CameraShakeInstance cameraShakeInstance = Singleton<CameraManager>.instance.CameraController.ShakeOnce(magnitude, assetConfig._roughness, assetConfig._fadeIn, assetConfig._fadeOut, assetConfig.sustainTime);
      if (cameraShakeInstance == null)
        return;
      cameraShakeInstance.PositionInfluence = assetConfig._positional;
      cameraShakeInstance.RotationInfluence = assetConfig._rotational;
    }
  }

  public bool TryGetAimAssistTarget(Vector3 cameraPos, ref Vector3 dir, ref GameObject aimTarget)
  {
    if (!((UnityEngine.Object) this.AimAssist != (UnityEngine.Object) null) || !this.AimAssist.HasSmartAdsorbTarget())
      return false;
    Transform smartAdsorbTarget = this.AimAssist.GetSmartAdsorbTarget();
    aimTarget = smartAdsorbTarget.gameObject;
    dir = smartAdsorbTarget.position - cameraPos;
    return true;
  }

  public bool AimAssistEnable(CharacterUnit characterUnit)
  {
    return (UnityEngine.Object) this.AimAssist != (UnityEngine.Object) null && (double) characterUnit.GetAttrValue(AttributeType.AARange, AttributeStateType.Final, false) != 0.0 && this.AimAssist.SmartAimAssistEnable();
  }
}
