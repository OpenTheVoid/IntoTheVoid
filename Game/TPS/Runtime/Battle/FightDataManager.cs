// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.FightDataManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using CODEROR.Scripts.Battle.Multiplayer;
using DrawSystem;
using Frame.Render;
using GameFramework;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Guirao.UltimateTextDamage;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.RunTime.Spline;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;



#nullable disable
namespace TPS.RunTime.Battle;

public class FightDataManager : BattleSingletonBase<FightDataManager>
{
  public static float EnemySpawnerAngle;
  public static float challengeRemainMS;
  private static CoroutineHandle corHandle;
  private static bool hadClearBattleData;
  public static bool cutSceneEnd;
  public static bool examCutSceneEnd;
  public static List<QuestRewardRequest> rewardRequestList;
  private static List<BattleQuestRewardRequest> battleQuestRewardRequests;
  public static List<SettleDataResponse> settleDataRespList;
  public static ExaminationSettleResponse examinationSettleResponse;
  public static List<SceneGameSettleDataPush> sceneGameSettleDataPushList;
  private static bool addQuestRewardEvent;
  private static List<SettleDataResponse> storyBreakCache;
  public static int QuestRequestID;
  public static bool IsShowCalculateWin;
  private static float startJumpTime;
  private static int inAirDeadEmyCount;
  private static CoroutineHandle mechaAirStayCoroutine;
  private static float lastMechaAirStayEventTime;
  public static float BattleTimer;
  public static float MultiplayerBattleTimer;
  public static bool calculateBattleTimer;
  private static Dictionary<EnmType, int> emyDeadCountDict;
  private static Dictionary<int, (int, int)> mechaWithAlliedRankExpDict;
  private static Dictionary<ExpType, List<int>> rankShtDic;
  private static Dictionary<int, int> rankUpDict;

  public float BattleTime { get; private set; }

  public static GameState GameState { get; private set; }

  public static GameState HappenedState { get; private set; }

  public static EndlessWaveCalculateType endlessWaveCalculateType { get; private set; }

  public override void OnEnter()
  {
    base.OnEnter();
    Singleton<ContextManager>.GetInstance().OnEnter();
    FightDataManager.HappenedState = GameState.Null;
    FightDataManager.hadClearBattleData = false;
    AutoReconnectController.IsOpen = false;
    FightDataManager.EnemySpawnerAngle = 60f;
    FightDataManager.endlessWaveCalculateType = EndlessWaveCalculateType.Normal;
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>("OnChallengeTimer", new Action<float>(FightDataManager.ChallengeTimerEvent));
    FightDataManager.InitialRecordData();
    FightDataManager.InitialNetCacheData();
    FightDataManager.InitQuestEventData();
    this.InitNewTowerBuildData();
    this.BattleTime = 0.0f;
    GameGlobalManager.s_OnApplicationLogicUpdate += new Action<float>(this.OnLogicUpdate);
  }

  protected override void OnExit()
  {
    base.OnExit();
    GameGlobalManager.s_OnApplicationLogicUpdate -= new Action<float>(this.OnLogicUpdate);
    BattleSingletonBase<ContextManager>.SafeExit();
    FightDataManager.HappenedState = GameState.Null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>("OnChallengeTimer", new Action<float>(FightDataManager.ChallengeTimerEvent));
    if (!FightDataManager.hadClearBattleData)
      FightDataManager.ClearBattleData((Action) null);
    FightDataManager.DisposeRecordData();
    FightDataManager.DisposeNetCacheData();
    FightDataManager.DisposeQuestEventData();
    this.DisposeNewTowerBuildData();
    Singleton<WheelManager>.instance.Clear();
    GlobalEvent.DispatchEvent("CloseBattleWindow");
    FightDataManager.challengeRemainMS = 0.0f;
    Singleton<AudioManager>.instance.disEnableWeakVoice = false;
  }

  private void OnLogicUpdate(float deltaTime)
  {
    if (!FightDataManager.GameIsFight())
      return;
    this.BattleTime += GameGlobalManager.GlobalDeltaTime;
  }

  private static void ChallengeTimerEvent(float remainTimer)
  {
    FightDataManager.challengeRemainMS = remainTimer;
  }

  public static void SetEndlessWaveContinue(EndlessWaveCalculateType calculateType)
  {
    try
    {
      FightDataManager.endlessWaveCalculateType = calculateType;
      FightDataManager.SetGameState(GameState.EndlessWaveContinue);
    }
    catch (Exception ex)
    {
      LogManager.LogError("SetEndlessWaveContinue encountered an error: " + ex.Message);
    }
  }

  public static void ResetEndlessWaveContinueType()
  {
    FightDataManager.endlessWaveCalculateType = EndlessWaveCalculateType.Normal;
  }

