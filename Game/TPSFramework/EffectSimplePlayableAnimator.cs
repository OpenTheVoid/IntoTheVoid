// Decompiled with JetBrains decompiler
// Type: TPSFramework.EffectSimplePlayableAnimator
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
namespace TPSFramework;

public class EffectSimplePlayableAnimator : EffectPlayableAnimatorBase
{
  [SerializeField]
  public string controllerPath;
  [Header("动画配置")]
  [SerializeField]
  public EffectSimplePlayableData[] playableData;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationMixerPlayable _mixerPlayable;
  private AnimationClipPlayable[] _clipPlayable;
  private Animator _animator;
  private CoroutineHandle _handle;
  private bool _isTransitioning;
  private bool _isGraphInitialized;
  private bool _isValidData;
  private bool isLoading;
  private bool isNeedPlay;

  private bool IsPlaying { get; set; }

  public void Awake()
  {
    this._animator = this.gameObject.SafeAddComponent<Animator>();
    if ((UnityEngine.Object) this._animator != (UnityEngine.Object) null)
      this._animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    this.ValidateData();
  }

  public override void Init()
  {
    if (!this._isValidData)
      return;
    if (this._isGraphInitialized)
    {
      this.PlayAnimation(0);
    }
    else
    {
      this.isNeedPlay = true;
      if (this.isLoading)
        return;
      this.isLoading = true;
      UniRx.Async.UniTaskExtensions.Forget(this.InitializePlayableGraph());
    }
  }

  private void OnDestroy()
  {
    this.StopAnimation();
    this.CleanupGraph();
    this._animator = (Animator) null;
    this._isGraphInitialized = false;
  }

  private void CleanupGraph()
  {
    if (this._playableGraph.IsValid())
      this._playableGraph.Destroy();
    this._clipPlayable = (AnimationClipPlayable[]) null;
  }

  private void ValidateData()
  {
    this._isValidData = this.playableData != null && this.playableData.Length != 0;
    if (!this._isValidData)
      return;
    for (int index = 0; index < this.playableData.Length; ++index)
    {
      if (string.IsNullOrEmpty(this.playableData[index].clipPath))
      {
        this._isValidData = false;
        LogManager.LogError(this.gameObject.name + ": EffectSimplePlayableAnimator含有空动画");
        break;
      }
    }
  }

  private async UniTask InitializePlayableGraph()
  {
    EffectSimplePlayableAnimator playableAnimator = this;
    CancellationToken token = AsyncTriggerExtensions.GetCancellationTokenOnDestroy((Component) playableAnimator);
    bool success = false;
    try
    {
      success = await playableAnimator.LoadAnimation(token);
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.ToString());
      playableAnimator.CleanupGraph();
    }
    finally
    {
      playableAnimator.isLoading = false;
    }
    if (!success)
      token = new CancellationToken();
    else if (token.IsCancellationRequested)
      token = new CancellationToken();
    else if ((UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
      token = new CancellationToken();
    else if (!playableAnimator.isNeedPlay)
    {
      token = new CancellationToken();
    }
    else
    {
      playableAnimator.PlayAnimation(0);
      token = new CancellationToken();
    }
  }

  private async UniTask<bool> LoadAnimation(CancellationToken token)
  {
    EffectSimplePlayableAnimator playableAnimator = this;
    if (token.IsCancellationRequested)
    {
      playableAnimator.CleanupGraph();
      return false;
    }
    playableAnimator._playableGraph = PlayableGraph.Create(playableAnimator.gameObject.name + "_EffectSimpleAnimation");
    playableAnimator._clipPlayable = new AnimationClipPlayable[playableAnimator.playableData.Length];
    for (int i = 0; i < playableAnimator.playableData.Length; ++i)
    {
      EffectSimplePlayableData data = playableAnimator.playableData[i];
      AnimationClip clip = await ResourceManager.LoadAssetsAsync<AnimationClip>(data.clipPath);
      if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
      {
        LogManager.LogError("EffectSimplePlayableAnimator: AnimationClip加载失败: " + data.clipPath);
        playableAnimator._isValidData = false;
        playableAnimator.CleanupGraph();
        return false;
      }
      if (token.IsCancellationRequested || (UnityEngine.Object) playableAnimator == (UnityEngine.Object) null)
      {
        playableAnimator.CleanupGraph();
        return false;
      }
      AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(playableAnimator._playableGraph, clip);
      playableAnimator._clipPlayable[i] = animationClipPlayable;
      data = new EffectSimplePlayableData();
    }
    playableAnimator._mixerPlayable = AnimationMixerPlayable.Create(playableAnimator._playableGraph, playableAnimator._clipPlayable.Length);
    for (int inputIndex = 0; inputIndex < playableAnimator._clipPlayable.Length; ++inputIndex)
      PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(playableAnimator._mixerPlayable, inputIndex, playableAnimator._clipPlayable[inputIndex], 0);
    playableAnimator.InitWeight();
    playableAnimator._playableOutput = AnimationPlayableOutput.Create(playableAnimator._playableGraph, "Animation", playableAnimator._animator);
    PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationMixerPlayable>(playableAnimator._playableOutput, playableAnimator._mixerPlayable);
    playableAnimator._playableGraph.Play();
    playableAnimator._isGraphInitialized = true;
    return true;
  }

  private void InitWeight()
  {
    if (!PlayableExtensions.IsValid<AnimationMixerPlayable>(this._mixerPlayable))
      return;
    for (int inputIndex = 0; inputIndex < this._clipPlayable.Length; ++inputIndex)
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, inputIndex, inputIndex == 0 ? 1f : 0.0f);
  }

