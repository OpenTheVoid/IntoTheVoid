// Decompiled with JetBrains decompiler
// Type: AdvancedUI.AdvancedUIGradient
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace AdvancedUI;

[AddComponentMenu("UI/AdvancedUIGradient")]
public class AdvancedUIGradient : Image
{
  public AdvancedUIGradient.GradientType gradientType;
  public Gradient gradient;
  public bool gradientOverride;
  private bool debugOn;
  private List<Vector3> vertexPositions = new List<Vector3>();
  public int resolutionGrid = 10;
  private Vector2 rtSize;

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    this.rtSize = this.rectTransform.rect.size;
    Vector2 pivot = this.rectTransform.pivot;
    vh.Clear();
    this.vertexPositions.Clear();
    if (this.resolutionGrid < 4)
      this.resolutionGrid = 4;
    Vector2 vector2 = this.rtSize / (float) this.resolutionGrid;
    for (int index1 = 0; index1 < this.resolutionGrid + 1; ++index1)
    {
      for (int index2 = 0; index2 < this.resolutionGrid + 1; ++index2)
        this.vertexPositions.Add(new Vector3((float) index2 * vector2.x, (float) index1 * vector2.y, 0.0f) - (Vector3) (this.rtSize * pivot));
    }
    foreach (Vector3 vertexPosition in this.vertexPositions)
      vh.AddVert(new UIVertex()
      {
        position = vertexPosition,
        uv0 = (Vector4) ((Vector2) (vertexPosition + (Vector3) (this.rtSize * pivot)) / this.rtSize),
        color = (Color32) this.color
      });
    for (int index3 = 0; index3 <= this.resolutionGrid - 1; ++index3)
    {
      int num = (this.resolutionGrid + 1) * index3;
      for (int index4 = 0; index4 < this.resolutionGrid; ++index4)
      {
        vh.AddTriangle(num + index4 + 1, num + index4, num + (this.resolutionGrid + 1) + index4);
        vh.AddTriangle(num + index4 + 1, num + index4 + (this.resolutionGrid + 1), num + index4 + (this.resolutionGrid + 1) + 1);
      }
    }
    this.SetColorGradientEffect(vh, new Vector2(0.0f, (float) vh.currentVertCount));
  }

  private void SetColorGradientEffect(VertexHelper vh, Vector2 vertRange)
  {
    int num1 = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    Vector4 vector4 = new Vector4(-0.5f, -0.5f, -0.5f, 0.0f);
    for (int index = 0; index < num1; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      Color color1 = (Color) vertex.color;
      if (this.gradientOverride)
        color1 = Color.white;
      Color color2;
      if (this.gradientType == AdvancedUIGradient.GradientType.horizontal)
        color2 = color1 * this.gradient.Evaluate(vertex.uv0.x);
      else if (this.gradientType == AdvancedUIGradient.GradientType.radial)
      {
        float num2 = Mathf.InverseLerp(0.5f, 1f, (vertex.uv0 + vector4).magnitude);
        color2 = color1 * this.gradient.Evaluate(num2 * 2f);
      }
      else
        color2 = color1 * this.gradient.Evaluate(vertex.uv0.y);
      vertex.color = (Color32) color2;
      vh.SetUIVertex(vertex, x + index);
    }
  }

  private void OnDrawGizmos()
  {
  }

  public enum GradientType
  {
    vertical,
    horizontal,
    radial,
  }
}
