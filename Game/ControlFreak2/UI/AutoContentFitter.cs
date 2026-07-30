// Decompiled with JetBrains decompiler
// Type: ControlFreak2.UI.AutoContentFitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.UI;

[ExecuteInEditMode]
public class AutoContentFitter : MonoBehaviour
{
  public RectTransform source;
  public bool autoWidth;
  public bool autoHeight;
  public float horzPadding = 10f;
  public float vertPadding = 10f;

  private void Update() => this.UpdatePreferredDimensions();

  public void UpdatePreferredDimensions()
  {
    if (!this.autoWidth && !this.autoHeight || (Object) this.source == (Object) null)
      return;
    RectTransform transform = (RectTransform) this.transform;
    Rect rect;
    if (this.autoHeight)
    {
      RectTransform rectTransform = transform;
      rect = this.source.rect;
      double size = (double) rect.height + (double) this.vertPadding;
      rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float) size);
    }
    if (!this.autoWidth)
      return;
    RectTransform rectTransform1 = transform;
    rect = this.source.rect;
    double size1 = (double) rect.width + (double) this.horzPadding;
    rectTransform1.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float) size1);
  }
}
