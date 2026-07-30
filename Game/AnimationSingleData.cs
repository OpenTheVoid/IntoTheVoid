// Decompiled with JetBrains decompiler
// Type: AnimationSingleData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class AnimationSingleData : IAnimationCtrl
{
  [SerializeField]
  private UIAnimation animation;
  [SerializeField]
  private string clipName;
  private Action endFun;

  public bool playEnd => this.animation.isDone;

  public void Play(Action endAct = null)
  {
    if ((UnityEngine.Object) this.animation == (UnityEngine.Object) null || string.IsNullOrEmpty(this.clipName))
    {
      LogManager.LogError("ClipName is Wrong obj=" + this.animation.gameObject.name);
    }
    else
    {
      if (endAct != null)
        this.endFun += endAct;
      this.animation.OnEnd((Action<string>) (clip =>
      {
        if (!(clip == this.clipName))
          return;
        Action endFun = this.endFun;
        if (endFun == null)
          return;
        endFun();
      }));
      this.animation.Play(this.clipName);
    }
  }

  public void Stop()
  {
    if ((UnityEngine.Object) this.animation == (UnityEngine.Object) null || string.IsNullOrEmpty(this.clipName))
      return;
    this.animation.Stop(this.clipName);
  }

  public void ClearEvent()
  {
    if ((bool) (UnityEngine.Object) this.animation)
      this.animation.Dispose();
    this.endFun = (Action) null;
  }

  public void Dispose()
  {
    this.ClearEvent();
    this.animation = (UIAnimation) null;
  }
}
