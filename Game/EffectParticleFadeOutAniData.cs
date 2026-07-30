// Decompiled with JetBrains decompiler
// Type: EffectParticleFadeOutAniData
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

#nullable disable
public struct EffectParticleFadeOutAniData : IEffectAnim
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
    ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>();
    if (LinqExtensions.IsNullOrEmpty<ParticleSystem>((IList<ParticleSystem>) componentsInChildren))
    {
      if (callBack == null)
        return;
      callBack();
    }
    else
    {
      ParticleSystem.MinMaxGradient startColor1;
      if (this.ctrlOriginFade)
      {
        foreach (ParticleSystem particleSystem in componentsInChildren)
        {
          ParticleSystem.MainModule main = particleSystem.main;
          ref ParticleSystem.MainModule local = ref main;
          startColor1 = (main).startColor;
          double r = (double) (startColor1).color.r;
          startColor1 = (main).startColor;
          double g = (double) (startColor1).color.g;
          startColor1 = (main).startColor;
          double b = (double) (startColor1).color.b;
          double originFade = (double) this.originFade;
          ParticleSystem.MinMaxGradient minMaxGradient = (new Color((float) r, (float) g, (float) b, (float) originFade));
          (local).startColor = minMaxGradient;
        }
      }
      foreach (ParticleSystem particleSystem in componentsInChildren)
      {
        ParticleSystem particle = particleSystem;
        ParticleSystem.MainModule main = particle.main;
        startColor1 = (main).startColor;
        float startColor = (startColor1).color.a;
        bool ctrlOriginFade1 = this.ctrlOriginFade;
        EffectParticleFadeOutAniData tmpThis = this;
        this.tweener = (Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => startColor), new DOSetter<float>(Update), this.targetFade, this.commonAniData.durationTime), this.commonAniData.easeType), new TweenCallback(Complete)), true);
        TweenExtensions.Restart((Tween) this.tweener, false);

        void Update(float colorA)
        {
          ParticleSystem.MainModule main = particle.main;
          ref ParticleSystem.MainModule local = ref main;
          ParticleSystem.MinMaxGradient startColor = (main).startColor;
          double r = (double) (startColor).color.r;
          startColor = (main).startColor;
          double g = (double) (startColor).color.g;
          startColor = (main).startColor;
          double b = (double) (startColor).color.b;
          double a = (double) colorA;
          ParticleSystem.MinMaxGradient minMaxGradient = (new Color((float) r, (float) g, (float) b, (float) a));
          (local).startColor = minMaxGradient;
        }

        void Complete()
        {
          tmpThis.PlayEnd();
          if (!completeRevert | ctrlOriginFade1)
            return;
          Timing.CallDelayed(0.1f, new Action(Delay));
        }

        void Delay()
        {
          ParticleSystem.MainModule main = particle.main;
          ref ParticleSystem.MainModule local = ref main;
          ParticleSystem.MinMaxGradient startColor = (main).startColor;
          double r = (double) (startColor).color.r;
          startColor = (main).startColor;
          double g = (double) (startColor).color.g;
          startColor = (main).startColor;
          double b = (double) (startColor).color.b;
          double a = (double) startColor.color.a;
          ParticleSystem.MinMaxGradient minMaxGradient = (new Color((float) r, (float) g, (float) b, (float) a));
          (local).startColor = minMaxGradient;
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
