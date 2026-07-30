// Decompiled with JetBrains decompiler
// Type: PlayableAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using System.Threading;
using UniRx.Async;
using UniRx.Async.Triggers;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
public class PlayableAnimator : MonoBehaviour
{
  [Header("动画片段配置")]
  [SerializeField]
  private List<PlayableAnimator.AnimationClipData> animationClips = new List<PlayableAnimator.AnimationClipData>();
  [Header("自动初始化")]
  [Tooltip("在Awake时自动初始化，如果为false需要手动调用Initialize()")]
  [SerializeField]
  private bool autoInitialize = true;
  [Header("自动获取Animator")]
  [Tooltip("如果为true，会自动获取或创建Animator组件")]
  [SerializeField]
  private bool autoGetAnimator = true;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationClipPlayable _clipPlayable;
  private Animator _animator;
  private Action _onComplete;
  private Dictionary<string, AnimationClip> _loadedClips = new Dictionary<string, AnimationClip>();
  private Dictionary<string, bool> _loadingClips = new Dictionary<string, bool>();
  private CoroutineHandle _handle;
  private bool _isGraphInitialized;
  private string _currentClipName;
  private int _currentClipIndex = -1;
  private bool _isDestroyed;
  private string _pendingPlayClipName;

  public bool IsPlaying { get; private set; }

  public string CurrentClipName => this._currentClipName;

  public int CurrentClipIndex => this._currentClipIndex;

  public bool IsLoading { get; private set; }

  private void Awake()
  {
    if (!this.autoInitialize)
      return;
    this.Initialize();
  }

  public void Initialize(Transform target = null)
  {
    if ((UnityEngine.Object) target == (UnityEngine.Object) null)
      target = this.transform;
    this._isDestroyed = false;
    if (this.autoGetAnimator)
    {
      if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      {
        this._animator = target.GetComponent<Animator>();
        if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
          this._animator = this.gameObject.AddComponent<Animator>();
      }
    }
    else
    {
      this._animator = target.GetComponent<Animator>();
      if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
        Debug.LogWarning((object) "PlayableAnimator: 未找到Animator组件，请确保目标对象有Animator组件");
    }
    if (this.animationClips == null || this.animationClips.Count <= 0)
      return;
    this.PreloadClips();
  }

