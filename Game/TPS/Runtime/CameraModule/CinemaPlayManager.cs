// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraModule.CinemaPlayManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;



#nullable disable
namespace TPS.RunTime.CameraModule;

public class CinemaPlayManager : Singleton<CinemaPlayManager>
{
  private GameObject cinemaCutPrefab;
  private CinemachineSmoothPath cinemaChineSmoothPath;
  private CinemachineVirtualCamera cinemaChineVirtualCamera;
  private Transform lookAtTarget;
  private Tween rotTween;
  private Tween posTween;
  private CinemachineBrain cinemachineBrain;
  private const float ROTATION_SPEED = 180f;
  private const float CINEMA_ANIMATION_DURATION = 0.75f;
  private const float CAMERA_DISTANCE_MULTIPLIER = 1.25f;
  private const float VERTICAL_OFFSET_MULTIPLIER = 2f;
  private const float PRIMARY_ANGLE_THRESHOLD = 50f;
  private const float SECONDARY_ANGLE_THRESHOLD = 30f;
  private const float RIGHT_ANGLE = 90f;
  private quaternion npcQuaternion;
  private BeUnit myCharacter;
  private Sequence _characterLookTween;
  private ItemData myCharacterData;
  private Vector3 originCameraPos;
  private Quaternion originCameraRot;
  private CinemaPlayManager.PlayParameters _playParameters;
  private const string PdaCameraAssetPath = "Assets/ABResources/Data/Scriptables/CameraPlayAsset/PdaCameraAsset.asset";
  private readonly LayerMask checkLayer = (LayerMask) LayerMask.GetMask(new string[1]
  {
    "Wall"
  });
  private const int EffectID = 61272551;
  private bool inPDA;
  private PdaCameraAsset pdaData;
  private Quaternion relativeRot;
  private Follower effectFollower;
  private Vector3 camRelativeCharaPoint;