  public static void SetGameState(GameState gameState, bool isRoomEvent = false)
  {
    if ((FightDataManager.GameState & gameState) == GameState.Null && !FightDataManager.StateIsBlock(gameState) && (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || isRoomEvent || gameState != GameState.GamePass && gameState != GameState.EndlessWaveContinue))
    {
      FightDataManager.GameState = gameState;
      FightDataManager.HappenedState |= gameState;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameState>("GameStateChange", gameState);
      if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() && gameState == GameState.GameFight)
        Opsive.Shared.Events.EventHandler.ExecuteEvent("GameStart");
      if (gameState <= GameState.GameEnd)
      {
        if (gameState <= GameState.GamePass)
        {
          switch (gameState - 1)
          {
            case GameState.Null:
              return;
            case GameState.GameReady:
              FightDataManager.StartCalculateTime();
              return;
            case GameState.GameFight:
              goto label_20;
            case GameState.GameReady | GameState.GameFight:
              return;
            default:
              if (gameState == GameState.GamePass)
                break;
              goto label_20;
          }
        }
        else
        {
          if (gameState == GameState.GameBreak)
            return;
          if (gameState != GameState.GameDefeat && gameState != GameState.GameEnd)
            goto label_20;
        }
        FightDataManager.EnterBattleEndFlow();
        return;
      }
      if (gameState <= GameState.GameCalculate)
      {
        if (gameState == GameState.CutPlay || gameState == GameState.GameNetReconnect || gameState == GameState.GameCalculate)
          return;
      }
      else if (gameState != GameState.EndlessWaveContinue)
      {
        if (gameState == GameState.CutPlayEnd || gameState == GameState.GameVictoryCameraMove)
          return;
      }
      else
      {
        FightDataManager.EnterEndlessBattlePassFlow();
        return;
      }
label_20:
      throw new ArgumentOutOfRangeException(nameof (gameState), (object) gameState, (string) null);
    }
  }

  private static bool StateIsBlock(GameState newState)
  {
    return (FightDataManager.HappenedState & newState) != GameState.Null && (GameState.JustOnceState & newState) != 0;
  }

  public static bool FightIsEnd() => (FightDataManager.HappenedState & GameState.FightEnd) != 0;

  public static bool FightIsFail() => (FightDataManager.HappenedState & GameState.FightFail) != 0;

  public static bool FightIsSuccess() => (FightDataManager.HappenedState & GameState.GamePass) != 0;

  public static bool GameIsFight() => (FightDataManager.HappenedState & GameState.GameFight) != 0;

  private static void InitialRecordData()
  {
    FightDataManager.BattleTimer = 0.0f;
    FightDataManager.chestlingHadSpawnerNum = 0;
    FightDataManager.hadKillChestlingNum = 0;
    FightDataManager.InteractiveShootScore = 0;
    FightDataManager.ShootingRangeShotScore = 0;
    FightDataManager.ShootingRangeShotCount = 0;
    FightDataManager.ShootingRangeCriticalShotCount = 0;
    FightDataManager.ShootingRangeCriticalShotScore = 0;
    FightDataManager.rankUpDict = new Dictionary<int, int>();
    FightDataManager.emyDeadCountDict = new Dictionary<EnmType, int>();
    FightDataManager.emyNumDict = new Dictionary<int, int>();
    FightDataManager.fightExpDataRecord = new FightExpDataRecord();
    FightDataManager.questTimerData = new QuestTimerData();
    FightDataManager.buffTierBonusData = new BuffTierBonusData();
    FightDataManager.DroppedAwardItems = new Dictionary<int, int>(5);
    FightDataManager.TmpDroppedAwardItems = new Dictionary<int, int>(5);
    MonoEventManager.s_OnApplicationFixedUpdate += new ApplicationVoidCallback(FightDataManager.OnUpdate);
  }

  private static void InitialNetCacheData()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.BattleQuestRewardResponse, new EventHandle(FightDataManager.ReceiveBattleQuestRewardResponse));
    GlobalEvent.AddEvent((Enum) NetRspType.SettleDataResponse, new EventHandle(FightDataManager.ReceiveSettleDataResponse));
    GlobalEvent.AddEvent((Enum) NetRspType.ExaminationSettleResponse, new EventHandle(FightDataManager.ReceiveExaminationSettleResponse));
    GlobalEvent.AddEvent((Enum) NetRspType.SettleActivityLevelResponse, new EventHandle(FightDataManager.ReceiveSettleActivityLevelResponse));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneGameSettleDataPush, new EventHandle(FightDataManager.ReciveSceneSettleDataPush));
    FightDataManager.settleDataRespList = (List<SettleDataResponse>) null;
    FightDataManager.IsShowCalculateWin = false;
    FightDataManager.sceneGameSettleDataPushList = (List<SceneGameSettleDataPush>) null;
    FightDataManager.battleQuestRewardRequests = (List<BattleQuestRewardRequest>) null;
    FightDataManager.QuestRequestID = 0;
    if (LinqExtensions.IsNullOrEmpty<SettleDataResponse>((IList<SettleDataResponse>) FightDataManager.storyBreakCache))
      return;
    FightDataManager.settleDataRespList = new List<SettleDataResponse>();
    FightDataManager.settleDataRespList.AddRange((IEnumerable<SettleDataResponse>) FightDataManager.storyBreakCache);
  }

  private static void DisposeRecordData()
  {
    MonoEventManager.s_OnApplicationFixedUpdate -= new ApplicationVoidCallback(FightDataManager.OnUpdate);
    FightDataManager.fightExpDataRecord?.DisposeAllData();
    FightDataManager.questTimerData.Dispose();
    FightDataManager.buffTierBonusData?.Dispose();
    FightDataManager.StopCalculateTime();
    FightDataManager.emyDeadCountDict?.Clear();
    FightDataManager.DroppedAwardItems?.Clear();
    FightDataManager.TmpDroppedAwardItems?.Clear();
    FightDataManager.mechaWithAlliedRankExpDict?.Clear();
    FightDataManager.rankShtDic?.Clear();
    FightDataManager.emyNumDict?.Clear();
    FightDataManager.rankUpDict?.Clear();
    FightDataManager.emyDeadCountDict = (Dictionary<EnmType, int>) null;
    FightDataManager.DroppedAwardItems = (Dictionary<int, int>) null;
    FightDataManager.TmpDroppedAwardItems = (Dictionary<int, int>) null;
    FightDataManager.BattleTimer = 0.0f;
    FightDataManager.chestlingHadSpawnerNum = 0;
    FightDataManager.hadKillChestlingNum = 0;
    FightDataManager.InteractiveShootScore = 0;
    FightDataManager.ShootingRangeShotScore = 0;
    FightDataManager.ShootingRangeShotCount = 0;
    FightDataManager.ShootingRangeCriticalShotCount = 0;
    FightDataManager.ShootingRangeCriticalShotScore = 0;
    FightDataManager.accumulateGoldCount = 0;
  }

  private static void DisposeNetCacheData()
  {
    FightDataManager.rewardRequestList?.Clear();
    if (FightDataManager.addQuestRewardEvent)
      GlobalEvent.RemoveEvent((Enum) NetRspType.QuestRewardResponse, new EventHandle(FightDataManager.ReceiveQuestRewardResp));
    GlobalEvent.RemoveEvent((Enum) NetRspType.BattleQuestRewardResponse, new EventHandle(FightDataManager.ReceiveBattleQuestRewardResponse));
    GlobalEvent.RemoveEvent((Enum) NetRspType.SettleDataResponse, new EventHandle(FightDataManager.ReceiveSettleDataResponse));
    GlobalEvent.RemoveEvent((Enum) NetRspType.ExaminationSettleResponse, new EventHandle(FightDataManager.ReceiveExaminationSettleResponse));
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneGameSettleDataPush, new EventHandle(FightDataManager.ReciveSceneSettleDataPush));
    FightDataManager.battleQuestRewardRequests = (List<BattleQuestRewardRequest>) null;
    FightDataManager.examinationSettleResponse = (ExaminationSettleResponse) null;
    FightDataManager.settleDataRespList?.Clear();
    FightDataManager.sceneGameSettleDataPushList?.Clear();
    FightDataManager.addQuestRewardEvent = false;
    FightDataManager.IsShowCalculateWin = false;
  }

  private static void DisposeQuestEventData()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, GameObject>("OnCharacterGrounded", new Action<bool, GameObject>(FightDataManager.OnCharacterGroundedEventFun));
    if (FightDataManager.mechaAirStayCoroutine.IsValid)
      Timing.KillCoroutines(FightDataManager.mechaAirStayCoroutine);
    FightDataManager.startJumpTime = 0.0f;
    FightDataManager.inAirDeadEmyCount = 0;
    FightDataManager.lastMechaAirStayEventTime = 0.0f;
  }

  private static void StartCalculateTime() => FightDataManager.calculateBattleTimer = true;

  private static void StopCalculateTime() => FightDataManager.calculateBattleTimer = false;

  private static void InitQuestEventData()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, GameObject>("OnCharacterGrounded", new Action<bool, GameObject>(FightDataManager.OnCharacterGroundedEventFun));
    FightDataManager.startJumpTime = 0.0f;
    FightDataManager.inAirDeadEmyCount = 0;
    FightDataManager.lastMechaAirStayEventTime = 0.0f;
  }

  private static void EnterEndlessBattlePassFlow()
  {
    QuestEvent.FinishLevelType((int) Singleton<LevelManager>.instance.levelSht.NodeType);
    Singleton<FightCalculateService>.instance.StartCalculate(LuaCSharpBridgeUtil.GetEnterFightPort());
  }

  private static void EnterBattleEndFlow()
  {
    if (FightDataManager.FightIsSuccess())
      QuestEvent.FinishLevelType((int) Singleton<LevelManager>.instance.levelSht.NodeType);
    MonoSingleton<DialogueManager>.Instance.ForceSkipAllDialogue();
    Singleton<UIGuidManager>.instance.SetActive(false);
    BehaviorManager.instance?.PauseAllBehaviors();
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    Singleton<FightCalculateService>.instance.StartCalculate(LuaCSharpBridgeUtil.GetEnterFightPort());
    RenderMachineMgr.EnterState(RenderStateType.FightEndState);
  }

  private static void HideBattleUI()
  {
    UltimateTextDamageManager.ShowOrHide(false);
    Transform canvasRoot = Singleton<SkillUIManager>.GetInstance().GetCanvasRoot();
    if (canvasRoot != null)
    {
      GameObject gameObject = canvasRoot.gameObject;
      if (gameObject != null)
        gameObject.UICustomActive(false);
    }
    MonoSingleton<DialogueManager>.Instance.ForceSkipAllDialogue();
    Singleton<UIGuidManager>.instance.SetActive(false);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(false);
  }

  public static void StartFightCalculateDialogue()
  {
    GlobalEvent.DispatchEvent("BattleEndBlur");
    FightDataManager.StartFightPassFungus();
  }

  public static void StartFightPassFungus(bool toMap = false)
  {
    FightDataManager.cutSceneEnd = false;
    int endFunGu = Singleton<LevelManager>.instance.levelSht.EndFunGus[0];
    if (FightDataManager.FightIsSuccess())
    {
      if (endFunGu > 0)
        MonoSingleton<DialogueManager>.Instance.EnterDialogue(Singleton<ExcelDataLoader>.instance.Get<FungusSht>(endFunGu), new Action(FightDataManager.PlayerEndCutScene));
      else
        FightDataManager.PlayerEndCutScene();
    }
    else
      FightDataManager.ProgressOnCutSceneEnd();
  }

  private static void PlayerEndCutScene()
  {
    int endCutScene = LevelParameterData.GetEndCutScene();
    if (endCutScene == 0)
    {
      FightDataManager.ProgressOnLoadCutScene();
      FightDataManager.ProgressOnCutSceneEnd();
    }
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(endCutScene, new Action(FightDataManager.ProgressOnLoadCutScene), new Action(FightDataManager.ProgressOnCutSceneEnd));
  }

  public static void PlayExamCutscene()
  {
    FightDataManager.examCutSceneEnd = false;
    Singleton<CutSceneManager>.instance.NewLoadCutScene(61700043, (Action<CommonEntityObject>) (entityObject =>
    {
      FightDataManager.ProgressOnLoadCutScene();
      if (!(bool) (UnityEngine.Object) entityObject || !(bool) (UnityEngine.Object) entityObject.transform)
        return;
      SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
      if (!(bool) (UnityEngine.Object) characterObj || !(bool) (UnityEngine.Object) characterObj.transform)
        return;
      entityObject.transform.SetPositionAndRotation(characterObj.transform.position, characterObj.transform.rotation);
    }), (Action) (() =>
    {
      FightDataManager.ProgressOnExamCutsceneEnd();
      TimelineManager.SetCharacterVisible(false);
    }), false);
  }

  private static void ProgressOnLoadCutScene()
  {
  }

  private static void ProgressOnCutSceneEnd()
  {
    if (FightDataManager.cutSceneEnd)
      return;
    FightDataManager.cutSceneEnd = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("CalculateDialogueEnd");
  }

  private static void ProgressOnExamCutsceneEnd()
  {
    if (FightDataManager.examCutSceneEnd)
      return;
    FightDataManager.examCutSceneEnd = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("ExamCutsceneEnd");
  }

  public static void ClearBattleData(Action cbFun)
  {
    FightDataManager.hadClearBattleData = true;
    Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    RenderMachineMgr.EnterState(RenderStateType.JustPanelState);
    CursorManager.SetCursor(true);
    FightDataManager.FightEndQuestEventsDispatch();
    Singleton<FightDataManager>.GetInstance().ExitBattle();
    Singleton<FightCalculateService>.DestroyInstance();
    if (cbFun == null)
      return;
    cbFun();
  }

  public void ExitBattle() => this.ExitFromMain();

  private void ExitFromMain()
  {
    try
    {
      Singleton<AudioManager>.instance.InteractableAudioStop();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ExitBattle encountered an error: " + ex.Message));
    }
    finally
    {
      GameGlobalManager.LoadTask?.Clear();
      this.ResetManagers();
    }
  }

  public void ClearRecordManager()
  {
    BattleSingletonBase<BuffManager>.SafeExit();
    BattleSingletonBase<CharacterManager>.SafeExit();
    GameEntry.Lua.CloseAllWindow();
  }

  public void ResetManagers()
  {
    GameGlobalManager.Token.Cancel();
    EffectResAnimationManager.Clear();
    DynamicParamsPool.Clear();
    BattleSingletonBase<SplineManager>.SafeExit();
    BattleSingletonBase<ParabolaManager>.SafeExit();
    BattleSingletonBase<BezeirCurveManager>.SafeExit();
    BattleSingletonBase<NormalTokenManager>.SafeExit();
    BattleSingletonBase<WeakTokenManager>.SafeExit();
    BattleSingletonBase<MapManager>.SafeExit();
    BattleSingletonBase<RORSpawnManager>.SafeExit();
    BattleSingletonBase<ContextManager>.SafeExit();
    BattleSingletonBase<ThreatManager>.SafeExit();
    BattleSingletonBase<EffectManager>.SafeExit();
    BattleSingletonBase<DrawSystemPool>.SafeExit();
    BattleSingletonBase<SurfaceManager>.SafeExit();
    BattleSingletonBase<TeamManager>.SafeExit();
    BattleSingletonBase<EntityManager>.SafeExit();
    BattleSingletonBase<EnemyManager>.SafeExit();
    BattleSingletonBase<SummonedManager>.SafeExit();
    BattleSingletonBase<AlliedManager>.SafeExit();
    BattleSingletonBase<BuffManager>.SafeExit();
    BattleSingletonBase<SkillManager>.SafeExit();
    BattleSingletonBase<CharacterManager>.SafeExit();
    BattleSingletonBase<EnvironmentManager>.SafeExit();
    BattleSingletonBase<InteractiveManager>.SafeExit();
    BattleSingletonBase<EffectManager>.SafeExit();
    Timing.KillCoroutines();
    LuaCSharpBridgeUtil.ExitBattle();
    BattleSingletonBase<CameraManager>.SafeExit();
    BattleSingletonBase<RoomNavigationManager>.SafeExit();
    BattleSingletonBase<DamageInfoManager>.SafeExit();
    BattleSingletonBase<DamagePerformanceManager>.SafeExit();
    BattleSingletonBase<InteractButtonManager>.SafeExit();
    BattleSingletonBase<ShieldManager>.SafeExit();
    BattleSingletonBase<DotManager>.SafeExit();
    Singleton<CutSceneManager>.SafeExit();
    BattleSingletonBase<TimelineManager>.SafeExit();
    BattleSingletonBase<MaterialDataManager>.SafeExit();
    BattleSingletonBase<AudioManager>.SafeExit();
    BattleSingletonBase<ContextManager>.SafeExit();
    BattleSingletonBase<BarDataManager>.SafeExit();
    BattleSingletonBase<AIMovementManager>.SafeExit();
    DataHelper.DestroyAll();
    ReferencePool.ClearAll();
    GameObjectExtensions.DomainReset();
    Singleton<ExcelDataLoader>.GetInstance().ForceClean();
    BattleSingletonBase<BuffIconManager>.SafeExit();
  }

  public static void ReturnToMainState()
  {
    FightDataManager.ClearStoryBreakCacheData();
    int num = Singleton<LevelManager>.instance.levelSht.NeedBackPosition ? 1 : 0;
    int nearestCityId = Singleton<LevelManager>.instance.nearestCityID;
    Singleton<LevelManager>.instance.EnterNewLevel(num == 0 || nearestCityId <= 0 ? LevelManager.MainLevelID : nearestCityId, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null);
  }

  public static void ToMainStateWithClearBattleData()
  {
    FightDataManager.ClearBattleData(new Action(FightDataManager.ReturnToMainState));
  }

  public static void StartNextFight(
    int nextLevelID,
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> mechaDataList,
    Dictionary<int, ItemData> servantDataList,
    Dictionary<int, ItemData> towerDataList,
    PetItemData petItemData,
    List<ItemData> wheels)
  {
    GlobalEvent.DispatchEvent("StartNextLevelFight", (object) nextLevelID);
    Singleton<LevelManager>.instance.EnterNewLevel(nextLevelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels);
  }

  public static void EnterNextLevelWithKeepLevelData(int nextLevelID, bool repeat = false)
  {
    GlobalEvent.DispatchEvent("StartNextLevelFight", (object) nextLevelID);
    Singleton<LevelManager>.instance.EnterNextLevelWithKeepLevelData(nextLevelID, true, repeat);
  }

  public static void SetBattleActive(bool isShow)
  {
    if ((bool) (UnityEngine.Object) Singleton<CameraManager>.instance._stackCamerUniversal)
      Singleton<CameraManager>.instance._stackCamerUniversal.renderPostProcessing = !isShow;
    Singleton<SkillUIManager>.instance.SetTouchPanelActive(isShow);
    Singleton<SkillUIManager>.instance.SetSkillScreenActive(isShow);
    if ((bool) (UnityEngine.Object) UltimateTextDamageManager.instance.gameObject)
      UltimateTextDamageManager.instance.gameObject.UICustomActive(isShow);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(isShow);
    Singleton<UIGuidManager>.instance.SetActive(isShow);
    Singleton<MapManager>.instance.SetMapCanvasActive(isShow);
  }

  public static void RepeatCurFight()
  {
    Singleton<LevelManager>.instance.EnterNextLevelWithKeepLevelData(Singleton<LevelManager>.instance.levelID, true);
  }

  public static void CommonEndStop()
  {
    GameEntry.Lua.HideWindow(LuaWindowConfig.GameBattleWindow);
    Opsive.Shared.Events.EventHandler.ExecuteEvent("GameEnd");
    Singleton<MapManager>.instance.StopBGM();
    Singleton<AudioManager>.instance.StopTimelineBGM();
    Timing.CallDelayed(0.1f, new Action(Singleton<AudioManager>.instance.InteractableAudioStop));
    GameGlobalManager.Pause(PauseFlag.Common);
    CursorManager.SetCursor(true);
  }

  public static void ReadyToExitLevelBattle()
  {
    FightDataManager.HideBattleUI();
    FightDataManager.CommonEndStop();
    Singleton<LevelManager>.instance.PreExist();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("ExitLevel");
  }

  public static void OpenRedmptionWindow()
  {
    CursorManager.SetCursor(true);
    GameGlobalManager.Pause(PauseFlag.Common);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    FightDataManager.HideBattleUI();
    GameEntry.Lua.HideWindow(LuaWindowConfig.GameBattleWindow);
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.Calculate_RedemptionWindow);
  }

  public static void StoryBreakCacheData()
  {
    if (LinqExtensions.IsNullOrEmpty<SettleDataResponse>((IList<SettleDataResponse>) FightDataManager.settleDataRespList))
      return;
    if (FightDataManager.storyBreakCache == null)
      FightDataManager.storyBreakCache = new List<SettleDataResponse>();
    FightDataManager.storyBreakCache.Clear();
    FightDataManager.storyBreakCache.AddRange((IEnumerable<SettleDataResponse>) FightDataManager.settleDataRespList);
  }

  public static void ClearStoryBreakCacheData() => FightDataManager.storyBreakCache?.Clear();

  public static void SendBattleQuestRewardReq(QuestRewardRequest rewardRequest, bool isRecord)
  {
    if (isRecord)
      FightDataManager.AddRewardRequestList(rewardRequest);
    NetworkManager.SendProtoMessage((IMessage) rewardRequest);
  }

  public static bool LevelClear()
  {
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    return (levelSht != null ? (levelSht.LevelType == LevelType.Endless ? 1 : 0) : 0) != 0 && FightDataManager.EndlessContinue() || (FightDataManager.HappenedState & GameState.GamePass) != 0;
  }

  public static bool EndlessContinue()
  {
    return (FightDataManager.HappenedState & GameState.EndlessWaveContinue) != GameState.Null && !FightDataManager.FightIsEnd() && !FightDataManager.FightIsFail();
  }

  public static bool IsBattleAndEndless()
  {
    return Singleton<LevelManager>.instance.levelSht.LevelType == LevelType.Endless & Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && !Singleton<RoomManagerDemo>.instance.IsEndlessVoteCompleted();
  }

  public static void ClearAsynchronousStageInfo()
  {
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if ((levelSht != null ? (levelSht.IsAsynchronousEvacuation == 1 ? 1 : 0) : 0) == 0)
      return;
    FightDataManager.DisposeCurStageData();
    FightDataManager.TmpDroppedAwardItems?.Clear();
  }

  public static void DisposeCurStageData()
  {
    FightDataManager.fightExpDataRecord?.DisposeCurStageData();
  }

  public static void SendSettleDataRequest()
  {
    int chapterId = Singleton<LevelManager>.instance.chapterID;
    int levelId = Singleton<LevelManager>.instance.levelID;
    LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(levelId);
    if (levelSht.LevelType == LevelType.Activity)
    {
      FightDataManager.SendSettleActivityLevelRequest();
    }
    else
    {
      bool levelClear = FightDataManager.LevelClear();
      SettleDataRequest req = new SettleDataRequest()
      {
        LevelClear = levelClear,
        LevelID = levelId
      };
      bool flag = levelSht.LevelType == LevelType.Endless && FightDataManager.EndlessContinue();
      if (levelClear | flag && FightDataManager.TmpDroppedAwardItems != null)
      {
        foreach (KeyValuePair<int, int> droppedAwardItem in FightDataManager.TmpDroppedAwardItems)
          req.Loot.Add(droppedAwardItem.Key, droppedAwardItem.Value);
        FightDataManager.TmpDroppedAwardItems.Clear();
      }
      req.CalculateResult = levelClear || !flag;
      req.CityID = chapterId;
      Dictionary<string, int> questTag = GameTagManager.QuestTAG;
      // ISSUE: explicit non-virtual call
      if (questTag != null && (questTag.Count) > 0)
      {
        foreach (KeyValuePair<string, int> keyValuePair in questTag)
        {
          if (keyValuePair.Value > 0)
          {
            StatActionData statData1;
            if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBp, out statData1))
            {
              req.StatData.Add(statData1);
            }
            else
            {
              StatActionData statData2;
              if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBpweekly, out statData2))
              {
                req.StatData.Add(statData2);
              }
              else
              {
                StatActionData statData3;
                if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeReputation, out statData3))
                {
                  req.StatData.Add(statData3);
                }
                else
                {
                  StatActionData statData4;
                  if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeEventMission, out statData4))
                  {
                    req.StatData.Add(statData4);
                  }
                  else
                  {
                    StatActionData statData5;
                    if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBounty, out statData5))
                    {
                      req.StatData.Add(statData5);
                    }
                    else
                    {
                      StatActionData statData6;
                      if (FightDataManager.TryGetStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeNormal, out statData6))
                        req.StatData.Add(statData6);
                    }
                  }
                }
              }
            }
          }
        }
      }
      req.FinalMonsterExp = Mathf.FloorToInt(FightDataManager.fightExpDataRecord.curStageAddFinalMonsterExp);
      Dictionary<int, FrameExpData> charaExpDict = FightDataManager.fightExpDataRecord.charaExpDict;
      // ISSUE: explicit non-virtual call
      if (charaExpDict != null && (charaExpDict.Count) > 0)
      {
        foreach (KeyValuePair<int, FrameExpData> keyValuePair1 in charaExpDict)
        {
          int charaId = keyValuePair1.Value.charaID;
          ItemData dataByCharacterId = Singleton<LevelManager>.GetInstance().GetCharaItemDataByCharacterID(charaId);
          if (dataByCharacterId != null)
          {
            CharacterExpInfo characterExpInfo = new CharacterExpInfo();
            characterExpInfo.CharacterID = charaId;
            characterExpInfo.FrameSeqID = dataByCharacterId.SeqID;
            characterExpInfo.GainFrameExp = Mathf.FloorToInt(keyValuePair1.Value.curStageFrameExp);
            Dictionary<int, float> stageWeaponExpDict = keyValuePair1.Value.curStageWeaponExpDict;
            // ISSUE: explicit non-virtual call
            if (stageWeaponExpDict != null && (stageWeaponExpDict.Count) > 0)
            {
              KeyValuePair<int, float> keyValuePair2 = stageWeaponExpDict.First<KeyValuePair<int, float>>();
              characterExpInfo.WeaponSeqID = keyValuePair2.Key;
              characterExpInfo.GainWeaponExp = Mathf.FloorToInt(keyValuePair2.Value);
              req.CharacterExpInfos.Add(characterExpInfo);
            }
          }
        }
      }
      foreach (KeyValuePair<ItemType, Dictionary<int, AccompanyExpInfo>> keyValuePair3 in FightDataManager.fightExpDataRecord.curStageAccompanyExpDict)
      {
        if (keyValuePair3.Value != null)
        {
          foreach (KeyValuePair<int, AccompanyExpInfo> keyValuePair4 in keyValuePair3.Value)
          {
            AccompanyExpInfo accompanyExpInfo = keyValuePair4.Value;
            req.AccompanyExpInfos.Add(accompanyExpInfo);
          }
        }
      }
      foreach (KeyValuePair<int, int> keyValuePair in FightDataManager.emyNumDict)
      {
        if (keyValuePair.Value > 0)
          req.EnemyData.Add(new EnemyCount()
          {
            EnemyID = keyValuePair.Key,
            Amount = keyValuePair.Value
          });
      }
      int score;
      if (FightDataManager.TryGetBattlePoints(levelSht, out score))
        req.BattlePoints = score;
      FightDataManager.fightExpDataRecord?.DisposeCurStageData();
      if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      {
        RoomManagerDemo.SendActionSubMsg<C_PlayerCommand>(new C_PlayerCommand()
        {
          Cmd = C_PlayerCommand.Types.Command.Settle
        });
      }
      else
      {
        FightDataManager.SetSettleDataStalkerWeight(req, levelClear);
        NetworkManager.SendProtoMessage((IMessage) req);
      }
    }
  }

  public static void SendMultiPlayerSettleDataRequest()
  {
    C_SettleDataReq msg = new C_SettleDataReq();
    Dictionary<string, int> questTag = GameTagManager.QuestTAG;
    // ISSUE: explicit non-virtual call
    if (questTag == null || (questTag.Count) <= 0)
      return;
    foreach (KeyValuePair<string, int> keyValuePair in questTag)
    {
      if (keyValuePair.Value > 0)
      {
        C_SettleDataReq.Types.StatActionData statData1;
        if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBp, out statData1))
        {
          msg.StatData.Add(statData1);
        }
        else
        {
          C_SettleDataReq.Types.StatActionData statData2;
          if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBpweekly, out statData2))
          {
            msg.StatData.Add(statData2);
          }
          else
          {
            C_SettleDataReq.Types.StatActionData statData3;
            if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeReputation, out statData3))
            {
              msg.StatData.Add(statData3);
            }
            else
            {
              C_SettleDataReq.Types.StatActionData statData4;
              if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeEventMission, out statData4))
              {
                msg.StatData.Add(statData4);
              }
              else
              {
                C_SettleDataReq.Types.StatActionData statData5;
                if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeBounty, out statData5))
                {
                  msg.StatData.Add(statData5);
                }
                else
                {
                  C_SettleDataReq.Types.StatActionData statData6;
                  if (FightDataManager.TryGetMultiPlayerStatActionData(keyValuePair.Key, keyValuePair.Value, StatActionType.ActionTypeNormal, out statData6))
                    msg.StatData.Add(statData6);
                }
              }
            }
          }
        }
      }
    }
    RoomManagerDemo.SendActionSubMsg<C_SettleDataReq>(msg);
    GlobalEvent.DispatchEvent("ClearCustomDataTag");
  }

  private static void SetSettleDataStalkerWeight(SettleDataRequest req, bool levelClear)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("BattleBeginSendSettleData", levelClear);
    req.StalkerWeight = Singleton<LevelManager>.instance.GetCurrentStalkerWeight();
  }

  public static void SendExaminationSettleRequest()
  {
    NetworkManager.SendProtoMessage((IMessage) new ExaminationSettleRequest()
    {
      LevelClear = FightDataManager.LevelClear(),
      LevelID = Singleton<LevelManager>.instance.levelID
    });
  }

  public static void SendSettleActivityLevelRequest()
  {
    NetworkManager.SendProtoMessage((IMessage) new SettleActivityLevelRequest()
    {
      LevelID = Singleton<LevelManager>.instance.levelID,
      Point = FightDataManager.GetTargetPracticeScore(),
      LevelClear = FightDataManager.LevelClear()
    });
  }

  private static bool TryGetStatActionData(
    string tagName,
    int strVal,
    StatActionType type,
    out StatActionData statData)
  {
    statData = (StatActionData) null;
    int tagValue = GameEntry.Lua.GetTagValue(tagName, type);
    if (type != StatActionType.ActionTypeNormal && tagValue == 0)
      return false;
    statData = new StatActionData()
    {
      StatType = tagName,
      Value = tagValue > 0 ? tagValue : strVal,
      ActionType = type
    };
    return true;
  }

  private static bool TryGetMultiPlayerStatActionData(
    string tagName,
    int strVal,
    StatActionType type,
    out C_SettleDataReq.Types.StatActionData statData)
  {
    statData = (C_SettleDataReq.Types.StatActionData) null;
    int tagValue = GameEntry.Lua.GetTagValue(tagName, type);
    if (type != StatActionType.ActionTypeNormal && tagValue == 0)
      return false;
    statData = new C_SettleDataReq.Types.StatActionData()
    {
      StatType = tagName,
      Value = tagValue > 0 ? tagValue : strVal,
      ActionType = (int) type
    };
    return true;
  }

  private static void ReceiveSettleDataResponse(object[] objs)
  {
    if (!(objs[0] is SettleDataResponse settleDataResponse))
      return;
    if (FightDataManager.settleDataRespList == null)
      FightDataManager.settleDataRespList = new List<SettleDataResponse>();
    FightDataManager.settleDataRespList.Add(settleDataResponse);
    Singleton<LevelManager>.instance.CalculateXpBoostValue(settleDataResponse.BoostData);
  }

  public static void RefreshDataBySettleDataRsp()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      Singleton<LevelManager>.instance.RefreshItemData();
      foreach (CharacterUnit characterUnit in Singleton<TeamManager>.instance.AllCharacter)
      {
        if (characterUnit != null && !characterUnit.Invalid())
        {
          LevelManager instance = Singleton<LevelManager>.GetInstance();
          CharacterSht characterSht = characterUnit.characterSht;
          int id = characterSht != null ? characterSht.ID : 0;
          if (instance.GetCharaItemDataByCharacterID(id) != null)
            characterUnit.RefreshDataWhileUpgrade();
        }
      }
    }
    else
    {
      if (LinqExtensions.IsNullOrEmpty<SettleDataResponse>((IList<SettleDataResponse>) FightDataManager.settleDataRespList))
        return;
      SettleDataResponse settleDataResponse = FightDataManager.settleDataRespList.Last<SettleDataResponse>();
      if (settleDataResponse == null)
        return;
      RepeatedField<CharacterExpInfo> characterExpInfos = settleDataResponse.CharacterExpInfos;
      Singleton<LevelManager>.instance.RefreshItemData();
      if (LinqExtensions.IsNullOrEmpty<CharacterExpInfo>((IList<CharacterExpInfo>) characterExpInfos))
        return;
      foreach (CharacterExpInfo characterExpInfo in characterExpInfos)
      {
        ItemData dataByCharacterId = Singleton<LevelManager>.GetInstance().GetCharaItemDataByCharacterID(characterExpInfo.CharacterID);
        if (dataByCharacterId != null && dataByCharacterId.SeqID == characterExpInfo.FrameSeqID)
        {
          CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterExpInfo.CharacterID, true);
          if (unitByExcelId == null)
            LogManager.LogError("Cant Find Character id={nfo.CharacterID}");
          else
            unitByExcelId.RefreshDataWhileUpgrade();
        }
        else
          LogManager.LogError($"Dont Find CharacterItemData By CharacterID={characterExpInfo.CharacterID}");
      }
      Singleton<LevelManager>.instance.levelPetData?.RefreshPetExp();
    }
  }

  private static void ReciveSceneSettleDataPush(object[] objs)
  {
    if (!(objs[0] is SceneGameSettleDataPush gameSettleDataPush))
      return;
    FightDataManager.MultiplayerBattleTimer = (float) gameSettleDataPush.ClearTime;
    if (FightDataManager.settleDataRespList == null)
      FightDataManager.settleDataRespList = new List<SettleDataResponse>();
    FightDataManager.settleDataRespList.Add(new SettleDataResponse()
    {
      LevelClear = gameSettleDataPush.LevelClear,
      BattleUpdateInfo = gameSettleDataPush.BattleUpdateInfo,
      LevelID = gameSettleDataPush.LevelID,
      SettleUpdateInfo = gameSettleDataPush.SettleUpdateInfo,
      QuestUpdateInfo = gameSettleDataPush.QuestUpdateInfo
    });
    if (gameSettleDataPush.LevelSettle)
      FightDataManager.IsShowCalculateWin = true;
    if (FightDataManager.sceneGameSettleDataPushList == null)
      FightDataManager.sceneGameSettleDataPushList = new List<SceneGameSettleDataPush>();
    FightDataManager.sceneGameSettleDataPushList.Add(gameSettleDataPush);
    FightDataManager.SetTmpBoostVal((IList<BoostType>) gameSettleDataPush.TmpBoost);
    Timing.CallDelayed(0.2f, (Action) (() => FightDataManager.RefreshDataBySettleDataRsp()));
  }

  private static void ReceiveExaminationSettleResponse(object[] objs)
  {
    if (!(objs[0] is ExaminationSettleResponse examinationSettleResponse))
      return;
    FightDataManager.examinationSettleResponse = examinationSettleResponse;
  }

  private static void ReceiveSettleActivityLevelResponse(object[] objs)
  {
    if (!(objs[0] is SettleActivityLevelResponse activityLevelResponse))
      return;
    if (FightDataManager.settleDataRespList == null)
      FightDataManager.settleDataRespList = new List<SettleDataResponse>();
    SettleDataResponse settleDataResponse = new SettleDataResponse()
    {
      SettleUpdateInfo = activityLevelResponse.UpdateInfo
    };
    FightDataManager.settleDataRespList.Add(settleDataResponse);
  }

  public static void SendBattleQuestRewardReq(BattleQuestRewardRequest rewardRequest, bool isRecord)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    switch (LuaCSharpBridgeUtil.GetEnterFightPort())
    {
      case "MemoryEnter":
        break;
      case "PracticeEnter":
        break;
      default:
        if (isRecord)
        {
          FightDataManager.battleQuestRewardRequests = new List<BattleQuestRewardRequest>();
          rewardRequest.SeqID = FightDataManager.GetQuestRequestID();
          FightDataManager.battleQuestRewardRequests.Add(rewardRequest);
        }
        NetworkManager.SendProtoMessage((IMessage) rewardRequest);
        break;
    }
  }

  private static void AddRewardRequestList(QuestRewardRequest rewardRequest)
  {
    if (FightDataManager.rewardRequestList == null)
      FightDataManager.rewardRequestList = new List<QuestRewardRequest>();
    if (FightDataManager.rewardRequestList.Contains(rewardRequest))
      return;
    if (!FightDataManager.addQuestRewardEvent)
    {
      FightDataManager.addQuestRewardEvent = true;
      GlobalEvent.AddEvent((Enum) NetRspType.QuestRewardResponse, new EventHandle(FightDataManager.ReceiveQuestRewardResp));
    }
    rewardRequest.SeqID = FightDataManager.GetQuestRequestID();
    FightDataManager.rewardRequestList.Add(rewardRequest);
  }

  private static void ReceiveQuestRewardResp(object[] objs)
  {
    if (!(objs[0] is QuestRewardResponse questRewardResponse) || FightDataManager.rewardRequestList.Count <= 0)
      return;
    for (int index = 0; index < FightDataManager.rewardRequestList.Count; ++index)
    {
      QuestRewardRequest rewardRequest = FightDataManager.rewardRequestList[index];
      if (rewardRequest != null && rewardRequest.SeqID == questRewardResponse.SeqID)
      {
        FightDataManager.rewardRequestList.Remove(rewardRequest);
        return;
      }
    }
    LogManager.LogError($"没有找到ID={questRewardResponse.SeqID} 的数据");
  }

  private static void ReceiveBattleQuestRewardResponse(object[] objs)
  {
    if (!(objs[0] is BattleQuestRewardResponse questRewardResponse))
      return;
    FightDataManager.SetTmpBoostVal((IList<BoostType>) questRewardResponse.TmpBoost);
    for (int index = 0; index < FightDataManager.battleQuestRewardRequests.Count; ++index)
    {
      BattleQuestRewardRequest questRewardRequest = FightDataManager.battleQuestRewardRequests[index];
      if (questRewardRequest != null && questRewardRequest.SeqID == questRewardResponse.SeqID)
      {
        FightDataManager.battleQuestRewardRequests.Remove(questRewardRequest);
        break;
      }
    }
  }

  private static void SetTmpBoostVal(IList<BoostType> tmpBoost)
  {
    if (LinqExtensions.IsNullOrEmpty<BoostType>(tmpBoost))
      return;
    foreach (BoostType boostType in (IEnumerable<BoostType>) tmpBoost)
    {
      if (boostType != null && boostType.Type == 34)
        Singleton<LevelManager>.instance.SetTmpXpBoostValue((float) boostType.BoostVal / 100f);
    }
  }

  public static IEnumerator<float> SendQuestMsgToNet(Action cbFun)
  {
    List<QuestRewardRequest> rewardRequestList = FightDataManager.rewardRequestList;
    int i;
    // ISSUE: explicit non-virtual call
    if ((rewardRequestList != null ? ((rewardRequestList.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      QuestRewardRequest[] copyRewardArray = FightDataManager.rewardRequestList.ToArray();
      for (i = copyRewardArray.Length - 1; i >= 0; --i)
      {
        QuestRewardRequest rewardRequest = copyRewardArray[i];
        if (rewardRequest != null)
          FightDataManager.SendBattleQuestRewardReq(rewardRequest, false);
        yield return 0.0f;
      }
      copyRewardArray = (QuestRewardRequest[]) null;
    }
    List<BattleQuestRewardRequest> questRewardRequests = FightDataManager.battleQuestRewardRequests;
    // ISSUE: explicit non-virtual call
    if ((questRewardRequests != null ? ((questRewardRequests.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      BattleQuestRewardRequest[] copyRewardArray = FightDataManager.battleQuestRewardRequests.ToArray();
      for (i = copyRewardArray.Length - 1; i >= 0; --i)
      {
        BattleQuestRewardRequest rewardRequest = copyRewardArray[i];
        if (rewardRequest != null)
          FightDataManager.SendBattleQuestRewardReq(rewardRequest, false);
        yield return 0.0f;
      }
      copyRewardArray = (BattleQuestRewardRequest[]) null;
    }
    Action action = cbFun;
    if (action != null)
      action();
  }

  private static int GetQuestRequestID()
  {
    FightDataManager.QuestRequestID = Interlocked.Increment(ref FightDataManager.QuestRequestID);
    return FightDataManager.QuestRequestID;
  }

  private static void OnCharacterGroundedEventFun(bool isGrounded, GameObject obj)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj || characterObj.CharacterLocomotion.gameObject != obj)
      return;
    if (!isGrounded)
    {
      FightDataManager.startJumpTime = Time.time;
      FightDataManager.lastMechaAirStayEventTime = Time.time;
      if (Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.ExcelID != Singleton<TeamManager>.instance.MechaID)
        return;
      if (FightDataManager.mechaAirStayCoroutine.IsValid)
        Timing.KillCoroutines(FightDataManager.mechaAirStayCoroutine);
      FightDataManager.mechaAirStayCoroutine = Timing.RunCoroutine(FightDataManager.MechaAirStayEventCoroutine());
    }
    else
    {
      if (FightDataManager.mechaAirStayCoroutine.IsValid)
        Timing.KillCoroutines(FightDataManager.mechaAirStayCoroutine);
      if ((double) FightDataManager.startJumpTime <= 0.0)
        return;
      float f = Time.time - FightDataManager.startJumpTime;
      if ((double) GameGlobalManager.TimeScaleZeroTime > (double) FightDataManager.startJumpTime && (double) GameGlobalManager.ScaleZero2OneOffset > 0.0)
        f -= GameGlobalManager.ScaleZero2OneOffset;
      QuestEvent.StayInAirOfTimeEvent(Mathf.CeilToInt(f));
      QuestEvent.StayInAirOfKillEmyEvent(FightDataManager.inAirDeadEmyCount);
      FightDataManager.startJumpTime = 0.0f;
      FightDataManager.inAirDeadEmyCount = 0;
      FightDataManager.lastMechaAirStayEventTime = 0.0f;
    }
  }

  public static void AddDeadEmy(EnemyUnit unit)
  {
    if (unit == null || unit.EnemySht == null)
      return;
    int num;
    FightDataManager.emyDeadCountDict.TryGetValue(unit.EnemyLevelSht.EnmType, out num);
    FightDataManager.emyDeadCountDict[unit.EnemyLevelSht.EnmType] = num + 1;
    FightDataManager.emyNumDict.TryGetValue(unit.EnemySht.ID, out num);
    FightDataManager.emyNumDict[unit.EnemySht.ID] = num + 1;
    if ((double) FightDataManager.startJumpTime > 0.0)
      ++FightDataManager.inAirDeadEmyCount;
    DamageProcessInfo lastDamageInfo = unit.LastDamageInfo;
    if ((lastDamageInfo != null ? (lastDamageInfo.hitWeakness ? 1 : 0) : 0) != 0)
      QuestEvent.HeadshotEmy();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EnemyUnit>("EnemyDead", unit);
  }

  private static IEnumerator<float> MechaAirStayEventCoroutine()
  {
    while ((double) FightDataManager.startJumpTime > 0.0)
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (character == null || character.ExcelID != Singleton<TeamManager>.instance.MechaID || (double) FightDataManager.startJumpTime <= 0.0)
        break;
      float time = Time.time;
      if ((double) time - (double) FightDataManager.lastMechaAirStayEventTime >= 1.0)
      {
        QuestEvent.AirStayInMecha();
        FightDataManager.lastMechaAirStayEventTime = time;
      }
      yield return Timing.WaitForSeconds(0.1f);
    }
  }

  public static void FightEndQuestEventsDispatch()
  {
    if (!LuaCSharpBridgeUtil.BattleIsWon())
      return;
    QuestEvent.PassFightTimeEvent(Mathf.CeilToInt(FightDataManager.BattleTimer));
    if (Singleton<TeamManager>.instance.GetAllCharacterID().FindAll((Predicate<int>) (x => x > 0)).Count == 1)
      QuestEvent.PassFightWithOneChara((CharacterUnit) Singleton<CharacterManager>.instance.Character);
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) Singleton<CharacterManager>.instance.GetDeadUnit()))
      return;
    QuestEvent.PassFightWithNoDead();
  }

  public static int chestlingHadSpawnerNum { get; set; }

  public static int hadKillChestlingNum { get; set; }

  public static int InteractiveShootScore { get; set; }

  public static int ShootingRangeShotCount { get; set; }

  public static int ShootingRangeShotScore { get; set; }

  public static int ShootingRangeCriticalShotCount { get; set; }

  public static int ShootingRangeCriticalShotScore { get; set; }

  public static Dictionary<int, int> emyNumDict { get; private set; }

  public static Dictionary<int, int> DroppedAwardItems { get; private set; }

  public static Dictionary<int, int> TmpDroppedAwardItems { get; private set; }

  public static FightExpDataRecord fightExpDataRecord { get; private set; }

  public static QuestTimerData questTimerData { get; private set; }

  public static BuffTierBonusData buffTierBonusData { get; private set; }

  public static int accumulateGoldCount { get; set; }

  private static void OnUpdate()
  {
    if (!FightDataManager.calculateBattleTimer)
      return;
    FightDataManager.BattleTimer += GameGlobalManager.GlobalDeltaTime;
  }

  public static void AddDropAwardItems(int itemID, int count)
  {
    if (FightDataManager.DroppedAwardItems.ContainsKey(itemID))
      FightDataManager.DroppedAwardItems[itemID] += count;
    else
      FightDataManager.DroppedAwardItems[itemID] = count;
    if (FightDataManager.TmpDroppedAwardItems.ContainsKey(itemID))
      FightDataManager.TmpDroppedAwardItems[itemID] += count;
    else
      FightDataManager.TmpDroppedAwardItems[itemID] = count;
  }

  public static int GetEmyCount(EnmType emyType)
  {
    int emyCount;
    FightDataManager.emyDeadCountDict.TryGetValue(emyType, out emyCount);
    return emyCount;
  }

  public static List<Tuple<int, float>> GetCharacterHp()
  {
    List<Tuple<int, float>> characterHp = new List<Tuple<int, float>>();
    IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.instance.GetAllUnit();
    if (allUnit != null)
    {
      foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allUnit)
      {
        if (characterUnit != null)
        {
          if (characterUnit.IsDead)
          {
            characterHp.Add(new Tuple<int, float>(characterUnit.ExcelID, 0.0f));
          }
          else
          {
            float attrValue = characterUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
            characterHp.Add(new Tuple<int, float>(characterUnit.ExcelID, attrValue));
          }
        }
      }
    }
    if (characterHp.Count >= Singleton<LevelManager>.instance.GetBattleCharactersAmount())
      return characterHp;
    int supportId1 = Singleton<LevelManager>.instance.GetBattleSupport1CharacterID();
    int supportId2 = Singleton<LevelManager>.instance.GetBattleSupport2CharacterID();
    int mainID = Singleton<LevelManager>.instance.GetBattleMainCharacterID();
    if ((supportId1 <= 0 ? 0 : (!characterHp.Exists((Predicate<Tuple<int, float>>) (x => x.Item1 == supportId1)) ? 1 : 0)) != 0)
      characterHp.Add(new Tuple<int, float>(supportId1, 0.0f));
    if ((supportId2 <= 0 ? 0 : (!characterHp.Exists((Predicate<Tuple<int, float>>) (x => x.Item1 == supportId2)) ? 1 : 0)) != 0)
      characterHp.Add(new Tuple<int, float>(supportId2, 0.0f));
    if (!characterHp.Exists((Predicate<Tuple<int, float>>) (x => x.Item1 == mainID)))
      characterHp.Add(new Tuple<int, float>(mainID, 0.0f));
    return characterHp;
  }

  public static void AddEnemyDeadExp(EnemyUnit emyUnit)
  {
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle)
      return;
    int emyLv = emyUnit.EmyLv;
    int dropExp = emyUnit.EnemyLevelSht.DropExp;
    FormulaUtilities.MonsterExp monsterExp = FormulaCalculate.MonsterExp;
    monsterExp.BaseExp = (double) dropExp;
    monsterExp.MonsterLv = (double) emyLv;
    monsterExp.ExpRate = (double) Singleton<CharacterManager>.instance.Character.GetAttrValue(AttributeType.ExpRate, AttributeStateType.Final, false);
    float num1 = (float) monsterExp.GetValue();
    FormulaUtilities.FinalMonsterExp finalMonsterExp = FormulaCalculate.FinalMonsterExp;
    finalMonsterExp.MonsterExp = (double) num1;
    finalMonsterExp.ExpBuff1 = 0.0;
    finalMonsterExp.ExpBuff2 = 0.0;
    finalMonsterExp.ExpBuff3 = 0.0;
    float num2 = (float) finalMonsterExp.GetValue();
    finalMonsterExp.ExpBuff1 = (double) Singleton<LevelManager>.instance.xPBoostVal;
    finalMonsterExp.ExpBuff2 = (double) Singleton<LevelManager>.instance.tmpXpBoostVal;
    double num3 = finalMonsterExp.GetValue();
    float finalExp = num2;
    float num4 = (float) num3;
    if ((double) finalExp <= 0.0)
      return;
    int excelId = Singleton<CharacterManager>.instance.Character.ExcelID;
    List<int> fightCharacterId = Singleton<LevelManager>.instance.GetAllFightCharacterID();
    LevelServantData levelServantData = Singleton<LevelManager>.instance.levelServantData;
    int servantCount = levelServantData != null ? levelServantData.servantCount : 0;
    int mechaCount = 0;
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    // ISSUE: explicit non-virtual call
    if (levelMechaData != null && (levelMechaData.calculateAttr))
      mechaCount = levelMechaData.mechaCount;
    int towernCount = 0;
    LevelTowerData levelTowerData = Singleton<LevelManager>.instance.levelTowerData;
    if (levelTowerData != null)
      towernCount = levelTowerData.towerCount;
    FightDataManager.AddCharacterExp(fightCharacterId, excelId, finalExp, num4);
    FightDataManager.AddMechaExp(levelMechaData, excelId, finalExp, num4, servantCount, fightCharacterId.Count, mechaCount);
    FightDataManager.AddServantExp(servantCount, finalExp, num4);
    FightDataManager.AddTowerExp(towernCount, finalExp, num4);
    FightDataManager.AddPetExp(finalExp, num4);
  }

  public static void AddCharacterExp(
    List<int> allCharacter,
    int mainCharaID,
    float finalExp,
    float boostFinalExp)
  {
    bool flag = false;
    foreach (int excelID in allCharacter)
    {
      CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(excelID, true);
      if ((unitByExcelId != null ? (unitByExcelId.Invalid() ? 1 : 0) : 1) == 0 && !(unitByExcelId is TempCharacterUnit))
      {
        FightExpDataRecord fightExpDataRecord = FightDataManager.fightExpDataRecord;
        int charaID = excelID;
        FrameSht frameSht = unitByExcelId.frameSht;
        int id1 = frameSht != null ? frameSht.ID : 0;
        FrameExpData frameExpData = null;
        ref FrameExpData local = ref frameExpData;
        fightExpDataRecord.AddAndGetCharacterFrameExpData(charaID, id1, out local);
        int num = excelID == mainCharaID ? 1 : 0;
        FormulaUtilities.FraDistributeExp fraDistributeExp = FormulaCalculate.fraDistributeExp;
        fraDistributeExp.FinalMonsterExp = (double) finalExp;
        fraDistributeExp.CharNumber = (double) num;
        float expNum1 = (float) fraDistributeExp.GetValue();
        fraDistributeExp.FinalMonsterExp = (double) boostFinalExp;
        float expNum2 = (float) fraDistributeExp.GetValue();
        FormulaUtilities.WeaponDistributeExp weaponDistributeExp = FormulaCalculate.WeaponDistributeExp;
        weaponDistributeExp.FinalMonsterExp = (double) finalExp;
        weaponDistributeExp.CharNumber = (double) num;
        float expNum3 = (float) weaponDistributeExp.GetValue();
        weaponDistributeExp.FinalMonsterExp = (double) boostFinalExp;
        float expNum4 = (float) weaponDistributeExp.GetValue();
        if (!flag)
        {
          FightDataManager.fightExpDataRecord.AddCurStageFinalMonsterExp(finalExp);
          flag = true;
        }
        frameExpData.AddFrameExp(expNum1);
        frameExpData.AddWeaponExp(unitByExcelId.WeaponIndex, expNum3);
        frameExpData.AddFrameBoostExp(expNum2);
        frameExpData.AddWeaponBoostExp(unitByExcelId.WeaponIndex, expNum4);
        int ownerExp1 = unitByExcelId.WeaponExp + Mathf.FloorToInt(frameExpData.GetCurStageWeaponBoostExp(unitByExcelId.WeaponIndex));
        int ownerExp2 = unitByExcelId.frameExp + Mathf.FloorToInt(frameExpData.curStageBoostFrameExp);
        if (unitByExcelId.weaponSht != null)
        {
          string showName = unitByExcelId.weaponSht.ShowName;
          int id2 = unitByExcelId.weaponSht.ID;
          int rank;
          if (!FightDataManager.GetRecordRank(id2, out rank))
            rank = unitByExcelId.WeaponRank;
          int targetRank;
          if (FightDataManager.UpgradeRankByExp(ExpType.Weapon, unitByExcelId.WeaponItemID, showName, unitByExcelId.oriWeaponRank, rank, ownerExp1, out targetRank))
          {
            FightDataManager.rankUpDict[id2] = targetRank;
            unitByExcelId.RefreshWeaponDataWhileUpgrade(targetRank);
          }
        }
        if (unitByExcelId.frameSht != null)
        {
          string showName = unitByExcelId.frameSht.ShowName;
          int id3 = unitByExcelId.frameSht.ID;
          int rank;
          if (!FightDataManager.GetRecordRank(id3, out rank))
            rank = unitByExcelId.frameRank;
          int targetRank;
          if (FightDataManager.UpgradeRankByExp(ExpType.Frame, unitByExcelId.frameItemID, showName, unitByExcelId.oriFrameRank, rank, ownerExp2, out targetRank))
          {
            FightDataManager.rankUpDict[id3] = targetRank;
            unitByExcelId.RefreshFrameDataWhileUpgrade(targetRank);
          }
        }
      }
    }
  }

  private static void AddMechaExp(
    LevelMechaData mechaInter,
    int mainCharaID,
    float finalExp,
    float boostExp,
    int servantCount,
    int charaCount,
    int mechaCount)
  {
    // ISSUE: explicit non-virtual call
    if (mechaInter == null || !(mechaInter.calculateAttr))
      return;
    foreach (ItemData itemData in mechaInter.GetAllMecha())
    {
      if (itemData != null)
      {
        int charaID;
        mechaInter.GetMechaCharaByID(itemData.SeqID, out charaID);
        FightDataManager.ProcessMechaExp(itemData.SeqID, itemData.ItemID, itemData.Rank, itemData.Exp, charaID, mainCharaID, finalExp, boostExp);
      }
    }
  }

  private static void ProcessMechaExp(
    int seqID,
    int itemID,
    int rank,
    int currentExp,
    int ownerCharaID,
    int mainCharaID,
    float finalExp,
    float boostExp)
  {
    int num1 = ownerCharaID == mainCharaID ? 1 : 0;
    FormulaUtilities.MacheDistributeExp mechaDistributeExp = FormulaCalculate.MechaDistributeExp;
    mechaDistributeExp.FinalMonsterExp = (double) finalExp;
    mechaDistributeExp.CharNumber = (double) num1;
    int finalVal = Mathf.FloorToInt((float) mechaDistributeExp.GetValue());
    mechaDistributeExp.FinalMonsterExp = (double) boostExp;
    int boostFinalVal = Mathf.FloorToInt((float) mechaDistributeExp.GetValue());
    int ownerExp = FightDataManager.fightExpDataRecord.AddAccompanyExp(ItemType.Mecha, CampType.Mecha, seqID, finalVal, boostFinalVal) + currentExp;
    int num2 = Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? 1 : 0;
    string equipName = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID)?.ShowName ?? "";
    int rank1;
    if (!FightDataManager.GetRecordRank(seqID, out rank1))
      rank1 = rank;
    int targetRank;
    if (!FightDataManager.UpgradeRankByExp(ExpType.Mecha, itemID, equipName, rank, rank1, ownerExp, out targetRank))
      return;
    FightDataManager.rankUpDict[seqID] = targetRank;
  }

  private static void AddServantExp(int servantCount, float finalExp, float boostFinalExp)
  {
    if (servantCount <= 0 || Singleton<LevelManager>.instance.levelServantData == null)
      return;
    foreach (ItemData servantData in Singleton<LevelManager>.instance.levelServantData.servantDataList)
    {
      if (servantData != null)
      {
        FormulaUtilities.servantDistributeExp servantDistributeExp = FormulaCalculate.ServantDistributeExp;
        servantDistributeExp.FinalMonsterExp = (double) finalExp;
        int finalVal = Mathf.FloorToInt((float) servantDistributeExp.GetValue());
        servantDistributeExp.FinalMonsterExp = (double) boostFinalExp;
        int boostFinalVal = Mathf.FloorToInt((float) servantDistributeExp.GetValue());
        int num = FightDataManager.fightExpDataRecord.AddAccompanyExp(ItemType.Servant, CampType.Servant, servantData.SeqID, finalVal, boostFinalVal);
        string equipName = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(servantData.ItemID)?.ShowName ?? "";
        int rank;
        if (!FightDataManager.GetRecordRank(servantData.SeqID, out rank))
          rank = servantData.Rank;
        int targetRank;
        if (FightDataManager.UpgradeRankByExp(ExpType.Servant, servantData.ItemID, equipName, servantData.Rank, rank, num + servantData.Exp, out targetRank, seqID: servantData.SeqID))
          FightDataManager.rankUpDict[servantData.SeqID] = targetRank;
      }
    }
  }

  private static void AddPetExp(float finalExp, float boostFinalExp)
  {
    if (Singleton<LevelManager>.instance.levelPetData == null)
      return;
    LevelPetData levelPetData = Singleton<LevelManager>.instance.levelPetData;
    FormulaUtilities.servantDistributeExp servantDistributeExp = FormulaCalculate.ServantDistributeExp;
    servantDistributeExp.FinalMonsterExp = (double) finalExp;
    int finalVal = Mathf.FloorToInt((float) servantDistributeExp.GetValue());
    servantDistributeExp.FinalMonsterExp = (double) boostFinalExp;
    int boostFinalVal = Mathf.FloorToInt((float) servantDistributeExp.GetValue());
    int num = FightDataManager.fightExpDataRecord.AddAccompanyExp(ItemType.Pet, CampType.Pet, levelPetData.petItemData.SeqID, finalVal, boostFinalVal);
    string equipName = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(levelPetData.petItemData.ItemID)?.ShowName ?? "";
    int rank;
    if (!FightDataManager.GetRecordRank(levelPetData.petItemData.SeqID, out rank))
      rank = levelPetData.petItemData.Rank;
    int targetRank;
    if (!FightDataManager.UpgradeRankByExp(ExpType.Pet, levelPetData.petItemData.ItemID, equipName, levelPetData.petItemData.Rank, rank, num + levelPetData.petItemData.Exp, out targetRank, seqID: levelPetData.petItemData.SeqID))
      return;
    FightDataManager.rankUpDict[levelPetData.petItemData.SeqID] = targetRank;
  }

  private static void AddTowerExp(int towernCount, float finalExp, float boostFinalExp)
  {
    IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<AlliedUnit>) allUnit).Count; ++index)
    {
      if (!allUnit[index].IsDead && allUnit[index].AlliedType == CampType.Tower)
      {
        ItemData towerUnitItemData = Singleton<LevelManager>.instance.GetTowerUnitItemData(allUnit[index]);
        if (towerUnitItemData != null && towerUnitItemData.PreinstallID <= 0)
        {
          ItemData itemData = towerUnitItemData;
          FormulaUtilities.TowerDistributeExp towerDistributeExp = FormulaCalculate.TowerDistributeExp;
          towerDistributeExp.FinalMonsterExp = (double) finalExp;
          int finalVal = Mathf.FloorToInt((float) towerDistributeExp.GetValue());
          towerDistributeExp.FinalMonsterExp = (double) boostFinalExp;
          int boostFinalVal = Mathf.FloorToInt((float) towerDistributeExp.GetValue());
          int ownerExp = FightDataManager.fightExpDataRecord.AddAccompanyExp(ItemType.Tower, CampType.Tower, itemData.SeqID, finalVal, boostFinalVal) + itemData.Exp;
          string equipName = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemData.ItemID)?.ShowName ?? "";
          int rank;
          if (!FightDataManager.GetRecordRank(itemData.SeqID, out rank))
            rank = itemData.Rank;
          int targetRank;
          if (FightDataManager.UpgradeRankByExp(ExpType.Servant, itemData.ItemID, equipName, itemData.Rank, rank, ownerExp, out targetRank))
            FightDataManager.rankUpDict[itemData.SeqID] = targetRank;
        }
      }
    }
  }

  private static bool GetRecordRank(int key, out int rank)
  {
    rank = 0;
    Dictionary<int, int> rankUpDict = FightDataManager.rankUpDict;
    // ISSUE: explicit non-virtual call
    return rankUpDict != null && (rankUpDict.TryGetValue(key, out rank));
  }

  public static bool UpgradeRankByExp(
    ExpType expType,
    int itemID,
    string equipName,
    int currentRank,
    int hadUpRank,
    int ownerExp,
    out int targetRank,
    bool showTip = true,
    int seqID = 0)
  {
    targetRank = currentRank;
    if (itemID <= 0)
      return false;
    List<int> rankExpList = FightDataManager.GetRankExpList(expType);
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) rankExpList))
      return false;
    int count = rankExpList.Count;
    if (currentRank >= count)
      return false;
    for (int index = currentRank; index < rankExpList.Count; ++index)
    {
      int num = rankExpList[index];
      if (ownerExp >= num)
      {
        targetRank = index + 1;
        ownerExp -= num;
      }
      else
        break;
    }
    bool flag = targetRank > hadUpRank;
    if (showTip & flag)
    {
      string text = LanguageManager.GetText(43198250, equipName);
      GlobalEvent.DispatchEvent("UnitRankUpEvent", (object) itemID, (object) text, (object) currentRank, (object) targetRank, (object) seqID);
    }
    return flag;
  }

  private static List<int> GetRankExpList(ExpType expType)
  {
    if (FightDataManager.rankShtDic == null)
      FightDataManager.rankShtDic = new Dictionary<ExpType, List<int>>();
    if (!FightDataManager.rankShtDic.TryGetValue(expType, out List<int> _))
    {
      List<int> list;
      switch (expType)
      {
        case ExpType.Weapon:
          list = Singleton<ExcelDataLoader>.instance.GetList<WeaponRankSht>().Select<WeaponRankSht, int>((Func<WeaponRankSht, int>) (x => x.WeaponExp)).ToList<int>();
          break;
        case ExpType.Frame:
          list = Singleton<ExcelDataLoader>.instance.GetList<FrameRankSht>().Select<FrameRankSht, int>((Func<FrameRankSht, int>) (x => x.FrameExp)).ToList<int>();
          break;
        case ExpType.Mecha:
          list = Singleton<ExcelDataLoader>.instance.GetList<MechaRankSht>().Select<MechaRankSht, int>((Func<MechaRankSht, int>) (x => x.MechaExp)).ToList<int>();
          break;
        case ExpType.Servant:
          list = Singleton<ExcelDataLoader>.instance.GetList<ServantRankSht>().Select<ServantRankSht, int>((Func<ServantRankSht, int>) (x => x.ServantExp)).ToList<int>();
          break;
        case ExpType.Pet:
          list = Singleton<ExcelDataLoader>.instance.GetList<PetRankSht>().Select<PetRankSht, int>((Func<PetRankSht, int>) (x => x.PetExp)).ToList<int>();
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof (expType), (object) expType, (string) null);
      }
      FightDataManager.rankShtDic[expType] = list;
    }
    return FightDataManager.rankShtDic[expType];
  }

  private static bool TryGetBattlePoints(LevelSht levelSht, out int score)
  {
    score = 0;
    if (levelSht == null)
      return false;
    switch (levelSht.LevelType)
    {
      case LevelType.Rogue:
        score = FightDataManager.GetWellingScore(levelSht.ID);
        return true;
      case LevelType.Activity:
        score = FightDataManager.GetTargetPracticeScore();
        return true;
      default:
        return false;
    }
  }

  private static int GetWellingScore(int levelID)
  {
    if (levelID == GameConfigUtilities.WellingLevel[0])
      return FormulaCalculate.GetWellingPoint2(RoguePoolData.WellingScore, RoguePoolData.CurBuildCount);
    return levelID == GameConfigUtilities.WellingLevel[1] ? FormulaCalculate.GetWellingPoint1(RoguePoolData.WellingScore, math.floor(FightDataManager.BattleTimer / 60f)) : 0;
  }

  private static int GetTargetPracticeScore()
  {
    return FightDataManager.InteractiveShootScore + FightDataManager.questTimerData.GetQuestTimerValue() * 50;
  }

  public Dictionary<ItemData, int> towerBuildList { get; private set; }

  public Dictionary<int, int> wheelTowerBuildList { get; private set; }

  private void InitNewTowerBuildData()
  {
    this.towerBuildList = new Dictionary<ItemData, int>();
    this.wheelTowerBuildList = new Dictionary<int, int>();
    List<ItemData> allTowers = Singleton<LevelManager>.instance.levelTowerData?.GetAllTowers();
    if (allTowers == null)
      return;
    foreach (ItemData key in allTowers)
      this.towerBuildList.Add(key, 0);
  }

  public int GetTempBuildCount(ItemData itemData)
  {
    int num;
    return this.towerBuildList.TryGetValue(itemData, out num) ? num : 0;
  }

  public void RemoveBuildTower(ItemData itemData)
  {
    if (itemData.SeqID != 0)
    {
      int num;
      if (!this.wheelTowerBuildList.TryGetValue(itemData.SeqID, out num) || num <= 0)
        return;
      this.wheelTowerBuildList[itemData.SeqID] = num - 1;
    }
    else
    {
      int num;
      if (!this.towerBuildList.TryGetValue(itemData, out num) || num <= 0)
        return;
      this.towerBuildList[itemData] = num - 1;
    }
  }

  public void NewBuildTower(ItemData itemData)
  {
    this.towerBuildList[itemData] = this.towerBuildList.ContainsKey(itemData) ? this.towerBuildList[itemData] + 1 : 1;
  }

  private void DisposeNewTowerBuildData()
  {
    this.towerBuildList.Clear();
    this.wheelTowerBuildList.Clear();
  }

  public void WheelNewBuildTower(ItemData itemData)
  {
    if (itemData.SeqID > 0)
      this.wheelTowerBuildList[itemData.SeqID] = this.wheelTowerBuildList.ContainsKey(itemData.SeqID) ? this.wheelTowerBuildList[itemData.SeqID] + 1 : 1;
    else
      this.towerBuildList[itemData] = this.towerBuildList.ContainsKey(itemData) ? this.towerBuildList[itemData] + 1 : 1;
  }

  public int GetWheelTowerBuildCount(ItemData itemData)
  {
    int num;
    return this.wheelTowerBuildList.TryGetValue(itemData.SeqID, out num) ? num : 0;
  }
}