  private async void PreloadClips()
  {
    PlayableAnimator playableAnimator = this;
    CancellationToken token = AsyncTriggerExtensions.GetCancellationTokenOnDestroy((Component) playableAnimator);
    foreach (PlayableAnimator.AnimationClipData animationClip1 in playableAnimator.animationClips)
    {
      if (token.IsCancellationRequested)
      {
        token = new CancellationToken();
        return;
      }
      if ((UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
      {
        token = new CancellationToken();
        return;
      }
      if (animationClip1.preload && (UnityEngine.Object) animationClip1.clip == (UnityEngine.Object) null && !string.IsNullOrEmpty(animationClip1.clipPath))
      {
        AnimationClip animationClip2 = await playableAnimator.LoadClipAsync(animationClip1.clipName, animationClip1.clipPath, token);
      }
    }
    token = new CancellationToken();
  }

  public async void Play(string clipName, Action onComplete = null, bool force = false)
  {
    PlayableAnimator playableAnimator = this;
    CancellationToken token = AsyncTriggerExtensions.GetCancellationTokenOnDestroy((Component) playableAnimator);
    if (playableAnimator._isDestroyed || token.IsCancellationRequested)
    {
      Debug.LogWarning((object) "PlayableAnimator: 组件已销毁，无法播放动画");
      token = new CancellationToken();
    }
    else if (!force && playableAnimator.IsPlaying && playableAnimator._currentClipName == clipName)
    {
      Debug.LogWarning((object) $"PlayableAnimator: 动画片段 '{clipName}' 正在播放中");
      token = new CancellationToken();
    }
    else
    {
      if (playableAnimator.IsPlaying && playableAnimator._currentClipName != clipName)
      {
        Timing.KillCoroutines(playableAnimator._handle);
        if (playableAnimator._playableGraph.IsValid())
          playableAnimator._playableGraph.Stop();
        playableAnimator.IsPlaying = false;
        playableAnimator._currentClipName = (string) null;
        playableAnimator._currentClipIndex = -1;
      }
      playableAnimator._onComplete = onComplete;
      playableAnimator._pendingPlayClipName = clipName;
      try
      {
        if ((UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
          token = new CancellationToken();
        else if (playableAnimator.animationClips == null)
        {
          token = new CancellationToken();
        }
        else
        {
          PlayableAnimator.AnimationClipData clipData = (PlayableAnimator.AnimationClipData) null;
          int index = -1;
          for (int index1 = 0; index1 < playableAnimator.animationClips.Count; ++index1)
          {
            if (playableAnimator.animationClips[index1].clipName == clipName)
            {
              clipData = playableAnimator.animationClips[index1];
              index = index1;
              break;
            }
          }
          if (clipData == null)
          {
            if (token.IsCancellationRequested)
              token = new CancellationToken();
            else if (!((UnityEngine.Object) playableAnimator != (UnityEngine.Object) null))
            {
              token = new CancellationToken();
            }
            else
            {
              playableAnimator.HandleAnimationError($"未找到名为 '{clipName}' 的动画片段配置");
              token = new CancellationToken();
            }
          }
          else
          {
            AnimationClip animationClipAsync = await playableAnimator.GetAnimationClipAsync(clipData, clipName, token);
            if (token.IsCancellationRequested)
              token = new CancellationToken();
            else if ((UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
              token = new CancellationToken();
            else if (playableAnimator._isDestroyed)
              token = new CancellationToken();
            else if (playableAnimator._pendingPlayClipName != clipName)
              token = new CancellationToken();
            else if ((UnityEngine.Object) animationClipAsync == (UnityEngine.Object) null)
            {
              playableAnimator.HandleAnimationError($"动画片段 '{clipName}' 加载失败");
              token = new CancellationToken();
            }
            else if ((UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
              token = new CancellationToken();
            else if ((UnityEngine.Object) playableAnimator._animator == (UnityEngine.Object) null)
            {
              token = new CancellationToken();
            }
            else
            {
              playableAnimator._currentClipName = clipName;
              playableAnimator._currentClipIndex = index;
              playableAnimator.StartPlayableAnimation(animationClipAsync);
              token = new CancellationToken();
            }
          }
        }
      }
      catch (OperationCanceledException ex)
      {
        token = new CancellationToken();
      }
      catch (Exception ex)
      {
        if (token.IsCancellationRequested)
          token = new CancellationToken();
        else if (!((UnityEngine.Object) playableAnimator != (UnityEngine.Object) null))
          token = new CancellationToken();
        else if (!(playableAnimator._pendingPlayClipName == clipName))
        {
          token = new CancellationToken();
        }
        else
        {
          playableAnimator.HandleAnimationError($"播放动画 '{clipName}' 异常: {ex.Message}");
          token = new CancellationToken();
        }
      }
      finally
      {
        if (playableAnimator._pendingPlayClipName == clipName)
          playableAnimator._pendingPlayClipName = (string) null;
      }
    }
  }

  public void Play(int index, Action onComplete = null, bool force = false)
  {
    if (index < 0 || index >= this.animationClips.Count)
    {
      this.HandleAnimationError($"动画片段索引 {index} 超出范围 (0-{this.animationClips.Count - 1})");
    }
    else
    {
      PlayableAnimator.AnimationClipData animationClip = this.animationClips[index];
      if (string.IsNullOrEmpty(animationClip.clipName))
        this.HandleAnimationError($"动画片段索引 {index} 的clipName为空，请使用Play(string)方法");
      else
        this.Play(animationClip.clipName, onComplete, force);
    }
  }

  private async UniTask<AnimationClip> GetAnimationClipAsync(
    PlayableAnimator.AnimationClipData clipData,
    string clipName,
    CancellationToken token)
  {
    PlayableAnimator playableAnimator = this;
    if (token.IsCancellationRequested || (UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
      return (AnimationClip) null;
    if ((UnityEngine.Object) clipData.clip != (UnityEngine.Object) null)
      return clipData.clip;
    AnimationClip animationClipAsync;
    if (playableAnimator._loadedClips.TryGetValue(clipName, out animationClipAsync))
      return animationClipAsync;
    if (!string.IsNullOrEmpty(clipData.clipPath))
      return await playableAnimator.LoadClipAsync(clipName, clipData.clipPath, token);
    if (!token.IsCancellationRequested && (UnityEngine.Object) playableAnimator != (UnityEngine.Object) null)
      Debug.LogWarning((object) $"PlayableAnimator: 片段 '{clipName}' 没有可用的动画配置");
    return (AnimationClip) null;
  }

  private async UniTask<AnimationClip> LoadClipAsync(
    string clipName,
    string path,
    CancellationToken token)
  {
    PlayableAnimator playableAnimator = this;
    bool flag;
    if (playableAnimator._loadingClips.TryGetValue(clipName, out flag) & flag)
    {
      if (!token.IsCancellationRequested && (UnityEngine.Object) playableAnimator != (UnityEngine.Object) null)
        Debug.LogWarning((object) $"PlayableAnimator: 动画片段 '{clipName}' 正在加载中，请等待");
      while (playableAnimator._loadingClips.ContainsKey(clipName) && playableAnimator._loadingClips[clipName] && !token.IsCancellationRequested && (UnityEngine.Object) playableAnimator != (UnityEngine.Object) null)
      {
        await UniTask.Yield();
        if (playableAnimator._pendingPlayClipName != clipName)
          return (AnimationClip) null;
      }
      if (token.IsCancellationRequested || (UnityEngine.Object) playableAnimator == (UnityEngine.Object) null || playableAnimator._isDestroyed)
        return (AnimationClip) null;
      AnimationClip animationClip;
      if (playableAnimator._loadedClips.TryGetValue(clipName, out animationClip))
        return animationClip;
    }
    playableAnimator._loadingClips[clipName] = true;
    playableAnimator.IsLoading = true;
    try
    {
      AnimationClip asset = await ResourceManager.LoadAssetsAsync<AnimationClip>(path);
      if (token.IsCancellationRequested || (UnityEngine.Object) playableAnimator == (UnityEngine.Object) null || playableAnimator._isDestroyed || playableAnimator._pendingPlayClipName != clipName)
      {
        if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
          ResourceManager.UnloadAsset((object) asset);
        return (AnimationClip) null;
      }
      if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
      {
        playableAnimator._loadedClips[clipName] = asset;
        return asset;
      }
      if (!token.IsCancellationRequested && (UnityEngine.Object) playableAnimator != (UnityEngine.Object) null)
        Debug.LogError((object) ("PlayableAnimator: 加载动画片段失败: " + path));
      return (AnimationClip) null;
    }
    catch (OperationCanceledException ex)
    {
      return (AnimationClip) null;
    }
    catch (Exception ex)
    {
      if (!token.IsCancellationRequested && (UnityEngine.Object) playableAnimator != (UnityEngine.Object) null && playableAnimator._pendingPlayClipName == clipName)
        Debug.LogError((object) ("PlayableAnimator: 异步加载动画片段异常: " + ex.Message));
      return (AnimationClip) null;
    }
    finally
    {
      if ((UnityEngine.Object) playableAnimator != (UnityEngine.Object) null)
      {
        playableAnimator._loadingClips[clipName] = false;
        playableAnimator.IsLoading = false;
      }
    }
  }

  private void StartPlayableAnimation(AnimationClip clip)
  {
    if (this._isDestroyed)
      return;
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
    {
      this.HandleAnimationError("Animator组件未初始化");
    }
    else
    {
      this.IsPlaying = true;
      try
      {
        if (!this._isGraphInitialized)
        {
          this.InitializePlayableGraph(clip);
        }
        else
        {
          if (PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
            PlayableExtensions.Destroy<AnimationClipPlayable>(this._clipPlayable);
          this._clipPlayable = AnimationClipPlayable.Create(this._playableGraph, clip);
          PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationClipPlayable>(this._playableOutput, this._clipPlayable);
        }
        PlayableExtensions.SetTime<AnimationClipPlayable>(this._clipPlayable, 0.0);
        PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._clipPlayable, 1.0);
        this._playableGraph.Play();
        Timing.KillCoroutines(this._handle);
        this._handle = Timing.CallDelayed(clip.length, new Action(this.Complete));
      }
      catch (Exception ex)
      {
        this.HandleAnimationError("播放动画异常: " + ex.Message);
      }
    }
  }

  private void InitializePlayableGraph(AnimationClip clip)
  {
    this._playableGraph = PlayableGraph.Create(nameof (PlayableAnimator));
    this._clipPlayable = AnimationClipPlayable.Create(this._playableGraph, clip);
    this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this._animator);
    PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationClipPlayable>(this._playableOutput, this._clipPlayable);
    this._isGraphInitialized = true;
  }

  private void Complete()
  {
    if (!((UnityEngine.Object) this != (UnityEngine.Object) null) || this._isDestroyed || !this.IsPlaying)
      return;
    this.OnAnimationComplete();
  }

  private void OnAnimationComplete()
  {
    if ((UnityEngine.Object) this == (UnityEngine.Object) null || this._isDestroyed)
      return;
    this.IsPlaying = false;
    try
    {
      Action onComplete = this._onComplete;
      if (onComplete != null)
        onComplete();
    }
    catch (Exception ex)
    {
      Debug.LogWarning((object) ("PlayableAnimator: 完成回调执行异常: " + ex.Message));
    }
    Timing.KillCoroutines(this._handle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    this._currentClipName = (string) null;
    this._currentClipIndex = -1;
  }

  public void Stop(bool force = false)
  {
    if (!force && !this.IsPlaying)
      return;
    this._pendingPlayClipName = (string) null;
    Timing.KillCoroutines(this._handle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    this.IsPlaying = false;
    this._currentClipName = (string) null;
    this._currentClipIndex = -1;
  }

  public void SetSpeed(float speed)
  {
    if (!this._isGraphInitialized || !PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      return;
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._clipPlayable, (double) speed);
  }

  public int ClipCount => this.animationClips == null ? 0 : this.animationClips.Count;

  public List<string> GetClipNames()
  {
    List<string> clipNames = new List<string>();
    if (this.animationClips != null)
    {
      foreach (PlayableAnimator.AnimationClipData animationClip in this.animationClips)
      {
        if (!string.IsNullOrEmpty(animationClip.clipName))
          clipNames.Add(animationClip.clipName);
      }
    }
    return clipNames;
  }

  public bool HasClip(string clipName)
  {
    if (this.animationClips == null)
      return false;
    foreach (PlayableAnimator.AnimationClipData animationClip in this.animationClips)
    {
      if (animationClip.clipName == clipName)
        return true;
    }
    return false;
  }

  public void Cleanup()
  {
    this._isDestroyed = true;
    this.Stop(true);
    if (this._playableGraph.IsValid())
      this._playableGraph.Destroy();
    this.ReleaseLoadedResources();
    this._onComplete = (Action) null;
    this._isGraphInitialized = false;
  }

  private void ReleaseLoadedResources()
  {
    foreach (KeyValuePair<string, AnimationClip> loadedClip in this._loadedClips)
    {
      if ((UnityEngine.Object) loadedClip.Value != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) loadedClip.Value);
    }
    this._loadedClips.Clear();
    this._loadingClips.Clear();
  }

  private void HandleAnimationError(string errorMessage)
  {
    LogManager.LogError("PlayableAnimator 错误: " + errorMessage);
    this.IsPlaying = false;
    Action onComplete = this._onComplete;
    if (onComplete != null)
      onComplete();
    this._currentClipName = (string) null;
    this._currentClipIndex = -1;
  }

  private void OnDestroy() => this.Cleanup();

  [Serializable]
  public class AnimationClipData
  {
    [Header("片段名称（用于Play(string)调用）")]
    public string clipName;
    [Header("直接引用（优先级高于异步路径）")]
    public AnimationClip clip;
    [Header("异步加载路径（当clip为空时使用）")]
    public string clipPath;
    [Header("是否预加载（在Initialize时加载）")]
    public bool preload;
  }
}
