// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UICircle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Circle")]
public class UICircle : UIPrimitiveBase
{
  [Tooltip("The Arc Invert property will invert the construction of the Arc.")]
  public bool ArcInvert = true;
  [Tooltip("The Arc property is a percentage of the entire circumference of the circle.")]
  [Range(0.0f, 1f)]
  public float Arc = 1f;
  [Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
  [Range(0.0f, 1000f)]
  public int ArcSteps = 100;
  [Tooltip("The Arc Rotation property permits adjusting the geometry orientation around the Z axis.")]
  [Range(0.0f, 360f)]
  public int ArcRotation;
  [Tooltip("The Progress property allows the primitive to be used as a progression indicator.")]
  [Range(0.0f, 1f)]
  public float Progress;
  private float _progress;
  public Color ProgressColor = new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue);
  public bool Fill = true;
  public float Thickness = 5f;
  public int Padding;
  private List<int> indices = new List<int>();
  private List<UIVertex> vertices = new List<UIVertex>();
  private Vector2 uvCenter = new Vector2(0.5f, 0.5f);

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    int num1 = this.ArcInvert ? -1 : 1;
    double width = (double) this.rectTransform.rect.width;
    Rect rect = this.rectTransform.rect;
    double height = (double) rect.height;
    double num2;
    if (width >= height)
    {
      rect = this.rectTransform.rect;
      num2 = (double) rect.height;
    }
    else
    {
      rect = this.rectTransform.rect;
      num2 = (double) rect.width;
    }
    double padding = (double) this.Padding;
    float num3 = (float) (num2 - padding);
    float num4 = -this.rectTransform.pivot.x * num3;
    float num5 = -this.rectTransform.pivot.x * num3 + this.Thickness;
    vh.Clear();
    this.indices.Clear();
    this.vertices.Clear();
    int num6 = 0;
    int num7 = 1;
    float num8 = this.Arc * 360f / (float) this.ArcSteps;
    this._progress = (float) this.ArcSteps * this.Progress;
    double f1 = (double) num1 * (Math.PI / 180.0) * (double) this.ArcRotation;
    float num9 = Mathf.Cos((float) f1);
    float num10 = Mathf.Sin((float) f1);
    UIVertex simpleVert = UIVertex.simpleVert with
    {
      color = (Color32) ((double) this._progress > 0.0 ? this.ProgressColor : this.color),
      position = (Vector3) new Vector2(num4 * num9, num4 * num10)
    };
    simpleVert.uv0 = (Vector4) new Vector2((float) ((double) simpleVert.position.x / (double) num3 + 0.5), (float) ((double) simpleVert.position.y / (double) num3 + 0.5));
    this.vertices.Add(simpleVert);
    Vector2 vector2 = new Vector2(num5 * num9, num5 * num10);
    if (this.Fill)
      vector2 = Vector2.zero;
    simpleVert.position = (Vector3) vector2;
    simpleVert.uv0 = (Vector4) (this.Fill ? this.uvCenter : new Vector2((float) ((double) simpleVert.position.x / (double) num3 + 0.5), (float) ((double) simpleVert.position.y / (double) num3 + 0.5)));
    this.vertices.Add(simpleVert);
    for (int index = 1; index <= this.ArcSteps; ++index)
    {
      double f2 = (double) num1 * (Math.PI / 180.0) * ((double) index * (double) num8 + (double) this.ArcRotation);
      float num11 = Mathf.Cos((float) f2);
      float num12 = Mathf.Sin((float) f2);
      simpleVert.color = (Color32) ((double) index > (double) this._progress ? this.color : this.ProgressColor);
      simpleVert.position = (Vector3) new Vector2(num4 * num11, num4 * num12);
      simpleVert.uv0 = (Vector4) new Vector2((float) ((double) simpleVert.position.x / (double) num3 + 0.5), (float) ((double) simpleVert.position.y / (double) num3 + 0.5));
      this.vertices.Add(simpleVert);
      if (!this.Fill)
      {
        simpleVert.position = (Vector3) new Vector2(num5 * num11, num5 * num12);
        simpleVert.uv0 = (Vector4) new Vector2((float) ((double) simpleVert.position.x / (double) num3 + 0.5), (float) ((double) simpleVert.position.y / (double) num3 + 0.5));
        this.vertices.Add(simpleVert);
        int num13 = num7;
        this.indices.Add(num6);
        this.indices.Add(num7 + 1);
        this.indices.Add(num7);
        int num14 = num7 + 1;
        num6 = num14;
        num7 = num14 + 1;
        this.indices.Add(num6);
        this.indices.Add(num7);
        this.indices.Add(num13);
      }
      else
      {
        this.indices.Add(num6);
        this.indices.Add(num7 + 1);
        if ((double) index > (double) this._progress)
          this.indices.Add(this.ArcSteps + 2);
        else
          this.indices.Add(1);
        ++num7;
        num6 = num7;
      }
    }
    if (this.Fill)
    {
      simpleVert.position = (Vector3) vector2;
      simpleVert.color = (Color32) this.color;
      simpleVert.uv0 = (Vector4) this.uvCenter;
      this.vertices.Add(simpleVert);
    }
    vh.AddUIVertexStream(this.vertices, this.indices);
  }

  public void SetProgress(float progress)
  {
    this.Progress = progress;
    this.SetVerticesDirty();
  }

  public void SetArcSteps(int steps)
  {
    this.ArcSteps = steps;
    this.SetVerticesDirty();
  }

  public void SetInvertArc(bool invert)
  {
    this.ArcInvert = invert;
    this.SetVerticesDirty();
  }

  public void SetArcRotation(int rotation)
  {
    this.ArcRotation = rotation;
    this.SetVerticesDirty();
  }

  public void SetFill(bool fill)
  {
    this.Fill = fill;
    this.SetVerticesDirty();
  }

  public void SetBaseColor(Color color)
  {
    this.color = color;
    this.SetVerticesDirty();
  }

  public void UpdateBaseAlpha(float value)
  {
    this.color = this.color with { a = value };
    this.SetVerticesDirty();
  }

  public void SetProgressColor(Color color)
  {
    this.ProgressColor = color;
    this.SetVerticesDirty();
  }

  public void UpdateProgressAlpha(float value)
  {
    this.ProgressColor.a = value;
    this.SetVerticesDirty();
  }

  public void SetPadding(int padding)
  {
    this.Padding = padding;
    this.SetVerticesDirty();
  }

  public void SetThickness(int thickness)
  {
    this.Thickness = (float) thickness;
    this.SetVerticesDirty();
  }
}
