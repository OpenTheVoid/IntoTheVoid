// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Vector3LerpEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class Vector3LerpEffectComponent : LerpEffectComponent<Vector3>
{
  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if ((double) this.Delay <= 0.0)
      this.TakeEffectDel(ownerObj);
    else
      Timing.CallDelayed(this.Delay, (Action) (() => this.TakeEffectDel(ownerObj)));
  }

  protected virtual void TakeEffectDel(GameObject ownerObj)
  {
    this.SafeKillSequence();
    Vector3 targetValue = this.GetTargetValue(ownerObj);
    Vector3 endValue1 = this.GetEndValue(ownerObj);
    Vector3 endValue2 = this.IsAdditive ? this.Getter() + targetValue : targetValue;
    Vector3 realEnd = this.IsAdditive ? this.Getter() + endValue1 : endValue1;
    float atPosition = Mathf.Max(this.BlendIn + this.BlendOut, (double) this.Duration == -1.0 ? (float) int.MaxValue : this.Duration) - this.BlendOut;
    this.mSequence = TweenSettingsExtensions.SetId<Sequence>(TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false), "TakeEffectDel " + ownerObj.name);
    this.mSequenceId = this.mSequence.GetHashCode();
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(DOTween.To(new DOGetter<Vector3>(((LerpEffectComponent<Vector3>) this).Getter), new DOSetter<Vector3>(((LerpEffectComponent<Vector3>) this).Setter), endValue2, this.BlendIn), this.BlendInEase));
    if ((double) this.BlendOut > 0.0)
      TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(DOTween.To(new DOGetter<Vector3>(((LerpEffectComponent<Vector3>) this).Getter), new DOSetter<Vector3>(((LerpEffectComponent<Vector3>) this).Setter), realEnd, this.BlendOut), this.BlendOutEase));
    else
      TweenSettingsExtensions.InsertCallback(this.mSequence, atPosition, (TweenCallback) (() => this.Setter(realEnd)));
    int currentSequenceId = this.mSequenceId;
    TweenSettingsExtensions.OnComplete<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequence == null || this.mSequenceId != this.mSequence.GetHashCode() || !TweenExtensions.IsActive((Tween) this.mSequence))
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

  protected virtual Vector3 GetTargetValue(GameObject ownerObj) => this.TargetValue;

  protected virtual Vector3 GetEndValue(GameObject ownerObj) => this.EndValue;
}
