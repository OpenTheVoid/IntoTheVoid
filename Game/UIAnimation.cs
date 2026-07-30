// Decompiled with JetBrains decompiler
// Type: UIAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animation))]
public class UIAnimation : AnimationBase
{
  private Animation _animation;
  private Coroutine _coroutine;
  private bool done;

  public bool isDone => this.done;

  private void OnEnable() => this._animation = this.gameObject.SafeAddComponent<Animation>();

  public override IAnimation Play(string clipName)
  {
    this.done = false;
    if ((Object) this._animation.GetClip(clipName) == (Object) null)
    {
      LogManager.LogError($"In Animation={this._animation.name} Dont Find ClipName={clipName}");
      this.done = true;
    }
    else
      this._coroutine = this.StartCoroutine(this.DoPlay(clipName));
    return (IAnimation) this;
  }

  public override IAnimation Stop(string clipName)
  {
    this._animation.Stop(clipName);
    return (IAnimation) this;
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this._animation.Stop();
    if (this._coroutine == null)
      return;
    this.StopCoroutine(this._coroutine);
  }

  private IEnumerator DoPlay(string clipName)
  {
    UIAnimation uiAnimation = this;
    uiAnimation.OnStart(clipName);
    uiAnimation._animation.Play(clipName);
    while (uiAnimation._animation.isPlaying)
      yield return (object) null;
    uiAnimation.done = true;
    uiAnimation.OnEnd(clipName);
  }
}
