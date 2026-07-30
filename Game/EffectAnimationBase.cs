// Decompiled with JetBrains decompiler
// Type: EffectAnimationBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public abstract class EffectAnimationBase : IEffectAnimtion
{
  [SerializeField]
  public Ease easeType = Ease.InSine;
  [SerializeField]
  public float durationTime;
  [SerializeField]
  public float delayTime;

  public abstract void Play(
    EffectObject obj,
    EffectAniType aniType,
    bool completeRevert,
    Action callBack);
}
