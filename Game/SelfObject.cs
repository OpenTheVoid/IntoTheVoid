// Decompiled with JetBrains decompiler
// Type: SelfObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using CODEROR.Scripts.Battle.Component;
using ControlFreak2;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.Utility.Builders;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class SelfObject : CharacterObject
{
  private Opsive.UltimateCharacterController.Camera.CameraController _camera;
  private float timer;
  private CoroutineHandle handle;
  private GameEventWeaponReloadUIBase reloadUIEvent;
  private GameEventWeaponStateUI stateUIEvent;
  private List<GameSettingManager.GameSettingFieldObserver> observers;
  private bool _autoFire;
  private bool _autoFireFlag;
  private bool _focusAutoFireFlag;
  private bool _sniperFocusAutoFireFlag;
  private bool _chargeShootAutoFireFlag;
  private int index;
  private bool fire;
  private CameraOffsetType curCameraType = CameraOffsetType.Walk;
  private float _autoFireLifeTimer;
  private GameObject _targetObj;

  public bool autoExitFocus { private set; get; }

  public bool clickFocus { private set; get; }

  public ClickFocusMobileType m_ClickFocusMobileType { private set; get; }

  public SelfUnit beUnit
  {
    get => (SelfUnit) base.beUnit;
    set => base.beUnit = (CharacterUnit) value;
  }

  public override void OnLoadAsset(CharacterAsset asset)
  {
    base.OnLoadAsset(asset);
    if (!(this._camera.ActiveViewType is ThirdPerson activeViewType))
      return;
    activeViewType.AnchorPositionSmoothTime = 0.0f;
    activeViewType.CollisionRadius = this.ObjectConfig.CollisionRadius;
    activeViewType.CollisionAnchorOffset = this.ObjectConfig.CollisionAnchorOffset;
  }

  protected override void BindBeUnit(object userData)
  {
    this.beUnit = userData as SelfUnit;
    if (this.beUnit == null)
      return;
    this.beUnit.beObject = this;
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this._camera = Singleton<CameraManager>.instance.MainCamera.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>();
  }

  protected internal override void OnShow(object userData)
  {
    base.OnShow(userData);
    this.RefreshCamera();
    this.UpdateCameraRunOrWalk();
    Singleton<GameSettingManager>.instance.ChangeFrameID(this.beUnit.frameID);
  }

  protected override void RefreshBeObject()
  {
    base.RefreshBeObject();
    this.AddSupportWheelAbility();
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    base.OnUpdate(elapseSeconds, realElapseSeconds);
    this.UpdateStartFire();
    Singleton<CharacterManager>.instance.lockTargetData?.FindTargets(realElapseSeconds);
  }

  protected override void InternalSetVisible(bool visible)
  {
    base.InternalSetVisible(visible);
    if (visible)
      return;
    this.StopAutoFire();
  }

  public void RefreshCamera()
  {
    this._camera.Reset = false;
    if (this.beUnit.UpdateCurrent)
      this._camera.Character = this.gameObject;
    ((CinemachineVirtualCameraBase) Singleton<CameraManager>.instance.GetCopyVirtualCamera()).LookAt = this.transform;
    Singleton<CameraManager>.instance.HideCopyAsVirtualCamera();
  }

  protected override void InitEventListener()
  {
    base.InitEventListener();
    if (this.observers == null)
      this.observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 39, (Action<object>) (value => this._autoFireFlag = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 41, (Action<object>) (value => this._focusAutoFireFlag = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 42, (Action<object>) (value => this._sniperFocusAutoFireFlag = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 34, (Action<object>) (value => this.autoExitFocus = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 33, (Action<object>) (value => this.clickFocus = (bool) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 37, (Action<object>) (value => this.m_ClickFocusMobileType = (ClickFocusMobileType) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 43, (Action<object>) (value => this._chargeShootAutoFireFlag = (bool) value)));
  }

  protected override void RmvEventListener()
  {
    base.RmvEventListener();
    if (this.observers == null)
      return;
    foreach (GameSettingManager.GameSettingFieldObserver observer in this.observers)
      observer?.Release();
    IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.observers);
    this.observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
  }

  protected override async UniTaskVoid LoadAsset()
  {
    SelfObject selfObject = this;
    CharacterAccessoryData characterAccessoryData = selfObject.beUnit.characterAccessoryData;
    if ((characterAccessoryData != null ? (characterAccessoryData.ResetCharacterAccessoryCtrl() ? 1 : 0) : 0) == 0)
      selfObject.SetPhysicsRootState(true);
    await selfObject.LoadWeaponAsset();
    await selfObject.LoadCharacterAsset();
    if (selfObject.beUnit.UpdateCurrent)
      selfObject.InitAimData();
    if (!selfObject.CanAutoLoadWeapon())
      return;
    selfObject.SetWeaponPrefab();
  }

  protected override async UniTaskVoid ReloadWeaponAssetAsync()
  {
    SelfObject selfObject = this;
    if (string.IsNullOrEmpty(selfObject.WeaponAssetPath))
      return;
    WeaponAsset weaponAsset = await ResourceManager.LoadAssetsAsync<WeaponAsset>(selfObject.WeaponAssetPath);
    selfObject._weaponAssetConfig = weaponAsset;
    selfObject.InitAimData();
  }

  public override void SetAnimatorMonitorLayer(AnimatorMonitor.LayerState layerState)
  {
    base.SetAnimatorMonitorLayer(layerState);
    if (!this.Visible)
      return;
    this.OnCameraChange(this.curCameraType);
  }

  public void ResetNormalCamera()
  {
    this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.Focus : (this._freeRunAbility.IsActive ? CameraOffsetType.Run : CameraOffsetType.Walk));
  }

  public void ResetRunOrWalkCamera(CameraOffsetType type)
  {
    this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.Focus : type);
  }

  public void UpdateCameraRunOrWalk()
  {
    if (this.FocusStateAbility == null || !this.Visible)
      return;
    this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.Focus : (this._freeRunAbility.IsActive ? CameraOffsetType.Run : CameraOffsetType.Walk));
  }

  public void UpdateCameraRunJumpOrWalkJump()
  {
    if (LevelManager.InCity)
      this.OnCameraChange(CameraOffsetType.CityJump);
    else if (this.Animator.m_LayerState == AnimatorMonitor.LayerState.Flight)
      this.OnCameraChange(CameraOffsetType.FlightJump);
    else if (this.Animator.m_LayerState == AnimatorMonitor.LayerState.Rider)
    {
      this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.RiderFocusJump : CameraOffsetType.RiderJump);
    }
    else
    {
      if (this.FocusStateAbility == null)
        return;
      this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.FocusJump : (this._freeRunAbility.IsActive ? CameraOffsetType.RunJump : CameraOffsetType.WalkJump));
    }
  }

  public void UpdateCameraRunFallOrWalkFall()
  {
    if (LevelManager.InCity)
      this.OnCameraChange(CameraOffsetType.CityFall);
    else if (this.Animator.m_LayerState == AnimatorMonitor.LayerState.Flight)
      this.OnCameraChange(CameraOffsetType.FlightFall);
    else if (this.Animator.m_LayerState == AnimatorMonitor.LayerState.Rider)
    {
      this.OnCameraChange(this.FocusStateAbility.IsEffect ? CameraOffsetType.RiderFocusFall : CameraOffsetType.RiderFall);
    }
    else
    {
      Opsive.UltimateCharacterController.Character.Abilities.FocusState focusStateAbility = this.FocusStateAbility;
      bool flag1 = focusStateAbility != null && focusStateAbility.IsEffect;
      FreeRun freeRunAbility = this._freeRunAbility;
      bool flag2 = freeRunAbility != null && freeRunAbility.IsActive;
      this.OnCameraChange(flag1 ? CameraOffsetType.FocusFall : (flag2 ? CameraOffsetType.RunFall : CameraOffsetType.WalkFall));
    }
  }

  public void OnCameraChange(CameraOffsetType cameraType)
  {
    this.curCameraType = cameraType;
    if (cameraType == CameraOffsetType.Walk || cameraType == CameraOffsetType.Run)
    {
      if (LevelManager.InCity)
      {
        cameraType = CameraOffsetType.CityWalk;
      }
      else
      {
        CameraOffsetType cameraOffsetType;
        switch (this.Animator.m_LayerState)
        {
          case AnimatorMonitor.LayerState.Rider:
            cameraOffsetType = this.FocusStateAbility.IsEffect ? CameraOffsetType.RiderFocusWalk : CameraOffsetType.RiderWalk;
            break;
          case AnimatorMonitor.LayerState.Flight:
            cameraOffsetType = CameraOffsetType.FlightWalk;
            break;
          default:
            cameraOffsetType = cameraType;
            break;
        }
        cameraType = cameraOffsetType;
      }
    }
    if (this.Animator.m_LayerState == AnimatorMonitor.LayerState.Rider)
    {
      switch (cameraType)
      {
        case CameraOffsetType.Focus:
          cameraType = CameraOffsetType.RiderFocusWalk;
          break;
        case CameraOffsetType.FocusJump:
          cameraType = CameraOffsetType.RiderFocusJump;
          break;
        case CameraOffsetType.FocusFall:
          cameraType = CameraOffsetType.RiderFocusFall;
          break;
      }
    }
    if (!this.beUnit.UpdateCurrent)
      return;
    int attrValue = (int) this.beUnit.GetAttrValue(AttributeType.CurGear, AttributeStateType.Final, false);
    int cameraDataIndex;
    if (!this.TryGetCameraOffsetIndex(cameraType, out cameraDataIndex, attrValue))
      return;
    Singleton<CameraManager>.instance.CameraAnimationByIndex(cameraDataIndex, cameraType);
  }

  public void CameraAddPositionForce(Vector3 force)
  {
    Vector3 force1 = this._camera.transform.InverseTransformDirection(force);
    if (this._camera.ActiveViewType is ThirdPerson activeViewType)
    {
      activeViewType.SecondaryPositionSpring.Value = force1;
      activeViewType.SecondaryPositionSpring.Stiffness = 0.5f;
      activeViewType.SecondaryPositionSpring.Damping = 0.8f;
    }
    this._camera.AddSecondaryPositionalForce(force1, 0.0f);
  }

  public void CameraSmooth(float duration, AnimationCurve animationCurve)
  {
    if (this.beUnit.IsNetworkedPlayer())
      return;
    ThirdPerson thirdPerson = this._camera.ActiveViewType as ThirdPerson;
    if (thirdPerson == null)
      return;
    this.timer = 0.0f;
    Timing.KillCoroutines(this.handle);
    this.handle = Timing.CallContinuously(duration, (Action) (() =>
    {
      this.timer += Time.deltaTime;
      thirdPerson.PositionSmoothing = animationCurve.Evaluate(this.timer);
    }));
  }

  public void CameraUseCachePosition(float timer)
  {
    if (this.beUnit.IsNetworkedPlayer())
      return;
    ThirdPerson thirdPerson = this._camera.ActiveViewType as ThirdPerson;
    if (thirdPerson == null)
      return;
    thirdPerson.UseCachePosition = true;
    Timing.CallDelayed(timer, (Action) (() => thirdPerson.UseCachePosition = false));
  }

  protected override bool InitCharacterLocomotion()
  {
    if (!base.InitCharacterLocomotion())
      return false;
    if (this._camera.ActiveViewType is Adventure activeViewType)
    {
      activeViewType.MinPitchLimit = this.ObjectConfig.MinPitchLimit;
      activeViewType.MaxPitchLimit = this.ObjectConfig.MaxPitchLimit;
      activeViewType.MinYawLimit = this.ObjectConfig.MinYawLimit;
      activeViewType.MaxYawLimit = this.ObjectConfig.MaxYawLimit;
    }
    return true;
  }

  public void InitAimData()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SelfUnit>("OnLoadWeaponAsset", this.beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnLoadWeaponAsset");
    Singleton<CameraManager>.instance.SetAimAssist((CharacterUnit) this.beUnit);
    if (LevelManager.InCity)
      return;
    this.WeaponStateUIEvent();
    this.WeaponReloadUIEvent();
  }

  private void WeaponStateUIEvent()
  {
    WeaponAsset weaponObjectAsset = this.weaponObjectAsset as WeaponAsset;
    if ((UnityEngine.Object) weaponObjectAsset == (UnityEngine.Object) null || !this.CanAddWeaponStateUIEvent(weaponObjectAsset))
      this.RemoveWeaponStateUIEvent();
    else if (this.stateUIEvent != null)
    {
      if (this.stateUIEvent.IsSame(weaponObjectAsset.weaponStateUIID))
        return;
      this.RemoveWeaponStateUIEvent();
      this.AddWeaponStateUIEvent();
    }
    else
      this.AddWeaponStateUIEvent();
  }

  private bool CanAddWeaponStateUIEvent(WeaponAsset weaponAsset)
  {
    return weaponAsset.weaponStateUIID > 0 && weaponAsset.isCreateNew && !LinqExtensions.IsNullOrEmpty<IEditorControlChildBase>((IList<IEditorControlChildBase>) weaponAsset.weaponStateControlArray);
  }

  private void AddWeaponStateUIEvent()
  {
    this.stateUIEvent = new GameEventWeaponStateUI();
    GameEventManager.AddGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.stateUIEvent);
  }

  private void RemoveWeaponStateUIEvent()
  {
    if (this.stateUIEvent == null)
      return;
    GameEventManager.RemoveGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.stateUIEvent);
    this.stateUIEvent = (GameEventWeaponStateUI) null;
  }

  private void WeaponReloadUIEvent()
  {
    WeaponAsset weaponObjectAsset = this.weaponObjectAsset as WeaponAsset;
    if ((UnityEngine.Object) weaponObjectAsset == (UnityEngine.Object) null || !this.CanAddWeaponReloadUIEvent((CharacterUnit) this.beUnit))
      this.RemoveWeaponReloadUIEvent();
    else if (this.reloadUIEvent != null)
    {
      if (this.reloadUIEvent.IsSame(this.beUnit.weaponSht.ReloadUI, weaponObjectAsset.weaponReloadType))
        return;
      this.RemoveWeaponReloadUIEvent();
      this.AddWeaponReloadUIEvent(weaponObjectAsset);
    }
    else
      this.AddWeaponReloadUIEvent(weaponObjectAsset);
  }

  private bool CanAddWeaponReloadUIEvent(CharacterUnit characterUnit)
  {
    return characterUnit?.weaponSht != null && characterUnit.weaponSht.ReloadUI > 0;
  }

  private void AddWeaponReloadUIEvent(WeaponAsset weaponAsset)
  {
    if (!this.TryNewWeaponReloadUIEvent(weaponAsset.weaponReloadType, out this.reloadUIEvent))
      return;
    GameEventManager.AddGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.reloadUIEvent);
  }

  private void RemoveWeaponReloadUIEvent()
  {
    if (this.reloadUIEvent == null)
      return;
    GameEventManager.RemoveGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.reloadUIEvent);
    this.reloadUIEvent = (GameEventWeaponReloadUIBase) null;
  }

  private bool TryNewWeaponReloadUIEvent(
    ReloadType reloadType,
    out GameEventWeaponReloadUIBase reloadEvent)
  {
    switch (reloadType)
    {
      case ReloadType.Null:
      case ReloadType.BarTime:
        reloadEvent = (GameEventWeaponReloadUIBase) new GameEventWeaponReloadBarTime();
        return true;
      case ReloadType.CellTime:
        reloadEvent = (GameEventWeaponReloadUIBase) new GameEventWeaponReloadCellTime();
        return true;
      case ReloadType.CellCur:
        reloadEvent = (GameEventWeaponReloadUIBase) new GameEventWeaponReloadCellCur();
        return true;
      default:
        LogManager.LogError($"未实现类型,{reloadType}");
        reloadEvent = (GameEventWeaponReloadUIBase) null;
        return false;
    }
  }

  protected override void OnHitAnimator(DamageProcessInfo damageProcessInfo)
  {
    base.OnHitAnimator(damageProcessInfo);
    int num = this.Animator.HasFlag(AnimatorMonitor.AnimatorState.InCombat) ? 1 : 0;
    float damageValue = damageProcessInfo.damage;
    if (num == 0)
      return;
    string resPath = AssetPathUtility.GetCameraShakeFullPath(61240057);
    CameraShakeAsset shakeData = Singleton<CameraManager>.GetInstance().GetShakeData(resPath);
    if ((UnityEngine.Object) shakeData != (UnityEngine.Object) null)
      this.CameraShake(damageValue, shakeData);
    else
      ResourceManager.LoadScriptObject<CameraShakeAsset>(resPath, (CallBack<CameraShakeAsset>) (cameraShakeAsset =>
      {
        Singleton<CameraManager>.GetInstance().AddShakeData(resPath, cameraShakeAsset);
        this.CameraShake(damageValue, cameraShakeAsset);
      }));
  }

  private void CameraShake(float damageValue, CameraShakeAsset assetConfig)
  {
    float magnitude = Math.Clamp((float) ((double) damageValue / (double) this.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false) / 0.070000000298023224), 0.0f, 1f);
    CameraShakeInstance cameraShakeInstance = Singleton<CameraManager>.GetInstance().CameraController.ShakeOnce(magnitude, assetConfig._roughness, assetConfig._fadeIn, assetConfig._fadeOut);
    if (cameraShakeInstance == null)
      return;
    cameraShakeInstance.PositionInfluence = assetConfig._positional;
    cameraShakeInstance.RotationInfluence = assetConfig._rotational;
  }

  public void BeginDialogue()
  {
    this.SetAimIKActive(false);
    this.CharacterLocomotion.LockX = true;
    this.CharacterLocomotion.LockZ = true;
    this.CharacterLocomotion.LockXAxis = true;
    this.CharacterLocomotion.LockYAxis = true;
    this.CharacterLocomotion.LockZAxis = true;
    KinematicObjectManager.SetCharacterMovementInput(0, 0.0f, 0.0f);
    this.AnimatorMonitor.SetForwardMovementParameter(0.0f, 1f, 0.0f);
    this.AnimatorMonitor.SetHorizontalMovementParameter(0.0f, 1f, 0.0f);
    this.CharacterLocomotion.InputVector = Vector2.zero;
    this.CharacterLocomotion.RawInputVector = Vector2.zero;
    this.CharacterLocomotion.Moving = false;
    if (!LevelManager.InCity)
      return;
    this.SetAnimatorIdle();
  }

  public void StopDialogue()
  {
    this.SetAimIKActive(true);
    this.CharacterLocomotion.LockX = false;
    this.CharacterLocomotion.LockZ = false;
    this.CharacterLocomotion.LockXAxis = false;
    this.CharacterLocomotion.LockYAxis = false;
    this.CharacterLocomotion.LockZAxis = false;
    this.AnimatorMonitor.IKTarget = AnimatorMonitor.IKTargetType.None;
    KinematicObjectManager.SetCharacterMovementInput(0, 0.0f, 0.0f);
    if (!LevelManager.InCity)
      return;
    this.AnimatorMonitor.SetPose1(true);
  }

  protected override void AddFlyDown()
  {
    base.AddFlyDown();
    GameObject btnUI;
    if (this._flyDown == null || !Singleton<SkillUIManager>.GetInstance().TryGetBtnObjBySkillIndex(SkillIndex.Skill_Slide, out btnUI))
      return;
    TouchButton component = btnUI.GetComponent<TouchButton>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !((UnityEngine.Object) component.rig != (UnityEngine.Object) null) || component.rig.axes == null)
      return;
    InputRig.AxisConfig axisConfig = component.rig.axes.Add("FlyDown", InputRig.AxisType.Digital, true);
    axisConfig.keyboardPositive = SkillConfig.GetMainKeyCodeBySkillIndex(SkillIndex.Skill_Slide);
    axisConfig.keyboardPositiveAlt0 = SkillConfig.GetSubKeyCodeBySkillIndex(SkillIndex.Skill_Slide);
    component.pressBinding.ReplaceOrAddTarget(0, "FlyDown", false);
  }

  public void SetTargetEnemy(BeUnit targetUnit, GameObject hitGameObject = null)
  {
    this.m_TargetUnit = targetUnit;
    GameObject gameObject = (UnityEngine.Object) hitGameObject != (UnityEngine.Object) null ? hitGameObject : targetUnit?.beObject.GetPointGameObject(TPSData.PointType.fixedChest);
    this.Target = gameObject;
    this.TrySetAimIKTarget(gameObject);
    if (!this.CanAutoFire(targetUnit))
      return;
    this.RefreshAutoFire(gameObject, targetUnit);
  }

  private bool CanAutoFire(BeUnit targetUnit)
  {
    bool isEffect = this.FocusStateAbility.IsEffect;
    int num = this._autoFireFlag ? 1 : 0;
    bool flag1 = this.beUnit.WeaponIsSniper ? this._sniperFocusAutoFireFlag : this._focusAutoFireFlag;
    bool flag2 = (UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null || (isEffect ? this.ObjectConfig.SupportFocusStateAutoFire : this.ObjectConfig.SupportAutoFire);
    bool flag3 = this.beUnit.CanAutoFire();
    bool flag4 = targetUnit == null || targetUnit.CanBeAutoFire();
    return ((num == 0 ? 0 : (!isEffect | flag1 ? 1 : 0)) & (flag2 ? 1 : 0) & (flag3 ? 1 : 0) & (flag4 ? 1 : 0)) != 0;
  }

  private void RefreshAutoFire(GameObject targetObj, BeUnit targetUnit)
  {
    if (!(bool) (UnityEngine.Object) targetObj || (1 << targetUnit.beObject.gameObject.layer & (int) TargetingConstants.LOCK_TARGET_LAYERS) == 0)
      return;
    if (this.beUnit.weaponSht.FireMode != FireMode.ChargeShot)
      this.beUnit.TryStartSkillAbility(SkillIndex.Skill_N);
    this.beUnit.AddState(StateFlag.AutoFire);
    this._autoFire = true;
    this._autoFireLifeTimer = 0.35f;
    this._targetObj = targetObj;
  }

  private void TrySetAimIKTarget(GameObject ikObj)
  {
    if (!(bool) (UnityEngine.Object) this.AnimStateController)
      return;
    this.AnimStateController.SetIKAimTarget((UnityEngine.Object) ikObj == (UnityEngine.Object) null ? (Transform) null : ikObj.transform);
  }

  public void UpdateStartFire()
  {
    if (!this._autoFire)
      return;
    this._autoFireLifeTimer -= Timing.DeltaTime;
    if ((double) this._autoFireLifeTimer <= 0.0)
    {
      SelfUnit beUnit = this.beUnit;
      if (beUnit != null)
        beUnit.RemoveState(StateFlag.AutoFire);
      this._autoFire = false;
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this._targetObj)
        return;
      this.TryFire();
    }
  }

  public void TryFire()
  {
    if (this.beUnit.HasState(StateFlag.UnArm))
      return;
    SkillAbility skillAbility = this.beUnit.GetSkillAbility(SkillIndex.Skill_N);
    if (skillAbility == null)
      return;
    if (this.beUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
      skillAbility.SkillCanReceiveMultipleStart = false;
    if (this._chargeShootAutoFireFlag && this.beUnit.weaponSht.FireMode == FireMode.ChargeShot)
      CF2Input.activeRig?.TriggerButtonByEnum(InputRig.NamedConfigEnum.Skill_N);
    else
      skillAbility.StartAbility();
    if (this.beUnit.ExcelID != Singleton<TeamManager>.instance.MechaID)
      return;
    skillAbility.SkillCanReceiveMultipleStart = true;
  }

  private void StopAutoFire() => this._autoFire = false;

  public override void TryExitFocusBySkill()
  {
    if (!this.clickFocus || !this.autoExitFocus)
      return;
    this.CharacterLocomotion.TryStopAbility((Ability) this.FocusStateAbility, true);
  }

  private void AddSupportWheelAbility()
  {
    if (this.SupportWheelAbility != null)
      return;
    SupportWheel supportWheel;
    this.SupportWheelAbility = supportWheel = this.CharacterLocomotion.GetAbility<SupportWheel>() ?? (SupportWheel) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (SupportWheel));
  }
}
