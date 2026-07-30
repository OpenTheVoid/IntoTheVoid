// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Vector4LerpVolume
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class Vector4LerpVolume : VolumeLerp<Vector4>
{
  public int Priority;

  public override void TakeEffect()
  {
    if (!this.CanStart())
      return;
    Vector4 endValue1 = this.IsAdditive ? this.Getter() + this.TargetValue : this.TargetValue;
    Vector4 endValue2 = this.IsAdditive ? this.Getter() + this.EndValue : this.EndValue;
    float atPosition = Mathf.Max(this.BlendIn + this.BlendOut, this.Duration) - this.BlendOut;
    if (this.mSequence != null && TweenExtensions.IsActive((Tween) this.mSequence))
      TweenExtensions.Kill((Tween) this.mSequence);
    this.mSequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector4, Vector4, VectorOptions>>(DOTween.To(new DOGetter<Vector4>((this).Getter), new DOSetter<Vector4>((this).Setter), endValue1, this.BlendIn), this.BlendInEase));
    TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector4, Vector4, VectorOptions>>(DOTween.To(new DOGetter<Vector4>((this).Getter), new DOSetter<Vector4>((this).Setter), endValue2, this.BlendOut), this.BlendOutEase));
    TweenSettingsExtensions.OnComplete<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequence != null && TweenExtensions.IsActive((Tween) this.mSequence))
        TweenExtensions.Kill((Tween) this.mSequence);
      this.mSequence = (Sequence) null;
      this.OnComplete();
    }));
    TweenExtensions.Play<Sequence>(this.mSequence);
  }
}
