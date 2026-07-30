// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureBattle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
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
using System;
using System.Collections.Generic;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.RunTime.Spline;
using TPS.Spawner;
using TPSData;
using UniRx.Async;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureBattle : ProcedureBase
{
  private ProcedureBattle.LoadState _state;
  private const string ROOM_NAME = "Room";
  public const string ROOM_SCENE = "Assets/Scenes/Room.unity";
  private Queue<Entity> _effectQueue;
  private Queue<object> _argsQueue;
  private Queue<Entity> _playerEffectQueue;
  private Queue<object> _playerArgsQueue;
  private bool _combatReadiness;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    AudioStringProcessor.ClearCache();
    this._effectQueue = new Queue<Entity>();
    this._argsQueue = new Queue<object>();
    this._playerEffectQueue = new Queue<Entity>();
    this._playerArgsQueue = new Queue<object>();
    this._combatReadiness = false;
    this.BeforeStartProgress();
    this.StartProgress();
    Opsive.Shared.Events.EventHandler.RegisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>((this).SetAntiAliasing));
  }

  private void BeforeStartProgress()
  {
    this._state = ProcedureBattle.LoadState.None;
    this.SetSeed(Guid.NewGuid().GetHashCode());
    this.ProgressInitManager();
  }

  protected override void UnLoadUnUseScene()
  {
    string[] loadedSceneAssetNames = GameEntry.Scene.GetLoadedSceneAssetNames();
    for (int index = 0; index < loadedSceneAssetNames.Length; ++index)
    {
      if (!(loadedSceneAssetNames[index] == "Assets/Scenes/Room.unity") && !GameEntry.Scene.SceneIsUnloading(loadedSceneAssetNames[index]))
        GameEntry.Scene.UnloadScene(loadedSceneAssetNames[index]);
    }
  }

  private void StartProgress()
  {
    if (SceneManager.GetActiveScene().name != "Room")
      this.LoadScene("Assets/Scenes/Room.unity", (object) this);
    else
      this.ProgressOnLoadSceneSuccess();
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    while (this._playerEffectQueue.Count > 0)
    {
      Entity entity = this._playerEffectQueue.Dequeue();
      object userData = this._playerArgsQueue.Dequeue();
      if ((UnityEngine.Object) entity != (UnityEngine.Object) null)
        entity.OnShowNextFrame(userData);
    }
    if (this._effectQueue.Count > 0)
    {
      int num = Mathf.Min(this._effectQueue.Count, EffectLimitConfig.GetCurrentPlatformEffectLimit());
      for (int index = 0; index < num; ++index)
      {
        Entity entity = this._effectQueue.Dequeue();
        object userData = this._argsQueue.Dequeue();
        if ((UnityEngine.Object) entity != (UnityEngine.Object) null)
          entity.OnShowNextFrame(userData);
      }
    }
    if (this._state != ProcedureBattle.LoadState.Finish)
      return;
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    Singleton<GameGlobalManager>.GetInstance().OnUpdate(elapseSeconds, realElapseSeconds);
    Singleton<GameGlobalManager>.GetInstance().OnLateUpdate(elapseSeconds, realElapseSeconds);
    Singleton<AudioManager>.GetInstance().BattleUpdate();
  }

  private void ClearHelperGroup()
  {
    this._effectQueue?.Clear();
    this._argsQueue?.Clear();
    this._playerEffectQueue?.Clear();
    this._playerArgsQueue?.Clear();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    this.ClearHelperGroup();
    ProcedureBattle.UnregisterEvent();
    Singleton<UICameraManager>.instance.SetUIAudioListenerActive(true);
    BattleSingletonBase<FightDataManager>.SafeExit();
    Singleton<RoomManagerDemo>.SafeExit();
    BattleSingletonBase<TimelineManager>.SafeExit();
    Singleton<VideoManager>.SafeExit();
    Singleton<CutSceneManager>.SafeExit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>((this).SetAntiAliasing));
    base.OnLeave(procedureOwner, isShutdown);
  }

  private static void RegisterEvent()
  {
  }

  private static void UnregisterEvent()
  {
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
    this.ProgressOnLoadSceneSuccess();
  }

  protected override void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
    ShowEntitySuccessEventArgs ne = (ShowEntitySuccessEventArgs) e;
    if (ne.EntityLogicType == typeof (SelfObject) || ne.EntityLogicType == typeof (PlayerObject) || ne.EntityLogicType == typeof (CharacterObject))
    {
      this.OnLoadCharacter(ne);
      EntityExtension.SetEntityInstanceLocked(ne.Entity, true);
    }
    else if (ne.EntityLogicType == typeof (EntityObject))
    {
      ne.Entity.OnShowNextFrame(ne.UserData);
    }
    else
    {
      if (!(ne.EntityLogicType == typeof (EffectObject)))
        return;
      if (this.IsPlayerEffect(ne.Entity, ne.UserData))
      {
        this._playerEffectQueue.Enqueue(ne.Entity);
        this._playerArgsQueue.Enqueue(ne.UserData);
      }
      else
      {
        this._effectQueue.Enqueue(ne.Entity);
        this._argsQueue.Enqueue(ne.UserData);
      }
    }
  }

  private bool IsPlayerEffect(Entity entity, object userData)
  {
    return userData is EffectData effectData && effectData.EffectCompose.OriginalCreator is CharacterUnit;
  }

  protected override void OnShowEntityFailure(object sender, GameEventArgs e)
  {
    ShowEntityFailureEventArgs failureEventArgs = (ShowEntityFailureEventArgs) e;
    if (!(failureEventArgs.EntityLogicType == typeof (EffectObject)) || !(failureEventArgs.UserData is EffectData userData))
      return;
    LogManager.LogError("加载特效失败：" + userData.EffectCompose.Error);
  }

  protected override void OnLoadLuaWindowSuccess(object sender, GameEventArgs e)
  {
    OpenLuaWindowSuccessEventArgs successEventArgs = (OpenLuaWindowSuccessEventArgs) e;
    string winName;
    if (!LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.GameBattleWindow, out winName) || !(successEventArgs.Window.name == winName))
      return;
    UniRx.Async.UniTaskExtensions.Forget(this.OnLoadGameBattleWindowSuccess());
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
      this.ProgressOnCameraAnim();
    else
      Singleton<CutSceneManager>.GetInstance().LoadCutScene(startCutScene, new Action(this.CommonBlock), new Action(this.ProgressOnCameraAnim));
  }

  private void CommonBlock()
  {
    GameGlobalManager.Pause(PauseFlag.Common);
    this.UICloseLoadingWindow();
    CheatCommands.CommandSetQuest(true);
    Singleton<CharacterManager>.GetInstance().Character.AddState(StateFlag.BlockAim);
    Singleton<CharacterManager>.GetInstance().Character.BeginDialogue();
  }

  private void ResumeBlock()
  {
    GameGlobalManager.Resume(PauseFlag.Common);
    CheatCommands.CommandSetQuest(false);
    SceneManager.SetActiveScene(SceneManager.GetSceneByName("Room"));
    foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      self.AddState(StateFlag.InPreparation);
      self.RemoveState(StateFlag.BlockAim);
      if (self is SelfUnit selfUnit)
        selfUnit.StopDialogue();
    }
    InputRig.globalInput = true;
  }

  public void CombatReadiness()
  {
    if (!RoomManagerDemo.IsProcedureBattleLoadOk || !this._combatReadiness)
      return;
    LuaCSharpBridgeUtil.UpdateLoading(100);
    this.OnCameraAnimation();
    this.ProgressFighting();
  }

  public bool GetCombatReadiness() => this._combatReadiness;

  private void ProgressOnCameraAnim()
  {
    this.StartPlayMusic();
    if ((UnityEngine.Object) Singleton<CharacterManager>.GetInstance().CharacterObj != (UnityEngine.Object) null)
      Singleton<CharacterManager>.GetInstance().CharacterObj.OnCameraChange(CameraOffsetType.Walk);
    OptimizersManager.SetNewMainCamera(Singleton<CameraManager>.GetInstance().MainCamera);
    Singleton<SkillUIManager>.instance.ResetSkillBtnPos();
    Singleton<QuestManager>.GetInstance().OpenAllQuest();
    QuestEvent.StartBattleCameraMove();
    int linkTimeline = LevelParameterData.GetLinkTimeline(0);
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      this._combatReadiness = true;
      this.CombatReadiness();
    }
    else if (linkTimeline == 0 || Singleton<GameSettingManager>.GetInstance().GetGamePlaySetting().IsShowTimeline)
    {
      this.OnCameraAnimation();
      this.ProgressFighting();
    }
    else
      Singleton<CutSceneManager>.instance.EnterTimelineCutscene(linkTimeline, (Action) (() =>
      {
        this.CommonBlock();
        this.OnCameraAnimation();
      }), new Action(this.ProgressFighting));
  }

  private void OnCameraAnimation()
  {
    RenderMachineMgr.EnterState(RenderStateType.FightingState);
    this.UICloseLoadingWindow();
  }

  private void ProgressFighting()
  {
    this.ResumeBlock();
    foreach (IBeUnitState self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      self.RemoveState(StateFlag.InPreparation);
    Singleton<CharacterManager>.GetInstance().Character.RemoveState(StateFlag.UnArm);
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.ProcedureBattle);
    CursorManager.SetCursor(false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", SpawnerIncident.CameraEnd);
    Singleton<EnvironmentManager>.GetInstance().AddBuff();
    Singleton<CameraManager>.GetInstance().SetNearClipPlane(0.01f);
    QuestEvent.CutCameraFinish();
    QuestEvent.SpecificLevelLoadFinish(Singleton<LevelManager>.instance.levelID);
    ResourceManager.DynamicSetLoadResourceAgentHelper(16 /*0x10*/);
  }

  private void StartPlayMusic()
  {
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.CutPlayEnd);
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameFight);
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    Singleton<MapManager>.instance.PlayerAmbientMusic(activeRoom.roomSht);
    Singleton<MapManager>.instance.SetBaseRTPC(activeRoom.roomSht);
    if (activeRoom.curRoomState == RoomState.Fighting)
      activeRoom.SetRoomState(RoomState.Fighting);
    else
      activeRoom.SetRoomState(RoomState.ReadlyFight);
  }

  private void OnLoadCharacter(ShowEntitySuccessEventArgs ne)
  {
    if (this._state == ProcedureBattle.LoadState.Finish || !Singleton<TeamManager>.GetInstance().PreLoadTeam())
      return;
    this._state = ProcedureBattle.LoadState.Finish;
    this.OnLoadComplete();
  }

  private void OnLoadComplete()
  {
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GameBattleWindow);
    foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      self.AddState(StateFlag.InPreparation);
      self.AddState(StateFlag.BlockAim);
      if (self is SelfUnit selfUnit)
        selfUnit.BeginDialogue();
    }
    Singleton<TeamManager>.instance.TeamUnit.UpdateTeamHp();
  }

  private async UniTask OnLoadGameBattleWindowSuccess()
  {
    await Singleton<MapManager>.GetInstance().CharacterEnterFirstRoom();
    this.ProgressGameFight();
  }

  private void ProgressGameFight()
  {
    Singleton<BuffManager>.GetInstance().InitRelic();
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.CutPlay);
    ProcedureBattle.ExecuteQuestEvent();
    Singleton<SkillUIManager>.GetInstance().SetBattleUICanvasMode();
    LuaCSharpBridgeUtil.DispatchCurrentCharacter();
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.ProcedureBattle);
    this.ProgressInitialCutScene();
    Singleton<AlliedManager>.GetInstance().CreateServant();
    this.CreatePet();
    GameGlobalManager.LoadTask.SetLoadLimit(256 /*0x0100*/);
    Singleton<MapManager>.instance.DispatchRegisterObjectEvent();
    GlobalEvent.DispatchEvent("LuaProgressGameFight");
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
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameReady);
    Singleton<GameGlobalManager>.GetInstance().OnEnter();
    Singleton<RORSpawnManager>.GetInstance().OnEnter();
    Singleton<ThreatManager>.GetInstance().OnEnter();
    Singleton<CharacterManager>.GetInstance().OnEnter();
    Singleton<ContextManager>.GetInstance().OnEnter();
    Singleton<BuffManager>.GetInstance().OnEnter();
    Singleton<SkillManager>.GetInstance().OnEnter();
    Singleton<EntityManager>.GetInstance().OnEnter();
    Singleton<InteractiveManager>.GetInstance().OnEnter();
    Singleton<NormalTokenManager>.GetInstance().OnEnter();
    Singleton<WeakTokenManager>.GetInstance().OnEnter();
    Singleton<TeamManager>.GetInstance().OnEnter();
    Singleton<SplineManager>.GetInstance().OnEnter();
    Singleton<ParabolaManager>.GetInstance().OnEnter();
    Singleton<BezeirCurveManager>.GetInstance().OnEnter();
    Singleton<DrawSystemPool>.GetInstance().OnEnter();
    Singleton<EnemyManager>.GetInstance().OnEnter();
    Singleton<SummonedManager>.GetInstance().OnEnter();
    Singleton<AlliedManager>.GetInstance().OnEnter();
    Singleton<SummonedManager>.GetInstance().OnEnter();
    Singleton<EffectManager>.GetInstance().OnEnter();
    Singleton<RoomNavigationManager>.GetInstance().OnEnter();
    Singleton<DamageInfoManager>.GetInstance().OnEnter();
    Singleton<DamagePerformanceManager>.GetInstance().OnEnter();
    Singleton<InteractButtonManager>.GetInstance().OnEnter();
    Singleton<PlayerManager>.GetInstance().OnEnter();
    Singleton<ShieldManager>.GetInstance().OnEnter();
    Singleton<DotManager>.GetInstance().OnEnter();
    Singleton<SurfaceManager>.GetInstance().OnEnter();
    Singleton<CutSceneManager>.GetInstance().InitData();
    Singleton<TimelineManager>.GetInstance().OnEnter();
    Singleton<VideoManager>.GetInstance().OnEnter();
    Singleton<AIMovementManager>.GetInstance().OnEnter();
    Singleton<RoomManagerDemo>.GetInstance().OnEnter();
    Singleton<MaterialDataManager>.GetInstance().OnEnter();
    Singleton<BarDataManager>.GetInstance().OnEnter();
    Singleton<BuffIconManager>.GetInstance().OnEnter();
  }

  private void ProgressOnLoadSceneSuccess()
  {
    Singleton<UICameraManager>.instance.SetUIAudioListenerActive(false);
    this.ProgressOnLoadSceneSuccessAsync();
  }

  private void ProgressOnLoadSceneSuccessAsync()
  {
    Singleton<CameraManager>.GetInstance().OnEnter();
    GameSettingGraphicsData graphicsSettingData = Singleton<GameSettingManager>.GetInstance().GetGraphicsSettingData();
    if (graphicsSettingData != null)
      this.SetAntiAliasing(graphicsSettingData.GameSettingGraphicsCustom.antiAliasing);
    Singleton<EnvironmentManager>.instance.CreatEnvironment();
    Singleton<SkillUIManager>.GetInstance().InitSkillGroupUI((SkillUIBase.LoadCallBack) (obj => UniRx.Async.UniTaskExtensions.Forget(this.ProgressOnLoadSkillGroupUISuccessAsync())));
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.ProcedureBattle);
  }

  private async UniTask ProgressOnLoadSkillGroupUISuccessAsync()
  {
    Singleton<SkillUIManager>.instance.SetSkillScreenActive(false);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(false);
    int num = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    Singleton<TeamManager>.GetInstance().PreLoadTeam();
  }

  private enum LoadState
  {
    None,
    Finish,
  }
}
