// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.VideoManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime.Quest;
using TPS.UI;
using TPSData;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;
using UnityEngine.Video;

#nullable disable
namespace TPS.RunTime;

public class VideoManager : Singleton<VideoManager>
{
  private const int MediaLoadingWindow = 61279104;
  private static Dictionary<string, VideoClip> _videoClips;
  private MediaPlayUI _mediaLoadingUI;
  private GameObject _pcLoadingCacheObj;

  public void OnEnter() => VideoManager._videoClips = new Dictionary<string, VideoClip>();

  protected override void OnExit() => VideoManager.UnloadAllVideoClip();

  public void PlayCommonMedia(
    int mediaResID,
    Action onLoadSuccess = null,
    Action onStop = null,
    bool pauseRoomAudio = true)
  {
    VideoManager.VideoBlock(pauseRoomAudio);
    this.OpenVideoPlayWindow(LuaWindowConfig.CutscenePlayWindow, mediaResID, (Action) (() =>
    {
      Action action = onLoadSuccess;
      if (action != null)
        action();
      CheatCommands.CommandSetQuest(false);
    }), (Action) (() =>
    {
      VideoManager.VideoResume();
      Action action = onStop;
      if (action != null)
        action();
      QuestEvent.ClickCloseButton();
    }));
  }

  public void PlayCommonMediaNotAutoClose(int mediaResID, Action onLoadSuccess = null, Action onStop = null)
  {
    VideoManager.VideoBlock();
    this.OpenNotAutoCloseVideoWindow(LuaWindowConfig.CutscenePlayWindow, mediaResID, (Action) (() =>
    {
      Action action = onLoadSuccess;
      if (action == null)
        return;
      action();
    }), (Action) (() =>
    {
      VideoManager.VideoResume();
      Action action = onStop;
      if (action != null)
        action();
      QuestEvent.ClickCloseButton();
    }));
  }

  public void PlayTutorialMedia(int mediaResID, Action onLoadSuccess = null, Action onStop = null)
  {
    VideoManager.VideoBlock();
    this.OpenVideoPlayWindow(LuaWindowConfig.MediaPlayWindow, mediaResID, (Action) (() =>
    {
      Action action = onLoadSuccess;
      if (action == null)
        return;
      action();
    }), (Action) (() =>
    {
      VideoManager.VideoResume();
      Action action = onStop;
      if (action != null)
        action();
      QuestEvent.ClickCloseButton();
    }));
  }

  private void OpenVideoPlayWindow(int windowID, int resID, Action onLoadSuccess = null, Action onStop = null)
  {
    GlobalEvent.DispatchEvent("OpenUIWithData", (object) windowID, (object) resID, (object) onLoadSuccess, (object) onStop);
  }

  private void OpenNotAutoCloseVideoWindow(
    int windowID,
    int resID,
    Action onLoadSuccess = null,
    Action onStop = null)
  {
    GlobalEvent.DispatchEvent("OpenNotAutoCloseVideoUI", (object) windowID, (object) resID, (object) onLoadSuccess, (object) onStop);
  }

  public static bool LoadingVideoPrepare { get; private set; }

  public static bool LoadingVideoPlaying { get; private set; }

  public void PlayLoadingMedia()
  {
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (levelSht == null || levelSht.LoadingType == 0 || levelSht.EndCameraMove <= 0 || VideoManager.LoadingVideoPrepare)
      return;
    this.PlayLoadingMedia(levelSht.EndCameraMove);
  }

  public void PlayLoadingMedia(int resID, Action onLoadSuccess = null, Action onStop = null)
  {
    if (VideoManager.LoadingVideoPrepare)
    {
      if (onLoadSuccess != null)
        onLoadSuccess();
      if (onStop == null)
        return;
      onStop();
    }
    else
    {
      VideoManager.LoadingVideoPrepare = true;
      VideoManager.LoadingVideoPlaying = false;
      if (this.TryShowLoadingMediaWindow(resID, onLoadSuccess, onStop))
        return;
      this.LoadLoadingMediaWindowWithPC(resID, onLoadSuccess, onStop);
    }
  }

