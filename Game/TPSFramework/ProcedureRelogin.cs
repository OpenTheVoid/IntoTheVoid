// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureRelogin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CODEROR.Scripts.Manager;
using Frame.Render;
using GameFramework.Fsm;
using GameFramework.Procedure;
using MyInk;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedureRelogin : ProcedureBase
{
  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    AutoReconnectController.IsOpen = false;
    Singleton<UICameraManager>.instance.ExitBattle();
    Singleton<UICameraManager>.instance.RestoreCtrlCamera();
    NetworkManager.DisConnect();
    MonoSingleton<DialogueManager>.Instance.ForceSkipAllDialogue();
    Singleton<AudioManager>.GetInstance().StopBGM();
    this.ClearAllEntity().Forget();
  }

  private async UniTaskVoid ClearAllEntity()
  {
    ProcedureRelogin procedureRelogin = this;
    await ResourceManager.AsyncHideAndRelease();
    procedureRelogin.UnLoadUnUseScene();
    int num = await UniTask.DelayFrame(1);
    Singleton<CharacterManager>.instance.ClearAccountData();
    LuaEnvironment.LuaEnv.FullGc();
    GlobalEvent.DispatchEvent("NetReLoginMsg");
    GameEntry.Base.ResetNormalGameSpeed();
    Singleton<LevelManager>.instance.Clear();
    LoginSceneManager.Instance.BackToLoginScene();
    GameTagManager.Clear();
    Singleton<NPCStateDataService>.instance.Clear();
    Singleton<TrackManager>.instance.Clear();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoginWindow);
    procedureRelogin.OnEnter().Forget();
  }

  private async UniTaskVoid OnEnter()
  {
    ProcedureRelogin userData = this;
    UniTask<int> uniTask = UniTask.DelayFrame(0);
    int num1 = await uniTask;
    GameEntry.Scene.LoadScene("Assets/Scenes/ReloginScene.unity", (object) userData);
    uniTask = UniTask.DelayFrame(0);
    int num2 = await uniTask;
    RenderMachineMgr.EnterState(RenderStateType.JustPanelState);
    userData.SetUIAudioListener(true);
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    this.SetUIAudioListener(false);
    base.OnLeave(procedureOwner, isShutdown);
  }

  private void SetUIAudioListener(bool isOpen)
  {
    Camera uiCamera = Singleton<UICameraManager>.instance.uiCamera;
    if (!(bool) (Object) uiCamera)
      return;
    AkAudioListener component = uiCamera.GetComponent<AkAudioListener>();
    if (!(bool) (Object) component)
      return;
    ((Behaviour) component).enabled = isOpen;
  }
}
