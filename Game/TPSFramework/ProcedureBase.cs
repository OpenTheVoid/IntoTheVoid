// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using DG.Tweening;
using GameFramework;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Spline;
using TPSData;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityGameFramework.Runtime;


using Utility = GameFramework.Utility;

#nullable disable
namespace TPSFramework;

public abstract class ProcedureBase : GameFramework.Procedure.ProcedureBase
{
  private static readonly Dictionary<string, System.Type> ProcedureDic = new Dictionary<string, System.Type>()
  {
    {
      "ProcedureLaunch",
      typeof (ProcedureLaunch)
    },
    {
      "ProcedureBattlePreLoad",
      typeof (ProcedureBattlePreLoad)
    },
    {
      "ProcedureCutScene",
      typeof (ProcedureCutScene)
    },
    {
      "ProcedureBattleTest",
      typeof (ProcedureBattleTest)
    },
    {
      "ProcedureRelogin",
      typeof (ProcedureRelogin)
    },
    {
      "ProcedurePlayEnterGameAnim",
      typeof (ProcedurePlayEnterGameAnim)
    },
    {
      "ProcedureCityPreLoad",
      typeof (ProcedureCityPreLoad)
    },
    {
      "ProcedureBattleRepeatPreLoad",
      typeof (ProcedureBattleRepeatPreLoad)
    }
  };
  private static readonly int LOADINGWINDOW = LuaWindowConfig.LoadingWindow;
  protected IFsm<IProcedureManager> m_ProcedureOwner;
  private bool _shaderVariantCollectionSign;

  protected virtual void OnInit(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnInit(procedureOwner);
    this.m_ProcedureOwner = procedureOwner;
  }

