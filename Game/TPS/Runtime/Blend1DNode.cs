// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Blend1DNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class Blend1DNode
{
  public string clipName;
  public float speed;
  public bool loop;
  protected AnimationClipPlayable _playable;

  public void InitPlayable(AnimationClipPlayable playable) => this._playable = playable;

  public void Update()
  {
    PlayableExtensions.Play<AnimationClipPlayable>(this._playable);
    if (!this.loop || !PlayableExtensions.IsDone<AnimationClipPlayable>(this._playable))
      return;
    PlayableExtensions.SetDone<AnimationClipPlayable>(this._playable, false);
    this.SetTime(0.0f);
  }

  public bool IsDone() => PlayableExtensions.IsDone<AnimationClipPlayable>(this._playable);

  public void Enter()
  {
  }

  public void SetTime(float timer)
  {
    if ((double) timer == 0.0)
      PlayableExtensions.SetDone<AnimationClipPlayable>(this._playable, false);
    PlayableExtensions.SetTime<AnimationClipPlayable>(this._playable, (double) timer);
  }

  public void setSpeed(float speed) => this.speed = speed;
}