  private bool TryShowLoadingMediaWindow(int resID, Action onLoadSuccess = null, Action onStop = null)
  {
    return (bool) (UnityEngine.Object) this._pcLoadingCacheObj && (bool) (UnityEngine.Object) this._mediaLoadingUI && this._mediaLoadingUI.TryPlayLoadingVideo(resID, (Action) (() =>
    {
      VideoManager.LoadingVideoPrepare = false;
      VideoManager.LoadingVideoPlaying = false;
      Action action = onStop;
      if (action != null)
        action();
      UniRx.Async.UniTaskExtensions.Forget(ResourceManager.AsyncRelease());
    }), (Action) (() =>
    {
      Action action = onLoadSuccess;
      if (action != null)
        action();
      VideoManager.LoadingVideoPlaying = true;
    }));
  }

  private void LoadLoadingMediaWindowWithPC(int resID, Action onLoadSuccess = null, Action onStop = null)
  {
    int num = (int) Singleton<UIResManager>.instance.LoadAssets(AssetPathUtility.GetResFullPath(61279104), (Action<uint, GameObject>) ((serID, obj) =>
    {
      Action action1 = onLoadSuccess;
      if (action1 != null)
        action1();
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) obj);
      this._pcLoadingCacheObj = obj;
      MediaPlayUI component;
      if (!obj.TryGetComponent<MediaPlayUI>(out component))
      {
        LogManager.LogError($"[PlayLoadingVideo] => objName={obj.name} 没有挂载配置MediaPlayUI");
        Singleton<UIResManager>.instance.ReleaseAsset(serID);
        VideoManager.LoadingVideoPrepare = false;
        VideoManager.LoadingVideoPlaying = false;
      }
      else
      {
        this._mediaLoadingUI = component;
        this._mediaLoadingUI.ShowLoadingVideoWithPC(resID, (Action) (() =>
        {
          VideoManager.LoadingVideoPrepare = false;
          VideoManager.LoadingVideoPlaying = false;
          Action action2 = onStop;
          if (action2 != null)
            action2();
          UniRx.Async.UniTaskExtensions.Forget(ResourceManager.AsyncRelease());
        }), (Action) (() => VideoManager.LoadingVideoPlaying = true));
      }
    }), (GameObject) null, true);
  }

  private void LoadLoadingMediaWindow(int resID, Action onLoadSuccess = null, Action onStop = null)
  {
    int num = (int) Singleton<UIResManager>.instance.LoadAssets(AssetPathUtility.GetResFullPath(61279104), (Action<uint, GameObject>) ((serID, obj) =>
    {
      Action action1 = onLoadSuccess;
      if (action1 != null)
        action1();
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) obj);
      this._pcLoadingCacheObj = obj;
      MediaPlayUI component;
      if (!obj.TryGetComponent<MediaPlayUI>(out component))
      {
        LogManager.LogError($"[PlayLoadingVideo] => objName={obj.name} 没有挂载配置MediaPlayUI");
        Singleton<UIResManager>.instance.ReleaseAsset(serID);
        VideoManager.LoadingVideoPrepare = false;
        VideoManager.LoadingVideoPlaying = false;
      }
      else
      {
        this._mediaLoadingUI = component;
        this._mediaLoadingUI.ShowLoadingVideo(resID, (Action) (() =>
        {
          VideoManager.LoadingVideoPrepare = false;
          VideoManager.LoadingVideoPlaying = false;
          this._mediaLoadingUI = (MediaPlayUI) null;
          Action action2 = onStop;
          if (action2 != null)
            action2();
          Singleton<UIResManager>.instance.ReleaseAsset(serID);
          UniRx.Async.UniTaskExtensions.Forget(ResourceManager.AsyncRelease());
        }), (Action) (() => VideoManager.LoadingVideoPlaying = true));
      }
    }), (GameObject) null, true);
  }

  public static bool GetLoadingVideoIsPlaying() => VideoManager.LoadingVideoPrepare;

  public static bool CheckLoadingMediaIsLoaded()
  {
    return LuaCSharpBridgeUtil.IsNormalLoading() || VideoManager.LoadingVideoPlaying;
  }

  public bool ClosePlayingUI() => false;

  public static void PlayVideo(
    int resID,
    VideoPlayer videoPlayer,
    RawImage rawImage,
    int rtWidth,
    int rtHeight,
    Action<VideoPlayer> onLoopReachedCB = null,
    string extraPath = null)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null || (UnityEngine.Object) rawImage == (UnityEngine.Object) null)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    string resPath;
    if (!AssetPathUtility.TryGetVideoAssetPath(empty, out resPath))
    {
      LogManager.LogError("[VideoManager]=>加载视频资源失败，assetName=" + empty);
    }
    else
    {
      VideoManager.SetVideoVolume(videoPlayer);
      if (!(bool) (UnityEngine.Object) videoPlayer.targetTexture)
      {
        RenderTexture videoTargetTexture = VideoManager.GetVideoTargetTexture(rtWidth, rtHeight);
        videoTargetTexture.name = "VideoRenderTexture_" + videoPlayer.name;
        rawImage.texture = (Texture) videoTargetTexture;
        videoPlayer.targetTexture = videoTargetTexture;
      }
      videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (player =>
      {
        Action<VideoPlayer> action = onLoopReachedCB;
        if (action == null)
          return;
        action(player);
      });
      if (!string.IsNullOrEmpty(extraPath))
      {
        int num = resPath.LastIndexOf(".mp4");
        if (num >= 0)
        {
          string str1 = resPath.Substring(0, num);
          string str2 = resPath.Substring(num);
          resPath = str1 + extraPath + str2;
        }
      }
      VideoManager.LoadVideoByPath(resPath, (Action<VideoClip>) (clip =>
      {
        VideoManager._videoClips.TryAdd(resPath, clip);
        videoPlayer.clip = clip;
        videoPlayer.errorReceived += (VideoPlayer.ErrorEventHandler) ((source, message) => LogManager.LogError($"播放视频{resPath}错误: {message}"));
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += (VideoPlayer.EventHandler) (source =>
        {
          if (videoPlayer.frameCount > 0UL)
          {
            VideoManager.AdjustRawImageToFitVideo(rawImage, videoPlayer);
            videoPlayer.Play();
          }
          else
            LogManager.LogError("视频预加载失败 " + resPath);
        });
      }));
    }
  }

  public static void PlayVideo(
    int resID,
    VideoPlayer videoPlayer,
    RawImage rawImage,
    int rtWidth,
    int rtHeight,
    Action onLoadedCB = null,
    Action<VideoPlayer> onLoopReachedCB = null,
    string extraPath = null)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null || (UnityEngine.Object) rawImage == (UnityEngine.Object) null)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    string resPath;
    if (!AssetPathUtility.TryGetVideoAssetPath(empty, out resPath))
    {
      LogManager.LogError("[VideoManager]=>加载视频资源失败，assetName=" + empty);
    }
    else
    {
      VideoManager.SetVideoVolume(videoPlayer);
      if (!(bool) (UnityEngine.Object) videoPlayer.targetTexture)
      {
        RenderTexture videoTargetTexture = VideoManager.GetVideoTargetTexture(rtWidth, rtHeight);
        videoTargetTexture.name = "VideoRenderTexture_" + videoPlayer.name;
        rawImage.texture = (Texture) videoTargetTexture;
        videoPlayer.targetTexture = videoTargetTexture;
      }
      videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (player =>
      {
        Action<VideoPlayer> action = onLoopReachedCB;
        if (action == null)
          return;
        action(player);
      });
      if (!string.IsNullOrEmpty(extraPath))
      {
        int num = resPath.LastIndexOf(".mp4");
        if (num >= 0)
        {
          string str1 = resPath.Substring(0, num);
          string str2 = resPath.Substring(num);
          resPath = str1 + extraPath + str2;
        }
      }
      VideoManager.LoadVideoByPath(resPath, (Action<VideoClip>) (clip =>
      {
        VideoManager._videoClips.TryAdd(resPath, clip);
        videoPlayer.clip = clip;
        videoPlayer.errorReceived += (VideoPlayer.ErrorEventHandler) ((source, message) => LogManager.LogError($"播放视频{resPath}错误: {message}"));
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += (VideoPlayer.EventHandler) (source =>
        {
          if (videoPlayer.frameCount > 0UL)
          {
            VideoManager.AdjustRawImageToFitVideo(rawImage, videoPlayer);
            Action action = onLoadedCB;
            if (action != null)
              action();
            videoPlayer.Play();
          }
          else
            LogManager.LogError("视频预加载失败 " + resPath);
        });
      }));
    }
  }

  public static void PlayVideo(
    int resID,
    VideoPlayer videoPlayer,
    RawImage rawImage,
    int rtWidth,
    int rtHeight,
    Action onLoadedCB = null,
    Action<VideoPlayer> onLoopReachedCB = null,
    Action failCb = null,
    string extraPath = null)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null || (UnityEngine.Object) rawImage == (UnityEngine.Object) null)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    string resPath;
    if (!AssetPathUtility.TryGetVideoAssetPath(empty, out resPath))
    {
      LogManager.LogError("[VideoManager]=>加载视频资源失败，assetName=" + empty);
    }
    else
    {
      VideoManager.SetVideoVolume(videoPlayer);
      if (!(bool) (UnityEngine.Object) videoPlayer.targetTexture)
      {
        RenderTexture videoTargetTexture = VideoManager.GetVideoTargetTexture(rtWidth, rtHeight);
        videoTargetTexture.name = "VideoRenderTexture_" + videoPlayer.name;
        rawImage.texture = (Texture) videoTargetTexture;
        videoPlayer.targetTexture = videoTargetTexture;
      }
      videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (player =>
      {
        Action<VideoPlayer> action = onLoopReachedCB;
        if (action == null)
          return;
        action(player);
      });
      if (!string.IsNullOrEmpty(extraPath))
      {
        int num = resPath.LastIndexOf(".mp4");
        if (num >= 0)
        {
          string str1 = resPath.Substring(0, num);
          string str2 = resPath.Substring(num);
          resPath = str1 + extraPath + str2;
        }
      }
      VideoManager.LoadVideoByPath(resPath, (Action<VideoClip>) (clip =>
      {
        VideoManager._videoClips.TryAdd(resPath, clip);
        videoPlayer.clip = clip;
        videoPlayer.errorReceived += (VideoPlayer.ErrorEventHandler) ((source, message) => LogManager.LogError($"播放视频{resPath}错误: {message}"));
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += (VideoPlayer.EventHandler) (source =>
        {
          if (videoPlayer.frameCount > 0UL)
          {
            VideoManager.AdjustRawImageToFitVideo(rawImage, videoPlayer);
            Action action = onLoadedCB;
            if (action != null)
              action();
            videoPlayer.Play();
          }
          else
            LogManager.LogError("视频预加载失败 " + resPath);
        });
      }), failCb);
    }
  }

  public static void PlayVideoWithFrameReady(
    int resID,
    VideoPlayer videoPlayer,
    RawImage rawImage,
    int rtWidth,
    int rtHeight,
    Action onLoadedCB = null,
    Action<VideoPlayer> onLoopReachedCB = null,
    string extraPath = null)
  {
    if (!(bool) (UnityEngine.Object) videoPlayer || !(bool) (UnityEngine.Object) rawImage)
      return;
    VideoManager.ResetVideoPlayer(videoPlayer);
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    string resPath;
    if (!AssetPathUtility.TryGetVideoAssetPath(empty, out resPath))
    {
      LogManager.LogError("[VideoManager]=>加载视频资源失败，assetName=" + empty);
    }
    else
    {
      VideoManager.SetVideoVolume(videoPlayer);
      if (!(bool) (UnityEngine.Object) videoPlayer.targetTexture)
      {
        RenderTexture videoTargetTexture = VideoManager.GetVideoTargetTexture(rtWidth, rtHeight);
        videoTargetTexture.name = "VideoRenderTexture_" + videoPlayer.name;
        rawImage.texture = (Texture) videoTargetTexture;
        videoPlayer.targetTexture = videoTargetTexture;
      }
      videoPlayer.loopPointReached += (VideoPlayer.EventHandler) (player =>
      {
        Action<VideoPlayer> action = onLoopReachedCB;
        if (action == null)
          return;
        action(player);
      });
      if (!string.IsNullOrEmpty(extraPath))
      {
        int num = resPath.LastIndexOf(".mp4");
        if (num >= 0)
        {
          string str1 = resPath.Substring(0, num);
          string str2 = resPath.Substring(num);
          resPath = str1 + extraPath + str2;
        }
      }
      VideoManager.LoadVideoByPath(resPath, (Action<VideoClip>) (clip =>
      {
        videoPlayer.clip = clip;
        videoPlayer.errorReceived += (VideoPlayer.ErrorEventHandler) ((source, message) => LogManager.LogError($"播放视频{resPath}错误: {message}"));
        videoPlayer.frameReady += (VideoPlayer.FrameReadyEventHandler) ((player, frameIdx) =>
        {
          if (frameIdx != 0L)
            return;
          player.sendFrameReadyEvents = false;
          player.Play();
          Action action = onLoadedCB;
          if (action == null)
            return;
          action();
        });
        videoPlayer.sendFrameReadyEvents = true;
        videoPlayer.prepareCompleted += (VideoPlayer.EventHandler) (source =>
        {
          if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null || !videoPlayer.gameObject.activeInHierarchy || !videoPlayer.enabled)
            return;
          if (videoPlayer.frameCount > 0UL)
          {
            if ((UnityEngine.Object) rawImage != (UnityEngine.Object) null)
              VideoManager.AdjustRawImageToFitVideo(rawImage, videoPlayer);
            videoPlayer.Play();
          }
          else
            LogManager.LogError("视频预加载失败 " + resPath);
        });
        videoPlayer.Prepare();
      }));
    }
  }

  public static void LoadVideoByPath(string resPath, Action<VideoClip> callBack, Action failCb = null)
  {
    ResourceManager.LoadAsset<VideoClip>(resPath, (CallBack<VideoClip>) (clip =>
    {
      Action<VideoClip> action = callBack;
      if (action == null)
        return;
      action(clip);
    }), (CallBack) (() =>
    {
      Action action = failCb;
      if (action != null)
        action();
      LogManager.LogError("[VideoManager]=>加载视频资源失败，path=" + resPath);
    }));
  }

  public static RenderTexture GetVideoTargetTexture(int rtWidth, int rtHeight)
  {
    Vector2 rtSize = VideoManager.CalculateRTSize();
    rtWidth = (int) Math.Min((float) rtWidth, rtSize.x);
    rtHeight = (int) Math.Min((float) rtHeight, rtSize.y);
    RenderTexture renderTexture = RenderUtility.CreateRenderTexture(rtWidth, rtHeight, false, false, 1);
    renderTexture.wrapMode = TextureWrapMode.Clamp;
    renderTexture.filterMode = FilterMode.Bilinear;
    renderTexture.depthStencilFormat = GraphicsFormat.None;
    renderTexture.graphicsFormat = GraphicsFormat.R8G8B8A8_SRGB;
    return renderTexture;
  }

  private static Vector2 CalculateRTSize()
  {
    int w;
    int h;
    UGUITool.GetPlatformRTSize(out w, out h);
    Vector2 rtSize = Singleton<QualityManager>.instance.GetTextureSizeByGraphicsQuality(new Vector2((float) w, (float) h));
    if ((double) rtSize.x == 0.0 || (double) rtSize.y == 0.0)
      rtSize = new Vector2(256f, 256f);
    return rtSize;
  }

  public static void UnloadVideoClip(string resPath)
  {
    VideoClip asset;
    if (!VideoManager._videoClips.TryGetValue(resPath, out asset) || (UnityEngine.Object) asset == (UnityEngine.Object) null)
      return;
    ResourceManager.UnloadAsset((object) asset);
    VideoManager._videoClips.Remove(resPath);
  }

  public static void UnloadVideoClip(int resID)
  {
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    string fullPath;
    if (!AssetPathUtility.TryGetVideoAssetPath(empty, out fullPath))
      return;
    VideoManager.UnloadVideoClip(fullPath);
  }

  public static void UnloadAllVideoClip()
  {
    Dictionary<string, VideoClip> videoClips = VideoManager._videoClips;
    if (videoClips == null || videoClips.Count <= 0)
      return;
    foreach (KeyValuePair<string, VideoClip> videoClip in VideoManager._videoClips)
    {
      if ((bool) (UnityEngine.Object) videoClip.Value)
        ResourceManager.UnloadAsset((object) videoClip.Value);
    }
    VideoManager._videoClips.Clear();
  }

  public static void SetVideoVolume(VideoPlayer videoPlayer)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null)
      return;
    GameSettingSound soundSetting = Singleton<GameSettingManager>.GetInstance().GetSoundSetting();
    if (soundSetting == null)
      return;
    float volume = (float) (soundSetting.MainVolume * soundSetting.CutsceneVolume) / 10000f;
    VideoManager.SetVideoVolume(videoPlayer, volume);
  }

  public static void SetVideoVolume(VideoPlayer videoPlayer, float volume)
  {
    if ((UnityEngine.Object) videoPlayer == (UnityEngine.Object) null)
      return;
    videoPlayer.SetDirectAudioVolume((ushort) 0, volume);
  }

  public static void ReleaseTemporaryTargetTexture(VideoPlayer videoPlayer, RawImage rawImage = null)
  {
    if (!(bool) (UnityEngine.Object) videoPlayer)
      return;
    if (videoPlayer.isPlaying)
      videoPlayer.Stop();
    videoPlayer.clip = (VideoClip) null;
    videoPlayer.url = (string) null;
    if ((bool) (UnityEngine.Object) videoPlayer.targetTexture)
    {
      if (videoPlayer.targetTexture.IsCreated())
        RenderTexture.ReleaseTemporary(videoPlayer.targetTexture);
      videoPlayer.targetTexture = (RenderTexture) null;
    }
    if (!(bool) (UnityEngine.Object) rawImage)
      return;
    rawImage.texture = (Texture) null;
  }

  public static void ReleaseTargetTexture(VideoPlayer videoPlayer)
  {
    if (!(bool) (UnityEngine.Object) videoPlayer)
      return;
    if (videoPlayer.isPlaying)
      videoPlayer.Stop();
    if (!(bool) (UnityEngine.Object) videoPlayer.targetTexture)
      return;
    videoPlayer.targetTexture.Release();
  }

  public static void ResetVideoPlayer(VideoPlayer videoPlayer)
  {
    if (!(bool) (UnityEngine.Object) videoPlayer)
      return;
    videoPlayer.Stop();
    try
    {
      foreach (EventInfo eventInfo in typeof (VideoPlayer).GetEvents())
      {
        string name = eventInfo.Name;
        if (name == "loopPointReached" || name == "errorReceived" || name == "prepareCompleted" || name == "frameReady")
        {
          FieldInfo field = typeof (VideoPlayer).GetField(eventInfo.Name, BindingFlags.Instance | BindingFlags.NonPublic);
          if (field != (FieldInfo) null)
            field.SetValue((object) videoPlayer, (object) null);
        }
      }
    }
    catch (Exception ex)
    {
    }
  }

  public static void VideoBlock(bool pauseRoomAudio = true)
  {
    GameGlobalManager.Pause(PauseFlag.Media);
    CursorManager.SetCursor(true, CursorFlag.Video);
    Singleton<AudioManager>.instance.StopTimelineBGM();
    if (pauseRoomAudio)
    {
      Singleton<AudioManager>.instance.RoomAudioPause();
      Singleton<AudioManager>.instance.InteractableAudioPause();
    }
    if (!(bool) (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj)
      return;
    Singleton<AudioManager>.instance.StopTimelineBGM(Singleton<CharacterManager>.instance.CharacterObj.gameObject);
  }

  public static void VideoResume()
  {
    GameGlobalManager.Resume(PauseFlag.Media);
    CursorManager.SetCursor(false, CursorFlag.Video);
    Singleton<AudioManager>.instance.RoomAudioResume();
    Singleton<AudioManager>.instance.InteractableAudioResume();
  }

  private static void AdjustRawImageToFitVideo(RawImage rawImage, VideoPlayer videoPlayer)
  {
    if ((UnityEngine.Object) rawImage == (UnityEngine.Object) null || (UnityEngine.Object) videoPlayer == (UnityEngine.Object) null || (UnityEngine.Object) videoPlayer.clip == (UnityEngine.Object) null)
      return;
    RenderTexture targetTexture = videoPlayer.targetTexture;
    if ((UnityEngine.Object) targetTexture == (UnityEngine.Object) null)
      return;
    AspectRatioFitter component = rawImage.GetComponent<AspectRatioFitter>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    component.aspectRatio = (float) targetTexture.width / (float) targetTexture.height;
  }

  public static void LoadVideoByPath(string resPath, Action<VideoClip> callBack)
  {
    ResourceManager.LoadAsset<VideoClip>(resPath, (CallBack<VideoClip>) (clip =>
    {
      Action<VideoClip> action = callBack;
      if (action == null)
        return;
      action(clip);
    }), (CallBack) (() => LogManager.LogError("[VideoManager]=>加载视频资源失败，path=" + resPath)));
  }
}
