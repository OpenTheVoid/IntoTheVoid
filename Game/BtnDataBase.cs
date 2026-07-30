// Decompiled with JetBrains decompiler
// Type: BtnDataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Coffee.UIExtensions;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BtnDataBase
{
  [SerializeField]
  private BtnDataBase.AnimationData[] anims;
  [SerializeField]
  private UIParticle[] effects;

  public void Play()
  {
    if (!LinqExtensions.IsNullOrEmpty<BtnDataBase.AnimationData>((IList<BtnDataBase.AnimationData>) this.anims))
    {
      foreach (BtnDataBase.AnimationData anim in this.anims)
        anim?.PlayAnim();
    }
    if (LinqExtensions.IsNullOrEmpty<UIParticle>((IList<UIParticle>) this.effects))
      return;
    foreach (UIParticle effect in this.effects)
    {
      if ((bool) (UnityEngine.Object) effect)
      {
        ((MonoBehaviour) effect).CustomActive(true);
        effect.Play();
      }
    }
  }

  public void Stop()
  {
    if (!LinqExtensions.IsNullOrEmpty<BtnDataBase.AnimationData>((IList<BtnDataBase.AnimationData>) this.anims))
    {
      foreach (BtnDataBase.AnimationData anim in this.anims)
        anim?.StopAnim();
    }
    if (LinqExtensions.IsNullOrEmpty<UIParticle>((IList<UIParticle>) this.effects))
      return;
    foreach (UIParticle effect in this.effects)
    {
      if ((bool) (UnityEngine.Object) effect)
      {
        effect.Stop();
        ((MonoBehaviour) effect).CustomActive(false);
      }
    }
  }

  [Serializable]
  private class AnimationData
  {
    [SerializeField]
    private bool isCtrlHideShow = true;
    [SerializeField]
    private Animation anim;
    [SerializeField]
    private WrapMode wrapMode = WrapMode.Once;

    public void PlayAnim()
    {
      if ((UnityEngine.Object) this.anim == (UnityEngine.Object) null)
        return;
      this.anim.wrapMode = this.wrapMode;
      this.anim.gameObject.CustomActive(true);
      foreach (AnimationState animationState in this.anim)
        this.anim.Play(animationState.name);
    }

    public void StopAnim()
    {
      if ((UnityEngine.Object) this.anim == (UnityEngine.Object) null)
        return;
      this.anim.Stop();
      if (!this.isCtrlHideShow)
        return;
      this.anim.gameObject.CustomActive(false);
    }
  }
}
