// Decompiled with JetBrains decompiler
// Type: TPSFramework.HpBarPlayableAnimator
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

public class HpBarPlayableAnimator : MonoBehaviour, IBarObjectAnimator
{
  [Header("动画配置")]
  [SerializeField]
  private AnimationClip hpIdleClip;
  [SerializeField]
  private AnimationClip hpShineClip;
  [SerializeField]
  private AnimationClip shieldIdleClip;
  [SerializeField]
  private AnimationClip shieldShineClip;
  [SerializeField]
  private AnimationClip deadIdleClip;
  [SerializeField]
  private AnimationClip deadClip;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationMixerPlayable _hpLayerMixer;
  private AnimationMixerPlayable _shieldLayerMixer;
  private AnimationMixerPlayable _deadLayerMixer;
  private AnimationLayerMixerPlayable _mixerPlayable;
  private AnimationClipPlayable _hpIdleClipPlayable;
  private AnimationClipPlayable _hpShineClipPlayable;
  private AnimationClipPlayable _shieldIdleClipPlayable;
  private AnimationClipPlayable _shieldShineClipPlayable;
  private AnimationClipPlayable _deadIdleClipPlayable;
  private AnimationClipPlayable _deadClipPlayable;
  private Animator m_Animator;
  private Action _onHpComplete;
  private Action _onShieldComplete;
  private Action _onDeadComplete;
  private CoroutineHandle _hpHandle;
  private CoroutineHandle _shieldHandle;
  private CoroutineHandle _deadHandle;
  private bool _isGraphInitialized;

  public bool IsHpPlaying { get; private set; }

  public bool IsShieldPlaying { get; private set; }

  public bool IsDeadPlaying { get; private set; }

