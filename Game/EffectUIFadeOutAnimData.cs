// Decompiled with JetBrains decompiler
// Type: EffectUIFadeOutAnimData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public struct EffectUIFadeOutAnimData : IEffectAnim
{
  public EffectAniCommonData commonAniData;
  private bool ctrlOriginFade;
  private float originFade;
  private float targetFade;
  private Tweener tweener;

  public void ResetData(
    Ease easeType,
    float duraTime,
    float delTime,
    bool ctrlOriScale,
    float oriFade,
    float tarFade)
  {
    this.commonAniData = new EffectAniCommonData(easeType, duraTime, delTime);
    this.ctrlOriginFade = ctrlOriScale;
    this.originFade = oriFade;
    this.targetFade = tarFade;
    this.tweener = (Tweener) null;
  }

  public int uid { get; set; }

  public void Play(EffectObject obj, bool completeRevert, Action callBack)
  {
    Image[] componentsInChildren = obj.GetComponentsInChildren<Image>();
    if (LinqExtensions.IsNullOrEmpty<Image>((IList<Image>) componentsInChildren))
    {
      Action action = callBack;
      if (action == null)
        return;
      action();
    }
    else
    {
      if (this.ctrlOriginFade)
      {
        foreach (Image image in componentsInChildren)
        {
          Color color = image.color;
          image.color = new Color(image.color.r, image.color.g, image.color.b, this.originFade);
        }
      }
      foreach (Image image1 in componentsInChildren)
      {
        Image image = image1;
        Color startColor = image.color;
        bool ctrlOriginFade1 = this.ctrlOriginFade;
        EffectUIFadeOutAnimData tmpThis = this;
        this.tweener = (Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.OnComplete<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTweenModuleUI.DOFade(image, this.targetFade, this.commonAniData.durationTime), this.commonAniData.easeType), new TweenCallback(Complete)), true);

        void Complete()
        {
          tmpThis.PlayEnd();
          if (completeRevert && !ctrlOriginFade1)
            Timing.CallDelayed(0.1f, (Action) (() => image.color = startColor));
          Action action = callBack;
          if (action == null)
            return;
          action();
        }
      }
    }
  }

  private void PlayEnd() => EffectResAnimationManager.EffectAniComplete((IEffectAnim) this);

  public void Stop()
  {
    Tweener tweener = this.tweener;
    if (tweener != null)
      TweenExtensions.Kill((Tween) tweener, true);
    this.tweener = (Tweener) null;
  }
}
