// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.VolumeLerp`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;

#nullable disable
namespace TPS.RunTime;

public abstract class VolumeLerp<T> : IVolumeLerp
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

  protected abstract T Getter();

  protected abstract void Setter(T val);

  public abstract void TakeEffect();

  protected virtual bool CanStart() => true;

  public abstract void OnComplete();

  protected virtual void OnKill()
  {
  }

  protected virtual Sequence mSequence { get; set; }
}
