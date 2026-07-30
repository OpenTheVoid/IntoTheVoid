// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LerpEffectComponent`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class LerpEffectComponent<T> : EffectComponent
{
  public T TargetValue;
  public T EndValue;
  public bool IsAdditive;
  public float Delay;
  public float Duration;
  public float BlendIn;
  public float BlendOut;
  public Ease BlendInEase = Ease.Linear;
  public Ease BlendOutEase = Ease.Linear;
  protected GameObject m_effectOwner;
  protected int mSequenceId = -1;

  public abstract T Getter();

  public abstract void Setter(T val);

  protected virtual Sequence mSequence { get; set; }

  protected void SafeKillSequence()
  {
    if (this.mSequence != null && TweenExtensions.IsActive((Tween) this.mSequence) && !TweenExtensions.IsComplete((Tween) this.mSequence))
      TweenExtensions.Kill((Tween) this.mSequence);
    this.mSequence = (Sequence) null;
    this.mSequenceId = -1;
  }

  public virtual void OnComplete(GameObject effectOwner)
  {
  }

  public virtual void OnKill(GameObject effectOwner)
  {
  }
}
