// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFloatToImageFillAmount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFloatToImageFillAmount : EditorControlTo<float>
{
  public bool isReverse;
  private Image image;

  public override void Init(Transform child)
  {
    if ((Object) child == (Object) null)
      return;
    this.image = child.gameObject.GetComponent<Image>();
  }

  public override void UnInit() => this.image = (Image) null;

  public override void Invoke(float value)
  {
    if ((Object) this.image == (Object) null)
      return;
    this.image.fillAmount = this.isReverse ? 1f - value : value;
  }
}
