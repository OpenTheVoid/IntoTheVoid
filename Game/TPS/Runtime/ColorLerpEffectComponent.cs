// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ColorLerpEffectComponent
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
public abstract class ColorLerpEffectComponent : LerpEffectComponent<Color>
{
  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    Color endValue = this.IsAdditive ? this.Getter() + this.TargetValue : this.TargetValue;
    Color realEnd = this.IsAdditive ? this.Getter() + this.EndValue : this.EndValue;
    float atPosition = Mathf.Max(this.BlendIn + this.BlendOut, (double) this.Duration == -1.0 ? (float) int.MaxValue : this.Duration) - this.BlendOut;
    this.SafeKillSequence();
    this.mSequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    this.mSequenceId = this.mSequence.GetHashCode();
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTween.To(new DOGetter<Color>(((LerpEffectComponent<Color>) this).Getter), new DOSetter<Color>(((LerpEffectComponent<Color>) this).Setter), endValue, this.BlendIn), this.BlendInEase));
    if ((double) this.BlendOut > 0.0)
      TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(DOTween.To(new DOGetter<Color>(((LerpEffectComponent<Color>) this).Getter), new DOSetter<Color>(((LerpEffectComponent<Color>) this).Setter), realEnd, this.BlendOut), this.BlendOutEase));
    else
      TweenSettingsExtensions.InsertCallback(this.mSequence, atPosition, (TweenCallback) (() => this.Setter(realEnd)));
    int currentSequenceId = this.mSequenceId;
    TweenSettingsExtensions.OnComplete<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequence == null || this.mSequenceId != currentSequenceId || !TweenExtensions.IsActive((Tween) this.mSequence))
        return;
      TweenExtensions.Kill((Tween) this.mSequence);
      this.mSequence = (Sequence) null;
      this.mSequenceId = -1;
      this.OnComplete(ownerObj);
    }));
    TweenSettingsExtensions.OnKill<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequenceId != currentSequenceId)
        return;
      this.mSequence = (Sequence) null;
      this.mSequenceId = -1;
      this.OnKill(ownerObj);
    }));
    TweenExtensions.Play<Sequence>(this.mSequence);
  }
}
