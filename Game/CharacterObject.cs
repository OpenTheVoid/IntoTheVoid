// Decompiled with JetBrains decompiler
// Type: CharacterObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using ControlFreak2;
using GameFramework;
using MagicaCloth2;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Integrations.ControlFreak;
using Opsive.UltimateCharacterController.ThirdPersonController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility.Builders;
using RootMotion.FinalIK;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using TrailsFX;
using UniRx.Async;
using Unity.Mathematics;
using UnityEngine;

using TeamManager = TPS.RunTime.TeamManager;

#nullable disable
public class CharacterObject : BeObject, IAxisOfRotUnitPoint, IBeObjectConfig<CharacterAsset>
{
  private const string BTREE_PLAYER_VARIABLE = "_Player";
  private AimIK _aimIK;
  private WheelPoseController _wheelPoseController;
  private float _attrExternalForceAirDamping;
  private AxisOfRotPointCtrl _axisOfRotPointCtrl;
  private BlockState _block;
  private float _bodyTileNormalSpeed;
  private float _bodyTileNormalTiltSensitivity;
  private CapsuleColliderPositioner _capsuleCollider;
  private CharacterAsset _charaAsset;
  private GetCapsulePos _compGetCapsulePos;
  private ControlFreakInput _controlFreakInput;
  private DashRun _dashRun;
  private JumpFly _jumpFly;
  protected FlyDown _flyDown;
  private DialogState _dialog;
  private FallRespawn _fallRespawn;
  private CharacterFootEffects _footstep;
  protected FreeRun _freeRunAbility;
  private int _lastWeaponID;
  private float _localScale;
  private bool _needUpdateCharacter;
  private string _oldCharacterPath;
  private string _oldWeaponPath;
  private SpeedChange _speedChange;
  protected WeaponAsset _weaponAssetConfig;
  private List<Transform> _weaponObjs;
  private float blendTime;
  private bool BodyTiltChange;
  protected bool BodyTiltGlobalActive = true;
  private float deltaTime;
  private EffectData[] runningEffect;
  private bool stillTryStartReload;
  private float targetTiltSpeed;
  private float targetWeight;
  private List<CommonEntityData> weaponDataList;
  private bool hadAddEventListener;
  private GameEventSuitsStateUI suitsStateUIEvent;
  private CameraOffsetType _pendingCameraOffsetType;
  private int _pendingCameraGear;
  private PriorityFloat m_GravityData;
  private List<GameObject> weaponEffects;
  private float reloadTimer;
  private const float RELOAD_INTERVAL = 0.1f;
  private bool _lockLayer;

  public GetCapsulePos compGetCapsulePos => this._compGetCapsulePos;

  public Opsive.UltimateCharacterController.Character.Abilities.FocusState FocusStateAbility { get; private set; }

  public FocusGear FocusGearAbility { get; private set; }

  public SupportWheel SupportWheelAbility { get; protected set; }

  public Opsive.UltimateCharacterController.Character.Abilities.CameraZoom CameraZoomAbility { get; private set; }

  protected string WeaponAssetPath => AssetPathUtility.GetWeaponAssetPath(this.beUnit.WeaponID);

  public bool lockRunning { get; set; }

  public CharacterUnit beUnit
  {
    get => (CharacterUnit) base.beUnit;
    set => base.beUnit = (BeUnit) value;
  }

  public bool AimIKEnabled => (UnityEngine.Object) this._aimIK != (UnityEngine.Object) null && this._aimIK.enabled;

  public bool BodyIKEnable => (UnityEngine.Object) this.BodyIK != (UnityEngine.Object) null && this.BodyIK.enabled;

  public CharacterSkinRendererGroup skinRenderGroup
  {
    get => base.skinRenderGroup as CharacterSkinRendererGroup;
  }

  public override ScriptableObject objectAsset => (ScriptableObject) this.ObjectConfig;

  public ScriptableObject weaponObjectAsset => (ScriptableObject) this._weaponAssetConfig;

  public UltimateCharacterLocomotion CharacterLocomotion { get; private set; }

  public UltimateCharacterLocomotionHandler CharacterLocomotionHandler { get; private set; }

  public PlayerInput PlayerInput { get; private set; }

  public MagicaCloth[] magicaCloth { get; private set; }

  public bool IsMoving { get; private set; }

  public bool IsOnGround
  {
    get
    {
      UltimateCharacterLocomotion characterLocomotion = this.CharacterLocomotion;
      return characterLocomotion == null || characterLocomotion.Grounded;
    }
  }

  private BodyTilt BodyTilt { get; set; }

  public Vector3 HitPos { get; private set; }

  public string AssetPath => AssetPathUtility.GetCharacterAssetPath(this.beUnit.ExcelID);

  public CharacterAsset ObjectConfig { get; set; }

  public CharacterAccessoryData characterAccessoryData { get; private set; }

  public virtual void OnLoadAsset(CharacterAsset asset)
  {
    CharacterUnit beUnit = this.beUnit;
    if (beUnit != null)
    {
      TPS.RunTime.CreateBeObjectSuccessCallback loadObjectCallBack = beUnit.SuccessLoadObjectCallBack;
      if (loadObjectCallBack != null)
        loadObjectCallBack((BeObject) this);
    }
    this.ObjectConfig = asset;
    if (!Mathf.Approximately(this._localScale, this.ObjectConfig.scale))
    {
      this._localScale = this.ObjectConfig.scale;
      this.SetLocalScale(this._localScale * this.transform.localScale);
    }
    this.InitCharacterLocomotion();
    this.InitFootStep();
    this.InitFreakInput();
    this.InitAxisOfRotPointCtrl();
    this.InitWidgetItems();
    this.InitGetCapsulePos();
    this.InitBodyTilt();
    this.AnimStateController.SetBrakeCd(this.ObjectConfig.RunBrakeCd);
    if (this._pendingCameraOffsetType != CameraOffsetType.None)
    {
      int cameraDataIndex;
      if (this.TryGetCameraOffsetIndex(this._pendingCameraOffsetType, out cameraDataIndex, this._pendingCameraGear) && cameraDataIndex != -1)
        Singleton<CameraManager>.instance.CameraAnimationByIndex(cameraDataIndex, this._pendingCameraOffsetType);
      this._pendingCameraOffsetType = CameraOffsetType.None;
      this._pendingCameraGear = 0;
    }
    if (this.beUnit == null)
      return;
    this.beUnit.SetAimSwitchTime(this.ObjectConfig.AimSwitchMoveTime);
    string frameAssetPath = AssetPathUtility.GetFrameAssetPath(this.beUnit.frameID);
    if (string.IsNullOrEmpty(frameAssetPath))
      return;
    ResourceManager.LoadAsset<FrameAsset>(frameAssetPath, (CallBack<FrameAsset>) (data =>
    {
      if (data.PreloadInput != null && (UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null)
      {
        foreach (SkillInputConfig skillInputConfig in data.PreloadInput)
        {
          GameSettingKeyboard.KeyboardSetData data1;
          if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(skillInputConfig.customKeyboardType, out data1))
            CF2Input.activeRig.PreAdd(skillInputConfig.inputName, data1.key1, data1.key2);
        }
      }
      if (LevelManager.InCity || !(this is SelfObject))
        return;
      this.SuitsStateUIEvent(data);
    }));
  }

  private void InitBodyTilt()
  {
    if (!(bool) (UnityEngine.Object) this.BodyTilt || !LevelManager.InCity)
      return;
    this.BodyTilt.weight = this.ObjectConfig.City_BodyTitleWeight;
  }

  private void InitGetCapsulePos()
  {
    this._compGetCapsulePos.ClipDist = this.ObjectConfig.ClipDist;
    this._compGetCapsulePos.ClipIntensity = this.ObjectConfig.ClipIntensity;
  }

  private void InitFreakInput() => this._controlFreakInput.LookMode = this.ObjectConfig.lookMode;

  private void InitAxisOfRotPointCtrl()
  {
    if (this._axisOfRotPointCtrl != null)
      return;
    this._axisOfRotPointCtrl = new AxisOfRotPointCtrl((IAxisOfRotUnitPoint) this);
  }

  private void InitFootStep()
  {
    if (!((UnityEngine.Object) this._footstep != (UnityEngine.Object) null))
      return;
    this._footstep.FootOffset = this.ObjectConfig.FootOffset;
    this._footstep.MoveDirectionFrameCount = this.ObjectConfig.MoveDirectionFrameCount;
  }

  protected override void StartAnim()
  {
    this.UpdateAnimatorFrameID(this.beUnit.frameSht.ID, this.beUnit.weaponSht.ID, this.beUnit.IsDefaultFrame(this.beUnit.frameSht.ID));
    base.StartAnim();
  }

  protected override bool CanChangeGameObjectActiveState(string objName, bool targetState)
  {
    if (!targetState || string.IsNullOrEmpty(objName))
      return true;
    int characterFrameSuitId = this.beUnit.GetCharacterFrameSuitID();
    List<int> hideSlots = IPool<int>.Get();
    List<string> hideNames = IPool<string>.Get();
    try
    {
      this.GetAccessoryConflictConfigs(characterFrameSuitId, ref hideSlots, ref hideNames);
      return this.CheckConflictData(objName, hideSlots, hideNames);
    }
    finally
    {
      IPool<int>.Release(hideSlots);
      IPool<string>.Release(hideNames);
    }
  }

