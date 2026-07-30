// Decompiled with JetBrains decompiler
// Type: AnimationCtrlBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AnimationCtrlBase : MonoBehaviour, IAnimationCtrl
{
  [SerializeField]
  private List<AnimationSingleData> animationDatas;
  private Action _onEnd;
  private bool inPlaying;

  public virtual void Play(Action endAct = null)
  {
    if (this.inPlaying)
    {
      LogManager.LogError("正在播放动画中，不能调用");
      if (endAct == null)
        return;
      endAct();
    }
    else if (LinqExtensions.IsNullOrEmpty<AnimationSingleData>((IList<AnimationSingleData>) this.animationDatas))
    {
      if (endAct == null)
        return;
      endAct();
    }
    else
    {
      this.inPlaying = true;
      this._onEnd = endAct;
      foreach (AnimationSingleData animationData in this.animationDatas)
        animationData?.Play(new Action(this.AnimationPlayEnd));
    }
  }

  public void Stop()
  {
    if (LinqExtensions.IsNullOrEmpty<AnimationSingleData>((IList<AnimationSingleData>) this.animationDatas))
      return;
    foreach (AnimationSingleData animationData in this.animationDatas)
      animationData?.Stop();
  }

  public void ClearEvent()
  {
    foreach (AnimationSingleData animationData in this.animationDatas)
      animationData?.ClearEvent();
    this._onEnd = (Action) null;
  }

  private void AnimationPlayEnd()
  {
    foreach (AnimationSingleData animationData in this.animationDatas)
    {
      if ((animationData != null ? (animationData.playEnd ? 1 : 0) : 1) == 0)
        return;
    }
    this.inPlaying = false;
    Action onEnd = this._onEnd;
    if (onEnd != null)
      onEnd();
    this.ClearEvent();
  }

  private void OnDestroy()
  {
    foreach (AnimationSingleData animationData in this.animationDatas)
      animationData?.Dispose();
    this.animationDatas.Clear();
    this.animationDatas = (List<AnimationSingleData>) null;
    this._onEnd = (Action) null;
  }
}
