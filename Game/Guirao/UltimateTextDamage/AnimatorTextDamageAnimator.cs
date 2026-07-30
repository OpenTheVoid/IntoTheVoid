// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.AnimatorTextDamageAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class AnimatorTextDamageAnimator : MonoBehaviour, ITextDamageAnimator
{
  private static readonly string AnimationClipName = "ui_damage";
  private Animator _animator;
  private Action _onComplete;

  public bool IsPlaying { get; private set; }

  public void Initialize(Transform target)
  {
    this._animator = target.GetComponent<Animator>();
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.cullingMode = AnimatorCullingMode.CullCompletely;
  }

  public void PlayAnimation(Action onComplete = null)
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      return;
    this._onComplete = onComplete;
    this.IsPlaying = true;
    this._animator.speed = 1f;
    this._animator.Play(AnimatorTextDamageAnimator.AnimationClipName, 0, 0.0f);
  }

  public void StopAnimation(bool force = false)
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      return;
    this._animator.speed = 0.0f;
    this.IsPlaying = false;
  }

  public void SetSpeed(float speed)
  {
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.speed = speed;
  }

  public void Cleanup()
  {
    this._animator = (Animator) null;
    this._onComplete = (Action) null;
    this.IsPlaying = false;
  }

  public void OnAnimationComplete()
  {
    this.IsPlaying = false;
    Action onComplete = this._onComplete;
    if (onComplete == null)
      return;
    onComplete();
  }
}
