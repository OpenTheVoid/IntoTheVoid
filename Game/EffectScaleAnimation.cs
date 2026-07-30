// Decompiled with JetBrains decompiler
// Type: EffectScaleAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class EffectScaleAnimation : EffectAnimationBase
{
  [SerializeField]
  public bool ctrlOriginScale;
  [SerializeField]
  public Vector3 originScale;
  [SerializeField]
  public Vector3 targetScale;

  public override void Play(
    EffectObject obj,
    EffectAniType aniType,
    bool completeRevert,
    Action callBack)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    EffectResAnimationManager.PlayScaleAnimation(obj, aniType, this, callBack, completeRevert);
  }
}
