// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.MaskRaycastTargetValid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

public class MaskRaycastTargetValid : MaskableGraphic, ICanvasRaycastFilter
{
  public RectTransform arrow;
  public Vector2 center = Vector2.zero;
  public Vector2 size = new Vector2(100f, 100f);
  public bool isFullScreenClick;

  public void RefreshUI() => this.SetAllDirty();

  public void DoUpdate()
  {
    if ((!(bool) (Object) this.arrow || !(this.center != this.arrow.anchoredPosition)) && !(this.size != this.arrow.sizeDelta * (Vector2) this.arrow.localScale))
      return;
    this.center = this.arrow.anchoredPosition;
    this.size = this.arrow.sizeDelta * (Vector2) this.arrow.localScale;
    this.SetAllDirty();
  }

  public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
  {
    return this.isFullScreenClick || !RectTransformUtility.RectangleContainsScreenPoint(this.arrow, sp, eventCamera);
  }

  protected override void OnPopulateMesh(VertexHelper vbo)
  {
    Vector4 vector4_1 = new Vector4(-this.rectTransform.pivot.x * this.rectTransform.rect.width, -this.rectTransform.pivot.y * this.rectTransform.rect.height, (1f - this.rectTransform.pivot.x) * this.rectTransform.rect.width, (1f - this.rectTransform.pivot.y) * this.rectTransform.rect.height);
    Vector4 vector4_2 = new Vector4(this.center.x - this.size.x / 2f, this.center.y - this.size.y / 2f, this.center.x + this.size.x * 0.5f, this.center.y + this.size.y * 0.5f);
    vbo.Clear();
    vbo.AddVert(new Vector3(vector4_1.x, vector4_1.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_1.x, vector4_1.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_2.x, vector4_1.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_2.x, vector4_1.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddTriangle(0, 1, 2);
    vbo.AddTriangle(2, 3, 1);
    vbo.AddVert(new Vector3(vector4_2.x, vector4_2.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_2.z, vector4_1.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_2.z, vector4_2.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddTriangle(3, 4, 5);
    vbo.AddTriangle(4, 5, 6);
    vbo.AddVert(new Vector3(vector4_2.z, vector4_1.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_1.z, vector4_1.w), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_1.z, vector4_1.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddTriangle(5, 7, 8);
    vbo.AddTriangle(7, 8, 9);
    vbo.AddVert(new Vector3(vector4_2.x, vector4_2.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddVert(new Vector3(vector4_2.z, vector4_2.y), (Color32) this.color, (Vector4) Vector2.zero);
    vbo.AddTriangle(7, 10, 11);
    vbo.AddTriangle(7, 10, 2);
  }

  private void Update() => this.DoUpdate();
}
