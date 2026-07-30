// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.LoginSceneManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using YooAsset;



#nullable disable
namespace CODEROR.Scripts.Manager;

public class LoginSceneManager : MonoBehaviour
{
  private static LoginSceneManager _instance;
  public GameObject m_LoginEffectCam;
  private MediaPlayUI m_MediaPlayer;
  private AssetHandle windowAssetHandle;
  public static string currentLoginVideo = "";
  private static string[] LoginVideos = new string[7]
  {
    "Loading/LoginShowVideo3.mp4",
    "Loading/LoginShowVideo4.mp4",
    "Loading/LoginShowVideo5.mp4",
    "Loading/LoginShowVideo6.mp4",
    "Loading/LoginShowVideo7.mp4",
    "Loading/LoginShowVideo8.mp4",
    "Loading/LoginShowVideo9.mp4"
  };
  private CoroutineHandle timer;

  public static LoginSceneManager Instance => LoginSceneManager._instance;

  private MediaPlayUI MediaPlayer
  {
    get
    {
      if ((UnityEngine.Object) this.m_MediaPlayer == (UnityEngine.Object) null)
      {
        GameObject original = (GameObject) null;
        if (true)
        {
          this.windowAssetHandle = YooAssets.GetPackage("intothevoid").LoadAssetSync<GameObject>("Assets/Resources/Res/Prefabs/MediaLoadingWindow.prefab");
          if (this.windowAssetHandle.IsDone)
            original = this.windowAssetHandle.AssetObject as GameObject;
        }
        if ((UnityEngine.Object) original != (UnityEngine.Object) null)
        {
          this.m_MediaPlayer = UnityEngine.Object.Instantiate<GameObject>(original, this.transform).GetComponent<MediaPlayUI>();
          this.m_MediaPlayer.GetComponent<Canvas>().worldCamera = Singleton<UICameraManager>.instance.uiCamera;
        }
      }
      return this.m_MediaPlayer;
    }
  }

  private void Awake() => LoginSceneManager._instance = this;

  public void Init()
  {
    this.InitEffectCam();
    this.EnterLoginScene();
  }

  public string GetTipsText(string key) => string.Empty;

  private string GetRandomLoginVideo()
  {
    string randomLoginVideo;
    int index;
    for (randomLoginVideo = LoginSceneManager.currentLoginVideo; randomLoginVideo == LoginSceneManager.currentLoginVideo; randomLoginVideo = LoginSceneManager.LoginVideos[index])
      index = UnityEngine.Random.Range(0, LoginSceneManager.LoginVideos.Length);
    LoginSceneManager.currentLoginVideo = randomLoginVideo;
    return randomLoginVideo;
  }

  public void PlayRandomLoginVideo()
  {
    if (!((UnityEngine.Object) this.MediaPlayer != (UnityEngine.Object) null))
      return;
    this.MediaPlayer.ShowLoginVideo(this.GetRandomLoginVideo(), false, stopped: new Action(this.Delay1FramePlayRandomLoginVideo));
  }

  public async void Delay1FramePlayRandomLoginVideo()
  {
    int num = await UniTask.DelayFrame(1);
    this.PlayRandomLoginVideo();
  }

  public void InitEffectCam()
  {
    this.m_LoginEffectCam.SetActive(true);
    Camera component = this.m_LoginEffectCam.GetComponent<Camera>();
    Singleton<UICameraManager>.instance.AddCameraToCtrlCameraStack(component, 3);
    component.depth = 150f;
  }

  public void EnterLoginScene()
  {
    this.PlayRandomLoginVideo();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("HideGameOpenGroup");
  }

  public void BackToLoginScene()
  {
    this.m_LoginEffectCam.GetComponent<Camera>().enabled = true;
    this.m_LoginEffectCam.SetActive(true);
    if (!((UnityEngine.Object) this.MediaPlayer != (UnityEngine.Object) null))
      return;
    this.MediaPlayer.ShowLoginVideo(this.GetRandomLoginVideo(), true);
  }

  public void HideProgressForm()
  {
  }

  public void SetProgress(float progress, string description)
  {
  }

  public void ShowErrorDialog(bool bQuit, string content, Action cb = null)
  {
  }

  public void ShowDialog(UpdateDialogWindowData data)
  {
  }

  public void PlayEnterGame(Action cb = null)
  {
    if ((UnityEngine.Object) this.MediaPlayer != (UnityEngine.Object) null)
      this.MediaPlayer.ShowLoginVideo("Loading/LoginStart.mp4", false, stopped: (Action) (() => DelayCall()), enterGame: true);
    else
      DelayCall();

    void DelayCall()
    {
      this.CloseLoginScene();
      Action action = cb;
      if (action == null)
        return;
      action();
    }
  }

  public void CloseLoginScene()
  {
    this.m_LoginEffectCam.GetComponent<Camera>().enabled = false;
    this.m_LoginEffectCam.SetActive(false);
    if ((bool) (UnityEngine.Object) this.m_MediaPlayer)
    {
      this.m_MediaPlayer.ReleaseTexture();
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_MediaPlayer.gameObject);
      this.windowAssetHandle?.Dispose();
      this.m_MediaPlayer = (MediaPlayUI) null;
    }
    GlobalEvent.DispatchEvent("LoginSceneOnDestroy");
    Timing.KillCoroutines(this.timer);
  }
}