  private bool CheckConflictData(string objName, List<int> hideSlots, List<string> hideNames)
  {
    if (!objName.StartsWith("Accessory"))
      return !hideNames.Contains(objName);
    int trailingNumber = StringNumberExtractor.ExtractTrailingNumber(objName);
    if (trailingNumber == -1)
    {
      LogManager.LogError("Failed to extract accessory number from object name: " + objName);
      return true;
    }
    return Singleton<CharacterManager>.instance.AreaIsCommonAccessory(trailingNumber) || !hideSlots.Contains(trailingNumber);
  }

  private void GetAccessoryConflictConfigs(
    int suitID,
    ref List<int> hideSlots,
    ref List<string> hideNames)
  {
    if (this.beUnit.helmetFrameCommonAccessorySht == null)
      return;
    Singleton<CharacterManager>.instance.GetCommonAccConflictConfigs(suitID, 10, ref hideSlots, ref hideNames);
  }

  public void UpdateAnimatorFrameID(int frameID, int weaponID, bool defaultFrame)
  {
    this.AnimatorMonitor.SetFrameID(frameID, defaultFrame);
    this.AnimatorMonitor.SetWeaponID(weaponID);
  }

  protected internal override void OnInit(object userData)
  {
    this.BindBeUnit(userData);
    if (this.beUnit == null)
      return;
    Action<CharacterObject> skeletonMeshEvent = this.beUnit.combineSkeletonMeshEvent;
    if (skeletonMeshEvent != null)
      skeletonMeshEvent(this);
    this.beUnit.combineSkeletonMeshEvent = (Action<CharacterObject>) null;
    base.OnInit(userData);
    this.lockRunning = false;
    this.InternalSetVisible(false);
    this.SetLayer(false);
    this.SetLockLayer(true);
    this.beUnit.combineSkeletonMeshEvent = (Action<CharacterObject>) null;
    this.beUnit.OnInit();
    ((Adventure) this.CharacterLocomotion.ActiveMovementType).SetAim(false);
    this.CharacterLocomotion.OnBeObjectInit();
  }

  protected virtual void BindBeUnit(object userData)
  {
    this.beUnit = userData as CharacterUnit;
    if (this.beUnit == null)
      return;
    this.beUnit.beObject = this;
  }

  protected internal override void InitSkinRendererGroup()
  {
    this.InitSkinRendererGroup<CharacterSkinRendererGroup>();
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this._wheelPoseController = this.GetComponent<WheelPoseController>();
    this.CharacterLocomotion = this.GetComponent<UltimateCharacterLocomotion>();
    this.CharacterLocomotionHandler = this.GetComponent<UltimateCharacterLocomotionHandler>();
    this.magicaCloth = this.GetComponentsInChildren<MagicaCloth>();
    this.PlayerInput = this.GetComponent<PlayerInput>();
    this.BodyTilt = this.GetComponent<BodyTilt>();
    if ((UnityEngine.Object) this.BodyTilt != (UnityEngine.Object) null)
    {
      this.BodyTilt.weight = 0.0f;
      this._bodyTileNormalTiltSensitivity = this.BodyTilt.tiltSensitivity;
      this._bodyTileNormalSpeed = this.BodyTilt.tiltSpeed;
    }
    this._capsuleCollider = this.CharacterLocomotion.GetComponentInChildren<CapsuleColliderPositioner>();
    this._controlFreakInput = this.gameObject.transform.GetComponent<ControlFreakInput>();
    this._footstep = this.gameObject.GetComponent<CharacterFootEffects>();
    this._aimIK = this.gameObject.GetComponent<AimIK>();
    if ((UnityEngine.Object) this.BodyIK != (UnityEngine.Object) null && (UnityEngine.Object) this.BodyTilt != (UnityEngine.Object) null)
      this.BodyTilt.ik = this.BodyIK;
    this._compGetCapsulePos = this.gameObject.GetComponent<GetCapsulePos>();
    if ((UnityEngine.Object) this._compGetCapsulePos == (UnityEngine.Object) null)
      this._compGetCapsulePos = this.gameObject.AddComponent<GetCapsulePos>();
    Transform transform1 = this.gameObject.transform.Find("ModelSlot");
    if ((bool) (UnityEngine.Object) transform1)
    {
      Transform transform2 = transform1.Find("Cloak");
      if ((bool) (UnityEngine.Object) transform2)
        transform2.gameObject.CustomActive(false);
    }
    this._compGetCapsulePos.RefreshRenderers();
    this._compGetCapsulePos.SetBeUnit((BeUnit) this.beUnit);
  }

  private void PreloadTrailEffect()
  {
    if (LevelManager.InCity)
      return;
    TrailEffect[] componentsInChildren = this.gameObject.GetComponentsInChildren<TrailEffect>();
    if (componentsInChildren == null)
      return;
    foreach (TrailEffect trailEffect in componentsInChildren)
      trailEffect.Preload();
  }

  protected internal override void OnShow(object userData)
  {
    this.InitAccessoryData();
    this.SetPhysicsRootState(false);
    base.OnShow(userData);
    this.InitEventListener();
    this.BindBeUnit(userData);
    this.Animator.ResetCullingMode();
    if (this.beUnit == null)
      return;
    this.OnObjectCreate();
    this.beUnit.OnCreate();
    this.OnShowAfter();
  }

  public void InitAccessoryData()
  {
    this.characterAccessoryData?.Release();
    this.characterAccessoryData = (CharacterAccessoryData) null;
    if (this.beUnit is TempMechaUnit || this.beUnit.AttrCharaID == Singleton<TeamManager>.instance.MechaID || this.beUnit.IsNetworkedMecha())
      return;
    this.characterAccessoryData = new CharacterAccessoryData(this.beUnit);
    this.characterAccessoryData.InitAccessory();
  }

  public void OnShowAfter()
  {
    this.SyncAttrToAbility();
    this.UpdateGlobalVariables();
    this.InternalSetVisible(true);
    this.ExecuteEvent();
  }

  private void UpdateGlobalVariables()
  {
    GlobalVariables.Instance.SetVariableValue("_Player", (object) this.gameObject);
  }

