// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureLaunch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CODEROR.Scripts.BeginnerGuidance;
using FIMSpace.FOptimizing;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using MyInk;
using Opsive.Shared.Events;
using System.Threading;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPSData;
using UniRx;
using UnityEngine;
using UnityEngine.Rendering;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureLaunch : ProcedureBase
{
  private static readonly string SceneName = "Assets/Scenes/Login.unity";

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    MainThreadDispatcher.Initialize();
    Debug.Log((object) "ProcedureLaunch.OnEnter");
    Singleton<ChannelManager>.GetInstance().Init();
    Debug.Log((object) "表格初始化");
    Singleton<ExcelDataLoader>.CreateInstance();
    Debug.Log((object) "表格初始化完成");
    Singleton<PatchDownloaderManager>.instance.StartBackGroundDownload();
    GameGlobalManager.Token = new CancellationTokenSource();
    AutoReconnectController.IsOpen = false;
    base.OnEnter(procedureOwner);
    int logtype = (int) LogConfig.instance._logtype;
    NetworkManager.AddNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(this.OnNetworkConnectStatus));
    if (DevicePerformanceUtil.GetDevicePerformanceLevel() == DevicePerformanceLevel.Low)
    {
      GameEntry.Resource.ResourceAutoReleaseInterval = 8f;
      GameEntry.Resource.UnloadYooAssetsInterval = 8f;
    }
    ResourceManager.SetResInitFinsh();
    ResourceManager.DynamicSetLoadResourceAgentHelper(256 /*0x0100*/);
    ResourceManager.SetUnLoadUnUsedAssetsInterval(3600f, 3600f);
    OptimizersManager instance = OptimizersManager.Instance;
    this.UnLoadUnUseScene();
    this.StartLogin();
  }

  protected override void UnLoadUnUseScene()
  {
    string[] loadedSceneAssetNames = GameEntry.Scene.GetLoadedSceneAssetNames();
    for (int index = 0; index < loadedSceneAssetNames.Length; ++index)
    {
      string sceneAssetName = loadedSceneAssetNames[index];
      if (!GameEntry.Scene.SceneIsUnloading(sceneAssetName) && !(sceneAssetName == ProcedureLaunch.SceneName))
        GameEntry.Scene.UnloadScene(loadedSceneAssetNames[index]);
    }
  }

  private void OnNetworkConnectStatus(InputNetworkConnectStatusEvent msg)
  {
    if ((NetworkManager.curNetworkState & NetworkState.NetBreaked) == (NetworkState) 0)
      return;
    LuaCSharpBridgeUtil.ShowTips(43198044);
  }

  protected override void OnLoadLuaWindowSuccess(object sender, GameEventArgs e)
  {
    OpenLuaWindowSuccessEventArgs successEventArgs = (OpenLuaWindowSuccessEventArgs) e;
    string winName;
    LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.LoginWindow, out winName);
    if (!(successEventArgs.Window.name == winName))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("HideGameOpenGroup");
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    NetworkManager.RmvNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(this.OnNetworkConnectStatus));
    Camera uiCamera = Singleton<UICameraManager>.instance.uiCamera;
    if ((bool) (Object) uiCamera)
    {
      AkAudioListener component = uiCamera.GetComponent<AkAudioListener>();
      if ((bool) (Object) component)
        ((Behaviour) component).enabled = false;
    }
    ExcelUtility.InitialExcelUtility();
    LoopListItemPoolManager.instance.OnAwake();
    base.OnLeave(procedureOwner, isShutdown);
  }

  private void StartLogin()
  {
    DebugManager.instance.displayPersistentRuntimeUI = false;
    GameEntry.Lua.InitLua();
    Singleton<SDKManager>.GetInstance().SDKInit();
    Singleton<GameSettingManager>.GetInstance().onLoadSettingAssetAfter += new GameSettingManager.OnLoadSettingAssetAfterCallBack(this.Init);
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoginWindow);
    Singleton<GameSettingManager>.GetInstance().InitSetting();
    Singleton<IllegalWordManager>.GetInstance();
    MonoSingleton<DialogueManager>.GetInstance();
    Singleton<TrainingManager>.GetInstance();
    MonoSingleton<CursorManager>.GetInstance();
    Singleton<NPCStateDataService>.GetInstance();
    Singleton<CharacterFrameColorMgr>.GetInstance();
    Singleton<TrackManager>.GetInstance();
  }

  private void Init()
  {
    Singleton<QualityManager>.Initialize();
    Singleton<GuideManager>.GetInstance();
    Singleton<AudioManager>.GetInstance().OnEnter();
  }
}
