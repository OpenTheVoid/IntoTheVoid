// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.PlayableTextDamageAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Threading;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class PlayableTextDamageAnimator : MonoBehaviour, ITextDamageAnimator
{
  [Header("动画配置")]
  [SerializeField]
  private AnimationClip damageClip;
  [SerializeField]
  private string clipPath;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationClipPlayable _clipPlayable;
  private Animator _animator;
  private Action _onComplete;
  private CancellationTokenSource _cancellationTokenSource;
  private bool _isLoadingClip;
  private CoroutineHandle _handle;
  private bool _isGraphInitialized;

  public bool IsPlaying { get; private set; }

  public bool IsLoading => this._isLoadingClip;

  public void Initialize(Transform target)
  {
    this._cancellationTokenSource = new CancellationTokenSource();
    if (!((UnityEngine.Object) this._animator == (UnityEngine.Object) null))
      return;
    this._animator = this.GetComponent<Animator>();
    if (!((UnityEngine.Object) this._animator == (UnityEngine.Object) null))
      return;
    this._animator = this.gameObject.AddComponent<Animator>();
  }

  public async void PlayAnimation(Action onComplete = null)
  {
    if (this.IsPlaying)
      return;
    this._onComplete = onComplete;
    try
    {
      if ((UnityEngine.Object) this.damageClip == (UnityEngine.Object) null)
        this.damageClip = await this.GetAnimationClipAsync();
      if ((UnityEngine.Object) this.damageClip == (UnityEngine.Object) null || this._cancellationTokenSource.Token.IsCancellationRequested)
        this.HandleAnimationError("动画片段加载失败或已取消");
      else
        this.StartPlayableAnimation(this.damageClip);
    }
    catch (OperationCanceledException ex)
    {
      Debug.Log((object) "动画加载已取消");
    }
    catch (Exception ex)
    {
      this.HandleAnimationError("动画播放异常: " + ex.Message);
    }
  }

  private async UniTask<AnimationClip> GetAnimationClipAsync()
  {
    if (!string.IsNullOrEmpty(this.clipPath))
      return await this.LoadClipAsync(this.clipPath);
    Debug.LogWarning((object) "没有可用的动画片段配置");
    return (AnimationClip) null;
  }

  private async UniTask<AnimationClip> LoadClipAsync(string path)
  {
    if (this._isLoadingClip)
    {
      Debug.LogWarning((object) "动画片段正在加载中，请等待");
      return (AnimationClip) null;
    }
    this._isLoadingClip = true;
    try
    {
      AnimationClip animationClip = await ResourceManager.LoadAssetsAsync<AnimationClip>(path);
      if (this._cancellationTokenSource.Token.IsCancellationRequested)
        throw new OperationCanceledException();
      if ((UnityEngine.Object) animationClip != (UnityEngine.Object) null)
        return animationClip;
      Debug.LogError((object) ("加载动画片段失败: " + path));
      return (AnimationClip) null;
    }
    catch (OperationCanceledException ex)
    {
      throw;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("异步加载动画片段异常: " + ex.Message));
      return (AnimationClip) null;
    }
    finally
    {
      this._isLoadingClip = false;
    }
  }

  private void StartPlayableAnimation(AnimationClip clip)
  {
    if (this._cancellationTokenSource.Token.IsCancellationRequested)
      return;
    this.IsPlaying = true;
    try
    {
      if (!this._isGraphInitialized)
        this.InitializePlayableGraph(clip);
      PlayableExtensions.SetDuration<AnimationClipPlayable>(this._clipPlayable, (double) clip.length);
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

  private void InitializePlayableGraph(AnimationClip clip)
  {
    this._playableGraph = PlayableGraph.Create("DamageAnimation");
    this._clipPlayable = AnimationClipPlayable.Create(this._playableGraph, clip);
    this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this._animator);
    PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationClipPlayable>(this._playableOutput, this._clipPlayable);
    this._isGraphInitialized = true;
  }

  private void Complete()
  {
    if (this._cancellationTokenSource.Token.IsCancellationRequested || !this.IsPlaying)
      return;
    this.OnAnimationComplete();
  }

  private void OnAnimationComplete()
  {
    this.IsPlaying = false;
    Action onComplete = this._onComplete;
    if (onComplete != null)
      onComplete();
    Timing.KillCoroutines(this._handle);
    if (!this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  public void StopAnimation(bool force = false)
  {
    if (!force && this.IsPlaying)
      return;
    this.CancelAsyncOperations();
    Timing.KillCoroutines(this._handle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    this.IsPlaying = false;
  }

  public void SetSpeed(float speed)
  {
    if (!this._isGraphInitialized || !PlayableExtensions.IsValid<AnimationClipPlayable>(this._clipPlayable))
      return;
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._clipPlayable, (double) speed);
  }

  public void Cleanup()
  {
    this.StopAnimation(true);
    if (this._playableGraph.IsValid())
      this._playableGraph.Destroy();
    this.ReleaseLoadedResources();
    this._onComplete = (Action) null;
    this._cancellationTokenSource?.Dispose();
    this._cancellationTokenSource = (CancellationTokenSource) null;
  }

  private void CancelAsyncOperations()
  {
    this._cancellationTokenSource?.Cancel();
    this._isLoadingClip = false;
  }

  private void ReleaseLoadedResources()
  {
    if (!((UnityEngine.Object) this.damageClip != (UnityEngine.Object) null))
      return;
    ResourceManager.UnloadAsset((object) this.damageClip);
    this.damageClip = (AnimationClip) null;
  }

  private void HandleAnimationError(string errorMessage)
  {
    Debug.LogError((object) ("PlayableTextDamageAnimator 错误: " + errorMessage));
    this.IsPlaying = false;
    Action onComplete = this._onComplete;
    if (onComplete == null)
      return;
    onComplete();
  }

  private void OnDestroy() => this.Cleanup();
}
