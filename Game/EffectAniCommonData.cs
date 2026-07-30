// Decompiled with JetBrains decompiler
// Type: EffectAniCommonData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;

#nullable disable
public struct EffectAniCommonData(Ease ease, float durTime, float delTime)
{
  public Ease easeType = ease;
  public float durationTime = durTime;
  public float delayTime = delTime;
}
