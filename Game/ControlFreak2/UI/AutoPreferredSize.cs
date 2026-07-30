// Decompiled with JetBrains decompiler
// Type: ControlFreak2.UI.AutoPreferredSize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2.UI;

[ExecuteInEditMode]
public class AutoPreferredSize : MonoBehaviour
{
  public LayoutElement target;
  public bool autoWidth;
  public bool autoHeight;
  public float horzPadding = 10f;
  public float vertPadding = 10f;
  public RectTransform source;

  private void OnEnable()
  {
    if (!((Object) this.target == (Object) null))
      return;
    this.target = this.GetComponent<LayoutElement>();
  }

  private void Update() => this.UpdatePreferredDimensions();

  public void UpdatePreferredDimensions()
  {
    if (!this.autoWidth && !this.autoHeight || (Object) this.source == (Object) null)
      return;
    Rect rect;
    if (this.autoHeight)
    {
      LayoutElement target = this.target;
      rect = this.source.rect;
      double num = (double) rect.height + (double) this.vertPadding;
      target.minHeight = (float) num;
    }
    if (!this.autoWidth)
      return;
    LayoutElement target1 = this.target;
    rect = this.source.rect;
    double num1 = (double) rect.width + (double) this.horzPadding;
    target1.minWidth = (float) num1;
  }
}
