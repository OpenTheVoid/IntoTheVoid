// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIPolygon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Polygon")]
public class UIPolygon : UIPrimitiveBase
{
  public bool fill = true;
  public float thickness = 5f;
  [Range(3f, 360f)]
  public int sides = 3;
  [Range(0.0f, 360f)]
  public float rotation;
  [Range(0.0f, 1f)]
  public float[] VerticesDistances = new float[3];
  private float size;

  public void DrawPolygon(int _sides)
  {
    this.sides = _sides;
    this.VerticesDistances = new float[_sides + 1];
    for (int index = 0; index < _sides; ++index)
      this.VerticesDistances[index] = 1f;
    this.rotation = 0.0f;
    this.SetAllDirty();
  }

  public void DrawPolygon(int _sides, float[] _VerticesDistances)
  {
    this.sides = _sides;
    this.VerticesDistances = _VerticesDistances;
    this.rotation = 0.0f;
    this.SetAllDirty();
  }

  public void DrawPolygon(int _sides, float[] _VerticesDistances, float _rotation)
  {
    this.sides = _sides;
    this.VerticesDistances = _VerticesDistances;
    this.rotation = _rotation;
    this.SetAllDirty();
  }

  private void Update()
  {
    this.size = this.rectTransform.rect.width;
    Rect rect = this.rectTransform.rect;
    double width = (double) rect.width;
    rect = this.rectTransform.rect;
    double height = (double) rect.height;
    this.size = width <= height ? this.rectTransform.rect.width : this.rectTransform.rect.height;
    this.thickness = Mathf.Clamp(this.thickness, 0.0f, this.size / 2f);
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    vh.Clear();
    Vector2 vector2_1 = Vector2.zero;
    Vector2 vector2_2 = Vector2.zero;
    Vector2 vector2_3 = new Vector2(0.0f, 0.0f);
    Vector2 vector2_4 = new Vector2(0.0f, 1f);
    Vector2 vector2_5 = new Vector2(1f, 1f);
    Vector2 vector2_6 = new Vector2(1f, 0.0f);
    float num1 = 360f / (float) this.sides;
    int length = this.sides + 1;
    if (this.VerticesDistances.Length != length)
    {
      this.VerticesDistances = new float[length];
      for (int index = 0; index < length - 1; ++index)
        this.VerticesDistances[index] = 1f;
    }
    this.VerticesDistances[length - 1] = this.VerticesDistances[0];
    for (int index = 0; index < length; ++index)
    {
      float num2 = -this.rectTransform.pivot.x * this.size * this.VerticesDistances[index];
      float num3 = -this.rectTransform.pivot.x * this.size * this.VerticesDistances[index] + this.thickness;
      double f = Math.PI / 180.0 * ((double) index * (double) num1 + (double) this.rotation);
      float num4 = Mathf.Cos((float) f);
      float num5 = Mathf.Sin((float) f);
      vector2_3 = new Vector2(0.0f, 1f);
      vector2_4 = new Vector2(1f, 1f);
      vector2_5 = new Vector2(1f, 0.0f);
      vector2_6 = new Vector2(0.0f, 0.0f);
      Vector2 vector2_7 = vector2_1;
      Vector2 vector2_8 = new Vector2(num2 * num4, num2 * num5);
      Vector2 vector2_9;
      Vector2 vector2_10;
      if (this.fill)
      {
        vector2_9 = Vector2.zero;
        vector2_10 = Vector2.zero;
      }
      else
      {
        vector2_9 = new Vector2(num3 * num4, num3 * num5);
        vector2_10 = vector2_2;
      }
      vector2_1 = vector2_8;
      vector2_2 = vector2_9;
      vh.AddUIVertexQuad(this.SetVbo(new Vector2[4]
      {
        vector2_7,
        vector2_8,
        vector2_9,
        vector2_10
      }, new Vector2[4]
      {
        vector2_3,
        vector2_4,
        vector2_5,
        vector2_6
      }));
    }
  }
}
