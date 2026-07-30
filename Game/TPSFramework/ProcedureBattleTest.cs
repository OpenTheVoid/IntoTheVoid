// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureBattleTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using Frame.Render;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using Opsive.UltimateCharacterController.Game;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Battle.Manager;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPS.RunTime.Spline;
using TPSData;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureBattleTest : ProcedureBase
{
  private bool _loadFinish;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    GameEntry.Lua.InitLua();
    ResourceManager.DynamicSetLoadResourceAgentHelper(256 /*0x0100*/);
    this._loadFinish = false;
    ExcelUtility.InitialExcelUtility();
    this.InitFight();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    Singleton<CutSceneManager>.SafeExit();
    Singleton<VideoManager>.SafeExit();
    base.OnLeave(procedureOwner, isShutdown);
  }

  protected virtual void OnDestroy(IFsm<IProcedureManager> procedureOwner)
  {
    Singleton<SplineManager>.GetInstance().UnInit();
    Singleton<FightDataManager>.GetInstance().ExitBattle();
    Singleton<FightDataManager>.GetInstance().ClearRecordManager();
    base.OnDestroy(procedureOwner);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this._loadFinish)
      return;
    Singleton<GameGlobalManager>.GetInstance().OnUpdate(elapseSeconds, realElapseSeconds);
    Singleton<GameGlobalManager>.GetInstance().OnLateUpdate(elapseSeconds, realElapseSeconds);
  }

  protected override void OnLoadSceneSuccess(object sender, GameEventArgs e)
  {
    if (((LoadSceneSuccessEventArgs) e).UserData != this)
      return;
    this.StartFight();
  }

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
    LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.GameBattleWindow, out winName);
    if (!(successEventArgs.Window.name == winName))
      return;
    this.OnLoadGameBattleSuccess();
  }

  private void OnLoadCharacter(ShowEntitySuccessEventArgs ne)
  {
    if (!Singleton<TeamManager>.GetInstance().PreLoadTeam() || this._loadFinish)
      return;
    this._loadFinish = true;
    this.OnLoadCharacterSuccess();
  }

  private void OnLoadCharacterSuccess()
  {
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GameBattleWindow);
    FightDataManager.SetGameState(GameState.GameFight);
  }

  private void OnLoadGameBattleSuccess()
  {
    RenderMachineMgr.EnterState(RenderStateType.FightingState);
    GameObject gameObject = GameObject.Find("CanvasRoot");
    if ((Object) gameObject == (Object) null)
    {
      LogManager.LogError("Dont Find canvasRoot");
    }
    else
    {
      Canvas[] componentsInChildren = gameObject.transform.GetComponentsInChildren<Canvas>();
      if (!LinqExtensions.IsNullOrEmpty<Canvas>((IList<Canvas>) componentsInChildren))
      {
        foreach (Canvas canvas in componentsInChildren)
        {
          string name = canvas.gameObject.name;
          if (name == "CF2-Canvas" || name == "Enemy2DBarCanvas" || name == "ScreenEffectCanvas" || name == "TextDamageManager_SCREENSPACE" || name == "UIMapCanvas")
          {
            canvas.gameObject.layer = LayerManager.UI;
            canvas.worldCamera = GameEntry.Lua.GetUICamera();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
          }
        }
      }
    }
    LuaCSharpBridgeUtil.DispatchCurrentCharacter();
    Singleton<MapManager>.GetInstance().InitTestMiniMap();
    Singleton<EnvironmentManager>.GetInstance().AddBuff();
  }

  private void InitFight()
  {
    Singleton<LevelManager>.instance.EnterBattleTest();
    Singleton<GameSettingManager>.GetInstance().InitSetting();
    ResourceManager.LoadScriptObject<GameSettingAsset>("Assets/ABResources/Data/Scriptables/GameSettingData/GameSetting.asset", (CallBack<GameSettingAsset>) (asset =>
    {
      FightDataManager.SetGameState(GameState.GameReady);
      Singleton<MapManager>.instance.InitialMapData();
      Singleton<VolumeManager>.Initialize();
      Singleton<QualityManager>.Initialize();
      Singleton<ThreatManager>.GetInstance().OnEnter();
      Singleton<GameGlobalManager>.GetInstance().OnEnter();
      Singleton<CharacterManager>.GetInstance().OnEnter();
      Singleton<ContextManager>.GetInstance().OnEnter();
      Singleton<EntityManager>.GetInstance().OnEnter();
      Singleton<BuffManager>.GetInstance().OnEnter();
      Singleton<NormalTokenManager>.GetInstance().OnEnter();
      Singleton<WeakTokenManager>.GetInstance().OnEnter();
      Singleton<SkillManager>.GetInstance().OnEnter();
      Singleton<FightDataManager>.GetInstance().OnEnter();
      Singleton<TeamManager>.GetInstance().OnEnter();
      Singleton<AudioManager>.GetInstance().OnEnter();
      Singleton<SplineManager>.GetInstance().OnEnter();
      Singleton<ParabolaManager>.GetInstance().OnEnter();
      Singleton<BezeirCurveManager>.GetInstance().OnEnter();
      Singleton<AIMovementManager>.GetInstance().OnEnter();
      Singleton<DrawSystemPool>.GetInstance().OnEnter();
      Singleton<EnemyManager>.GetInstance().OnEnter();
      Singleton<SummonedManager>.GetInstance().OnEnter();
      Singleton<AlliedManager>.GetInstance().OnEnter();
      Singleton<InteractiveManager>.GetInstance().OnEnter();
      Singleton<SummonedManager>.GetInstance().OnEnter();
      Singleton<PlayerManager>.GetInstance().OnEnter();
      Singleton<EffectManager>.GetInstance().OnEnter();
      Singleton<DamageInfoManager>.GetInstance().OnEnter();
      Singleton<DamagePerformanceManager>.GetInstance().OnEnter();
      Singleton<InteractButtonManager>.GetInstance().OnEnter();
      Singleton<ShieldManager>.GetInstance().OnEnter();
      Singleton<DotManager>.GetInstance().OnEnter();
      Singleton<SurfaceManager>.GetInstance().OnEnter();
      Singleton<CutSceneManager>.GetInstance().InitData();
      Singleton<TimelineManager>.GetInstance().OnEnter();
      Singleton<VideoManager>.GetInstance().OnEnter();
      Singleton<MaterialDataManager>.GetInstance().OnEnter();
      Singleton<BarDataManager>.GetInstance().OnEnter();
      Singleton<BuffIconManager>.GetInstance().OnEnter();
      this.PreAddGroup();
      DynamicParamsPool.InitPoolBase();
      this.StartFight();
    }));
  }

  private void StartFight()
  {
    Singleton<CameraManager>.GetInstance().OnEnter();
    ProcedureBattleTest.InitMainCameraAudioListener();
    Singleton<SkillUIManager>.GetInstance().InitSkillGroupUI((SkillUIBase.LoadCallBack) (obj =>
    {
      Singleton<TeamManager>.GetInstance().PreLoadTeam();
      CheatCommands.CommandSetQuest(false);
      Singleton<SkillUIManager>.instance.ResetSkillBtnPos();
    }));
  }

  private static void InitMainCameraAudioListener()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (Object) mainCamera)
      return;
    AkGameObj akGameObj = mainCamera.gameObject.SafeAddComponent<AkGameObj>();
    AkAudioListener akAudioListener = mainCamera.gameObject.SafeAddComponent<AkAudioListener>();
    akAudioListener.isDefaultListener = true;
    AkSoundEngine.RegisterGameObj(((Component) akGameObj).gameObject, ((Object) akGameObj).name);
    ((AkAudioListener.BaseListenerList) AkAudioListener.DefaultListeners).Remove(akAudioListener);
    ((AkAudioListener.BaseListenerList) AkAudioListener.DefaultListeners).Add(akAudioListener);
  }
}
