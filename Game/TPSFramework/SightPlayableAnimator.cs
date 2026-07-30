// Decompiled with JetBrains decompiler
// Type: TPSFramework.SightPlayableAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPSFramework;

public class SightPlayableAnimator : MonoBehaviour
{
  [Header("动画配置")]
  [SerializeField]
  private AnimationClip whiteClip;
  [SerializeField]
  private AnimationClip redClip;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationMixerPlayable _focusLayerMixer;
  private AnimationClipPlayable _whiteClipPlayable;
  private AnimationClipPlayable _redClipPlayable;
  private Animator m_Animator;
  private Action _onFocusComplete;
  private CoroutineHandle _focusHandle;
  private bool _isGraphInitialized;

  public bool IsFocusPlaying { get; private set; }

  public bool IsPlaying => this.IsFocusPlaying;

  public void Init(Transform target)
  {
    this.m_Animator = target.gameObject.SafeAddComponent<Animator>();
    if ((UnityEngine.Object) this.m_Animator != (UnityEngine.Object) null)
      this.m_Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    this.InitializePlayableGraph();
  }

  public void UnInit()
  {
    this.StopAnimation(true);
    if (this._playableGraph.IsValid())
      this._playableGraph.Destroy();
    this.m_Animator = (Animator) null;
    this._onFocusComplete = (Action) null;
    this._isGraphInitialized = false;
  }

  private void OnDestroy() => this.UnInit();

  private void InitializePlayableGraph()
  {
    if (this._isGraphInitialized || (UnityEngine.Object) this.whiteClip == (UnityEngine.Object) null || (UnityEngine.Object) this.redClip == (UnityEngine.Object) null)
      return;
    this._playableGraph = PlayableGraph.Create("SightAnimation");
    this._whiteClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.whiteClip);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._whiteClipPlayable, 1.0);
    this._redClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.redClip);
    this._focusLayerMixer = AnimationMixerPlayable.Create(this._playableGraph, 2);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._focusLayerMixer, 0, this._whiteClipPlayable, 0);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._focusLayerMixer, 1, this._redClipPlayable, 0);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 1, 0.0f);
    this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this.m_Animator);
    PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationMixerPlayable>(this._playableOutput, this._focusLayerMixer);
    this._playableGraph.Play();
    this._isGraphInitialized = true;
  }

  public void PlayAnimation(SightAnimationType type, Action onComplete = null)
  {
    this.InitializePlayableGraph();
    if (type != SightAnimationType.White)
    {
      if (type != SightAnimationType.Red)
        return;
      this.PlayFocusAnimation(true, onComplete);
    }
    else
      this.PlayFocusAnimation(false, onComplete);
  }

  public void StopAnimation(bool force = false)
  {
    if (!force)
      return;
    Timing.KillCoroutines(this._focusHandle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    if (this._isGraphInitialized)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 1, 0.0f);
    }
    this.IsFocusPlaying = false;
    Action onFocusComplete = this._onFocusComplete;
    if (onFocusComplete != null)
      onFocusComplete();
    this._onFocusComplete = (Action) null;
  }

  private void PlayFocusAnimation(bool isRed, Action onComplete)
  {
    if (isRed)
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(this._redClipPlayable, 0.0);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._redClipPlayable, 1.0);
    }
    else
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(this._whiteClipPlayable, 0.0);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._whiteClipPlayable, 1.0);
    }
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 0, isRed ? 0.0f : 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 1, isRed ? 1f : 0.0f);
    if (!this.IsPlaying)
      this._playableGraph.Play();
    this.IsFocusPlaying = true;
    this._onFocusComplete = onComplete;
    Timing.KillCoroutines(this._focusHandle);
    this._focusHandle = Timing.CallDelayed(this.redClip.length + 0.3f, (Action) (() => this.CompleteFocusAnimation(isRed)));
  }

  public void StopFocusAnimation(bool immediate = false)
  {
    if (!this.IsFocusPlaying)
      return;
    Timing.KillCoroutines(this._focusHandle);
    if (immediate)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 1, 0.0f);
      this.IsFocusPlaying = false;
      this._onFocusComplete = (Action) null;
      if (this.IsPlaying || !this._playableGraph.IsValid())
        return;
      this._playableGraph.Stop();
    }
    else
      this.CompleteFocusAnimation(true);
  }

  private void CompleteFocusAnimation(bool isRed)
  {
    this.IsFocusPlaying = false;
    Action onFocusComplete = this._onFocusComplete;
    if (onFocusComplete != null)
      onFocusComplete();
    this._onFocusComplete = (Action) null;
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 0, isRed ? 1f : 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._focusLayerMixer, 1, isRed ? 0.0f : 1f);
    if (this.IsPlaying || !this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }
}