  public bool IsPlaying => this.IsHpPlaying || this.IsShieldPlaying || this.IsDeadPlaying;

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
    this._onHpComplete = (Action) null;
    this._onShieldComplete = (Action) null;
    this._onDeadComplete = (Action) null;
    this._isGraphInitialized = false;
  }

  private void OnDestroy() => this.UnInit();

  private void InitializePlayableGraph()
  {
    if (this._isGraphInitialized)
      return;
    this._playableGraph = PlayableGraph.Create("HpBarAnimation");
    this._hpIdleClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.hpIdleClip);
    this._hpShineClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.hpShineClip);
    this._shieldIdleClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.shieldIdleClip);
    this._shieldShineClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.shieldShineClip);
    this._deadIdleClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.deadIdleClip);
    this._deadClipPlayable = AnimationClipPlayable.Create(this._playableGraph, this.deadClip);
    this._hpLayerMixer = AnimationMixerPlayable.Create(this._playableGraph, 2);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._hpLayerMixer, 0, this._hpIdleClipPlayable, 0);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._hpLayerMixer, 1, this._hpShineClipPlayable, 0);
    this._shieldLayerMixer = AnimationMixerPlayable.Create(this._playableGraph, 2);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._shieldLayerMixer, 0, this._shieldIdleClipPlayable, 0);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._shieldLayerMixer, 1, this._shieldShineClipPlayable, 0);
    this._deadLayerMixer = AnimationMixerPlayable.Create(this._playableGraph, 2);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._deadLayerMixer, 0, this._deadIdleClipPlayable, 0);
    PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this._deadLayerMixer, 1, this._deadClipPlayable, 0);
    this._mixerPlayable = AnimationLayerMixerPlayable.Create(this._playableGraph, 3);
    PlayableExtensions.ConnectInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this._mixerPlayable, 0, this._hpLayerMixer, 0);
    PlayableExtensions.ConnectInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this._mixerPlayable, 1, this._shieldLayerMixer, 0);
    PlayableExtensions.ConnectInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this._mixerPlayable, 2, this._deadLayerMixer, 0);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 1, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 1, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 1, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this._mixerPlayable, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this._mixerPlayable, 1, 1f);
    PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this._mixerPlayable, 2, 1f);
    this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this.m_Animator);
    PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationLayerMixerPlayable>(this._playableOutput, this._mixerPlayable);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._hpIdleClipPlayable, 1.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._shieldIdleClipPlayable, 1.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._deadIdleClipPlayable, 1.0);
    this._playableGraph.Play();
    this._isGraphInitialized = true;
  }

  public void PlayAnimation(AnimationType type, Action onComplete = null)
  {
    this.InitializePlayableGraph();
    switch (type)
    {
      case AnimationType.Hp:
        this.PlayHpAnimation(onComplete);
        break;
      case AnimationType.Shield:
        this.PlayShieldAnimation(onComplete);
        break;
      case AnimationType.Dead:
        this.PlayDeadAnimation(onComplete);
        break;
    }
  }

  public void StopAnimation(bool force = false)
  {
    if (!force)
      return;
    Timing.KillCoroutines(this._hpHandle);
    Timing.KillCoroutines(this._shieldHandle);
    Timing.KillCoroutines(this._deadHandle);
    if (this._playableGraph.IsValid())
      this._playableGraph.Stop();
    if (this._isGraphInitialized)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 1, 0.0f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 1, 0.0f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 1, 0.0f);
    }
    this.IsHpPlaying = false;
    this.IsShieldPlaying = false;
    this.IsDeadPlaying = false;
    Action onHpComplete = this._onHpComplete;
    if (onHpComplete != null)
      onHpComplete();
    Action onShieldComplete = this._onShieldComplete;
    if (onShieldComplete != null)
      onShieldComplete();
    Action onDeadComplete = this._onDeadComplete;
    if (onDeadComplete != null)
      onDeadComplete();
    this._onHpComplete = (Action) null;
    this._onShieldComplete = (Action) null;
    this._onDeadComplete = (Action) null;
  }

  private void PlayHpAnimation(Action onComplete)
  {
    PlayableExtensions.SetTime<AnimationClipPlayable>(this._hpShineClipPlayable, 0.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._hpShineClipPlayable, 1.0);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 0, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 1, 1f);
    if (!this.IsPlaying)
      this._playableGraph.Play();
    this.IsHpPlaying = true;
    this._onHpComplete = onComplete;
    Timing.KillCoroutines(this._hpHandle);
    this._hpHandle = Timing.CallDelayed(this.hpShineClip.length + 0.3f, new Action(this.CompleteHpAnimation));
  }

  private void PlayShieldAnimation(Action onComplete)
  {
    PlayableExtensions.SetTime<AnimationClipPlayable>(this._shieldShineClipPlayable, 0.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._shieldShineClipPlayable, 1.0);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 0, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 1, 1f);
    if (!this.IsPlaying)
      this._playableGraph.Play();
    this.IsShieldPlaying = true;
    this._onShieldComplete = onComplete;
    Timing.KillCoroutines(this._shieldHandle);
    this._shieldHandle = Timing.CallDelayed(this.shieldShineClip.length + 0.3f, new Action(this.CompleteShieldAnimation));
  }

  private void PlayDeadAnimation(Action onComplete)
  {
    PlayableExtensions.SetTime<AnimationClipPlayable>(this._deadClipPlayable, 0.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._deadClipPlayable, 1.0);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 0, 0.0f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 1, 1f);
    if (!this.IsPlaying)
      this._playableGraph.Play();
    this.IsDeadPlaying = true;
    this._onDeadComplete = onComplete;
    Timing.KillCoroutines(this._deadHandle);
    this._deadHandle = Timing.CallDelayed(this.deadClip.length + 0.3f, new Action(this.CompleteDeadAnimation));
  }

  public void StopHpAnimation(bool immediate = false)
  {
    if (!this.IsHpPlaying)
      return;
    Timing.KillCoroutines(this._hpHandle);
    if (immediate)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 1, 0.0f);
      this.IsHpPlaying = false;
      this._onHpComplete = (Action) null;
      if (this.IsPlaying || !this._playableGraph.IsValid())
        return;
      this._playableGraph.Stop();
    }
    else
      this.CompleteHpAnimation();
  }

  public void StopShieldAnimation(bool immediate = false)
  {
    if (!this.IsShieldPlaying)
      return;
    Timing.KillCoroutines(this._shieldHandle);
    if (immediate)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 1, 0.0f);
      this.IsShieldPlaying = false;
      this._onShieldComplete = (Action) null;
      if (this.IsPlaying || !this._playableGraph.IsValid())
        return;
      this._playableGraph.Stop();
    }
    else
      this.CompleteShieldAnimation();
  }

  public void StopDeadAnimation(bool immediate = false)
  {
    if (!this.IsDeadPlaying)
      return;
    Timing.KillCoroutines(this._deadHandle);
    if (immediate)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 0, 1f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 1, 0.0f);
      this.IsDeadPlaying = false;
      this._onDeadComplete = (Action) null;
      if (this.IsPlaying || !this._playableGraph.IsValid())
        return;
      this._playableGraph.Stop();
    }
    else
      this.CompleteDeadAnimation();
  }

  private void CompleteHpAnimation()
  {
    this.IsHpPlaying = false;
    Action onHpComplete = this._onHpComplete;
    if (onHpComplete != null)
      onHpComplete();
    this._onHpComplete = (Action) null;
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._hpLayerMixer, 1, 0.0f);
    if (this.IsPlaying || !this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  private void CompleteShieldAnimation()
  {
    this.IsShieldPlaying = false;
    Action onShieldComplete = this._onShieldComplete;
    if (onShieldComplete != null)
      onShieldComplete();
    this._onShieldComplete = (Action) null;
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._shieldLayerMixer, 1, 0.0f);
    if (this.IsPlaying || !this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  private void CompleteDeadAnimation()
  {
    this.IsDeadPlaying = false;
    Action onDeadComplete = this._onDeadComplete;
    if (onDeadComplete != null)
      onDeadComplete();
    this._onDeadComplete = (Action) null;
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 0, 1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._deadLayerMixer, 1, 0.0f);
    if (this.IsPlaying || !this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  public void SetSpeed(float speed)
  {
  }
}