  protected virtual void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    UIObject3DLight.CloseDirectionalLight((UIObject3DBase) null);
    GameEntry.Lua.SetBgState(true);
    TweenSettingsExtensions.SetAutoKill<Tween>(DOVirtual.DelayedCall(1f, (TweenCallback) (() => GameEntry.Lua.SetBgState(false))), true);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ProcedureBase>("ProcedureChange", this);
    Opsive.Shared.Events.EventHandler.RegisterEvent<string>("LuaProcedure", new Action<string>(this.ChangeScene));
    GameEntry.Event.Subscribe(LoadSceneUpdateEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneUpdate));
    GameEntry.Event.Subscribe(LoadSceneSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneSuccess));
    GameEntry.Event.Subscribe(LoadSceneFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneFailure));
    GameEntry.Event.Subscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    GameEntry.Event.Subscribe(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure));
    GameEntry.Event.Subscribe(OpenLuaWindowSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadLuaWindowSuccess));
  }

  protected virtual void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    base.OnLeave(procedureOwner, isShutdown);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string>("LuaProcedure", new Action<string>(this.ChangeScene));
    if (GameEntry.Event.Check(LoadSceneSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneSuccess)))
      GameEntry.Event.Unsubscribe(LoadSceneSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneSuccess));
    if (GameEntry.Event.Check(LoadSceneFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneFailure)))
      GameEntry.Event.Unsubscribe(LoadSceneFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneFailure));
    if (GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess)))
      GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    if (GameEntry.Event.Check(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure)))
      GameEntry.Event.Unsubscribe(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure));
    if (GameEntry.Event.Check(LoadSceneUpdateEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneUpdate)))
      GameEntry.Event.Unsubscribe(LoadSceneUpdateEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadSceneUpdate));
    if (GameEntry.Event.Check(OpenLuaWindowSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadLuaWindowSuccess)))
      GameEntry.Event.Unsubscribe(OpenLuaWindowSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnLoadLuaWindowSuccess));
    if (!isShutdown)
      return;
    try
    {
      Singleton<URPRenderManager>.GetInstance().UnInit();
      if (Singleton<SplineManager>.HasInstance())
        Singleton<SplineManager>.GetInstance().UnInit();
      Singleton<SDKManager>.GetInstance().OnApplicationQuit();
      GameGlobalManager.Token.Cancel();
      GameEntry.Entity.HideAllLoadingEntities();
      GameEntry.Entity.HideAllLoadedEntities();
      GameEntry.ObjectPool.ReleaseAllUnused();
      GameEntry.ObjectPool.Release();
      GameEntry.Resource.ForceUnloadUnusedAssets(true);
      Resources.UnloadUnusedAssets();
      GC.Collect();
      UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Quit);
    }
    catch (Exception ex)
    {
      Console.WriteLine((object) ex);
      throw;
    }
  }

  protected virtual void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!Input.GetKeyDown(KeyCode.Escape))
      return;
    Singleton<SDKManager>.GetInstance().OnClickReturn();
  }

  protected virtual void OnLoadSceneSuccess(object sender, GameEventArgs e)
  {
  }

  protected virtual void OnLoadSceneUpdate(object sender, GameEventArgs e)
  {
  }

  protected virtual void OnLoadSceneFailure(object sender, GameEventArgs e)
  {
  }

  protected virtual void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
  }

  protected virtual void OnShowEntityFailure(object sender, GameEventArgs e)
  {
  }

  protected virtual void OnLoadLuaWindowSuccess(object sender, GameEventArgs e)
  {
  }

  private void ChangeScene(string procedureName)
  {
    if (ProcedureBase.ProcedureDic.ContainsKey(procedureName))
      (this).ChangeState(this.m_ProcedureOwner, ProcedureBase.ProcedureDic[procedureName]);
    else
      LogManager.LogError("缺失procedure:" + procedureName);
  }

  protected void ResetProcedure()
  {
    this.UnLoadUnUseScene();
    GameEntry.Sound.StopAllLoadingSounds();
    GameEntry.Sound.StopAllLoadedSounds();
    GameEntry.Base.ResetNormalGameSpeed();
  }

  protected virtual void PreAddGroup()
  {
    EntityExtension.CheckCommonEntityGroup();
    EntityExtension.CheckEffectGroup();
    EntityExtension.CheckMapGroup();
  }

  protected virtual void UnLoadUnUseScene()
  {
    string[] loadedSceneAssetNames = GameEntry.Scene.GetLoadedSceneAssetNames();
    for (int index = 0; index < loadedSceneAssetNames.Length; ++index)
    {
      if (!GameEntry.Scene.SceneIsUnloading(loadedSceneAssetNames[index]))
        GameEntry.Scene.UnloadScene(loadedSceneAssetNames[index]);
    }
  }

  protected void Set2DCanvasMode(RenderMode renderMode)
  {
    GameEntry.Lua.Set2DCanvasMode(renderMode);
  }

  protected void SetSeed(int seed) => GameFramework.Utility.Random.SetSeed(seed);

  protected virtual void ResetGameEntry()
  {
    this.UnLoadUnUseScene();
    DOTween.KillAll(true);
  }

  public void LoadScene(string sceneAssetName, object userData)
  {
    GameEntry.Scene.LoadScene(sceneAssetName, userData);
  }

  protected void UIStartLoadingWindow()
  {
    GameEntry.Lua.OpenUIWindow(ProcedureBase.LOADINGWINDOW);
    GlobalEvent.DispatchEvent("UIUpdateLoading", (object) 0.0f);
  }

  protected void UIUpdateLoadingWindow(int progress)
  {
    GlobalEvent.DispatchEvent("UIUpdateLoading", (object) progress);
  }

  protected void UICloseLoadingWindow() => GlobalEvent.DispatchEvent("UICloseLoading");

  protected void SetAntiAliasing(AntiAliasingType antiAliasingType)
  {
    if ((UnityEngine.Object) Singleton<CameraManager>.GetInstance().MainCamera != (UnityEngine.Object) null)
      Singleton<QualityManager>.GetInstance().SetCameraAA(Singleton<CameraManager>.GetInstance().MainCamera, antiAliasingType);
    if (!((UnityEngine.Object) Singleton<UICameraManager>.GetInstance().uiCamera != (UnityEngine.Object) null))
      return;
    Singleton<QualityManager>.GetInstance().SetCameraAA(Singleton<UICameraManager>.GetInstance().uiCamera, antiAliasingType);
  }

  protected async UniTask LoadShadervariants()
  {
    if (this._shaderVariantCollectionSign)
      return;
    string ShaderVariantPath = "Assets/ABResources/Base/Shader/ShaderVariant/";
    int num1 = 300;
    int hasMaxNum = 0;
    for (int index = 0; index < num1 && GameEntry.Resource.HasAsset($"{ShaderVariantPath}ShaderVariantCollection_{index}.shadervariants") != null; ++index)
      hasMaxNum = index;
    int finishCount = 0;
    LoginSceneManager.Instance.SetProgress(0.0f, LoginSceneManager.Instance.GetTipsText("CsTip_StartCVS"));
    for (int i = 0; i < hasMaxNum; ++i)
    {
      ShaderVariantCollection asset = ResourceManager.LoadAssetSync<ShaderVariantCollection>($"{ShaderVariantPath}ShaderVariantCollection_{i}.shadervariants");
      if ((bool) (UnityEngine.Object) asset)
      {
        asset.WarmUp();
        ResourceManager.UnloadAsset((object) asset);
        ++finishCount;
        ResourceManager.UnloadAsset((object) asset);
        float progress = (float) Math.Round((double) finishCount / (double) hasMaxNum, 2);
        LoginSceneManager.Instance.SetProgress(progress, string.Format(LoginSceneManager.Instance.GetTipsText("CsTip_ProcessCVS"), (object) $"{(ValueType) (float) ((double) progress * 100.0)}%"));
        int num2 = await UniTask.DelayFrame(1);
      }
      else
        break;
    }
    LoginSceneManager.Instance.SetProgress(1f, LoginSceneManager.Instance.GetTipsText("CsTip_FinishCVS"));
    LoginSceneManager.Instance.HideProgressForm();
    this._shaderVariantCollectionSign = true;
    ShaderVariantPath = (string) null;
  }
}