  private void ExecuteEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("OnCharaShow", this.beUnit);
    this.beUnit.OnShowCallBack((BeObject) this);
  }

  protected override void FindPoint()
  {
    this.BeObjectPoint = (BeObjectPoint) new CharacterPoint((BeObject) this);
    this.BeObjectPoint.FindPoint();
  }

  public void InitWidgetItems()
  {
    ((CharacterPoint) this.BeObjectPoint).InitWidgetItems(this.ObjectConfig);
  }

  protected override void RefreshBeObject()
  {
    base.RefreshBeObject();
    this._capsuleCollider.AdjustHeight = false;
    this.InitHitSkeleton();
    this.CharacterLocomotion.AlignToGravity = true;
    this.AddFreeRunAbility();
    this.AddDashRun();
    this.AddFallRespawnAbility();
    this.AddSpeedChangeAbility();
    this.AddFocusStateAbility();
    this.AddFocusGearAbility();
    this.AddInputControlAbility();
    this.AddDialog();
  }

  private void AddFocusStateAbility()
  {
    if (this.FocusStateAbility == null)
    {
      Opsive.UltimateCharacterController.Character.Abilities.FocusState focusState;
      this.FocusStateAbility = focusState = this.CharacterLocomotion.GetAbility<Opsive.UltimateCharacterController.Character.Abilities.FocusState>() ?? (Opsive.UltimateCharacterController.Character.Abilities.FocusState) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (Opsive.UltimateCharacterController.Character.Abilities.FocusState));
    }
    this.FocusStateAbility.Enabled = !this.beUnit.frameSht.DisableFocus;
  }

  private void AddFocusGearAbility()
  {
    if (this.FocusGearAbility != null)
      return;
    FocusGear focusGear;
    this.FocusGearAbility = focusGear = this.CharacterLocomotion.GetAbility<FocusGear>() ?? (FocusGear) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (FocusGear));
  }

  private void AddInputControlAbility()
  {
    this.CameraZoomAbility = this.CharacterLocomotion.GetAbility<Opsive.UltimateCharacterController.Character.Abilities.CameraZoom>() ?? (Opsive.UltimateCharacterController.Character.Abilities.CameraZoom) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (Opsive.UltimateCharacterController.Character.Abilities.CameraZoom));
  }

  private void AddSpeedChangeAbility()
  {
    if (this._speedChange != null)
      return;
    this._speedChange = this.CharacterLocomotion.GetAbility<SpeedChange>();
    this._speedChange.RequireMovement = false;
  }

  private void AddFallRespawnAbility()
  {
    if (this._fallRespawn != null)
      return;
    this._fallRespawn = this.CharacterLocomotion.GetAbility<FallRespawn>() ?? (FallRespawn) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (FallRespawn));
  }

  private void AddFreeRunAbility()
  {
    if (this._freeRunAbility != null)
      return;
    this._freeRunAbility = this.CharacterLocomotion.GetAbility<FreeRun>() ?? (FreeRun) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (FreeRun));
    this._freeRunAbility.StartType = Ability.AbilityStartType.Automatic;
  }

  private void AddDashRun()
  {
    if (this._dashRun != null)
      return;
    this._dashRun = this.CharacterLocomotion.GetAbility<DashRun>() ?? (DashRun) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (DashRun));
    this._dashRun.StartType = Ability.AbilityStartType.Manual;
    this._dashRun.InputNames = new string[1]{ "DashRun" };
    this._dashRun.State = "";
    this._dashRun.LongPressDuration = 5f;
    this._dashRun.AbilityIndexParameter = -1;
    this._dashRun.Initialize(this.CharacterLocomotion, this._dashRun.Index);
    this._dashRun.RegisterInputEvent();
  }

  public void SetPhysicsRootState(bool isShow)
  {
    Transform transform = this.transform.Find("Physics");
    if (!(bool) (UnityEngine.Object) transform)
      return;
    ShowModelDelayActiveComp component = transform.GetComponent<ShowModelDelayActiveComp>();
    if ((bool) (UnityEngine.Object) component)
    {
      if (isShow)
        component.Launch();
      else
        component.Stop();
    }
    else
      transform.gameObject.SetActive(isShow);
  }

  public void StartFly()
  {
    this._jumpFly = this.CharacterLocomotion.GetAbility<JumpFly>();
    if (this._jumpFly == null)
      this.AddJumpFly();
    else
      this._jumpFly.Enabled = true;
    this._flyDown = this.CharacterLocomotion.GetAbility<FlyDown>();
    if (this._flyDown == null)
      this.AddFlyDown();
    else
      this._flyDown.Enabled = true;
    this.AnimatorMonitor?.AddStatus(BlockModify.LockFly);
    Singleton<SkillManager>.GetInstance().ChangeFlyDown(this.beUnit);
    this.CharacterLocomotion.StickToGround = false;
  }

  public void RemoveFly()
  {
    if (this._jumpFly != null)
      this._jumpFly.Enabled = false;
    if (this._flyDown != null)
      this._flyDown.Enabled = false;
    this.AnimatorMonitor?.RemoveStatus(BlockModify.LockFly);
    Singleton<SkillManager>.GetInstance().ChangeFlyDown(this.beUnit);
    this.CharacterLocomotion.StickToGround = true;
  }

  private void AddJumpFly()
  {
    this._jumpFly = (JumpFly) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (JumpFly));
    if (this._jumpFly == null)
      return;
    this._jumpFly.DetectVerticalCollisions = Ability.AbilityBoolOverride.NoOverride;
    this._jumpFly.StartType = Ability.AbilityStartType.LongPress;
    this._jumpFly.LongPressDuration = (float) this.beUnit.frameSht.ChargeJumpTime / 1000f;
    this._jumpFly.StopType = Ability.AbilityStopType.ButtonUp;
    this._jumpFly.RegisterChargeInputEvent();
  }

  protected virtual void AddFlyDown()
  {
    this._flyDown = (FlyDown) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (FlyDown));
    if (this._flyDown == null)
      return;
    this._flyDown.StartType = Ability.AbilityStartType.LongPress;
    this._flyDown.LongPressDuration = (float) this.beUnit.frameSht.ChargeJumpTime / 1000f;
    this._flyDown.StopType = Ability.AbilityStopType.ButtonUp;
    this._flyDown.RegisterChargeInputEvent();
  }

  private void AddChargeJump()
  {
    Jump jump = (Jump) null;
    bool flag = false;
    foreach (Jump ability in this.CharacterLocomotion.GetAbilities<Jump>())
    {
      if (ability.StartType == Ability.AbilityStartType.LongPress)
      {
        jump = ability;
        flag = true;
        break;
      }
    }
    if (!flag)
      jump = (Jump) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (Jump));
    jump.ForceDamping = this.ObjectConfig.ForceDamping;
    jump.ForceHold = this.ObjectConfig.ForceHold;
    jump.Force = this.ObjectConfig.JumpForce;
    jump.AirborneJumpForce = this.ObjectConfig.AirborneJumpForce;
    jump.CameraPosSmoothingInAir = this.ObjectConfig.CameraPosSmoothingInAir;
    jump.CameraPosSmoothingDampingInAir = this.ObjectConfig.CameraPosSmoothingDampingInAir;
    jump.FixedInputJumpType = this.ObjectConfig.FixedInputJumpType;
    jump.AirJumpCD = (float) this.ObjectConfig.AirJumpCD;
    jump.BackwardsForceMultiplier = 1f;
    jump.AirborneJumpFrames = 0;
    jump.PrevntSlopeLimitJump = this.ObjectConfig.PreventSlopeLimitJump;
    jump.StartType = Ability.AbilityStartType.LongPress;
    jump.LongPressDuration = (float) this.beUnit.frameSht.ChargeJumpTime / 1000f;
    jump.Index = 0;
    jump.RegisterChargeInputEvent();
  }

  private void AddDialog()
  {
    if (this._dialog == null)
    {
      this._dialog = this.CharacterLocomotion.GetAbility<DialogState>() ?? (DialogState) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (DialogState));
      this._dialog.StartType = Ability.AbilityStartType.Manual;
      this._dialog.StopType = Ability.AbilityStopType.Manual;
    }
    if (this._block != null)
      return;
    this._block = this.CharacterLocomotion.GetAbility<BlockState>() ?? (BlockState) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (BlockState));
    this._block.StartType = Ability.AbilityStartType.Manual;
    this._block.StopType = Ability.AbilityStopType.Manual;
  }

  private void BodyIKAfter()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>("CharAfterRefreshIK", this);
  }

  private void BeforeBodyIK()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>("CharBeforeRefreshIK", this);
  }

  private void AimIKAfter()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>("CharAimAfterRefreshIK", this);
  }

  private void BeforeAimIK()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterObject>("CharAimBeforeRefreshIK", this);
  }

  public void InitHitSkeleton()
  {
    if (this.beUnit.characterSht == null)
      this.BeObjectPoint.SetNormalPoint(TPSData.PointType.attack);
    else
      this.BeObjectPoint.SetNormalPoint(this.beUnit.characterSht.HitSkeleton);
  }

  protected virtual void InitEventListener()
  {
    if (this.hadAddEventListener)
      return;
    this.hadAddEventListener = true;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "OnCharacterMoving", new Action<bool>(this.OnCharacterMovingEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "OnCharacterGrounded", new Action<bool>(this.OnCharacterOnGroundedEvent));
    this.InitRimMccColorListenerAndInvoke();
    if (!LevelManager.InCity)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this, "EnterRunningState", new Action(this.EnterRunningState));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this, "ExitRunningState", new Action(this.ExitRunningState));
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.gameObject, "EditorInvokeAsset", new Action(this.OnEditorInvokeAsset));
    if ((bool) (UnityEngine.Object) this.BodyIK)
    {
      IKSolverFullBodyBiped solver1 = this.BodyIK.solver;
      solver1.OnPostUpdate = solver1.OnPostUpdate + new IKSolver.UpdateDelegate(this.BodyIKAfter);
      IKSolverFullBodyBiped solver2 = this.BodyIK.solver;
      solver2.OnPreUpdate = solver2.OnPreUpdate + new IKSolver.UpdateDelegate(this.BeforeBodyIK);
    }
    if (!(bool) (UnityEngine.Object) this._aimIK)
      return;
    this._aimIK.GetIKSolver().OnPostUpdate += new IKSolver.UpdateDelegate(this.AimIKAfter);
    IKSolverAim solver = this._aimIK.solver;
    solver.OnPreUpdate = solver.OnPreUpdate + new IKSolver.UpdateDelegate(this.BeforeAimIK);
  }

  protected virtual void RmvEventListener()
  {
    if (!this.hadAddEventListener)
      return;
    this.hadAddEventListener = false;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "OnCharacterMoving", new Action<bool>(this.OnCharacterMovingEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "OnCharacterGrounded", new Action<bool>(this.OnCharacterOnGroundedEvent));
    this.UnInitRimMccColorListenerAndInvoke();
    if (!LevelManager.InCity)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this, "EnterRunningState", new Action(this.EnterRunningState));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this, "ExitRunningState", new Action(this.ExitRunningState));
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.gameObject, "EditorInvokeAsset", new Action(this.OnEditorInvokeAsset));
    if ((bool) (UnityEngine.Object) this.BodyIK)
    {
      IKSolverFullBodyBiped solver1 = this.BodyIK.solver;
      solver1.OnPostUpdate = solver1.OnPostUpdate - new IKSolver.UpdateDelegate(this.BodyIKAfter);
      IKSolverFullBodyBiped solver2 = this.BodyIK.solver;
      solver2.OnPreUpdate = solver2.OnPreUpdate - new IKSolver.UpdateDelegate(this.BeforeBodyIK);
    }
    if (!(bool) (UnityEngine.Object) this._aimIK)
      return;
    this._aimIK.GetIKSolver().OnPostUpdate -= new IKSolver.UpdateDelegate(this.AimIKAfter);
    IKSolverAim solver = this._aimIK.solver;
    solver.OnPreUpdate = solver.OnPreUpdate - new IKSolver.UpdateDelegate(this.BeforeAimIK);
  }

  private void OnCharacterOnGroundedEvent(bool grounded)
  {
    if (this.AnimatorMonitor.HasStatus(BlockModify.LockFly))
      return;
    if (grounded)
    {
      this.beUnit.RemoveState(StateFlag.InAir);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnGround");
      if (this.CharacterLocomotion.Moving)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnStopMoveAndOnGround");
    }
    else
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnBeginInTheAir");
      this.beUnit.AddState(StateFlag.InAir);
    }
  }

  private void OnCharacterMovingEvent(bool moving)
  {
    this.IsMoving = moving;
    if (moving)
      this.beUnit.AddState(StateFlag.InMoving);
    else
      this.beUnit.RemoveState(StateFlag.InMoving);
    if (this.IsMoving)
    {
      if ((UnityEngine.Object) this.BodyIK != (UnityEngine.Object) null && !this.Animator.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
        this.SetBodyTiltWeight(true);
    }
    else if ((UnityEngine.Object) this.BodyIK != (UnityEngine.Object) null && !this.Animator.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
      this.SetBodyTiltWeight(false);
    if (this.beUnit.HasState(StateFlag.Glide))
    {
      if (!moving)
      {
        this.CharacterLocomotion.PreviousAccelerationInfluence = 1f;
        this.CharacterLocomotion.MotorDamping = 0.01f;
      }
      else
      {
        this.CharacterLocomotion.PreviousAccelerationInfluence = 0.0f;
        this.CharacterLocomotion.MotorDamping = 0.0f;
      }
    }
    Timing.CallDelayed(0.1f, (Action) (() =>
    {
      if (this.beUnit == null || this.beUnit.Invalid())
        return;
      if (moving)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnBeginMove");
      }
      else
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnStopMove");
        if (!this.CharacterLocomotion.Grounded)
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnStopMoveAndOnGround");
      }
    }));
    if (!this.lockRunning || this.runningEffect == null)
      return;
    foreach (EffectData effectData in this.runningEffect)
    {
      if (effectData != null && (bool) (UnityEngine.Object) effectData.BeObject)
        effectData.BeObject.Visible = moving;
    }
  }

  public void OnFallDmg()
  {
    if (this.beUnit.HasState(StateFlag.InPreparation))
      return;
    FormulaCalculate.fallDmg.MaxHp = (double) this.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    int num = (int) Math.Floor(FormulaCalculate.fallDmg.GetValue());
    if (num <= 0 || double.IsNaN((double) num))
      return;
    ElementInfo oneElementInfo = ElementInfo.CreateOneElementInfo(ElementFlag.ELMT0, (float) num);
    CriticalInfo criticalInfo = new CriticalInfo();
    BeUnitSnapShot beUnitSnapShot = BeUnitSnapShot.SnapShotAndUse((BeUnit) this.beUnit);
    DamageProcessInfo damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.receiverSnapShot = beUnitSnapShot;
    damageProcessInfo.hurtBox = this.HurtBox;
    damageProcessInfo.elementInfo = oneElementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    this.HurtBox.hitPoint = this.GetPointPos(TPSData.PointType.chest);
    damageProcessInfo.AddHurtBox(this.HurtBox);
    Singleton<DamageInfoManager>.instance.Add(damageProcessInfo);
    damageProcessInfo.Recycle();
  }

  private void EnterRunningState()
  {
    if (!this.Visible)
      return;
    this.lockRunning = true;
    if (this.runningEffect != null)
    {
      foreach (EffectData effectData in this.runningEffect)
      {
        if (effectData != null && (bool) (UnityEngine.Object) effectData.BeObject)
          effectData.BeObject.Visible = true;
      }
    }
    else
      this.CreateRunningEffect();
    if (!((UnityEngine.Object) this.GrounderFbbik != (UnityEngine.Object) null))
      return;
    this.GrounderFbbik.weight = 1f;
  }

  private void ExitRunningState()
  {
    this.lockRunning = false;
    if (this.runningEffect != null)
    {
      foreach (EffectData effectData in this.runningEffect)
        effectData?.Recycle();
      this.runningEffect = (EffectData[]) null;
    }
    if (!((UnityEngine.Object) this.GrounderFbbik != (UnityEngine.Object) null))
      return;
    this.GrounderFbbik.weight = 0.0f;
  }

  private void CreateRunningEffect()
  {
    if (this.beUnit == null || this.beUnit.Invalid() || !(bool) (UnityEngine.Object) this.ObjectConfig)
      return;
    int characterFrameSuitId = this.beUnit.GetCharacterFrameSuitID();
    CharacterAsset.RunningEffect[] runningEffectArray1 = (CharacterAsset.RunningEffect[]) null;
    CharacterAsset.RunningEffect[] runningEffectArray2;
    if (this.ObjectConfig.SuitRunningEffectIDArray != null && this.ObjectConfig.SuitRunningEffectIDArray.TryGetValue(characterFrameSuitId, out runningEffectArray2) && runningEffectArray2 != null)
      runningEffectArray1 = runningEffectArray2;
    else if (this.ObjectConfig.runningEffectIDArray != null)
      runningEffectArray1 = this.ObjectConfig.runningEffectIDArray;
    if (runningEffectArray1 == null || runningEffectArray1.Length == 0)
      return;
    this.runningEffect = new EffectData[runningEffectArray1.Length];
    for (int index = 0; index < runningEffectArray1.Length; ++index)
    {
      CharacterAsset.RunningEffect runningEffect = runningEffectArray1[index];
      if (runningEffect != null)
        this.runningEffect[index] = this.CreateSingleEffect(runningEffect.ID, runningEffect.PointType, !runningEffect.NotFollow);
    }
  }

  private EffectData CreateSingleEffect(int runningEffectID, TPSData.PointType pointType, bool follow)
  {
    Vector3 one = Vector3.one;
    GameObject pointGameObject = this.GetPointGameObject(pointType);
    if (!(bool) (UnityEngine.Object) pointGameObject)
      return (EffectData) null;
    Vector3 position = pointGameObject.transform.position;
    Quaternion rotation = pointGameObject.transform.rotation;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = runningEffectID,
      Position = position,
      Rotation = rotation,
      Scale = one,
      Independent = false,
      ForceFollow = follow,
      FollowRotation = follow,
      FollowUnit = (BeUnit) this.beUnit,
      Parent = pointGameObject,
      ForceFollowObject = pointGameObject,
      PosOffset = Vector3.zero,
      DurationTime = -1f,
      OriginalCreator = (BeUnit) this.beUnit
    };
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (effect =>
    {
      if (!(bool) (UnityEngine.Object) effect)
        return;
      effect.Visible = this.Visible && this.lockRunning && this.IsMoving;
    }));
    Singleton<EffectManager>.instance.AddFollowEffects(effectByIdAsync);
    return effectByIdAsync;
  }

  protected override void LoadScriptableObject() => this.LoadAsset().Forget();

  protected bool CanAutoLoadWeapon() => true;

  protected virtual async UniTaskVoid LoadAsset()
  {
    CharacterAccessoryData characterAccessoryData = this.characterAccessoryData;
    if ((characterAccessoryData != null ? (characterAccessoryData.ResetCharacterAccessoryCtrl() ? 1 : 0) : 0) == 0)
      this.SetPhysicsRootState(true);
    await this.LoadWeaponAsset();
    await this.LoadCharacterAsset();
    if (!this.CanAutoLoadWeapon())
      return;
    this.SetWeaponPrefab();
  }

  protected async Task LoadCharacterAsset()
  {
    this._needUpdateCharacter = true;
    if (string.IsNullOrEmpty(this.AssetPath))
      return;
    if ((UnityEngine.Object) this._charaAsset == (UnityEngine.Object) null)
    {
      this._oldCharacterPath = this.AssetPath;
      CharacterAsset data = Singleton<CharacterManager>.GetInstance().GetData(this.AssetPath);
      if ((UnityEngine.Object) data == (UnityEngine.Object) null)
      {
        this._charaAsset = await ResourceManager.LoadAssetsAsync<CharacterAsset>(this.AssetPath);
        Singleton<CharacterManager>.GetInstance().AddData(this.AssetPath, this._charaAsset);
      }
      else
        this._charaAsset = data;
    }
    else if (this._oldCharacterPath != this.AssetPath)
    {
      this._charaAsset = await ResourceManager.LoadAssetsAsync<CharacterAsset>(this.AssetPath);
      Singleton<CharacterManager>.GetInstance().AddData(this.AssetPath, this._charaAsset);
    }
    else
      this._needUpdateCharacter = false;
    if (!this._needUpdateCharacter)
      return;
    this.OnLoadAsset(this._charaAsset);
  }

  protected async Task LoadWeaponAsset()
  {
    CharacterObject characterObject = this;
    if (string.IsNullOrEmpty(characterObject.WeaponAssetPath))
      return;
    if ((UnityEngine.Object) characterObject._weaponAssetConfig == (UnityEngine.Object) null)
    {
      characterObject._oldWeaponPath = characterObject.WeaponAssetPath;
      WeaponAsset weaponAsset = await ResourceManager.LoadAssetsAsync<WeaponAsset>(characterObject.WeaponAssetPath);
      characterObject._weaponAssetConfig = weaponAsset;
    }
    else if (characterObject._oldWeaponPath != characterObject.WeaponAssetPath)
    {
      WeaponAsset weaponAsset = await ResourceManager.LoadAssetsAsync<WeaponAsset>(characterObject.WeaponAssetPath);
      characterObject._weaponAssetConfig = weaponAsset;
    }
    if (!((UnityEngine.Object) characterObject.AnimStateController != (UnityEngine.Object) null))
      return;
    characterObject.AnimStateController.AnimatedDirection = characterObject._weaponAssetConfig.gunInGame.IKDirection;
  }

  public void SetWeaponPrefab()
  {
    if (this.beUnit?.weaponSht == null)
      return;
    int id = this.beUnit.weaponSht.ID;
    if (id <= 0 || this._lastWeaponID == id)
      return;
    this._lastWeaponID = id;
    this.weaponDataList = Singleton<CharacterManager>.instance.ChangeCharacterWeapon(this.transform, id, new Action<List<Transform>>(this.ChangeWeaponCallBack));
  }

  public void ChangeFrameCallBack()
  {
    this.skinRenderGroup.InitSkinnedMeshRenderer(this.transform);
    if (this.beUnit?.weaponSht == null)
      return;
    this.weaponDataList = Singleton<CharacterManager>.instance.ChangeCharacterWeapon(this.transform, this.beUnit.weaponSht.ID, new Action<List<Transform>>(this.ChangeWeaponCallBack));
  }

  private void ChangeWeaponCallBack(List<Transform> weapons)
  {
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) weapons))
      return;
    if (this._weaponObjs == null)
      this._weaponObjs = new List<Transform>();
    foreach (Transform weapon in weapons)
    {
      foreach (FixedUpdateFollow componentsInChild in weapon.GetComponentsInChildren<FixedUpdateFollow>())
      {
        if ((UnityEngine.Object) componentsInChild != (UnityEngine.Object) null)
          componentsInChild.SetFollowData(this.gameObject, FixedUpdateFollow.UpdateType.ByParent);
      }
      this._weaponObjs.Add(weapon);
    }
    this.skinRenderGroup?.InitWeaponSkinnedMeshRenderer(weapons);
    if (!((UnityEngine.Object) this._compGetCapsulePos != (UnityEngine.Object) null))
      return;
    this._compGetCapsulePos.RefreshRenderers();
  }

  public override void SetVfx(SkinRender.ShaderVfxType type)
  {
    if (type == SkinRender.ShaderVfxType.BeHitRimLighting)
      this.skinRenderGroup.BatchBeHitRim();
    else
      base.SetVfx(type);
  }

  public void ReloadWeaponAsset()
  {
    this.ReloadWeaponAssetAsync().Forget();
    this.SetWeaponPrefab();
  }

  protected virtual async UniTaskVoid ReloadWeaponAssetAsync()
  {
    if (string.IsNullOrEmpty(this.WeaponAssetPath))
      return;
    this._weaponAssetConfig = await ResourceManager.LoadAssetsAsync<WeaponAsset>(this.WeaponAssetPath);
  }

  public void SetBodyTiltActive(bool bodyTiltGlobalActive)
  {
    this.SetBodyTiltWeight(bodyTiltGlobalActive);
    this.BodyTiltGlobalActive = bodyTiltGlobalActive;
  }

  public void SetBodyTileSpeed(float speed, float tiltSensitivity)
  {
    this.BodyTilt.tiltSpeed = speed;
    this.BodyTilt.tiltSensitivity = tiltSensitivity;
  }

  public void ReSetBodyTileSpeed()
  {
    this.BodyTilt.tiltSpeed = this._bodyTileNormalSpeed;
    this.BodyTilt.tiltSensitivity = this._bodyTileNormalTiltSensitivity;
  }

  public void SetBodyTiltWeight(bool active, bool fromSkill = false)
  {
    if ((UnityEngine.Object) this.BodyTilt == (UnityEngine.Object) null || !this.BodyTiltGlobalActive)
      return;
    this.BodyTiltChange = true;
    if (active)
    {
      this.targetWeight = !fromSkill ? (this.IsMoving ? 1f : 0.0f) : 1f;
      CharacterAsset objectAsset = (CharacterAsset) this.objectAsset;
      this.blendTime = objectAsset != null ? objectAsset.BodyTiltBlendIn : 0.0f;
    }
    else
    {
      this.targetWeight = 0.0f;
      CharacterAsset objectAsset = (CharacterAsset) this.objectAsset;
      this.blendTime = objectAsset != null ? objectAsset.BodyTiltBlendOut : 0.0f;
    }
    if ((double) this.blendTime == 0.0)
    {
      this.BodyTilt.weight = this.targetWeight;
      this.BodyTiltChange = false;
    }
    this.deltaTime = 0.0f;
  }

  private void UpdateBodyTiltWeight()
  {
    if (!this.BodyTiltChange)
      return;
    if ((double) this.deltaTime < (double) this.blendTime)
    {
      this.BodyTilt.weight = math.lerp(this.BodyTilt.weight, this.targetWeight, this.deltaTime / this.blendTime);
    }
    else
    {
      this.BodyTilt.weight = this.targetWeight;
      this.BodyTiltChange = false;
    }
    this.deltaTime += Time.deltaTime;
  }

  private void OnEditorInvokeAsset() => this.InitCharacterLocomotion();

  protected virtual bool InitCharacterLocomotion()
  {
    if ((UnityEngine.Object) this.CharacterLocomotion == (UnityEngine.Object) null)
      return false;
    this.CharacterLocomotion.SmoothGravityYawDelta = true;
    this.CharacterLocomotion.PreviousAccelerationInfluence = 0.0f;
    this.CharacterLocomotion.MotorDamping = 0.0f;
    this.CharacterLocomotion.MotorAirborneDamping = 0.0f;
    this.CharacterLocomotion.MotorBackwardsMultiplier = 1f;
    this.CharacterLocomotion.SkinWidth = 40f;
    this.CharacterLocomotion.ColliderSpacing_originValue = this.ObjectConfig.colliderSpace;
    if (LevelManager.InCity)
    {
      this.CharacterLocomotion.Mass = this.ObjectConfig.City_Mass;
      this.CharacterLocomotion.SlopeLimit = this.ObjectConfig.City_SlopeLimit;
      this.CharacterLocomotion.JumpSlopeLimit = this.ObjectConfig.JumpSlopeLimit;
      this._attrExternalForceAirDamping = this.ObjectConfig.City_ExternalForceAirDamping;
      this.CharacterLocomotion.ExternalForceAirDamping = this.ObjectConfig.City_ExternalForceAirDamping;
    }
    else
    {
      this.CharacterLocomotion.Mass = this.ObjectConfig.Mass;
      this.CharacterLocomotion.SlopeLimit = this.ObjectConfig.SlopeLimit;
      this.CharacterLocomotion.JumpSlopeLimit = this.ObjectConfig.JumpSlopeLimit;
      this._attrExternalForceAirDamping = this.ObjectConfig.ExternalForceAirDamping;
      this.CharacterLocomotion.ExternalForceAirDamping = this.ObjectConfig.ExternalForceAirDamping;
    }
    PriorityFloat priorityFloat1;
    if (!LevelManager.InCity)
    {
      PriorityFloat priorityFloat2 = new PriorityFloat();
      priorityFloat2.priority = 0;
      priorityFloat2.value = (double) this.ObjectConfig.GravityMagnitude == 0.0 ? 9.8f : this.ObjectConfig.GravityMagnitude;
      priorityFloat1 = priorityFloat2;
    }
    else
    {
      priorityFloat1 = new PriorityFloat();
      priorityFloat1.priority = 0;
      priorityFloat1.value = (double) this.ObjectConfig.GravityMagnitude == 0.0 ? 9.8f : this.ObjectConfig.City_GravityMagnitude;
    }
    PriorityFloat data = priorityFloat1;
    if (this.m_GravityData != null)
      this.CharacterLocomotion.RemoveGravity(this.m_GravityData);
    this.CharacterLocomotion.AddGravity(data);
    this.m_GravityData = data;
    this.CharacterLocomotion.MotorAcceleration = new Vector3(1f, 1f, 1f);
    this.CharacterLocomotion.MotorAirborneAcceleration = new Vector3(1f, 0.0f, 1f);
    this.CharacterLocomotion.PreviousAccelerationInfluence = 0.0f;
    if (LevelManager.InCity)
      this.CharacterLocomotion.MotorRotationSpeed = this.ObjectConfig.City_MotorRotationSpeed;
    else
      this.CharacterLocomotion.MotorRotationSpeed = this.ObjectConfig.MotorRotationSpeed;
    this.CharacterLocomotion.BackMargin = this.ObjectConfig.BackMargin;
    Jump ability1 = this.CharacterLocomotion.GetAbility<Jump>();
    if (ability1 != null)
    {
      if (LevelManager.InCity)
      {
        ability1.ForceDamping = this.ObjectConfig.City_ForceDamping;
        ability1.ForceHold = this.ObjectConfig.City_ForceHold;
        ability1.Force = this.ObjectConfig.City_JumpForce;
        ability1.AirborneJumpForce = this.ObjectConfig.City_AirborneJumpForce;
        ability1.CameraPosSmoothingInAir = this.ObjectConfig.City_CameraPosSmoothingInAir;
        ability1.CameraPosSmoothingDampingInAir = this.ObjectConfig.City_CameraPosSmoothingDampingInAir;
        ability1.FixedInputJumpType = this.ObjectConfig.City_FixedInputJumpType;
        ability1.AirJumpCD = (float) this.ObjectConfig.City_AirJumpCD;
        ability1.BackwardsForceMultiplier = 1f;
        ability1.AirborneJumpFrames = 0;
        ability1.PrevntSlopeLimitJump = this.ObjectConfig.City_PreventSlopeLimitJump;
      }
      else
      {
        ability1.ForceDamping = this.ObjectConfig.ForceDamping;
        ability1.ForceHold = this.ObjectConfig.ForceHold;
        ability1.Force = this.ObjectConfig.JumpForce;
        ability1.AirborneJumpForce = this.ObjectConfig.AirborneJumpForce;
        ability1.CameraPosSmoothingInAir = this.ObjectConfig.CameraPosSmoothingInAir;
        ability1.CameraPosSmoothingDampingInAir = this.ObjectConfig.CameraPosSmoothingDampingInAir;
        ability1.FixedInputJumpType = this.ObjectConfig.FixedInputJumpType;
        ability1.AirJumpCD = (float) this.ObjectConfig.AirJumpCD;
        ability1.BackwardsForceMultiplier = 1f;
        ability1.AirborneJumpFrames = 0;
        ability1.PrevntSlopeLimitJump = this.ObjectConfig.PreventSlopeLimitJump;
      }
      FrameSht frameSht = this.beUnit.frameSht;
      if (frameSht != null && frameSht.ChargeJump > 0)
        this.AddChargeJump();
      ability1.DetectVerticalCollisions = Ability.AbilityBoolOverride.False;
    }
    JumpFly ability2 = this.CharacterLocomotion.GetAbility<JumpFly>();
    if (ability2 != null)
    {
      if (LevelManager.InCity)
      {
        ability2.ForceDamping = this.ObjectConfig.City_ForceDamping;
        ability2.ForceHold = this.ObjectConfig.City_ForceHold;
        ability2.Force = this.ObjectConfig.City_JumpForce;
        ability2.AirborneJumpForce = this.ObjectConfig.City_AirborneJumpForce;
        ability2.CameraPosSmoothingInAir = this.ObjectConfig.City_CameraPosSmoothingInAir;
        ability2.CameraPosSmoothingDampingInAir = this.ObjectConfig.City_CameraPosSmoothingDampingInAir;
        ability2.AirJumpCD = (float) this.ObjectConfig.City_AirJumpCD;
        ability2.BackwardsForceMultiplier = 1f;
        ability2.AirborneJumpFrames = 0;
        ability2.PrevntSlopeLimitJump = this.ObjectConfig.City_PreventSlopeLimitJump;
      }
      else
      {
        ability2.ForceDamping = this.ObjectConfig.ForceDamping;
        ability2.ForceHold = this.ObjectConfig.ForceHold;
        ability2.Force = this.ObjectConfig.JumpForce;
        ability2.AirborneJumpForce = this.ObjectConfig.AirborneJumpForce;
        ability2.CameraPosSmoothingInAir = this.ObjectConfig.CameraPosSmoothingInAir;
        ability2.CameraPosSmoothingDampingInAir = this.ObjectConfig.CameraPosSmoothingDampingInAir;
        ability2.AirJumpCD = (float) this.ObjectConfig.AirJumpCD;
        ability2.BackwardsForceMultiplier = 1f;
        ability2.AirborneJumpFrames = 0;
        ability2.PrevntSlopeLimitJump = this.ObjectConfig.PreventSlopeLimitJump;
      }
    }
    Fall ability3 = this.CharacterLocomotion.GetAbility<Fall>();
    if (ability3 != null)
    {
      ability3.FixedInputJumpType = this.ObjectConfig.FixedInputJumpType;
      ability3.MinFallHeight = this.ObjectConfig.MinFallHeight;
    }
    if ((double) this.ObjectConfig.MaxGravityAmount != 0.0)
      this.CharacterLocomotion.MaxGravityAmount = this.ObjectConfig.MaxGravityAmount;
    Slide slide = this.CharacterLocomotion.GetAbility<Slide>() ?? (Slide) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (Slide));
    if (slide != null)
    {
      slide.MinSlideLimit = this.ObjectConfig.MinSlideLimit;
      slide.MaxSlideLimit = this.ObjectConfig.MaxSlideLimit;
      slide.Multiplier = this.ObjectConfig.Multiplier;
      slide.MaxSlideSpeed = this.ObjectConfig.MaxSlideSpeed;
    }
    DashEx dashEx = this.CharacterLocomotion.GetAbility<DashEx>() ?? (DashEx) AbilityBuilder.AddAbility(this.CharacterLocomotion, typeof (DashEx));
    if (dashEx != null)
      dashEx.AllowPositionalInput = true;
    if ((UnityEngine.Object) this._capsuleCollider != (UnityEngine.Object) null)
      this._capsuleCollider.HeightOverride = this.ObjectConfig.HeightOverride;
    if (LevelManager.InCity)
      this.SetBodyTiltActive(true);
    return true;
  }

  public void ResetMotorRotationSpeed()
  {
    if ((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null)
      return;
    this.CharacterLocomotion.MotorRotationSpeed = this.ObjectConfig.MotorRotationSpeed;
  }

  public void SetMotorRotationSpeed(float motorRotationSpeed)
  {
    if ((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null)
      return;
    this.CharacterLocomotion.MotorRotationSpeed = motorRotationSpeed;
  }

  public void SyncAttrToAbility(AttributeType attr = AttributeType.MaxCount)
  {
    if (attr == AttributeType.JumpHeight || attr == AttributeType.JumpAddNumber || attr == AttributeType.MaxCount)
    {
      Jump ability = this.CharacterLocomotion.GetAbility<Jump>();
      ability.MinCeilingJumpHeight = -1f;
      ability.MaxAirborneJumpCount = (int) this.beUnit.GetAttrValue(AttributeType.JumpAddNumber, AttributeStateType.Final, false);
    }
    if ((attr == AttributeType.RunSpdChange || attr == AttributeType.MoveSpd || attr == AttributeType.MaxCount || attr == AttributeType.OutsideMoveSpd) && this._speedChange != null)
    {
      float num = !LevelManager.InCity ? this.beUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false) : this.beUnit.GetAttrValue(AttributeType.OutsideMoveSpd, AttributeStateType.Final, false);
      this.Animator.MoveSpdMult = num;
      this.Animator.RunSpdMult = num;
      this._speedChange.MaxSpeedChangeValue = num;
      this._speedChange.MinSpeedChangeValue = -num;
      this._speedChange.SpeedChangeMultiplier = num;
    }
    if (!((UnityEngine.Object) this.DropSphereCollider != (UnityEngine.Object) null))
      return;
    this.DropSphereCollider.radius = this.beUnit.GetAttrValue(AttributeType.DroppingAbsorb, AttributeStateType.Final, false) / 2f;
  }

  public override void UpdateMoveSpd(float finalValue)
  {
    base.UpdateMoveSpd(finalValue);
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle)
      return;
    this._speedChange.MaxSpeedChangeValue = finalValue;
  }

  public override void UpdateRunScale(float finalValue)
  {
    base.UpdateRunScale(finalValue);
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle)
      return;
    this._speedChange.SpeedChangeMultiplier = finalValue;
  }

  public void SetHitPos(Vector3 hitPos) => this.HitPos = hitPos;

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit result,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    return this.CharacterLocomotion.SingleCast(direction, offset, layers, ref result, triggerInteraction);
  }

  public override float GetEffectScale()
  {
    if ((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null)
      return 0.0f;
    return (double) this.ObjectConfig.effectScale != 0.0 ? this.ObjectConfig.effectScale : 1f;
  }

  public override void SetColliderSize(float finalScale)
  {
    this.HurtBox.transform.localScale = Vector3.one * finalScale;
  }

  public void SetInvulnerable(bool state) => this.Animator.SetInvulnerable(state);

  public override void OnObjectRecycle()
  {
    this._axisOfRotPointCtrl?.Dispose();
    this._wheelPoseController.Recycle();
    this.RmvEventListener();
    this.RecycleModelSlot();
    base.OnObjectRecycle();
  }

  protected override void ResetPlayable()
  {
  }

  protected override void OnDestroy()
  {
    this._localScale = 0.0f;
    this.RecycleModelSlot();
    base.OnDestroy();
  }

  public void RecycleModelSlot()
  {
    try
    {
      if (this.weaponDataList != null)
      {
        this.weaponDataList.ForEach((Action<CommonEntityData>) (x => x.OnRecycle()));
        this.weaponDataList.Clear();
      }
      this.characterAccessoryData?.DisposeAccessoryCtrl();
      Transform transform = this.transform.Find("ModelSlot");
      if ((bool) (UnityEngine.Object) transform)
      {
        CommonEntityObject component = transform.GetComponent<CommonEntityObject>();
        if ((bool) (UnityEngine.Object) component)
          EntityExtension.HideCommonEntity((BaseObject) component);
      }
      this.skinRenderGroup.OnRecycleClear();
    }
    catch (Exception ex)
    {
      LogManager.LogError("Log:[CharacterObject] RecycleModelSlot error:" + ex.Message);
    }
    finally
    {
      this._lastWeaponID = 0;
    }
  }

  protected internal override void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
    if ((double) this.CachedTransform.position.y < -300.0)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.gameObject, "OnTriggerFallRespawn", 2);
    if (this.beUnit.HasState(StateFlag.InAir))
    {
      if (this.CharacterLocomotionHandler.getPlayerInput.GetButtonDown("Jump"))
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnJumpButtonDown");
      if (this.CharacterLocomotionHandler.getPlayerInput.GetButtonUp("Jump"))
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.beUnit, "OnJumpButtonUp");
    }
    if (this.beUnit is TempCharacterUnit && this.beUnit.ExcelID == EffectTools.ExcelID_MECH)
      this.BodyIKAfter();
    else if (this.beUnit.ExcelID == Singleton<TeamManager>.GetInstance().MechaID)
      this.BodyIKAfter();
    this.UpdateBodyTiltWeight();
    if (this.stillTryStartReload)
    {
      this.reloadTimer += realElapseSeconds;
      if ((double) this.reloadTimer >= 0.10000000149011612)
      {
        this.StartReload();
        this.reloadTimer = 0.0f;
      }
    }
    else
      this.reloadTimer = 0.0f;
    base.OnUpdate(elapseSeconds, realElapseSeconds);
  }

  public override void Resurrect()
  {
    base.Resurrect();
    this.ResumeWeaponEffects();
  }

  public override void OnDemiDead()
  {
    base.OnDemiDead();
    this.HideWeaponEffects();
  }

  public override void OnDead()
  {
    base.OnDemiDead();
    this.HideWeaponEffects();
  }

  private void HideWeaponEffects()
  {
    Transform characterWeaponObj = Singleton<CharacterManager>.instance.GetCharacterWeaponObj(this.transform, out Transform _, out string _);
    if (!(bool) (UnityEngine.Object) characterWeaponObj)
      return;
    if (this.weaponEffects == null)
      this.weaponEffects = new List<GameObject>();
    foreach (GameObject gameObject in characterWeaponObj)
    {
      if (gameObject.activeSelf)
      {
        gameObject.CustomActive(false);
        this.weaponEffects.Add(gameObject);
      }
    }
  }

  private void ResumeWeaponEffects()
  {
    if (this.weaponEffects == null)
      return;
    for (int index = 0; index < this.weaponEffects.Count; ++index)
      this.weaponEffects[index].CustomActive(true);
  }

  public void TryStartReload(bool reload) => this.stillTryStartReload = reload;

  private void StartReload()
  {
    SkillReloadAmmoAbility ability = this.CharacterLocomotion.GetAbility<SkillReloadAmmoAbility>();
    if (ability == null || ability.IsActive || !this.CharacterLocomotion.TryStartAbility((Ability) ability, false))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("FireAbility", false);
  }

  public override void UpdateTimeScale(float timeScale)
  {
    this.CharacterLocomotion.TimeScale = timeScale;
    base.UpdateTimeScale(timeScale);
  }

  protected override void InternalSetVisible(bool visible)
  {
    this.gameObject.CustomActive(true);
    this.HurtBox.EnableCollider(visible);
    if ((UnityEngine.Object) this.DropCollider != (UnityEngine.Object) null)
      this.DropCollider.gameObject.SetActive(visible);
    if (visible && this.beUnit.HasState(StateFlag.BInvisible))
      this.HurtBox.EnableCollider(true);
    if ((UnityEngine.Object) this._footstep != (UnityEngine.Object) null)
      this._footstep.enabled = visible;
    this.CharacterLocomotion.enabled = visible;
    if ((bool) (UnityEngine.Object) this._controlFreakInput)
      this._controlFreakInput.enabled = visible;
    this.CharacterLocomotionHandler.enabled = visible;
    this.AnimStateController.enabled = visible;
    this._aimIK.enabled = visible;
    this.BodyIK.enabled = visible;
    this._wheelPoseController.enabled = visible;
    this.SetGrounderIKEnable(visible);
    this._compGetCapsulePos.enabled = visible;
    this.AnimatorMonitor.Visible = visible;
    if (this.magicaCloth != null)
    {
      foreach (Behaviour behaviour in this.magicaCloth)
        behaviour.enabled = visible;
    }
    this.SetLayer(visible);
    if (visible)
      this.gameObject.GetComponent<CharacterLayerManager>().RemoveSolidObjectLayers((LayerMask) (1 << LayerManager.Character));
    if (!visible)
      this.ClearDetectedTriggerObjects();
    this.VisibleEvent(visible);
    Singleton<EffectManager>.instance.ShowOrHideFollowTargetEffects((BeUnit) this.beUnit, visible);
  }

  protected override void FindHurtBoxComponent()
  {
    this.Colliders = this.transform.Find("Colliders");
    if ((UnityEngine.Object) this.Colliders != (UnityEngine.Object) null)
      this.CollidersLayer = this.Colliders.gameObject.layer;
    this.HurtBox = this.Colliders.GetComponentInChildren<HurtBox>();
    if ((UnityEngine.Object) this.HurtBox != (UnityEngine.Object) null)
      this.HurtBox.Init((BeObject) this);
    HurtBox componentInChildren = this.transform.GetComponentInChildren<HurtBox>();
    if (!((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null))
      return;
    componentInChildren.Init((BeObject) this);
  }

  public void SetLockLayer(bool lockLayer)
  {
    if (this._lockLayer == lockLayer)
      return;
    this._lockLayer = lockLayer;
    this.SetLayer(this.Visible);
  }

  public void SetLayer(bool visible)
  {
    if (this._lockLayer)
      return;
    this.gameObject.SetLayer(visible ? LayerManager.Character : LayerManager.CameraIgnore);
    if (!((UnityEngine.Object) this.DropCollider != (UnityEngine.Object) null))
      return;
    this.DropCollider.gameObject.layer = LayerManager.DropLayer;
  }

  private void ClearDetectedTriggerObjects()
  {
    if (this.beUnit.IsNetworkedPlayer())
      return;
    this.CharacterLocomotion.GetAbility<Interact>()?.ClearDetectedTriggerObjects((BeUnit) this.beUnit);
  }

  public override string GetVisualPath()
  {
    return $"Data/VisualData/VisualGraphs/Characters/RuntimeData/Visual_{this.beUnit.ExcelID}";
  }

  public void RefreshAimIkPoint(string gunPoint, string gunTail)
  {
    if (!string.IsNullOrEmpty(gunPoint))
    {
      if (gunPoint == "None")
      {
        this.AnimStateController.GunPoint = (GameObject) null;
      }
      else
      {
        Transform transfrom = CharacterObject.FindTransfrom(this.gameObject, gunPoint);
        if ((bool) (UnityEngine.Object) transfrom)
          this.AnimStateController.GunPoint = transfrom.gameObject;
      }
    }
    if (string.IsNullOrEmpty(gunTail))
      return;
    if (gunTail == "None")
    {
      this.AnimStateController.GunTail = (GameObject) null;
    }
    else
    {
      Transform transfrom = CharacterObject.FindTransfrom(this.gameObject, gunTail);
      if (!(bool) (UnityEngine.Object) transfrom)
        return;
      this.AnimStateController.GunTail = transfrom.gameObject;
    }
  }

  public static Transform FindTransfrom(GameObject prefab, string name)
  {
    foreach (Transform componentsInChild in prefab.GetComponentsInChildren<Transform>())
    {
      if (componentsInChild.name == name)
        return componentsInChild;
    }
    return (Transform) null;
  }

  public override bool SetIK(
    AnimStateController animStateController,
    ref AimIKTranslateBase aimIKTranslate)
  {
    if ((bool) (UnityEngine.Object) this._aimIK && aimIKTranslate == null)
      aimIKTranslate = (AimIKTranslateBase) new CharacterAimIK(animStateController);
    bool flag;
    if (!(bool) (UnityEngine.Object) this.GrounderFbbik || !(bool) (UnityEngine.Object) this._aimIK)
    {
      LogManager.LogError("@策划 角色 缺少AimIk或者FootIK ");
      flag = false;
    }
    else
      flag = true;
    return flag;
  }

  public override void SetAimIKActive(bool active) => this._aimIK.enabled = active;

  public void SetExternalForceAirDamping(float externalForceAirDamping)
  {
  }

  public void ReSetExternalForceAirDamping()
  {
    this.CharacterLocomotion.ExternalForceAirDamping = this._attrExternalForceAirDamping;
  }

  public void ClearExternalForceAirDamping()
  {
    this.CharacterLocomotion.ExternalForceAirDamping = 0.0f;
  }

  protected override void OnHitAnimator(DamageProcessInfo damageProcessInfo)
  {
    bool isCombat = this.Animator.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
    float hitWeight = damageProcessInfo.damage / this.beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false) * ((CharacterAsset) this.objectAsset).HitWeightRatio;
    if (!(bool) (UnityEngine.Object) this.Animator)
      return;
    this.Animator.SetHit(true, isCombat, hitWeight);
  }

  public virtual void TryExitFocusBySkill()
  {
    this.CharacterLocomotion.TryStopAbility((Ability) this.FocusStateAbility, true);
  }

  public void ForceExitFocusBySkill()
  {
    this.CharacterLocomotion.TryStopAbility((Ability) this.FocusStateAbility, true);
  }

  public override void SetPDAPose(bool inPose, int poseType)
  {
    this.Animator.SetPose1(true, !inPose ? 0 : poseType);
  }

  public void SetPlayable(int resID) => this._wheelPoseController.Play(resID, this.beUnit.frameID);

  public void SetPlayable(WheelActionSht sht)
  {
    this._wheelPoseController.Play(sht, this.beUnit.frameID);
  }

  public override void ResetFocusIK()
  {
    if (!this._weaponAssetConfig.focusStateNoIK)
      return;
    this.Animator.skillLogicIKBlendOutTime = 0.2f;
    this.Animator.IKTarget = AnimatorMonitor.IKTargetType.None;
  }

  protected bool TryGetCameraOffsetIndex(
    CameraOffsetType cameraOffsetType,
    out int cameraDataIndex,
    int gear = 0)
  {
    cameraDataIndex = -1;
    if ((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null)
    {
      this._pendingCameraOffsetType = cameraOffsetType;
      this._pendingCameraGear = gear;
      return false;
    }
    if (GameEntry.Procedure.CurrentProcedure is ProcedureCity && cameraOffsetType != CameraOffsetType.CityWalk && cameraOffsetType != CameraOffsetType.CityJump && cameraOffsetType != CameraOffsetType.CityFall && cameraOffsetType != CameraOffsetType.PDA)
      return false;
    CameraInfo cameraData = new CameraInfo();
    int num = -1;
    switch (cameraOffsetType)
    {
      case CameraOffsetType.None:
        cameraDataIndex = num;
        if (num == -1)
          Singleton<CameraManager>.instance.CameraAnimationByData(cameraData);
        return true;
      case CameraOffsetType.Walk:
        if (this.ObjectConfig.WalkIndex == -1)
        {
          cameraData = this.ObjectConfig.WalkInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.WalkIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.WalkJump:
        if (this.ObjectConfig.WalkJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.WalkJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.WalkJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.WalkFall:
        if (this.ObjectConfig.WalkFallIndex == -1)
        {
          cameraData = this.ObjectConfig.WalkFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.WalkFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.Run:
        if (this.ObjectConfig.RunIndex == -1)
        {
          cameraData = this.ObjectConfig.RunInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RunIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RunJump:
        if (this.ObjectConfig.RunJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.RunJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RunJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RunFall:
        if (this.ObjectConfig.RunFallIndex == -1)
        {
          cameraData = this.ObjectConfig.RunFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RunFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.Focus:
        if ((UnityEngine.Object) this._weaponAssetConfig != (UnityEngine.Object) null && this._weaponAssetConfig.overrideFocusCamera && this._weaponAssetConfig.focusCameraWeaponData != null && gear > 0 && this._weaponAssetConfig.focusCameraWeaponData.Length > gear - 1)
        {
          FocusCameraWeaponData cameraWeaponData = this._weaponAssetConfig.focusCameraWeaponData[gear - 1];
          if (cameraWeaponData.FireIndex == -1)
          {
            cameraData = cameraWeaponData.FireInfo;
            num = -1;
            goto case CameraOffsetType.None;
          }
          num = cameraWeaponData.FireIndex;
          goto case CameraOffsetType.None;
        }
        if (this.ObjectConfig.FireIndex == -1)
        {
          cameraData = this.ObjectConfig.FireInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FireIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.FocusJump:
        if ((UnityEngine.Object) this._weaponAssetConfig != (UnityEngine.Object) null && this._weaponAssetConfig.overrideFocusCamera && this._weaponAssetConfig.focusCameraWeaponData != null && gear > 0 && this._weaponAssetConfig.focusCameraWeaponData.Length > gear - 1)
        {
          FocusCameraWeaponData cameraWeaponData = this._weaponAssetConfig.focusCameraWeaponData[gear - 1];
          if (cameraWeaponData.FireJumpIndex == -1)
          {
            cameraData = cameraWeaponData.FireJumpInfo;
            num = -1;
            goto case CameraOffsetType.None;
          }
          num = cameraWeaponData.FireJumpIndex;
          goto case CameraOffsetType.None;
        }
        if (this.ObjectConfig.FireJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.FireJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FireJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.FocusFall:
        if ((UnityEngine.Object) this._weaponAssetConfig != (UnityEngine.Object) null && this._weaponAssetConfig.overrideFocusCamera && this._weaponAssetConfig.focusCameraWeaponData != null && gear > 0 && this._weaponAssetConfig.focusCameraWeaponData.Length > gear - 1)
        {
          FocusCameraWeaponData cameraWeaponData = this._weaponAssetConfig.focusCameraWeaponData[gear - 1];
          if (cameraWeaponData.FireFallIndex == -1)
          {
            cameraData = cameraWeaponData.FireFallInfo;
            num = -1;
            goto case CameraOffsetType.None;
          }
          num = cameraWeaponData.FireFallIndex;
          goto case CameraOffsetType.None;
        }
        if (this.ObjectConfig.FireFallIndex == -1)
        {
          cameraData = this.ObjectConfig.FireFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FireFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.CityWalk:
        if (this.ObjectConfig.CityIndex == -1)
        {
          cameraData = this.ObjectConfig.CityInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.CityIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.CityJump:
        if (this.ObjectConfig.CityJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.CityJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.CityJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.CityFall:
        if (this.ObjectConfig.CityFallIndex == -1)
        {
          cameraData = this.ObjectConfig.CityFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.CityFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.PDA:
        if (this.ObjectConfig.PDAIndex == -1)
        {
          cameraData = this.ObjectConfig.PDAInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.PDAIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderWalk:
        if (this.ObjectConfig.RiderIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderJump:
        if (this.ObjectConfig.RiderJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderFall:
        if (this.ObjectConfig.RiderFallIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.FlightWalk:
        if (this.ObjectConfig.FlightIndex == -1)
        {
          cameraData = this.ObjectConfig.FlightInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FlightIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.FlightJump:
        if (this.ObjectConfig.FlightJumpIndex == -1)
        {
          cameraData = this.ObjectConfig.FlightJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FlightJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.FlightFall:
        if (this.ObjectConfig.FlightFallIndex == -1)
        {
          cameraData = this.ObjectConfig.FlightFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.FlightFallIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderFocusWalk:
        if (this.ObjectConfig.RiderFocusIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderFocusInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderFocusIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderFocusJump:
        if (this.ObjectConfig.RiderFocusIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderFocusJumpInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderFocusJumpIndex;
        goto case CameraOffsetType.None;
      case CameraOffsetType.RiderFocusFall:
        if (this.ObjectConfig.RiderFocusIndex == -1)
        {
          cameraData = this.ObjectConfig.RiderFocusFallInfo;
          num = -1;
          goto case CameraOffsetType.None;
        }
        num = this.ObjectConfig.RiderFocusFallIndex;
        goto case CameraOffsetType.None;
      default:
        return false;
    }
  }

  public void ResetAimIdle()
  {
    int cameraDataIndex;
    if (!this.TryGetCameraOffsetIndex(CameraOffsetType.Walk, out cameraDataIndex))
      return;
    Singleton<CameraManager>.instance.CameraAnimationByIndex(cameraDataIndex, CameraOffsetType.Walk);
  }

  public GameObject GetPointObj(TPSData.PointType pointType)
  {
    return this.BeObjectPoint.GetPointObj(pointType);
  }

  public void SetPointObj(TPSData.PointType pointType, GameObject obj)
  {
    this.BeObjectPoint.SetPointObj(pointType, obj);
  }

  public float GetAxisOfRotSpeed(TPSData.PointType pointType)
  {
    return pointType != TPSData.PointType.buffPoint ? this.ObjectConfig.entityPointRotSpeed : this.ObjectConfig.buffPointRotSpeed;
  }

  public float GetAxisOfRotRider(TPSData.PointType pointType)
  {
    return pointType != TPSData.PointType.buffPoint ? this.ObjectConfig.entityPointOffset : this.ObjectConfig.buffPointOffset;
  }

  public BeObject BeObject => (BeObject) this;

  public Vector3 GetAxisOfRotPointPos(TPSData.PointType pointType, out int index, out GameObject follow)
  {
    index = 1;
    follow = this.transform.gameObject;
    if (pointType != TPSData.PointType.buffPoint && pointType != TPSData.PointType.entityPoint)
    {
      LogManager.LogError($"不支持 pointType={pointType},作为公转挂点类型 ");
      return this.transform.position;
    }
    if (!((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null))
      return this._axisOfRotPointCtrl.GetPointPos(pointType, ref index, ref follow);
    LogManager.LogError($"缺少资源配置文件 ID={this.beUnit?.ExcelID} ");
    return this.transform.position;
  }

  public void RegisterAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff)
  {
    this._axisOfRotPointCtrl?.RegistrPointObj(pointType, index, eff);
  }

  public void RemoveAxisOfRotPointObj(TPSData.PointType pointType, int index, GameObject eff)
  {
    this._axisOfRotPointCtrl?.RemovePointObj(pointType, index, eff);
  }

  public override void UpdateAnim(float timer)
  {
  }

  public void TryStopAbility(bool force = false)
  {
    if (this.beUnit == null)
      return;
    this.beUnit.TryStopSkillAbility(force);
  }

  private void SuitsStateUIEvent(FrameAsset frameAsset)
  {
    int characterFrameSuitId = this.beUnit.GetCharacterFrameSuitID();
    SuitStateUI data;
    if ((UnityEngine.Object) frameAsset == (UnityEngine.Object) null || frameAsset.SuitStateUIDic == null || !frameAsset.SuitStateUIDic.TryGetValue(characterFrameSuitId, out data) || !this.CanAddSuitsStateUIEvent(data))
      this.RemoveSuitsStateUIEvent();
    else if (this.suitsStateUIEvent != null)
    {
      if (this.suitsStateUIEvent.IsSame(data.ResID))
        return;
      this.RemoveSuitsStateUIEvent();
      this.AddSuitsStateUIEvent();
    }
    else
      this.AddSuitsStateUIEvent();
  }

  private bool CanAddSuitsStateUIEvent(SuitStateUI data)
  {
    return data.ResID > 0 && data.ControlArray != null;
  }

  private void AddSuitsStateUIEvent()
  {
    this.suitsStateUIEvent = new GameEventSuitsStateUI();
    GameEventManager.AddGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.suitsStateUIEvent);
  }

  private void RemoveSuitsStateUIEvent()
  {
    if (this.suitsStateUIEvent == null)
      return;
    GameEventManager.RemoveGameEvent((BaseUnit) this.beUnit, (IGameEvent) this.suitsStateUIEvent);
    this.suitsStateUIEvent = (GameEventSuitsStateUI) null;
  }
}
