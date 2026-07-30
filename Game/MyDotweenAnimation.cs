// Decompiled with JetBrains decompiler
// Type: MyDotweenAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
public class MyDotweenAnimation : DOTweenAnimation
{
  protected override void Awake()
  {
  }

  protected override void Start()
  {
  }

  protected override Tween SetTransformFade()
  {
    Sequence seqTween = DOTween.Sequence();
    Renderer[] componentsInChildren = this.targetGO.GetComponentsInChildren<Renderer>();
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (index == 0)
        this.PlayFirstRenderer(componentsInChildren[index], seqTween);
      else
        this.PlayRenderer(componentsInChildren[index], seqTween);
    }
    return (Tween) seqTween;
  }

  private void PlayFirstRenderer(Renderer renderer, Sequence seqTween)
  {
    if (renderer is SpriteRenderer)
      TweenSettingsExtensions.Append(seqTween, (Tween) ((SpriteRenderer) renderer).DOFade(this.endValueFloat, this.duration));
    else
      TweenSettingsExtensions.Append(seqTween, (Tween) ShortcutExtensions.DOFade(renderer.material, this.endValueFloat, this.duration));
  }

  private void PlayRenderer(Renderer renderer, Sequence seqTween)
  {
    if (renderer is SpriteRenderer)
      TweenSettingsExtensions.Join(seqTween, (Tween) ((SpriteRenderer) renderer).DOFade(this.endValueFloat, this.duration));
    else
      TweenSettingsExtensions.Join(seqTween, (Tween) ShortcutExtensions.DOFade(renderer.material, this.endValueFloat, this.duration));
  }
}