  public override void StopAnimation()
  {
    Timing.KillCoroutines(this._handle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    this.InitWeight();
    this.IsPlaying = false;
    this._isTransitioning = false;
    this.isNeedPlay = false;
  }

  private void PlayAnimation(int index, double startTime = 0.0)
  {
    if (!this._isGraphInitialized || index >= this._clipPlayable.Length)
    {
      if (index < this._clipPlayable.Length)
        return;
      this.CompleteAnimation();
    }
    else
    {
      AnimationClipPlayable playable = this._clipPlayable[index];
      AnimationClip animationClip = playable.GetAnimationClip();
      bool isLast = index >= this._clipPlayable.Length - 1;
      PlayableExtensions.SetTime<AnimationClipPlayable>(playable, startTime);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(playable, 1.0);
      for (int inputIndex = 0; inputIndex < this._clipPlayable.Length; ++inputIndex)
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, inputIndex, inputIndex == index ? 1f : 0.0f);
      if (!this.IsPlaying)
        this._playableGraph.Play();
      this.IsPlaying = true;
      Timing.KillCoroutines(this._handle);
      if (isLast && animationClip.isLooping)
        return;
      EffectSimplePlayableData simplePlayableData = this.playableData[index];
      float num = (double) simplePlayableData.exitTime > 0.0 ? simplePlayableData.exitTime : 1f;
      float delay = Mathf.Max(0.0f, (float) ((double) animationClip.length * (double) num - startTime + (isLast ? 0.20000000298023224 : 0.0)));
      if ((double) delay > 0.0)
        this._handle = Timing.CallDelayed(delay, (Action) (() =>
        {
          if (!isLast)
            this.StartTransitionToNext(index);
          else
            this.CompleteAnimation();
        }));
      else if (!isLast)
        this.StartTransitionToNext(index);
      else
        this.CompleteAnimation();
    }
  }

  private void StartTransitionToNext(int currentIndex)
  {
    if (this._isTransitioning)
      return;
    int index = currentIndex + 1;
    if (index >= this._clipPlayable.Length)
      return;
    this._isTransitioning = true;
    AnimationClipPlayable playable = this._clipPlayable[index];
    PlayableExtensions.SetTime<AnimationClipPlayable>(playable, 0.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(playable, 1.0);
    EffectSimplePlayableData simplePlayableData = this.playableData[currentIndex];
    float duration = simplePlayableData.fixedDuration ? simplePlayableData.transitionDuration : simplePlayableData.transitionDuration * this._clipPlayable[currentIndex].GetAnimationClip().length;
    if ((double) duration > 0.0)
    {
      Timing.KillCoroutines(this._handle);
      this._handle = Timing.RunCoroutine(this.TransitionCoroutine(currentIndex, index, duration));
    }
    else
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, currentIndex, 0.0f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, index, 1f);
      this._isTransitioning = false;
      this.PlayAnimation(index);
    }
  }

  private IEnumerator<float> TransitionCoroutine(int fromIndex, int toIndex, float duration)
  {
    float timer = 0.0f;
    while ((double) timer < (double) duration)
    {
      if (!PlayableExtensions.IsValid<AnimationMixerPlayable>(this._mixerPlayable))
        yield break;
      float weight = timer / duration;
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, fromIndex, 1f - weight);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, toIndex, weight);
      timer += Time.deltaTime;
      yield return float.NegativeInfinity;
    }
    if (PlayableExtensions.IsValid<AnimationMixerPlayable>(this._mixerPlayable))
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, fromIndex, 0.0f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, toIndex, 1f);
      this._isTransitioning = false;
      this.PlayAnimation(toIndex, PlayableExtensions.GetTime<AnimationClipPlayable>(this._clipPlayable[toIndex]));
    }
  }

  private void CompleteAnimation()
  {
    this.IsPlaying = false;
    this._isTransitioning = false;
    this.InitWeight();
    if (!this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  public override void PlayByTriggerName(string triggerName)
  {
  }
}
