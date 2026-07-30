// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureCity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.Decorate;
using ControlFreak2;
using DrawSystem;
using FIMSpace.FOptimizing;
using Frame.Render;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Protos;
using System;
using System.Collections.Generic;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.CameraModule;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.RunTime.Spline;
using TPS.UI;
using TPSData;
using UniRx;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureCity : ProcedureBase
{
  private ProcedureCity.LoadState _state;
  private const string ROOM_NAME = "NewMainScene";
  public const string ROOM_SCENE = "Assets/Scenes/NewMainScene.unity";
  private static int incipientWinID = LuaWindowConfig.MainWindow_Roam;
  public Quaternion characterLevelRot;
  public Vector3 characterLeavePos;
  public bool lockCharacterExitState;
  private AstarPath active;

  private bool beAutoGuid => GameEntry.Lua.BeAutoGuid();

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.AsyncProgress();
  }

  protected async void AsyncProgress()
  {
    Application.backgroundLoadingPriority = ThreadPriority.High;
    ResourceManager.DynamicSetLoadResourceAgentHelper(256 /*0x0100*/);
    int num = await UniTask.DelayFrame(0);
    AudioStringProcessor.ClearCache();
    this.BeforeStartProgress();
    this.StartProgress();
    QuestEvent.BeforeEnterRoom();
  }

  private void BeforeStartProgress()
  {
    this._state = ProcedureCity.LoadState.None;
    this.SetSeed(Guid.NewGuid().GetHashCode());
    this.ProgressInitManager();
    Singleton<URPRenderManager>.GetInstance().EnemyVFXEnable(false);
  }

  protected override void UnLoadUnUseScene()
  {
    string[] loadedSceneAssetNames = GameEntry.Scene.GetLoadedSceneAssetNames();
    for (int index = 0; index < loadedSceneAssetNames.Length; ++index)
    {
      if (!(loadedSceneAssetNames[index] == "Assets/Scenes/NewMainScene.unity") && !GameEntry.Scene.SceneIsUnloading(loadedSceneAssetNames[index]))
        GameEntry.Scene.UnloadScene(loadedSceneAssetNames[index]);
    }
  }

  private void StartProgress()
  {
    if (SceneManager.GetActiveScene().name != "NewMainScene")
      this.LoadScene("Assets/Scenes/NewMainScene.unity", (object) this);
    else
      this.SecondStepOnLoadSceneEnd();
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    if (this._state != ProcedureCity.LoadState.Finish)
      return;
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    Singleton<GameGlobalManager>.GetInstance().OnUpdate(elapseSeconds, realElapseSeconds);
    Singleton<GameGlobalManager>.GetInstance().OnLateUpdate(elapseSeconds, realElapseSeconds);
    Singleton<AudioManager>.GetInstance().BattleUpdate();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    this.LeaveProcedure();
    this.RemoveGlobalEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>((this).SetAntiAliasing));
    base.OnLeave(procedureOwner, isShutdown);
  }

  private async void LeaveProcedure()
  {
    await UniTask.SwitchToMainThread();
    Singleton<UICameraManager>.instance.SetUIAudioListenerActive(true);
    BattleSingletonBase<FightDataManager>.SafeExit();
    Singleton<AudioManager>.instance.InteractableAudioStop();
    GameGlobalManager.Token.Cancel();
    GameGlobalManager.LoadTask?.Clear();
    BattleSingletonBase<TeamManager>.SafeExit();
    BattleSingletonBase<SplineManager>.SafeExit();
    BattleSingletonBase<MapManager>.SafeExit();
    BattleSingletonBase<EntityManager>.SafeExit();
    BattleSingletonBase<ParabolaManager>.SafeExit();
    BattleSingletonBase<BezeirCurveManager>.SafeExit();
    BattleSingletonBase<CharacterManager>.SafeExit();
    BattleSingletonBase<CameraManager>.SafeExit();
    BattleSingletonBase<SkillManager>.SafeExit();
    BattleSingletonBase<PlayerManager>.SafeExit();
    DynamicParamsPool.Clear();
    BattleSingletonBase<InteractiveManager>.SafeExit();
    BattleSingletonBase<AlliedManager>.SafeExit();
    Singleton<RoomManagerDemo>.SafeExit();
    BattleSingletonBase<TimelineManager>.SafeExit();
    Singleton<VideoManager>.SafeExit();
    Singleton<CutSceneManager>.SafeExit();
    BattleSingletonBase<InteractButtonManager>.SafeExit();
    Singleton<DecorateManager>.SafeExit();
    BattleSingletonBase<EffectManager>.SafeExit();
    BattleSingletonBase<AudioManager>.SafeExit();
    BattleSingletonBase<BuffManager>.SafeExit();
    BattleSingletonBase<CharacterManager>.SafeExit();
    BattleSingletonBase<EnvironmentManager>.SafeExit();
    BattleSingletonBase<EnemyManager>.SafeExit();
    UIProfileManager.UnloadAnimatorController();
    if ((UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null)
    {
      Canvas componentInChildren = CF2Input.activeRig.GetComponentInChildren<Canvas>();
      if ((bool) (UnityEngine.Object) componentInChildren)
        componentInChildren.renderMode = RenderMode.ScreenSpaceOverlay;
    }
    BattleSingletonBase<ContextManager>.SafeExit();
    Singleton<ExcelDataLoader>.GetInstance().ForceClean();
  }

  protected virtual void OnDestroy(IFsm<IProcedureManager> procedureOwner)
  {
    Singleton<FightDataManager>.GetInstance().ExitBattle();
    base.OnDestroy(procedureOwner);
  }

  protected override void OnLoadSceneSuccess(object sender, GameEventArgs e)
  {
    if (((LoadSceneSuccessEventArgs) e).UserData != this)
      return;
    this.SecondStepOnLoadSceneEnd();
  }

  private void SecondStepOnLoadSceneEnd() => this.ProgressOnLoadSceneSuccessAsync();

  protected override void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
    ShowEntitySuccessEventArgs ne = (ShowEntitySuccessEventArgs) e;
    if (ne.EntityLogicType == typeof (SelfObject) || ne.EntityLogicType == typeof (PlayerObject) || ne.EntityLogicType == typeof (CharacterObject))
      this.OnLoadCharacter(ne);
    else if (ne.EntityLogicType == typeof (EntityObject))
    {
      ne.Entity.OnShowNextFrame(ne.UserData);
    }
    else
    {
      if (!(ne.EntityLogicType == typeof (EffectObject)))
        return;
      ne.Entity.OnShowNextFrame(ne.UserData);
    }
  }

  protected override void OnLoadLuaWindowSuccess(object sender, GameEventArgs e)
  {
    if (!(e is OpenLuaWindowSuccessEventArgs successEventArgs))
      return;
    string winName;
    LuaWindowConfig.GetWindowNameByID(ProcedureCity.incipientWinID, out winName);
    if ((UnityEngine.Object) successEventArgs.Window != (UnityEngine.Object) null)
    {
      if (!(successEventArgs.Window.name == winName))
        return;
      UniRx.Async.UniTaskExtensions.Forget(this.OnLoadGameBattleWindowSuccess());
    }
    else
      LogManager.LogError("[OnLoadLuaWindowSuccess] ne.Window == null!");
  }

  private void ProgressInitialCutScene()
  {
    int initialCutScene = LevelParameterData.GetInitialCutScene();
    if (initialCutScene == 0)
      this.ProgressDialogue(0);
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(initialCutScene, new Action(this.CommonBlock), (Action) (() => this.ProgressDialogue(0)));
  }

  private void ProgressDialogue(int index)
  {
    int startFungId = LevelParameterData.GetStartFungID(index);
    if (startFungId > 0)
    {
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(startFungId);
      this.CommonBlock();
      MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) (() => Timing.CallDelayed(0.0f, (Action) (() =>
      {
        ++index;
        this.ProgressDialogue(index);
      }))));
    }
    else
      this.ProgressCutScene();
  }

  private void ProgressCutScene()
  {
    int startCutScene = LevelParameterData.GetStartCutScene();
    if (startCutScene == 0)
      this.ProgressOnCutSceneEnd();
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(startCutScene, new Action(this.CommonBlock), new Action(this.ProgressOnCutSceneEnd));
  }

  private void CommonBlock()
  {
    GameGlobalManager.Pause(PauseFlag.Common);
    this.UICloseLoadingWindow();
  }

  private void ResumeBlock()
  {
    GameGlobalManager.Resume(PauseFlag.Common);
    CheatCommands.CommandSetQuest(false);
    SceneManager.SetActiveScene(SceneManager.GetSceneByName("NewMainScene"));
    Singleton<CharacterManager>.GetInstance().Character.AddState(StateFlag.BlockAim);
    InputRig.globalInput = true;
  }

  private void ProgressOnCutSceneEnd()
  {
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.CutPlayEnd);
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameFight);
    ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ => Singleton<MapManager>.instance.activeRoom != null))), (Action<long>) (_ =>
    {
      Singleton<MapManager>.instance.PlayerAmbientMusic(Singleton<MapManager>.instance.activeRoom.roomSht);
      int resID = this.beAutoGuid ? 61250298 : Singleton<MapManager>.instance.activeRoom.roomSht.PeaceSounds;
      Singleton<AudioManager>.GetInstance().PlayBGM(resID);
      Singleton<MapManager>.instance.SetBaseRTPC(Singleton<MapManager>.instance.activeRoom.roomSht);
      Singleton<MapManager>.instance.SetRTPCByTime();
      Singleton<MapManager>.instance.activeRoom.SetRoomState(RoomState.ReadlyFight);
      this.ProgressOnCameraAnim();
    }));
  }

  private void ProgressOnCameraAnim()
  {
    if ((UnityEngine.Object) Singleton<CharacterManager>.GetInstance().CharacterObj != (UnityEngine.Object) null)
      Singleton<CharacterManager>.GetInstance().CharacterObj.OnCameraChange(CameraOffsetType.Walk);
    OptimizersManager.SetNewMainCamera(Singleton<CameraManager>.GetInstance().MainCamera);
    Singleton<QuestManager>.GetInstance().OpenAllQuest();
    QuestEvent.StartBattleCameraMove();
    int linkTimeline = LevelParameterData.GetLinkTimeline(0);
    if (linkTimeline == 0 || Singleton<GameSettingManager>.GetInstance().GetGamePlaySetting().IsShowTimeline)
    {
      this.ProgressFighting();
    }
    else
    {
      this.CommonBlock();
      Singleton<CutSceneManager>.instance.EnterTimelineCutscene(linkTimeline, new Action(this.OnCameraAnimation), new Action(this.ProgressFighting));
    }
  }

  private void OnCameraAnimation()
  {
    RenderMachineMgr.EnterState(RenderStateType.FightingState);
    this.UICloseLoadingWindow();
  }

  private void ProgressFighting()
  {
    this.ResumeBlock();
    Singleton<CharacterManager>.GetInstance().Character.RemoveState(StateFlag.UnArm);
    foreach (IBeUnitState self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      self.RemoveState(StateFlag.InPreparation);
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.ProcedureBattle);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", SpawnerIncident.CameraEnd);
    ResourceManager.DynamicSetLoadResourceAgentHelper(256 /*0x0100*/);
    QuestEvent.CutCameraFinish();
    QuestEvent.SpecificLevelLoadFinish(Singleton<LevelManager>.instance.levelID);
    Singleton<CameraManager>.GetInstance().SetNearClipPlane(0.01f);
    if (this.beAutoGuid)
      Singleton<MapManager>.instance.SetMapCanvasActive(false);
    Singleton<LevelManager>.instance.EnterMainScene();
    this.UICloseLoadingWindow();
    AutoReconnectController.IsOpen = true;
    if (this.beAutoGuid || Singleton<LevelManager>.instance.lastLevelID != 0 || Singleton<CharacterManager>.instance.Character == null)
      return;
    int characterId = Singleton<CharacterManager>.instance.characterID;
    int frameId = Singleton<CharacterManager>.instance.Character.frameID;
    if (characterId == 0 || frameId == 0)
      return;
    int characterFrameSuitId = Singleton<CharacterManager>.instance.Character.GetCharacterFrameSuitID();
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSuitSht>(characterFrameSuitId);
    if (frameSuitSht == null)
      return;
    Singleton<AudioManager>.instance.PlayUICharacterVoice(61250492, characterId, frameId, frameSuitSht.SuitOrder - 2);
  }

  private void OnLoadCharacter(ShowEntitySuccessEventArgs ne)
  {
    if (this._state == ProcedureCity.LoadState.Finish || !Singleton<TeamManager>.GetInstance().PreLoadTeam())
      return;
    this._state = ProcedureCity.LoadState.Finish;
    this.OnLoadCompleteAsync();
  }

  private async UniTask OnLoadGameBattleWindowSuccess()
  {
    int num = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    await Singleton<MapManager>.GetInstance().CharacterEnterFirstRoom();
    this.ProgressGameFight();
  }

  private void ProgressGameFight()
  {
    ProcedureCity.ExecuteQuestEvent();
    Singleton<SkillUIManager>.GetInstance().SetBattleUICanvasMode();
    LuaCSharpBridgeUtil.DispatchCurrentCharacter();
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.ProcedureBattle);
    this.ProgressInitialCutScene();
    this.AddGlobalEvent();
    this.CreatePet();
    GameGlobalManager.LoadTask.SetLoadLimit(256 /*0x0100*/);
    Singleton<MapManager>.instance.DispatchRegisterObjectEvent();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("EnterCityAfter");
    GlobalEvent.DispatchEvent("LuaProgressCity");
  }

  private void CreatePet()
  {
    if (Singleton<LevelManager>.instance.levelPetData == null)
      return;
    Vector3 posAroundCharacter = Singleton<AlliedManager>.instance.GetPetRandomPosAroundCharacter();
    Singleton<AlliedManager>.instance.CreateNewPetByLevelPetData(Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject.transform.position + posAroundCharacter);
  }

  private static void ExecuteQuestEvent()
  {
    QuestEvent.LoadFinish();
    if (Singleton<LevelManager>.instance.levelSht.NodeType != TPSData.NodeType.Normal)
      return;
    QuestEvent.NormalLoadFinish();
  }

  private void ProgressInitManager()
  {
    Singleton<FightDataManager>.GetInstance().OnEnter();
    FightDataManager.ClearStoryBreakCacheData();
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameReady);
    Singleton<GameGlobalManager>.GetInstance().OnEnter();
    Singleton<CharacterManager>.GetInstance().OnEnter();
    Singleton<ContextManager>.GetInstance().OnEnter();
    Singleton<BuffManager>.GetInstance().OnEnter();
    Singleton<SkillManager>.GetInstance().OnEnter();
    Singleton<EntityManager>.GetInstance().OnEnter();
    Singleton<InteractiveManager>.GetInstance().OnEnter();
    Singleton<AlliedManager>.GetInstance().OnEnter();
    Singleton<TeamManager>.GetInstance().OnEnter();
    Singleton<SplineManager>.GetInstance().OnEnter();
    Singleton<SummonedManager>.GetInstance().OnEnter();
    Singleton<EffectManager>.GetInstance().OnEnter();
    Singleton<RoomNavigationManager>.GetInstance().OnEnter();
    Singleton<SurfaceManager>.GetInstance().OnEnter();
    Singleton<CutSceneManager>.GetInstance().InitData();
    Singleton<TimelineManager>.GetInstance().OnEnter();
    Singleton<VideoManager>.GetInstance().OnEnter();
    Singleton<PlayerManager>.GetInstance().OnEnter();
    Singleton<ParabolaManager>.GetInstance().OnEnter();
    Singleton<BezeirCurveManager>.GetInstance().OnEnter();
    Singleton<CinemaPlayManager>.GetInstance();
    Singleton<RoomManagerDemo>.GetInstance().OnEnter();
    Singleton<WeaponWallManager>.GetInstance();
    Singleton<MaterialDataManager>.GetInstance().OnEnter();
    Singleton<InteractButtonManager>.GetInstance().OnEnter();
    Singleton<DecorateManager>.GetInstance().OnEnter();
    Singleton<AIMovementManager>.GetInstance().OnEnter();
    Singleton<DrawSystemPool>.GetInstance().OnEnter();
  }

  private async void ProgressOnLoadSceneSuccessAsync()
  {
    if ((UnityEngine.Object) this.active == (UnityEngine.Object) null)
      this.active = GameObject.Find("[---------managers-------] ").transform.Find("AStarPath").GetComponent<AstarPath>();
    ((Component) this.active).gameObject.SetActive(true);
    int num = await UniTask.DelayFrame(0);
    this.ProgressOnLoadSceneSuccess();
  }

  private void ProgressOnLoadSceneSuccess()
  {
    Singleton<UICameraManager>.instance.SetUIAudioListenerActive(false);
    this.ProgressInitCamera();
    Singleton<UIResManager>.instance.Load3DConfig();
    Singleton<CameraManager>.GetInstance().OnEnter();
    this.InitSkillMode();
  }

  private async void OnLoadCompleteAsync()
  {
    UniTask<int> uniTask = UniTask.DelayFrame(0);
    int num1 = await uniTask;
    this.OnLoadComplete();
    uniTask = UniTask.DelayFrame(0);
    int num2 = await uniTask;
    this.SetMainUI();
  }

  private void OnLoadComplete()
  {
    this.HideCharacter();
    ProcedureCity.incipientWinID = !this.beAutoGuid ? LuaWindowConfig.MainWindow_Roam : LuaWindowConfig.LevelWindow;
    Singleton<UICameraManager>.instance.ResetCameraDepth();
    Canvas componentInChildren = CF2Input.activeRig.GetComponentInChildren<Canvas>();
    componentInChildren.renderMode = RenderMode.ScreenSpaceCamera;
    componentInChildren.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    componentInChildren.gameObject.layer = LayerManager.UI;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("GameEventInteractionRegisterStart");
  }

  private void HideCharacter()
  {
  }

  private void InitSkillMode()
  {
    Singleton<SkillUIManager>.GetInstance().InitSkillGroupUI((SkillUIBase.LoadCallBack) (obj => this.InitSkillModeAfter()));
  }

  private void InitSkillModeAfter()
  {
    Singleton<SkillUIManager>.instance.SetSkillScreenActive(false);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(false);
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.ProcedureBattle);
    this.PreLoadTeam();
  }

  private async void PreLoadTeam()
  {
    int num = await UniTask.DelayFrame(0);
    Singleton<TeamManager>.GetInstance().PreLoadTeam();
  }

  private void SetMainUI()
  {
    RenderMachineMgr.EnterState(RenderStateType.MainState);
    GameEntry.Lua.OpenUIWindow(ProcedureCity.incipientWinID);
  }

  private void ProgressInitCamera()
  {
    Singleton<UICameraManager>.instance.RestoreCtrlCamera();
    Opsive.Shared.Events.EventHandler.RegisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>((this).SetAntiAliasing));
    GameSettingGraphicsData graphicsSettingData = Singleton<GameSettingManager>.GetInstance().GetGraphicsSettingData();
    if (graphicsSettingData == null)
      return;
    this.SetAntiAliasing(graphicsSettingData.GameSettingGraphicsCustom.antiAliasing);
  }

  private void AddGlobalEvent()
  {
    GlobalEvent.AddEvent("ChangeTeamMainPosCharacter", new EventHandle(this.OnChangeCharacter));
    GlobalEvent.AddEvent("ChangeTeamMainPosPet", new EventHandle(this.OnChangePet));
    GlobalEvent.AddEvent("UnloadTeamMainPosPet", new EventHandle(this.OnUnloadPet));
    GlobalEvent.AddEvent((Enum) NetRspType.ChangeWeaponResponse, new EventHandle(this.OnChangeWeaponEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int>("ChangeCharacterAccessoryPrefab", new Action<int, int, int, int>(this.OnChangeAccessoryEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int>("ChangeSceneCommonAccessory", new Action<int, int, int, int>(this.OnChangeCommonAccessoryEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int>("CloseSceneCommonAccessory", new Action<int, int, int>(this.OnCloseCommonAccessoryEvent));
    GlobalEvent.AddEvent((Enum) NetRspType.ChangeFrameSkinResponse, new EventHandle(this.OnChangeCharacterSkin));
    GlobalEvent.AddEvent("ChangeFrameColor", new EventHandle(this.OnChangeCharacterFrameColor));
  }

  private void RemoveGlobalEvent()
  {
    GlobalEvent.RemoveEvent("ChangeTeamMainPosCharacter", new EventHandle(this.OnChangeCharacter));
    GlobalEvent.RemoveEvent("ChangeTeamMainPosPet", new EventHandle(this.OnChangePet));
    GlobalEvent.RemoveEvent("UnloadTeamMainPosPet", new EventHandle(this.OnUnloadPet));
    GlobalEvent.RemoveEvent((Enum) NetRspType.ChangeWeaponResponse, new EventHandle(this.OnChangeWeaponEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int>("ChangeCharacterAccessoryPrefab", new Action<int, int, int, int>(this.OnChangeAccessoryEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int>("ChangeSceneCommonAccessory", new Action<int, int, int, int>(this.OnChangeCommonAccessoryEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int>("CloseSceneCommonAccessory", new Action<int, int, int>(this.OnCloseCommonAccessoryEvent));
    GlobalEvent.RemoveEvent((Enum) NetRspType.ChangeFrameSkinResponse, new EventHandle(this.OnChangeCharacterSkin));
    GlobalEvent.RemoveEvent("ChangeFrameColor", new EventHandle(this.OnChangeCharacterFrameColor));
  }

  private void OnChangeCharacter(params object[] objs)
  {
    if (GameEntry.Lua.BeAutoGuid())
      return;
    int int32 = Convert.ToInt32(objs[0]);
    if (int32 <= 0 || Singleton<LevelManager>.instance.battleModeType != BattleModeType.InSimplerBattle)
      return;
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) Singleton<CharacterManager>.instance.Character);
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(int32, ItemType.Frame);
    if (bagItemData == null)
      LogManager.LogError($"Dont Find seqID={int32}的fram数据");
    else if (itemDataByCharacter != null && itemDataByCharacter.SeqID == int32)
    {
      this.ChangeCharacterSkin(int32, bagItemData.CurrentSkin);
    }
    else
    {
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(bagItemData.ItemID);
      if (shtByItemLinkId == null)
        return;
      Singleton<CharacterManager>.instance.mainPosFrameSeqID = int32;
      Singleton<LevelManager>.instance.SetCharacterSquad(new Dictionary<int, ItemData>()
      {
        {
          1,
          bagItemData
        }
      });
      Singleton<TeamManager>.instance.CreateAndChangeCityCharacterByFrame(shtByItemLinkId.ID, (Action) (() => Singleton<LevelManager>.instance.ResetCharaModBuffs()));
    }
  }

  private void OnChangePet(params object[] objs)
  {
    if (GameEntry.Lua.BeAutoGuid())
      return;
    int int32 = Convert.ToInt32(objs[0]);
    if (int32 <= 0)
      return;
    PetItemData petItemData = Singleton<LevelManager>.instance.levelPetData?.petItemData;
    if (GameEntry.Lua.GetGeneralItemData<PetItemData>(int32, ItemType.Pet) == null)
    {
      LogManager.LogError($"Dont Find seqID={int32}的PetItemData数据");
    }
    else
    {
      if (petItemData != null && petItemData.SeqID == int32)
        return;
      Singleton<TeamManager>.instance.ChangePetData(int32);
    }
  }

  private void OnUnloadPet(params object[] objs)
  {
    if (GameEntry.Lua.BeAutoGuid())
      return;
    Singleton<TeamManager>.instance.ChangePetData(0);
  }

  private void OnChangeWeaponEvent(params object[] objs)
  {
    ChangeWeaponResponse changeWeaponResponse = objs[0] as ChangeWeaponResponse;
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(Singleton<CharacterManager>.instance.Character?.characterSht?.ID ?? default);
    if (dataByCharacterId != null && changeWeaponResponse.FrameSeqID != dataByCharacterId.SeqID)
      return;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(GameEntry.Lua.GetBagItemData(changeWeaponResponse.WeaponSeqID, ItemType.Weapon).ItemID);
    if (itemSht == null || itemSht.LinkID <= 0)
      return;
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(itemSht.LinkID);
    if (weaponSht == null)
      return;
    Singleton<CharacterManager>.instance.Character?.ReplaceWeaponModel(weaponSht.ID);
  }

  private void OnChangeAccessoryEvent(int seqID, int skinID, int areaID, int frameAccShtID)
  {
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(Singleton<CharacterManager>.instance.Character?.characterSht?.ID ?? default);
    if (dataByCharacterId == null || skinID != dataByCharacterId.CurrentSkin || dataByCharacterId.SeqID != seqID)
      return;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    character.ReplaceAccessoryModel(new Dictionary<int, int>()
    {
      {
        areaID,
        frameAccShtID
      }
    });
  }

  private void OnChangeCommonAccessoryEvent(
    int seqID,
    int skinID,
    int areaID,
    int frameCommonAccShtID)
  {
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(Singleton<CharacterManager>.instance.Character?.characterSht?.ID ?? default);
    if (dataByCharacterId == null || skinID != dataByCharacterId.CurrentSkin || dataByCharacterId.SeqID != seqID)
      return;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    character.ReplaceCommonAccessoryModel(new Dictionary<int, int>()
    {
      {
        areaID,
        frameCommonAccShtID
      }
    });
  }

  private void OnCloseCommonAccessoryEvent(int seqID, int skinID, int areaID)
  {
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(Singleton<CharacterManager>.instance.Character?.characterSht?.ID ?? default);
    if (dataByCharacterId == null || skinID != dataByCharacterId.CurrentSkin || dataByCharacterId.SeqID != seqID)
      return;
    Singleton<CharacterManager>.instance.Character?.RmvCommonAccessoryModelByArea(areaID);
  }

  private void OnChangeCharacterFrameColor(params object[] objs)
  {
    AccessoryType accessoryType = (AccessoryType) objs[0];
    int int32 = Convert.ToInt32(objs[1]);
    Convert.ToInt32(objs[2]);
    if (Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(int32) == null)
    {
      LogManager.LogError($"cant find FrameSuitSht suitID={int32}");
    }
    else
    {
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) Singleton<CharacterManager>.instance.Character);
      if (itemDataByCharacter == null)
        return;
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(itemDataByCharacter.CurrentSkin);
      if (shtByItemLinkId == null)
      {
        LogManager.LogError($"cant find frameSuitSht CurrentSkin={itemDataByCharacter.CurrentSkin}");
      }
      else
      {
        if (shtByItemLinkId.ID != int32)
          return;
        if (accessoryType == AccessoryType.Frame)
          Singleton<CharacterManager>.instance.Character.characterAccessoryData?.ResetAccessoryFrameColor();
        else
          Singleton<CharacterManager>.instance.Character.characterAccessoryData?.ResetCommonAccColor(accessoryType);
      }
    }
  }

  private void OnChangeCharacterSkin(params object[] objs)
  {
    ChangeFrameSkinResponse frameSkinResponse = objs[0] as ChangeFrameSkinResponse;
    this.ChangeCharacterSkin(frameSkinResponse.FrameSeqID, frameSkinResponse.SkinID);
  }

  private void ChangeCharacterSkin(int seqID, int suitID)
  {
    if (ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(suitID) == null)
    {
      LogManager.LogError($"cant find FrameSuitSht suitID={suitID}");
    }
    else
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) character);
      if (itemDataByCharacter != null && itemDataByCharacter.SeqID != seqID || itemDataByCharacter != null && itemDataByCharacter.CurrentSkin == suitID)
        return;
      Singleton<LevelManager>.instance.ReplaceCharacterSkin(character.characterSht.ID, suitID);
      Singleton<TeamManager>.instance.CreateAndChangeCityCharacterByFrame(character.frameSht.ID, (Action) (() => { }));
    }
  }

  private enum LoadState
  {
    None,
    Finish,
  }
}
