// Decompiled with JetBrains decompiler
// Type: AdvancedUI.AdvancedUICircle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace AdvancedUI;

[AddComponentMenu("UI/AdvancedUICircle")]
public class AdvancedUICircle : Image
{
  [Header("Fill")]
  public bool fill = true;
  public AdvancedUICircle.GradientType gradientType;
  public bool gradientOverride;
  public Gradient gradient;
  [Header("Circle")]
  public int circleResolution = 36;
  public float offsetRotation;
  [Header("Outer Glow")]
  public float outerGlow;
  public Color outerGlowColor = Color.white;
  [Header("Inner Glow")]
  public float innerGlow;
  public Color innerGlowColor = Color.black;
  [Header("Drop Shadow")]
  public Vector2 dropShadow = Vector2.zero;
  public Color dropShadowColor = Color.black;
  public float dropShadowFade;
  public float dropShadowScale = 1f;
  [Header("Border")]
  public float borderWidth;
  public bool innerBorder = true;
  public bool borderFade;
  public Color borderColor = Color.black;
  public bool AABorder = true;
  public float AABorderPixel = 1f;
  private Vector2 rtSize;
  private UIVertex vert;
  private Vector2 startEndEdge = Vector2.zero;
  private Vector2 startEndBorderIn = Vector2.zero;
  private Vector2 startEnd_ShadowEdge = Vector2.zero;
  private Vector2 startEnd_ShadowBorderIn = Vector2.zero;
  private bool debug;
  private List<Vector3> vertexPositions = new List<Vector3>();

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    if (this.type != Image.Type.Simple)
    {
      this.type = Image.Type.Simple;
      Debug.Log((object) "Custom Image does not support sliced, tiled or filled. To use filled you can create parent gameObject as a mask with standard Unity Image component and mask component");
    }
    vh.Clear();
    if (this.debug)
      this.vertexPositions.Clear();
    Color color = this.color;
    this.rtSize = this.rectTransform.rect.size;
    Vector2 vector2_1 = new Vector2(this.rectTransform.rect.size.x - this.borderWidth, this.rectTransform.rect.size.y - this.borderWidth);
    if ((double) this.borderWidth < 0.0)
      this.borderWidth = 0.0f;
    if ((double) this.dropShadowFade < 0.0)
      this.dropShadowFade = 0.0f;
    if ((double) this.outerGlow < 0.0)
      this.outerGlow = 0.0f;
    if ((double) this.innerGlow < 0.0)
      this.innerGlow = 0.0f;
    Vector2 zero1 = Vector2.zero;
    Vector2 zero2 = Vector2.zero;
    Vector2 zero3 = Vector2.zero;
    Vector2 vector2_2 = Vector2.zero;
    Vector2 zero4 = Vector2.zero;
    float num1 = this.rtSize.x;
    float num2 = this.rtSize.y / this.rtSize.x;
    if ((double) this.rtSize.y < (double) this.rtSize.x)
    {
      num1 = this.rtSize.y;
      num2 = this.rtSize.x / this.rtSize.y;
    }
    if ((double) this.dropShadow.magnitude > 0.0)
    {
      Color dropShadowColor = this.dropShadowColor;
      dropShadowColor.a *= color.a;
      zero1.x = (float) vh.currentVertCount;
      Vector2 vector2_3 = this.rtSize * 0.5f - this.rtSize * this.rectTransform.pivot;
      this.vert.uv0 = (Vector4) this.rectTransform.pivot;
      vector2_2 = Vector2.up * (num1 * 0.5f);
      this.vert.color = (Color32) dropShadowColor;
      this.vert.position = (Vector3) vector2_3;
      int currentVertCount1 = vh.currentVertCount;
      vh.AddVert(this.vert);
      int currentVertCount2 = vh.currentVertCount;
      float num3 = 360f / (float) this.circleResolution;
      zero2.x = (float) vh.currentVertCount;
      for (int index = 0; index < this.circleResolution; ++index)
      {
        Vector2 vector2_4 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num3 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * (float) (((double) num1 - (double) this.dropShadowFade) * 0.5)));
        Vector2 vector2_5 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num3 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * 0.5f));
        this.vert.position = (Vector3) (vector2_3 + vector2_4);
        this.vert.color = (Color32) dropShadowColor;
        if ((double) this.rtSize.y > (double) this.rtSize.x)
          this.vert.position.y *= num2;
        else
          this.vert.position.x *= num2;
        this.vert.uv0 = (Vector4) ((Vector2) (this.vert.position + (Vector3) (vector2_1 * this.rectTransform.pivot)) / vector2_1);
        vh.AddVert(this.vert);
      }
      for (int index = 0; index < this.circleResolution; ++index)
      {
        if (index == this.circleResolution - 1)
          vh.AddTriangle(currentVertCount1, currentVertCount2, currentVertCount2 + index);
        else
          vh.AddTriangle(currentVertCount1, currentVertCount2 + index + 1, currentVertCount2 + index);
      }
      zero1.y = (float) vh.currentVertCount;
      zero2.y = (float) vh.currentVertCount;
      Vector2 zero5 = Vector2.zero;
      if ((double) this.dropShadowFade > 0.0)
      {
        zero5.x = (float) vh.currentVertCount;
        for (int index = 0; index < this.circleResolution; ++index)
        {
          Vector2 vector2_6 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num3 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * (num1 * 0.5f)));
          Vector2 vector2_7 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num3 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * 0.5f));
          this.vert.position = (Vector3) (vector2_3 + vector2_6);
          this.vert.color = (Color32) this.color;
          if ((double) this.rtSize.y > (double) this.rtSize.x)
            this.vert.position.y *= num2;
          else
            this.vert.position.x *= num2;
          this.vert.uv0 = (Vector4) ((Vector2) (this.vert.position + (Vector3) (vector2_1 * this.rectTransform.pivot)) / vector2_1);
          vh.AddVert(this.vert);
        }
        zero5.y = (float) vh.currentVertCount;
        Vector2 vector2_8 = zero2;
        this.UniformVertsBetweenFill(vh, zero5, vector2_8, dropShadowColor);
        this.SetUV(vh, zero5, Vector2.zero);
        this.SetUV(vh, vector2_8, Vector2.zero);
      }
      this.ApplyScaleToVertices(vh, zero5, this.dropShadowScale);
      this.ApplyScaleToVertices(vh, zero1, this.dropShadowScale);
      this.ApplyOffsetToVertices(vh, zero5, (Vector3) this.dropShadow);
      this.ApplyOffsetToVertices(vh, zero1, (Vector3) this.dropShadow);
    }
    zero1.x = (float) vh.currentVertCount;
    Vector2 vector2_9 = this.rtSize * 0.5f - this.rtSize * this.rectTransform.pivot;
    this.vert.uv0 = (Vector4) this.rectTransform.pivot;
    vector2_2 = Vector2.up * (num1 * 0.5f);
    this.vert.color = (Color32) this.color;
    this.vert.position = (Vector3) vector2_9;
    int currentVertCount3 = vh.currentVertCount;
    vh.AddVert(this.vert);
    int currentVertCount4 = vh.currentVertCount;
    float num4 = 360f / (float) this.circleResolution;
    Vector2 zero6 = Vector2.zero;
    zero2.x = (float) vh.currentVertCount;
    for (int index = 0; index < this.circleResolution; ++index)
    {
      Vector2 vector2_10 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * (float) (((double) num1 - (double) this.borderWidth) * 0.5)));
      Vector2 vector2_11 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * 0.5f));
      this.vert.position = (Vector3) (vector2_9 + vector2_10);
      this.vert.color = (Color32) this.color;
      if ((double) this.rtSize.y > (double) this.rtSize.x)
        this.vert.position.y *= num2;
      else
        this.vert.position.x *= num2;
      this.vert.uv0 = (Vector4) ((Vector2) (this.vert.position + (Vector3) (vector2_1 * this.rectTransform.pivot)) / vector2_1);
      vh.AddVert(this.vert);
    }
    if (this.fill)
    {
      for (int index = 0; index < this.circleResolution; ++index)
      {
        if (index == this.circleResolution - 1)
          vh.AddTriangle(currentVertCount3, currentVertCount4, currentVertCount4 + index);
        else
          vh.AddTriangle(currentVertCount3, currentVertCount4 + index + 1, currentVertCount4 + index);
      }
    }
    zero1.y = (float) vh.currentVertCount;
    zero2.y = (float) vh.currentVertCount;
    if (this.gradientType != AdvancedUICircle.GradientType.none)
      this.SetColorGradientEffect(vh, zero1);
    if (this.AABorder)
      this.AddAAEdgeCenter(vh, zero1, currentVertCount3, this.AABorderPixel);
    Vector2 vertRange1 = zero2;
    Vector2 vertRange2 = Vector2.zero;
    Vector2 zero7 = Vector2.zero;
    if ((double) this.borderWidth > 0.0)
    {
      Color borderColor = this.borderColor;
      borderColor.a *= color.a;
      zero7.x = (float) vh.currentVertCount;
      for (int index = 0; index < this.circleResolution; ++index)
      {
        Vector2 vector2_12 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * (num1 * 0.5f)));
        Vector2 vector2_13 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * 0.5f));
        this.vert.position = (Vector3) (vector2_9 + vector2_12);
        this.vert.color = (Color32) this.color;
        if ((double) this.rtSize.y > (double) this.rtSize.x)
          this.vert.position.y *= num2;
        else
          this.vert.position.x *= num2;
        this.vert.uv0 = (Vector4) ((Vector2) (this.vert.position + (Vector3) (vector2_1 * this.rectTransform.pivot)) / vector2_1);
        vh.AddVert(this.vert);
      }
      zero7.y = (float) vh.currentVertCount;
      vertRange2 = zero7;
      Vector2 vector2_14 = this.DupicateVertRange(vh, zero2);
      this.UniformVertsBetweenFill(vh, zero7, vector2_14, borderColor, this.borderFade);
      this.SetUV(vh, zero7, Vector2.zero);
      this.SetUV(vh, vector2_14, Vector2.zero);
    }
    Vector2 zero8 = Vector2.zero;
    if ((double) this.outerGlow > 0.0)
    {
      Color outerGlowColor = this.outerGlowColor;
      outerGlowColor.a *= color.a;
      Vector2 vector2_15 = (double) this.borderWidth <= 0.0 ? this.DupicateVertRange(vh, vertRange1) : this.DupicateVertRange(vh, vertRange2);
      zero8.x = (float) vh.currentVertCount;
      for (int index = 0; index < this.circleResolution; ++index)
      {
        Vector2 vector2_16 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * (float) (((double) num1 + (double) this.outerGlow) * 0.5)));
        Vector2 vector2_17 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num4 * (float) index + this.offsetRotation) * (Vector3) (Vector2.up * 0.5f));
        this.vert.position = (Vector3) (vector2_9 + vector2_16);
        this.vert.color = (Color32) this.color;
        if ((double) this.rtSize.y > (double) this.rtSize.x)
          this.vert.position.y *= num2;
        else
          this.vert.position.x *= num2;
        this.vert.uv0 = (Vector4) ((Vector2) (this.vert.position + (Vector3) (vector2_1 * this.rectTransform.pivot)) / vector2_1);
        vh.AddVert(this.vert);
      }
      zero8.y = (float) vh.currentVertCount;
      this.UniformVertsBetweenFill(vh, zero8, vector2_15, outerGlowColor);
      this.SetUV(vh, zero8, Vector2.zero);
      this.SetUV(vh, vector2_15, Vector2.zero);
    }
    zero4 = Vector2.zero;
    if ((double) this.innerGlow > 0.0)
      this.AddInnerGlow(vh, zero1, currentVertCount3);
    if (!this.debug)
      return;
    UIVertex vertex = new UIVertex();
    for (int i = 0; i < vh.currentVertCount; ++i)
    {
      vh.PopulateUIVertex(ref vertex, i);
      this.vertexPositions.Add(new Vector3(vertex.position.x, vertex.position.y, vertex.position.z));
    }
  }

  private void OnDrawGizmos()
  {
  }

  public void AddInnerGlow(VertexHelper vh, Vector2 startAndEndVerts, int center)
  {
    UIVertex vertex = new UIVertex();
    UIVertex uiVertex = new UIVertex();
    Vector2 vertRange = this.DupicateVertRange(vh, startAndEndVerts);
    float num = vertRange.y - vertRange.x;
    int x = (int) vertRange.x;
    int currentVertCount = vh.currentVertCount;
    this.SetColorOfVertsRange(vh, vertRange, new Color(this.innerGlowColor.r, this.innerGlowColor.g, this.innerGlowColor.b, this.innerGlowColor.a * this.color.a), false);
    vh.PopulateUIVertex(ref vertex, center);
    Vector3 position1 = vertex.position;
    for (int index = 0; (double) index < (double) num; ++index)
    {
      vh.PopulateUIVertex(ref vertex, x + index);
      Vector3 position2 = vertex.position;
      Vector3 normalized = (position1 - position2).normalized;
      UIVertex v = new UIVertex();
      v.position = position2 + normalized * this.innerGlow;
      Color innerGlowColor = this.innerGlowColor with
      {
        a = 0.0f
      };
      v.color = (Color32) innerGlowColor;
      vh.AddVert(v);
    }
    Vector2 vector2 = new Vector2((float) currentVertCount, (float) vh.currentVertCount);
    vh.PopulateUIVertex(ref vertex, x);
    vertex.color = (Color32) Color.white;
    vh.SetUIVertex(vertex, x);
    for (int index = 0; (double) index < (double) num; ++index)
    {
      if ((double) index < (double) num - 1.0)
      {
        vh.AddTriangle(currentVertCount + index, currentVertCount + index + 1, x + index);
        vh.AddTriangle(x + index, x + index + 1, currentVertCount + index + 1);
      }
      else
      {
        vh.AddTriangle((int) vector2.x + 1, (int) vector2.y - 1, x + 1);
        vh.AddTriangle((int) vector2.y - 1, (int) vertRange.y - 1, x + 1);
      }
    }
  }

  public void AddAAEdgeCenter(VertexHelper vh, Vector2 startAndEndVerts, int center, float stroke)
  {
    UIVertex vertex = new UIVertex();
    UIVertex uiVertex = new UIVertex();
    int currentVertCount = vh.currentVertCount;
    float num = startAndEndVerts.y - startAndEndVerts.x;
    int x = (int) startAndEndVerts.x;
    for (int index = 0; (double) index < (double) num; ++index)
    {
      vh.PopulateUIVertex(ref vertex, x + index);
      Vector3 position = vertex.position;
      vh.PopulateUIVertex(ref vertex, center);
      Vector3 normalized = (vertex.position - position).normalized;
      UIVertex v = new UIVertex();
      v.position = position + normalized * -stroke;
      Color color = (Color) this.vert.color with
      {
        a = 0.0f
      };
      v.color = (Color32) color;
      vh.AddVert(v);
    }
    Vector2 vector2 = new Vector2((float) currentVertCount, (float) currentVertCount + num);
    for (int index = 0; (double) index < (double) num; ++index)
    {
      if ((double) index != (double) num - 1.0)
      {
        vh.AddTriangle(currentVertCount + index, currentVertCount + index + 1, x + index);
        vh.AddTriangle(x + index, x + index + 1, currentVertCount + index + 1);
      }
      else
      {
        vh.AddTriangle((int) vector2.x + 1, (int) vector2.y - 1, x + 1);
        vh.AddTriangle((int) vector2.y - 1, (int) startAndEndVerts.y - 1, x + 1);
      }
    }
  }

  private Vector2 DupicateVertRange(VertexHelper vh, Vector2 vertRange)
  {
    Vector2 zero = Vector2.zero with
    {
      x = (float) vh.currentVertCount
    };
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vh.AddVert(vertex);
    }
    zero.y = (float) vh.currentVertCount;
    return zero;
  }

  public static float RemapValue01(float val, Vector2 inMinMax, bool clamp = false)
  {
    float t = Mathf.InverseLerp(inMinMax.x, inMinMax.y, val);
    return clamp ? Mathf.Clamp(Mathf.Lerp(0.0f, 1f, t), 0.0f, 1f) : Mathf.Lerp(0.0f, 1f, t);
  }

  private void UniformVertsBetweenFill(
    VertexHelper vh,
    Vector2 outVertsRange,
    Vector2 inVertsRange,
    Color col,
    bool fadeOut = true)
  {
    int x1 = (int) outVertsRange.x;
    int x2 = (int) inVertsRange.x;
    float num = outVertsRange.y - outVertsRange.x;
    this.SetColorOfVertsRange(vh, inVertsRange, col, false);
    this.SetColorOfVertsRange(vh, outVertsRange, col, fadeOut);
    for (int index = 0; (double) index < (double) num; ++index)
    {
      if ((double) index != (double) num - 1.0)
      {
        vh.AddTriangle(x1 + index, x1 + index + 1, x2 + index);
        vh.AddTriangle(x2 + index, x2 + index + 1, x1 + index + 1);
      }
      else
      {
        vh.AddTriangle(x2 + index, x1 + index, x2);
        vh.AddTriangle(x1 + index, x1, x2);
      }
    }
    if (!this.AABorder)
      return;
    UIVertex vertex = new UIVertex();
    UIVertex uiVertex = new UIVertex();
    int currentVertCount1 = vh.currentVertCount;
    UIVertex v;
    for (int index = 0; (double) index < (double) num; ++index)
    {
      vh.PopulateUIVertex(ref vertex, x1 + index);
      Vector3 position1 = vertex.position;
      vh.PopulateUIVertex(ref vertex, x2 + index);
      Vector3 position2 = vertex.position;
      Vector3 normalized = (position2 - position1).normalized;
      v = new UIVertex();
      v.position = position2 + normalized * this.AABorderPixel;
      Color color = (Color) this.vert.color with
      {
        a = 0.0f
      };
      v.color = (Color32) color;
      vh.AddVert(v);
    }
    Vector2 vector2 = new Vector2((float) currentVertCount1, (float) currentVertCount1 + num);
    for (int index = 0; (double) index < (double) num; ++index)
    {
      if ((double) index != (double) num - 1.0)
      {
        vh.AddTriangle(currentVertCount1 + index, currentVertCount1 + index + 1, x2 + index);
        vh.AddTriangle(x2 + index, x2 + index + 1, currentVertCount1 + index + 1);
      }
      else
      {
        vh.AddTriangle(x2 + index, currentVertCount1 + index, x2);
        vh.AddTriangle(currentVertCount1 + index, currentVertCount1, x2);
      }
    }
    int currentVertCount2 = vh.currentVertCount;
    for (int index = 0; (double) index < (double) num; ++index)
    {
      vh.PopulateUIVertex(ref vertex, x1 + index);
      Vector3 position = vertex.position;
      vh.PopulateUIVertex(ref vertex, x2 + index);
      Vector3 normalized = (vertex.position - position).normalized;
      v = new UIVertex();
      v.position = position + normalized * -this.AABorderPixel;
      Color color = (Color) this.vert.color with
      {
        a = 0.0f
      };
      v.color = (Color32) color;
      vh.AddVert(v);
    }
    for (int index = 0; (double) index < (double) num; ++index)
    {
      if ((double) index != (double) num - 1.0)
      {
        vh.AddTriangle(currentVertCount2 + index, currentVertCount2 + index + 1, x1 + index);
        vh.AddTriangle(x1 + index, x1 + index + 1, currentVertCount2 + index + 1);
      }
      else
      {
        vh.AddTriangle(x1 + index, currentVertCount2 + index, x1);
        vh.AddTriangle(currentVertCount2 + index, currentVertCount2, x1);
      }
    }
  }

  private void SetUV(VertexHelper vh, Vector2 vertRange, Vector2 UV)
  {
    Vector2 zero = Vector2.zero;
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vertex.uv0 = (Vector4) UV;
      vh.SetUIVertex(vertex, x + index);
    }
  }

  private void CorrectUV(VertexHelper vh, Vector2 vertRange, Vector2 offset, float scale = 1f)
  {
    Vector2 zero = Vector2.zero;
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vertex.position -= (Vector3) offset;
      Debug.Log((object) vertex.position);
      vh.SetUIVertex(vertex, x + index);
    }
  }

  private Vector2 ApplyOffsetToVertices(VertexHelper vh, Vector2 vertRange, Vector3 offset)
  {
    Vector2 zero = Vector2.zero with
    {
      x = (float) vh.currentVertCount
    };
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vertex.position += offset;
      vh.SetUIVertex(vertex, x + index);
    }
    zero.y = (float) vh.currentVertCount;
    return zero;
  }

  private Vector2 ApplyScaleToVertices(VertexHelper vh, Vector2 vertRange, float scale)
  {
    Vector2 zero = Vector2.zero with
    {
      x = (float) vh.currentVertCount
    };
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vertex.position -= (Vector3) (this.rtSize * 0.5f);
      vertex.position *= scale;
      vertex.position += (Vector3) (this.rtSize * this.rectTransform.pivot) * scale;
      vh.SetUIVertex(vertex, x + index);
    }
    zero.y = (float) vh.currentVertCount;
    return zero;
  }

  private void SetColorOfVertsRange(VertexHelper vh, Vector2 vertRange, Color c, bool fade)
  {
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    Color color = c;
    color.a *= fade ? 0.0f : 1f;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      vertex.color = (Color32) color;
      vh.SetUIVertex(vertex, x + index);
    }
  }

  private void SetColorGradientEffect(VertexHelper vh, Vector2 vertRange)
  {
    int num = (int) ((double) vertRange.y - (double) vertRange.x);
    int x = (int) vertRange.x;
    for (int index = 0; index < num; ++index)
    {
      UIVertex vertex = new UIVertex();
      vh.PopulateUIVertex(ref vertex, x + index);
      Color color1 = (Color) vertex.color;
      if (this.gradientOverride)
        color1 = Color.white;
      Color color2;
      if (this.gradientType == AdvancedUICircle.GradientType.horizontal)
        color2 = color1 * this.gradient.Evaluate(vertex.uv0.x);
      else if (this.gradientType == AdvancedUICircle.GradientType.vertical)
      {
        color2 = color1 * this.gradient.Evaluate(vertex.uv0.y);
      }
      else
      {
        float time = (float) (1.0 - (double) ((Vector2) vertex.uv0 - this.rectTransform.pivot).magnitude * 2.0);
        color2 = color1 * this.gradient.Evaluate(time);
      }
      vertex.color = (Color32) color2;
      vh.SetUIVertex(vertex, x + index);
    }
  }

  public enum GradientType
  {
    none,
    vertical,
    horizontal,
    radial,
  }

  public enum CornerType
  {
    Uniform,
    Free,
    Circle,
  }
}