  private void InitUIModule()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("StartPDATimeLine", new Action(this.EnterPdaPlayEventFun));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ExitPDATimeLine", new Action(this.ExitPdaPlayEventFun));
    ResourceManager.LoadScriptObject<PdaCameraAsset>("Assets/ABResources/Data/Scriptables/CameraPlayAsset/PdaCameraAsset.asset", (CallBack<PdaCameraAsset>) (asset => this.pdaData = asset));
    EntityExtension.ShowCommonEntity(61272551, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      CommonEntityObject commonEntityObject = entity;
      commonEntityObject.name = "PDA_Effect";
      commonEntityObject.transform.SetParent(this.cinemaCutPrefab.transform);
      commonEntityObject.gameObject.CustomActive(false);
      EntityExtension.SetEntityInstanceLocked(commonEntityObject.Entity, true);
      this.effectFollower = commonEntityObject.gameObject.SafeAddComponent<Follower>();
    }));
  }

  private void InitInteractive()
  {
  }

  private void UnInitUIModel()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StartPDATimeLine", new Action(this.EnterPdaPlayEventFun));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ExitPDATimeLine", new Action(this.ExitPdaPlayEventFun));
  }

  private void UnInitInteractiveModule()
  {
  }

  public override void Init()
  {
    base.Init();
    this.cinemaCutPrefab = this.CreateObj("[CinemaCutPrefab]", (Transform) null);
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.cinemaCutPrefab);
    this.cinemaChineSmoothPath = this.CreateObj("[TrackPath]", this.cinemaCutPrefab.transform).SafeAddComponent<CinemachineSmoothPath>();
    this.cinemaChineVirtualCamera = this.CreateObj("[CinemaVirtualCamera]", this.cinemaCutPrefab.transform).SafeAddComponent<CinemachineVirtualCamera>();
    ((Behaviour) this.cinemaChineVirtualCamera).enabled = false;
    if (!(bool) (UnityEngine.Object) this.cinemaChineVirtualCamera.GetCinemachineComponent<CinemachineHardLookAt>())
      this.cinemaChineVirtualCamera.AddCinemachineComponent<CinemachineHardLookAt>();
    this.lookAtTarget = this.CreateObj("[CinemaLookObj]", this.cinemaCutPrefab.transform).transform;
    this.InitUIModule();
    this.InitInteractive();
  }

  private GameObject CreateObj(string objName, Transform parent)
  {
    GameObject gameObject = new GameObject(objName);
    if (!(bool) (UnityEngine.Object) parent)
      return gameObject;
    gameObject.transform.SetParent(parent);
    gameObject.transform.SetLocalPositionAndRotation(Vector3.zero, (Quaternion) quaternion.identity);
    return gameObject;
  }

  private void BackToOriginCamera(Vector3 oriPos, Quaternion oriRot, Action completeFun)
  {
    if (!(bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera.transform || !(bool) (UnityEngine.Object) this.cinemaChineSmoothPath || ((UnityEngine.Object) this.cinemaChineSmoothPath).IsNull())
      return;
    ((Component) this.cinemaChineSmoothPath).transform.position = Vector3.zero;
    this.cinemaChineSmoothPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[2];
    this.cinemaChineSmoothPath.m_Waypoints[0].position = ((Component) this.cinemaChineVirtualCamera).transform.position;
    this.cinemaChineSmoothPath.m_Waypoints[1].position = oriPos;
    ((CinemachinePathBase) this.cinemaChineSmoothPath).InvalidateDistanceCache();
    if (oriRot != ((Component) this.cinemaChineVirtualCamera).transform.rotation)
      this.Rot2OriginalTween(Ease.Linear, 0.4f, 0.1f, oriRot, (Action) null);
    this.StartPosTween(Ease.Linear, 0.4f, 0.1f, (Action) (() =>
    {
      ((Behaviour) this.cinemaChineVirtualCamera).enabled = false;
      this.ResumeCharacter();
      ((Behaviour) this.GetBrain()).enabled = false;
      Action action = completeFun;
      if (action == null)
        return;
      action();
    }));
  }

  private void Rot2OriginalTween(
    Ease easeType,
    float time,
    float delay,
    Quaternion oriRot,
    Action completeFun)
  {
    if (this.rotTween != null && TweenExtensions.IsActive(this.rotTween))
    {
      Tween rotTween = this.rotTween;
      if (rotTween != null)
        TweenExtensions.Kill(rotTween);
    }
    this.rotTween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(DOTween.To((DOGetter<Quaternion>) (() => ((Component) this.cinemaChineVirtualCamera).transform.rotation), (DOSetter<Quaternion>) (value => ((Component) this.cinemaChineVirtualCamera).transform.rotation = value), oriRot.eulerAngles, time), easeType), delay), false);
    this.rotTween.onComplete = (TweenCallback) (() =>
    {
      Tween rotTween = this.rotTween;
      if (rotTween != null)
        TweenExtensions.Kill(rotTween);
      this.rotTween = (Tween) null;
      Action action = completeFun;
      if (action == null)
        return;
      action();
    });
    TweenExtensions.Play<Tween>(this.rotTween);
  }

  private void StartPosTween(Ease easeType, float time, float delay, Action completeFun)
  {
    if (this.posTween != null && TweenExtensions.IsActive(this.posTween))
    {
      Tween posTween = this.posTween;
      if (posTween != null)
        TweenExtensions.Kill(posTween);
    }
    this.posTween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => 0.0f), (DOSetter<float>) (value => ((Component) this.cinemaChineVirtualCamera).transform.position = ((CinemachinePathBase) this.cinemaChineSmoothPath).EvaluatePositionAtUnit(value, (CinemachinePathBase.PositionUnits) 2)), 1f, time), easeType), delay), false);
    this.posTween.onComplete = (TweenCallback) (() =>
    {
      Tween posTween = this.posTween;
      if (posTween != null)
        TweenExtensions.Kill(posTween);
      this.posTween = (Tween) null;
      Action action = completeFun;
      if (action == null)
        return;
      action();
    });
    TweenExtensions.Play<Tween>(this.posTween);
  }

  private void BlockCharacter()
  {
    SkillActiveFlagEx.AddFlag(SkillActiveFlag.Cinema);
    GameGlobalManager.Pause(PauseFlag.Cinema, PauseType.IgnoreCharacterScale);
    CursorManager.SetCursor(true, CursorFlag.Cinema);
  }

  private void ResumeCharacter()
  {
    SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.Cinema);
    GameGlobalManager.Resume(PauseFlag.Cinema, PauseType.IgnoreCharacterScale);
    CursorManager.SetCursor(false, CursorFlag.Cinema);
  }

  private CinemachineBrain GetBrain()
  {
    if ((bool) (UnityEngine.Object) this.cinemachineBrain)
      return this.cinemachineBrain;
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (UnityEngine.Object) mainCamera)
      return (CinemachineBrain) null;
    this.cinemachineBrain = mainCamera.gameObject.SafeAddComponent<CinemachineBrain>();
    return this.cinemachineBrain;
  }

  public override void UnInit()
  {
    this.UnInitUIModel();
    this.UnInitInteractiveModule();
    if (!(bool) (UnityEngine.Object) this.cinemaCutPrefab)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.cinemaCutPrefab);
  }

  private InteractiveUnit currentNpcUnit => this._playParameters.unit;

  public void Play(CinemaPlayManager.PlayParameters playParameters)
  {
    this._playParameters = playParameters;
    this.TriggerNpcPlay();
  }

  public void Exit()
  {
    if (this._playParameters.isPlayCamera)
    {
      Sequence characterLookTween = this._characterLookTween;
      if (characterLookTween != null)
        TweenExtensions.Kill((Tween) characterLookTween);
      this._characterLookTween = (Sequence) null;
      this.PlayCinemaExitCutPlay();
    }
    if (!this._playParameters.isTurnToPlayer || this.currentNpcUnit == null || !(bool) (UnityEngine.Object) this.currentNpcUnit.beObject)
      return;
    this.currentNpcUnit.beObject.transform.rotation = (Quaternion) this.npcQuaternion;
  }

  private void TriggerNpcPlay()
  {
    this.myCharacter = (BeUnit) Singleton<CharacterManager>.GetInstance().Character;
    TimelineManager.SetCinemachineBrainEnabled(false);
    CharacterSht characterSheet;
    CharacterPreinstallSht preinstallSheet;
    FrameSht frameSheet;
    if (!this.AnalysisMainSceneCharacter(out characterSheet, out preinstallSheet, out frameSheet))
      return;
    this.myCharacterData = (ItemData) null;
    if (this.ShouldPlayCinemaDirectly(characterSheet, frameSheet))
      this.PlayCinemaCutPlay();
    else
      this.PrepareCharacterSwitch(preinstallSheet, characterSheet);
  }

  private bool ShouldPlayCinemaDirectly(CharacterSht characterSheet, FrameSht frameSheet)
  {
    if (!this._playParameters.isChangeCharacter)
      return true;
    return this.myCharacter is CharacterUnit character ? character.frameSht.ID == frameSheet.ID : this.myCharacter.ExcelID == characterSheet.ID;
  }

  private void PrepareCharacterSwitch(
    CharacterPreinstallSht preinstallSheet,
    CharacterSht characterSheet)
  {
    this.myCharacterData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) Singleton<CharacterManager>.instance.Character);
    Dictionary<int, ItemData> dictionary = IDictionaryPool<int, ItemData>.Get();
    dictionary[LevelManager.MainPosition] = new ItemData()
    {
      SeqID = 0,
      ItemID = preinstallSheet.ItemID,
      PreinstallID = preinstallSheet.ID,
      Rank = 1
    };
    Singleton<LevelManager>.instance.SetCharacterSquad(dictionary);
    IDictionaryPool<int, ItemData>.Release(dictionary);
    Singleton<TeamManager>.instance.CreateAndChangeCharacter(characterSheet.ID, new Action(this.PlayCinemaCutPlay));
  }

  private void PlayCinemaCutPlay() => this.PlayCinemaStartCutPlay();

  private void PlayCinemaStartCutPlay(CinemachineAsset asset = null)
  {
    this.BlockCharacter();
    if (this._playParameters.isPlayCamera)
    {
      this.SetupCameraSystem();
      this.PlayLookAt();
      this.PlayCinemaEntryCutPlay();
    }
    else
      this.PlayLookAt((Action) (() =>
      {
        Action enterPlayCallback = this._playParameters.enterPlayCallback;
        if (enterPlayCallback != null)
          enterPlayCallback();
        this.ResumeCharacter();
      }));
  }

  private void SetupCameraSystem()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    ((Behaviour) this.GetBrain()).enabled = true;
    this.SetupCameraPath(mainCamera.transform);
    this.SetupVirtualCamera(mainCamera);
  }

  private void SetupCameraPath(Transform mainCamera)
  {
    ((Component) this.cinemaChineSmoothPath).transform.position = Vector3.zero;
    this.cinemaChineSmoothPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[2];
    this.cinemaChineSmoothPath.m_Waypoints[0].position = mainCamera.position;
    ((CinemachinePathBase) this.cinemaChineSmoothPath).InvalidateDistanceCache();
  }

  private void SetupVirtualCamera(Camera mainCamera)
  {
    ((Behaviour) this.cinemaChineVirtualCamera).enabled = true;
    this.cinemaChineVirtualCamera.m_Lens = LensSettings.FromCamera(mainCamera);
    ((Component) this.cinemaChineVirtualCamera).transform.SetPositionAndRotation(mainCamera.transform.position, mainCamera.transform.rotation);
  }

  private void PlayCinemaEntryCutPlay()
  {
    this.InitializeCameraOriginState();
    Transform characterHeadTransform = CinemaPlayManager.GetCharacterHeadTransform();
    Transform npcHeadTransform = this.GetNpcHeadTransform();
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    Transform npcHead = npcHeadTransform;
    Transform cameraTransform = transform;
    CinemaPlayManager.CinemaParameters cinemaParameters = CinemaPlayManager.CalculateCinemaParameters(characterHeadTransform, npcHead, cameraTransform);
    Vector3 targetCameraPosition = this.CalculateTargetCameraPosition(cinemaParameters);
    Quaternion targetCameraRotation = CinemaPlayManager.CalculateTargetCameraRotation(cinemaParameters, targetCameraPosition);
    TimelineManager.SetCinemachineBrainEnabled(true);
    this.ExecuteCinemaAnimation(targetCameraPosition, targetCameraRotation);
  }

  private void InitializeCameraOriginState()
  {
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    this.originCameraPos = transform.position;
    this.originCameraRot = transform.rotation;
  }

  private static Transform GetCharacterHeadTransform()
  {
    return Singleton<CharacterManager>.GetInstance().Character.beObject.GetPointGameObject(TPSData.PointType.head).transform;
  }

  private Transform GetNpcHeadTransform()
  {
    return this.currentNpcUnit.beObject.GetPointGameObject(TPSData.PointType.head).transform;
  }

  private static CinemaPlayManager.CinemaParameters CalculateCinemaParameters(
    Transform characterHead,
    Transform npcHead,
    Transform cameraTransform)
  {
    Vector3 position1 = characterHead.position;
    Vector3 position2 = npcHead.position;
    Vector3 forward = cameraTransform.forward;
    Vector3 vector3_1 = position2;
    Vector3 lhs1 = position1 - vector3_1;
    float magnitude = lhs1.magnitude;
    Vector3 lhs2 = lhs1 / magnitude;
    Vector3 vector3_2 = lhs2 * (magnitude * 0.5f) + position2;
    Vector3 vector3_3 = Vector3.Cross(lhs1, Vector3.down);
    double num1 = (double) Vector3.Dot(lhs2, forward);
    float y = forward.y;
    float num2 = Mathf.Acos(Mathf.Clamp((float) num1, -1f, 1f)) * 57.29578f;
    float num3 = Mathf.Acos(Mathf.Clamp(y, -1f, 1f)) * 57.29578f;
    return new CinemaPlayManager.CinemaParameters()
    {
      lookVector = lhs1,
      middlePosition = vector3_2,
      verticalVector = vector3_3,
      cameraForward = forward,
      offsetAngle = num2,
      offsetAngle2 = num3
    };
  }

  private Vector3 CalculateTargetCameraPosition(CinemaPlayManager.CinemaParameters cinemaParams)
  {
    Vector3 targetPosition = (double) Math.Abs(cinemaParams.offsetAngle - 90f) >= 50.0 || (double) Math.Abs(cinemaParams.offsetAngle2 - 90f) >= 30.0 ? CinemaPlayManager.CalculatePositionForLargeOffset(cinemaParams) : this.CalculatePositionForSmallOffset(cinemaParams);
    return CinemaPlayManager.CheckWallCollision(cinemaParams.middlePosition, targetPosition);
  }

  private static Vector3 CalculatePositionForLargeOffset(
    CinemaPlayManager.CinemaParameters cinemaParams)
  {
    Vector3 middlePosition = cinemaParams.middlePosition;
    Vector3 vector3_1 = new Vector3(cinemaParams.lookVector.x, 0.0f, cinemaParams.lookVector.z);
    Vector3 normalized = cinemaParams.verticalVector.normalized;
    Vector3 vector3_2 = 2f * normalized;
    float num1 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(normalized, cinemaParams.cameraForward.normalized), -1f, 1f)) * 57.29578f;
    int num2 = (double) cinemaParams.offsetAngle <= 90.0 ? 1 : 0;
    bool flag = (double) num1 >= 90.0;
    Vector3 positionForLargeOffset;
    if (num2 != 0)
    {
      Vector3 vector3_3 = middlePosition - vector3_1;
      positionForLargeOffset = flag ? vector3_3 + vector3_2 : vector3_3 - vector3_2;
    }
    else
    {
      Vector3 vector3_4 = middlePosition + vector3_1;
      positionForLargeOffset = flag ? vector3_4 + vector3_2 : vector3_4 - vector3_2;
    }
    return positionForLargeOffset;
  }

  private Vector3 CalculatePositionForSmallOffset(CinemaPlayManager.CinemaParameters cinemaParams)
  {
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    Vector3 forward = transform.forward;
    Vector3 position = transform.position;
    Vector3 normalized = cinemaParams.verticalVector.normalized;
    Vector3 middlePosition = cinemaParams.middlePosition;
    Vector3 vector3_1 = (double) Math.Abs(Vector3.Dot(forward, normalized)) < 9.9999999747524271E-07 ? middlePosition : forward + position;
    Vector3 positionForSmallOffset = ((Component) this.cinemaChineVirtualCamera).transform.position + (middlePosition - vector3_1);
    Vector3 vector3_2 = positionForSmallOffset - middlePosition;
    float magnitude = vector3_2.magnitude;
    if ((double) magnitude > 9.9999999747524271E-07)
      positionForSmallOffset += vector3_2 / magnitude * 1.25f;
    return positionForSmallOffset;
  }

  private static Vector3 CheckWallCollision(Vector3 startPosition, Vector3 targetPosition)
  {
    Vector3 normalized = (targetPosition - startPosition).normalized;
    float maxDistance = Vector3.Distance(startPosition, targetPosition);
    int mask = LayerMask.GetMask(new string[1]{ "Wall" });
    RaycastHit hitInfo;
    return UnityEngine.Physics.Raycast(startPosition, normalized, out hitInfo, maxDistance, mask) ? hitInfo.point : targetPosition;
  }

  private static Quaternion CalculateTargetCameraRotation(
    CinemaPlayManager.CinemaParameters cinemaParams,
    Vector3 targetPosition)
  {
    double num1 = (double) cinemaParams.offsetAngle - 90.0;
    float num2 = cinemaParams.offsetAngle2 - 90f;
    if ((num1 * num1 >= 2500.0 ? 1 : ((double) num2 * (double) num2 >= 900.0 ? 1 : 0)) == 0)
      return Quaternion.identity;
    Vector3 forward = cinemaParams.middlePosition - targetPosition;
    return (double) forward.sqrMagnitude <= 9.9999999747524271E-07 ? Quaternion.identity : Quaternion.LookRotation(forward);
  }

  private void ExecuteCinemaAnimation(Vector3 targetPosition, Quaternion targetRotation)
  {
    this.cinemaChineSmoothPath.m_Waypoints[1].position = targetPosition;
    this.ExecutePositionAnimation();
    if (!(targetRotation != Quaternion.identity))
      return;
    this.ExecuteRotationAnimation(targetRotation);
  }

  private void ExecutePositionAnimation()
  {
    if (this.posTween != null && TweenExtensions.IsActive(this.posTween))
      TweenExtensions.Kill(this.posTween);
    this.posTween = (Tween) TweenSettingsExtensions.SetEase<Tweener>(TweenSettingsExtensions.SetAutoKill<Tweener>(TweenSettingsExtensions.OnComplete<Tweener>(DOTween.To((DOSetter<float>) (value => ((Component) this.cinemaChineVirtualCamera).transform.position = ((CinemachinePathBase) this.cinemaChineSmoothPath).EvaluatePositionAtUnit(value, (CinemachinePathBase.PositionUnits) 2)), 0.0f, 1f, 0.75f), (TweenCallback) (() =>
    {
      Tween posTween = this.posTween;
      if (posTween != null)
        TweenExtensions.Kill(posTween);
      this.posTween = (Tween) null;
      Action enterPlayCallback = this._playParameters.enterPlayCallback;
      if (enterPlayCallback == null)
        return;
      enterPlayCallback();
    })), false), Ease.Linear);
    TweenExtensions.Play<Tween>(this.posTween);
  }

  private void ExecuteRotationAnimation(Quaternion targetRotation)
  {
    if (this.rotTween != null && TweenExtensions.IsActive(this.rotTween))
    {
      Tween rotTween = this.rotTween;
      if (rotTween != null)
        TweenExtensions.Kill(rotTween);
    }
    this.rotTween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.OnComplete<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(DOTween.To((DOGetter<Quaternion>) (() => ((Component) this.cinemaChineVirtualCamera).transform.rotation), (DOSetter<Quaternion>) (value => ((Component) this.cinemaChineVirtualCamera).transform.rotation = value), targetRotation.eulerAngles, 0.75f), (TweenCallback) (() =>
    {
      Tween rotTween = this.rotTween;
      if (rotTween != null)
        TweenExtensions.Kill(rotTween);
      this.rotTween = (Tween) null;
    })), false);
    TweenExtensions.Play<Tween>(this.rotTween);
  }

  private void PlayLookAt(Action rotationCallback = null)
  {
    this.ExecuteLookAtAnimationSequence((CharacterObject) Singleton<CharacterManager>.GetInstance().Character.beObject, rotationCallback);
  }

  private void ExecuteLookAtAnimationSequence(
    CharacterObject characterBeObject,
    Action completeCallback = null)
  {
    if (this._characterLookTween != null && TweenExtensions.IsActive((Tween) this._characterLookTween))
    {
      Sequence characterLookTween = this._characterLookTween;
      if (characterLookTween != null)
        TweenExtensions.Kill((Tween) characterLookTween);
    }
    this._characterLookTween = DOTween.Sequence();
    TweenSettingsExtensions.Join(this._characterLookTween, this.CreateLookAtTween(characterBeObject.transform, this.currentNpcUnit.beObject.transform.position, characterBeObject));
    if (this._playParameters.isTurnToPlayer)
    {
      this.npcQuaternion = (quaternion) this.currentNpcUnit.beObject.transform.rotation;
      TweenSettingsExtensions.Join(this._characterLookTween, this.CreateLookAtTween(this.currentNpcUnit.beObject.transform, characterBeObject.transform.position));
    }
    TweenSettingsExtensions.OnComplete<Sequence>(this._characterLookTween, (TweenCallback) (() =>
    {
      Sequence characterLookTween = this._characterLookTween;
      if (characterLookTween != null)
        TweenExtensions.Kill((Tween) characterLookTween);
      this._characterLookTween = (Sequence) null;
      Action action = completeCallback;
      if (action == null)
        return;
      action();
    }));
    TweenExtensions.Play<Sequence>(this._characterLookTween);
  }

  private Tween CreateLookAtTween(
    Transform targetTransform,
    Vector3 targetPosition,
    CharacterObject characterObject = null)
  {
    Quaternion b = Quaternion.LookRotation((targetPosition - targetTransform.position) with
    {
      y = 0.0f
    });
    float num = Quaternion.Angle(targetTransform.rotation, b);
    return (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(DOTween.To((DOGetter<Quaternion>) (() => targetTransform.rotation), (DOSetter<Quaternion>) (value =>
    {
      if ((UnityEngine.Object) characterObject != (UnityEngine.Object) null)
        characterObject.CharacterLocomotion.SetRotation(value, false, false);
      else
        targetTransform.rotation = value;
    }), b.eulerAngles, num / 180f), false);
  }

  private bool AnalysisMainSceneCharacter(
    out CharacterSht characterSheet,
    out CharacterPreinstallSht preinstallSheet,
    out FrameSht frameSheet)
  {
    characterSheet = (CharacterSht) null;
    frameSheet = (FrameSht) null;
    preinstallSheet = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(19200004);
    if (preinstallSheet == null)
      return false;
    frameSheet = ExcelUtility.GetShtByItemLinkID<FrameSht>(preinstallSheet.ItemID);
    if (frameSheet == null)
      return false;
    characterSheet = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameSheet.Character);
    return characterSheet != null;
  }

  private void PlayCinemaExitCutPlay()
  {
    if (!(bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera.transform)
      return;
    this.ChangeTeamMainChara();
    this.BackToOriginCamera(this.originCameraPos, this.originCameraRot, (Action) (() => TimelineManager.SetCinemachineBrainEnabled(false)));
  }

  private void ChangeTeamMainChara()
  {
    if (!this._playParameters.isChangeCharacter)
      return;
    if (this.myCharacterData != null)
    {
      Dictionary<int, ItemData> dictionary = IDictionaryPool<int, ItemData>.Get();
      dictionary[LevelManager.MainPosition] = this.myCharacterData;
      Singleton<LevelManager>.instance.SetCharacterSquad(dictionary);
      IDictionaryPool<int, ItemData>.Release(dictionary);
    }
    if (this.myCharacter == null)
      return;
    Singleton<CharacterManager>.instance.Character.ForceStopDialogue();
    Singleton<CharacterManager>.instance.Character.SystemIgnoreGlobalTimeScale = false;
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter(this.myCharacter);
    if (itemDataByCharacter == null)
      return;
    GlobalEvent.DispatchEvent("ChangeTeamMainPosCharacter", (object) itemDataByCharacter.SeqID);
  }

  private void EnterPdaPlayEventFun()
  {
    this.inPDA = true;
    this.BlockCharacter();
    Singleton<CharacterManager>.instance.ShowOrHideCharacterWeapon(false);
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    SelfObject charaObj = Singleton<CharacterManager>.instance.CharacterObj;
    this.camRelativeCharaPoint = charaObj.transform.InverseTransformPoint(transform.transform.position);
    this.relativeRot = Quaternion.Inverse(charaObj.transform.rotation) * transform.rotation;
    CinemachineBrain brain = this.GetBrain();
    ((Behaviour) brain).enabled = true;
    ((Component) this.cinemaChineSmoothPath).transform.position = Vector3.zero;
    this.SetCharacterPdaState((CharacterObject) charaObj, true);
    charaObj.SetPDAPose(true, this.pdaData.pdaOpenPoseIndex);
    Vector3 pointPos = charaObj.GetPointPos(this.pdaData.pointType);
    CameraMoveData validCinemaData = this.GetValidCinemaData(pointPos, charaObj.transform);
    List<Vector3> pathPoints = validCinemaData.pathPoints;
    this.SetWayPoints(pathPoints.Count, pointPos, charaObj.transform.localToWorldMatrix, pathPoints);
    ((CinemachinePathBase) this.cinemaChineSmoothPath).InvalidateDistanceCache();
    this.cinemaChineVirtualCamera.m_Lens = LensSettings.FromCamera(Singleton<CameraManager>.instance.MainCamera);
    ((Behaviour) this.cinemaChineVirtualCamera).enabled = true;
    this.lookAtTarget.position = this.GetLookAtPos(charaObj.transform, pointPos);
    ((CinemachineVirtualCameraBase) this.cinemaChineVirtualCamera).LookAt = this.lookAtTarget;
    ((Component) this.cinemaChineVirtualCamera).transform.position = ((Component) brain).transform.position;
    this.StartPosTween(validCinemaData.easeType, validCinemaData.moveTime, 0.0f, (Action) (() => charaObj.SetPDAPose(true, this.pdaData.pdaIdlePoseIndex)));
  }

  private void SetCharacterPdaState(CharacterObject characterObject, bool isEnterPda)
  {
    Singleton<CharacterManager>.instance.ShowOrHideCharacterWeapon(!isEnterPda);
    if (!(bool) (UnityEngine.Object) this.effectFollower)
      return;
    if (isEnterPda)
    {
      GameObject pointObj = characterObject.GetPointObj(TPSData.PointType.PDA);
      if (!(bool) (UnityEngine.Object) pointObj)
        return;
      if ((UnityEngine.Object) this.effectFollower.transform.parent != (UnityEngine.Object) this.cinemaCutPrefab.transform)
        this.effectFollower.transform.SetParent(this.cinemaCutPrefab.transform);
      this.effectFollower.gameObject.CustomActive(true);
      this.effectFollower.constraintActive = true;
      this.effectFollower.enabled = true;
      this.effectFollower.SetFollow(pointObj.transform);
      this.effectFollower.SetFollow(true, true);
    }
    else
    {
      this.effectFollower.enabled = false;
      this.effectFollower.constraintActive = false;
      this.effectFollower.gameObject.CustomActive(false);
    }
  }

  private Vector3 GetLookAtPos(Transform charaObj, Vector3 pointPos)
  {
    if ((double) this.pdaData.pointOffset.magnitude <= 0.0)
      return pointPos;
    Vector3 vector3 = charaObj.transform.TransformDirection(this.pdaData.pointOffset);
    return pointPos + vector3;
  }

  private void SetWayPoints(
    int length,
    Vector3 originalPos,
    Matrix4x4 matrix,
    List<Vector3> offsetList)
  {
    this.cinemaChineSmoothPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[length];
    for (int index = 0; index < offsetList.Count; ++index)
    {
      Vector3 vector3_1 = matrix.MultiplyPoint3x4(offsetList[index]) - matrix.GetPosition();
      Vector3 vector3_2 = originalPos + vector3_1;
      this.cinemaChineSmoothPath.m_Waypoints[index].position = vector3_2;
    }
  }

  private CameraMoveData GetValidCinemaData(Vector3 pointPos, Transform charaTrans)
  {
    List<CameraMoveData> startPdaList = this.pdaData.startPdaList;
    if (startPdaList.Count == 1)
      return startPdaList[0];
    for (int index = 0; index < startPdaList.Count - 1; ++index)
    {
      Vector3 pathPoint = startPdaList[index].pathPoints[0];
      Vector3 vector3_1 = charaTrans.transform.TransformDirection(pathPoint);
      Vector3 origin = pointPos + vector3_1;
      Vector3 vector3_2 = pointPos - origin;
      if (!UnityEngine.Physics.Raycast(origin, vector3_2.normalized, vector3_2.magnitude, (int) this.checkLayer))
        return startPdaList[index];
    }
    return startPdaList.Last<CameraMoveData>();
  }

  private void ExitPdaPlayEventFun()
  {
    if (!this.inPDA)
      return;
    this.inPDA = false;
    ((CinemachineVirtualCameraBase) this.cinemaChineVirtualCamera).LookAt = (Transform) null;
    this.SetExitPdaData();
  }

  private void SetExitPdaData()
  {
    CinemachineBrain brain = this.GetBrain();
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    this.SetCharacterPdaState((CharacterObject) characterObj, false);
    if (!(bool) (UnityEngine.Object) brain || !(bool) (UnityEngine.Object) characterObj)
    {
      this.Reset2OriginalState(Vector3.zero, Quaternion.identity);
    }
    else
    {
      Transform transform = characterObj.transform;
      Vector3 oriPos = transform.TransformPoint(this.camRelativeCharaPoint);
      Quaternion oriRot = transform.rotation * this.relativeRot;
      Matrix4x4 matrix = Matrix4x4.TRS(oriPos, oriRot, Vector3.one);
      if ((bool) (UnityEngine.Object) brain)
        ((Component) brain).transform.position = oriPos;
      Singleton<CharacterManager>.instance.CharacterObj.SetPDAPose(true, this.pdaData.pdaClosePoseIndex);
      if (!(bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera.transform)
        return;
      List<Vector3> pathPoints = this.pdaData.exitPdaData?.pathPoints;
      if (LinqExtensions.IsNullOrEmpty<Vector3>((IList<Vector3>) pathPoints))
      {
        this.BackToOriginCamera(oriPos, oriRot, (Action) (() => Singleton<CharacterManager>.instance.CharacterObj.SetPDAPose(false, 0)));
      }
      else
      {
        int length = pathPoints.Count + 1;
        this.SetWayPoints(length, oriPos, matrix, pathPoints);
        this.cinemaChineSmoothPath.m_Waypoints[length - 1].position = matrix.GetPosition();
        ((CinemachinePathBase) this.cinemaChineSmoothPath).InvalidateDistanceCache();
        CameraMoveData exitPdaData = this.pdaData.exitPdaData;
        this.Rot2OriginalTween(exitPdaData.easeType, 0.0f, 0.0f, oriRot, (Action) null);
        this.StartPosTween(exitPdaData.easeType, exitPdaData.moveTime, 0.0f, (Action) (() => this.Reset2OriginalState(oriPos, oriRot)));
        SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.Cinema);
      }
    }
  }

  private void Reset2OriginalState(Vector3 pos, Quaternion rot)
  {
    if ((UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj != (UnityEngine.Object) null)
    {
      Singleton<CharacterManager>.instance.CharacterObj.SetPDAPose(false, 0);
      Singleton<CharacterManager>.instance.CharacterObj.AnimatorMonitor.SetInBrake(false);
    }
    ((Behaviour) this.cinemaChineVirtualCamera).enabled = false;
    this.ResumeCharacter();
    CinemachineBrain brain = this.GetBrain();
    if (!(bool) (UnityEngine.Object) brain)
      return;
    ((Behaviour) brain).enabled = false;
  }

  public struct PlayParameters
  {
    public readonly InteractiveUnit unit;
    public readonly bool isTurnToPlayer;
    public readonly bool isChangeCharacter;
    public readonly bool isPlayCamera;
    public readonly Action enterPlayCallback;

    public PlayParameters(InteractiveUnit unit, bool isTurnToPlayer, Action enterPlayCallback = null)
    {
      this.unit = unit;
      this.isTurnToPlayer = isTurnToPlayer;
      this.isChangeCharacter = !(GameEntry.Procedure.CurrentProcedure is ProcedureBattle);
      this.isPlayCamera = !(GameEntry.Procedure.CurrentProcedure is ProcedureBattle);
      this.enterPlayCallback = enterPlayCallback;
    }
  }

  private struct CinemaParameters
  {
    public Vector3 lookVector;
    public Vector3 middlePosition;
    public Vector3 verticalVector;
    public Vector3 cameraForward;
    public float offsetAngle;
    public float offsetAngle2;
  }
}
