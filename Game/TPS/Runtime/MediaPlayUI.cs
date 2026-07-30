// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MediaPlayUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.RunTime.Quest;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (VideoPlayer))]
public class MediaPlayUI : MonoBehaviour
{
  public Canvas canvas;
  public RawImage rawImage;
  private CanvasGroup _canvasGroup;
  private VideoPlayer _player;
  private Action _stopped;
  private CoroutineHandle _failsafeHandle;
  private int _currentResID = -1;

  private CanvasGroup canvasGroup
  {
    get
    {
      return !(bool) (UnityEngine.Object) this._canvasGroup ? (this._canvasGroup = this.transform.GetComponent<CanvasGroup>()) : this._canvasGroup;
    }
  }

  private VideoPlayer player
  {
    get
    {
      return !(bool) (UnityEngine.Object) this._player ? (this._player = this.transform.GetComponent<VideoPlayer>()) : this._player;
    }
  }

  public void ShowLoginVideo(
    string assetName,
    bool loop,
    Action onLoadSuccess = null,
    Action stopped = null,
    bool enterGame = false)
  {
    Singleton<GameSettingManager>.GetInstance().RunWithSettingLoaded(new Action(this.SetCutsceneVolume));
    this._stopped = stopped;
    this.player.isLooping = loop;
    assetName = $"{Application.streamingAssetsPath}/Video/{assetName}";
    if (!loop)
    {
      this.player.loopPointReached += new VideoPlayer.EventHandler(this.EndReached);
      if (enterGame)
      {
        this.player.errorReceived += new VideoPlayer.ErrorEventHandler(this.OnVideoError);
        this.player.prepareCompleted += new VideoPlayer.EventHandler(this.OnPrepareCompleted);
      }
    }
    this.gameObject.CustomActive(true);
    this.player.url = assetName;
  }

  public void ShowLoadingVideo(int resID, Action onStop = null, Action onLoadSuccess = null)
  {
    this._stopped = onStop;
    if ((bool) (UnityEngine.Object) this.canvas)
    {
      this.canvas.renderMode = RenderMode.ScreenSpaceCamera;
      this.canvas.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
      this.canvas.sortingOrder = 555;
    }
    GlobalEvent.AddEvent("MediaLoadingWindowEvent", new EventHandle(this.CloseLoadingWindow));
    VideoManager.SetVideoVolume(this.player);
    VideoManager.PlayVideoWithFrameReady(resID, this.player, this.rawImage, 2500, 1080, onLoadSuccess);
  }

  public void ShowLoadingVideoWithPC(int resID, Action onStop = null, Action onLoadSuccess = null)
  {
    this._currentResID = resID;
    this._stopped = onStop;
    if ((bool) (UnityEngine.Object) this.canvas)
    {
      this.canvas.renderMode = RenderMode.ScreenSpaceCamera;
      this.canvas.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
      this.canvas.sortingOrder = 555;
    }
    if ((bool) (UnityEngine.Object) this.canvasGroup)
      this.canvasGroup.alpha = 1f;
    GlobalEvent.AddEvent("MediaLoadingWindowEvent", new EventHandle(this.CloseLoadingWindowWithPC));
    VideoManager.SetVideoVolume(this.player);
    VideoManager.PlayVideoWithFrameReady(resID, this.player, this.rawImage, 2500, 1080, onLoadSuccess);
  }

  public bool TryPlayLoadingVideo(int resID, Action onStop = null, Action onLoadSuccess = null)
  {
    if (!(bool) (UnityEngine.Object) this.player)
      return false;
    this._stopped = onStop;
    if ((bool) (UnityEngine.Object) this.canvasGroup)
      this.canvasGroup.alpha = 1f;
    this.CustomActive(true);
    if (this._currentResID != resID)
    {
      this._currentResID = resID;
      VideoManager.SetVideoVolume(this.player);
      VideoManager.PlayVideoWithFrameReady(resID, this.player, this.rawImage, 2500, 1080, onLoadSuccess);
    }
    else
    {
      VideoManager.SetVideoVolume(this.player);
      this.player.Play();
      if (onLoadSuccess != null)
        onLoadSuccess();
    }
    return true;
  }

  public void ReleaseTexture()
  {
    if (!(bool) (UnityEngine.Object) this.player)
      return;
    VideoManager.ReleaseTargetTexture(this.player);
  }

  private void CloseLoadingWindow(params object[] args)
  {
    if ((bool) (UnityEngine.Object) this.player)
      VideoManager.ReleaseTemporaryTargetTexture(this.player, this.rawImage);
    if ((bool) (UnityEngine.Object) this.canvasGroup)
      this.canvasGroup.alpha = 0.0f;
    this.Exit();
  }

  private void CloseLoadingWindowWithPC(params object[] args)
  {
    if ((bool) (UnityEngine.Object) this.player)
      this.player.Pause();
    if ((bool) (UnityEngine.Object) this.canvasGroup)
      this.canvasGroup.alpha = 0.0f;
    this.CustomActive(false);
    Action stopped = this._stopped;
    if (stopped != null)
      stopped();
    this._stopped = (Action) null;
    QuestEvent.ClickCloseButton();
  }

  private void SetCutsceneVolume() => VideoManager.SetVideoVolume(this.player);

  private void OnVideoError(VideoPlayer source, string message)
  {
    this.player.errorReceived -= new VideoPlayer.ErrorEventHandler(this.OnVideoError);
    LogManager.LogError("LoginVideo Error: " + message);
    Timing.CallDelayed(0.0f, (Action) (() => this.EndReached(source)));
  }

  private void OnPrepareCompleted(VideoPlayer source)
  {
    source.prepareCompleted -= new VideoPlayer.EventHandler(this.OnPrepareCompleted);
    if (source.isLooping)
      return;
    this._failsafeHandle = Timing.CallDelayed(3f, (Action) (() => this.EndReached(source)));
  }

  private void EndReached(VideoPlayer videoPlayer)
  {
    videoPlayer.Stop();
    CursorManager.SetCursor(false, CursorFlag.Video);
    GameGlobalManager.Resume(PauseFlag.Media);
    Action stopped = this._stopped;
    if (stopped != null)
      stopped();
    this._stopped = (Action) null;
    VideoManager.ReleaseTargetTexture(videoPlayer);
    videoPlayer.loopPointReached -= new VideoPlayer.EventHandler(this.EndReached);
    videoPlayer.errorReceived -= new VideoPlayer.ErrorEventHandler(this.OnVideoError);
    videoPlayer.prepareCompleted -= new VideoPlayer.EventHandler(this.OnPrepareCompleted);
    Timing.KillCoroutines(this._failsafeHandle);
  }

  private void ExitEvent() => QuestEvent.ClickCloseButton();

  public void Exit()
  {
    Action stopped = this._stopped;
    if (stopped != null)
      stopped();
    this._stopped = (Action) null;
    Timing.CallDelayed(0.1f, (Action) (() => GlobalEvent.RemoveEvent("MediaLoadingWindowEvent", new EventHandle(this.CloseLoadingWindow))));
    this.ExitEvent();
  }

  private void OnDestroy()
  {
    GlobalEvent.RemoveEvent("MediaLoadingWindowEvent", new EventHandle(this.CloseLoadingWindow));
    GlobalEvent.RemoveEvent("MediaLoadingWindowEvent", new EventHandle(this.CloseLoadingWindowWithPC));
  }
}
