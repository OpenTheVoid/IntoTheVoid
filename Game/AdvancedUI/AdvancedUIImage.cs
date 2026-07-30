// Decompiled with JetBrains decompiler
// Type: AdvancedUI.AdvancedUIImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace AdvancedUI;

[AddComponentMenu("UI/AdvancedUIImage")]
public class AdvancedUIImage : Image
{
  [Header("Fill")]
  public bool fill = true;
  public AdvancedUIImage.GradientType gradientType;
  public Gradient gradient;
  public bool gradientOverride;
  [Header("Corner")]
  public AdvancedUIImage.CornerType cornerType;
  public float cornerRadius;
  public int cornerResolution = 5;
  public float LT;
  public float RT;
  public float RB;
  public float LB;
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
  public bool borderSoft;
  public Color borderColor = Color.black;
  public bool borderColorOveride;
  public bool AABorder = true;
  public float AABorderPixel = 1f;
  private Vector2 rtSize;
  private UIVertex vert;
  private Vector2 startEndEdge = Vector2.zero;
  private Vector2 startEndBorderIn = Vector2.zero;
  private Vector2 startEnd_ShadowEdge = Vector2.zero;
  private Vector2 startEnd_ShadowBorderIn = Vector2.zero;
  private int resolutionLimit = 20;
  private bool debugsToggle;
  private Vector3 centerPosDebug;

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    if (this.type != Image.Type.Simple)
    {
      this.type = Image.Type.Simple;
      Debug.Log((object) "Custom Image does not support sliced, tiled or filled. To use filled you can create parent gameObject as a mask with standard Unity Image component and mask component");
    }
    vh.Clear();
    this.rtSize = this.rectTransform.rect.size;
    Rect rect = this.rectTransform.rect;
    if (this.cornerResolution > this.resolutionLimit)
      this.cornerResolution = this.resolutionLimit;
    float num1 = this.cornerRadius;
    if (this.cornerType == AdvancedUIImage.CornerType.Circle)
    {
      num1 = this.rtSize.x * 0.5f;
      if ((double) this.rtSize.y < (double) this.rtSize.x)
        num1 = this.rtSize.y * 0.5f;
      this.LT = num1;
      this.RT = num1;
      this.RB = num1;
      this.LB = num1;
    }
    if ((double) num1 > (double) this.rtSize.x * 0.5)
      num1 = this.rtSize.x * 0.5f;
    if ((double) num1 > (double) this.rtSize.y * 0.5)
      num1 = this.rtSize.y * 0.5f;
    if ((double) this.borderWidth < 0.0)
      this.borderWidth = 0.0f;
    if ((double) this.dropShadowFade < 0.0)
      this.dropShadowFade = 0.0f;
    if ((double) this.outerGlow < 0.0)
      this.outerGlow = 0.0f;
    if ((double) num1 < 0.0)
      num1 = 0.0f;
    if ((double) this.LT < 0.0)
      this.LT = 0.0f;
    if ((double) this.RT < 0.0)
      this.RT = 0.0f;
    if ((double) this.RB < 0.0)
      this.RB = 0.0f;
    if ((double) this.LB < 0.0)
      this.LB = 0.0f;
    double borderWidth = (double) this.borderWidth;
    if (this.cornerType == AdvancedUIImage.CornerType.Uniform)
    {
      this.LT = num1;
      this.RT = num1;
      this.RB = num1;
      this.LB = num1;
    }
    if (this.cornerResolution <= 0)
      this.cornerResolution = 1;
    Vector2 vector2_1 = new Vector2(0.0f, this.rtSize.y);
    Vector2 vector2_2 = new Vector2(this.rtSize.x, this.rtSize.y);
    Vector2 vector2_3 = new Vector2(this.rtSize.x, 0.0f);
    Vector2 vector2_4 = new Vector2(0.0f, 0.0f);
    List<Vector2> vector2List1 = new List<Vector2>();
    List<Vector2> vector2List2 = new List<Vector2>();
    Vector2 vector2_5 = new Vector2(0.0f, this.rtSize.y - this.LT);
    Vector2 vector2_6 = new Vector2(this.LT, this.rtSize.y);
    Vector2 vector2_7 = new Vector2(this.rtSize.x - this.RT, this.rtSize.y);
    Vector2 vector2_8 = new Vector2(this.rtSize.x, this.rtSize.y - this.RT);
    Vector2 vector2_9 = new Vector2(this.rtSize.x, this.RB);
    Vector2 vector2_10 = new Vector2(this.rtSize.x - this.RB, 0.0f);
    Vector2 vector2_11 = new Vector2(this.LB, 0.0f);
    Vector2 vector2_12 = new Vector2(0.0f, this.LB);
    Vector2 vector2_13 = new Vector2(vector2_6.x, vector2_5.y);
    Vector2 vector2_14 = new Vector2(vector2_7.x, vector2_8.y);
    Vector2 vector2_15 = new Vector2(vector2_10.x, vector2_9.y);
    Vector2 vector2_16 = new Vector2(vector2_11.x, vector2_12.y);
    Vector2 centerVert = new Vector2((float) (((double) vector2_13.x + (double) vector2_14.x + (double) vector2_15.x + (double) vector2_16.x) / 4.0), (float) (((double) vector2_13.y + (double) vector2_14.y + (double) vector2_15.y + (double) vector2_16.y) / 4.0));
    this.DrawCircle(vh, vector2_5 - this.rtSize * 0.5f, 4f, Color.red);
    this.DrawCircle(vh, vector2_6 - this.rtSize * this.rectTransform.pivot, 4f, Color.blue);
    this.DrawCircle(vh, vector2_13 - this.rtSize * this.rectTransform.pivot, 4f, Color.green);
    float num2 = 90f / (float) this.cornerResolution;
    vector2List1.Add(vector2_5);
    Vector2 vector2_17;
    if ((double) this.LT > 0.0)
    {
      List<Vector2> vector2List3 = vector2List2;
      vector2_17 = vector2_5 - vector2_13;
      Vector2 normalized1 = vector2_17.normalized;
      vector2List3.Add(normalized1);
      for (int index = 1; index < this.cornerResolution; ++index)
      {
        Vector2 normalized2 = (vector2_5 - vector2_13).normalized;
        Vector2 vector2_18 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num2 * (float) -index) * (Vector3) normalized2);
        vector2List2.Add(vector2_18);
        this.DrawCircle(vh, vector2_13 + vector2_18 * this.LT - this.rtSize * this.rectTransform.pivot, 2f, Color.cyan);
        vector2List1.Add(vector2_13 + vector2_18 * this.LT);
      }
      vector2List1.Add(vector2_6);
      List<Vector2> vector2List4 = vector2List2;
      vector2_17 = vector2_6 - vector2_13;
      Vector2 normalized3 = vector2_17.normalized;
      vector2List4.Add(normalized3);
    }
    else
    {
      List<Vector2> vector2List5 = vector2List2;
      vector2_17 = vector2_5 - centerVert;
      Vector2 normalized = vector2_17.normalized;
      vector2List5.Add(normalized);
    }
    this.DrawCircle(vh, vector2_7 - this.rtSize * this.rectTransform.pivot, 4f, Color.red);
    this.DrawCircle(vh, vector2_8 - this.rtSize * this.rectTransform.pivot, 4f, Color.blue);
    this.DrawCircle(vh, vector2_14 - this.rtSize * this.rectTransform.pivot, 4f, Color.green);
    vector2List1.Add(vector2_7);
    if ((double) this.RT > 0.0)
    {
      List<Vector2> vector2List6 = vector2List2;
      vector2_17 = vector2_7 - vector2_14;
      Vector2 normalized4 = vector2_17.normalized;
      vector2List6.Add(normalized4);
      for (int index = 1; index < this.cornerResolution; ++index)
      {
        Vector2 normalized5 = (vector2_7 - vector2_14).normalized;
        Vector2 vector2_19 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num2 * (float) -index) * (Vector3) normalized5);
        vector2List2.Add(vector2_19);
        this.DrawCircle(vh, vector2_14 + vector2_19 * this.RT - this.rtSize * this.rectTransform.pivot, 2f, Color.cyan);
        vector2List1.Add(vector2_14 + vector2_19 * this.RT);
      }
      vector2List1.Add(vector2_8);
      List<Vector2> vector2List7 = vector2List2;
      vector2_17 = vector2_8 - vector2_14;
      Vector2 normalized6 = vector2_17.normalized;
      vector2List7.Add(normalized6);
    }
    else
    {
      List<Vector2> vector2List8 = vector2List2;
      vector2_17 = vector2_7 - centerVert;
      Vector2 normalized = vector2_17.normalized;
      vector2List8.Add(normalized);
    }
    this.DrawCircle(vh, vector2_9 - this.rtSize * this.rectTransform.pivot, 4f, Color.red);
    this.DrawCircle(vh, vector2_10 - this.rtSize * this.rectTransform.pivot, 4f, Color.blue);
    this.DrawCircle(vh, vector2_15 - this.rtSize * this.rectTransform.pivot, 4f, Color.green);
    vector2List1.Add(vector2_9);
    if ((double) this.RB > 0.0)
    {
      List<Vector2> vector2List9 = vector2List2;
      vector2_17 = vector2_9 - vector2_15;
      Vector2 normalized7 = vector2_17.normalized;
      vector2List9.Add(normalized7);
      for (int index = 1; index < this.cornerResolution; ++index)
      {
        Vector2 normalized8 = (vector2_9 - vector2_15).normalized;
        Vector2 vector2_20 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num2 * (float) -index) * (Vector3) normalized8);
        vector2List2.Add(vector2_20);
        this.DrawCircle(vh, vector2_15 + vector2_20 * this.RB - this.rtSize * this.rectTransform.pivot, 2f, Color.cyan);
        vector2List1.Add(vector2_15 + vector2_20 * this.RB);
      }
      vector2List1.Add(vector2_10);
      List<Vector2> vector2List10 = vector2List2;
      vector2_17 = vector2_10 - vector2_15;
      Vector2 normalized9 = vector2_17.normalized;
      vector2List10.Add(normalized9);
    }
    else
    {
      List<Vector2> vector2List11 = vector2List2;
      vector2_17 = vector2_9 - centerVert;
      Vector2 normalized = vector2_17.normalized;
      vector2List11.Add(normalized);
    }
    this.DrawCircle(vh, vector2_11 - this.rtSize * this.rectTransform.pivot, 4f, Color.red);
    this.DrawCircle(vh, vector2_12 - this.rtSize * this.rectTransform.pivot, 4f, Color.blue);
    this.DrawCircle(vh, vector2_16 - this.rtSize * this.rectTransform.pivot, 4f, Color.green);
    vector2List1.Add(vector2_11);
    if ((double) this.LB > 0.0)
    {
      List<Vector2> vector2List12 = vector2List2;
      vector2_17 = vector2_11 - vector2_16;
      Vector2 normalized10 = vector2_17.normalized;
      vector2List12.Add(normalized10);
      for (int index = 1; index < this.cornerResolution; ++index)
      {
        Vector2 normalized11 = (vector2_11 - vector2_16).normalized;
        Vector2 vector2_21 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num2 * (float) -index) * (Vector3) normalized11);
        vector2List2.Add(vector2_21);
        this.DrawCircle(vh, vector2_16 + vector2_21 * this.LB - this.rtSize * this.rectTransform.pivot, 2f, Color.cyan);
        vector2List1.Add(vector2_16 + vector2_21 * this.LB);
      }
      vector2List1.Add(vector2_12);
      List<Vector2> vector2List13 = vector2List2;
      vector2_17 = vector2_12 - vector2_16;
      Vector2 normalized12 = vector2_17.normalized;
      vector2List13.Add(normalized12);
    }
    else
    {
      List<Vector2> vector2List14 = vector2List2;
      vector2_17 = vector2_11 - centerVert;
      Vector2 normalized = vector2_17.normalized;
      vector2List14.Add(normalized);
    }
    vector2List1.Add(vector2_5);
    if ((double) this.LT > 0.0)
    {
      List<Vector2> vector2List15 = vector2List2;
      vector2_17 = vector2_5 - vector2_13;
      Vector2 normalized = vector2_17.normalized;
      vector2List15.Add(normalized);
    }
    else
    {
      List<Vector2> vector2List16 = vector2List2;
      vector2_17 = vector2_5 - centerVert;
      Vector2 normalized = vector2_17.normalized;
      vector2List16.Add(normalized);
    }
    if ((double) this.dropShadow.magnitude > 0.0)
    {
      Vector2 center = this.FillToCenter(vh, vector2List1.ToArray(), centerVert, this.dropShadowColor);
      this.ApplyOffsetToVertices(vh, center, (Vector3) this.dropShadow);
      this.ApplyScaleToVertices(vh, center, this.dropShadowScale);
    }
    if ((double) this.dropShadowFade > 0.0)
    {
      Vector2 vertRange = this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), this.dropShadowFade, this.dropShadowColor, true);
      this.ApplyOffsetToVertices(vh, vertRange, (Vector3) this.dropShadow);
      this.ApplyScaleToVertices(vh, vertRange, this.dropShadowScale);
    }
    if (this.fill)
    {
      Vector2 center = this.FillToCenter(vh, vector2List1.ToArray(), centerVert, this.color);
      if (this.gradientType != AdvancedUIImage.GradientType.none)
        this.SetColorGradientEffect(vh, center);
      if ((double) this.borderWidth == 0.0 && this.AABorder)
      {
        Vector2 vertRange = this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), this.AABorderPixel * 0.5f, this.color, true);
        if (this.gradientType != AdvancedUIImage.GradientType.none)
          this.SetColorGradientEffect(vh, vertRange);
      }
    }
    if ((double) this.outerGlow > 0.0)
      this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), this.outerGlow, new Color(this.outerGlowColor.r, this.outerGlowColor.g, this.outerGlowColor.b, this.outerGlowColor.a * this.color.a), true);
    if ((double) this.innerGlow > 0.0)
      this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), -this.innerGlow, new Color(this.innerGlowColor.r, this.innerGlowColor.g, this.innerGlowColor.b, this.innerGlowColor.a * this.color.a), true);
    if ((double) this.borderWidth <= 0.0)
      return;
    this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), (float) (-(double) this.borderWidth * 0.5), this.borderColor);
    if (!this.AABorder)
      return;
    this.FromCenter(vh, vector2List1.ToArray(), vector2List2.ToArray(), this.AABorderPixel * 0.5f, this.borderColor, true);
    this.FromCenterOff(vh, vector2List1.ToArray(), this.borderWidth, vector2List2.ToArray(), this.AABorderPixel * 0.5f, this.borderColor, true);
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

  private Vector2 FillToCenter(
    VertexHelper vh,
    Vector2[] outsideVerts,
    Vector2 centerVert,
    Color c)
  {
    int currentVertCount1 = vh.currentVertCount;
    for (int index = 0; index < outsideVerts.Length; ++index)
      vh.AddVert(new UIVertex()
      {
        position = (Vector3) (outsideVerts[index] - this.rtSize * this.rectTransform.pivot),
        uv0 = (Vector4) (outsideVerts[index] / this.rtSize),
        color = (Color32) c
      });
    int currentVertCount2 = vh.currentVertCount;
    vh.AddVert(new UIVertex()
    {
      position = (Vector3) (centerVert - this.rtSize * this.rectTransform.pivot),
      uv0 = (Vector4) (centerVert / this.rtSize),
      color = (Color32) c
    });
    for (int index = 0; index < outsideVerts.Length - 1; ++index)
      vh.AddTriangle(currentVertCount1 + index, currentVertCount1 + index + 1, currentVertCount2);
    return new Vector2((float) currentVertCount1, (float) (currentVertCount2 + 1));
  }

  private Vector2 FromCenter(
    VertexHelper vh,
    Vector2[] outsideVerts,
    Vector2[] dirVerts,
    float thickness,
    Color c,
    bool alpha = false)
  {
    int currentVertCount1 = vh.currentVertCount;
    for (int index = 0; index < outsideVerts.Length; ++index)
      vh.AddVert(new UIVertex()
      {
        position = (Vector3) (outsideVerts[index] - this.rtSize * this.rectTransform.pivot),
        uv0 = (Vector4) (outsideVerts[index] / this.rtSize),
        color = (Color32) c
      });
    Vector2 zero = (Vector2) Vector3.zero;
    Vector2 vector2_1 = this.rtSize * (Vector2) new Vector3(0.5f, 0.5f);
    int currentVertCount2 = vh.currentVertCount;
    Color color = c;
    if (alpha)
      color.a = 0.0f;
    for (int index = 0; index < outsideVerts.Length; ++index)
    {
      UIVertex v = new UIVertex();
      if ((double) Mathf.Abs(thickness) <= (double) this.cornerRadius)
      {
        v.position = (Vector3) (outsideVerts[index] + dirVerts[index] * thickness - this.rtSize * this.rectTransform.pivot);
        v.uv0 = (Vector4) ((Vector2) (v.position + (Vector3) (this.rtSize * this.rectTransform.pivot)) / this.rtSize);
      }
      else
      {
        float num = this.cornerRadius;
        if ((double) num > (double) this.rtSize.x * 0.5)
          num = this.rtSize.x * 0.5f;
        if ((double) thickness < 0.0)
          num *= -1f;
        Vector2 vector2_2 = outsideVerts[index] + dirVerts[index] * num;
        Vector2 vector2_3 = vector2_2 - vector2_1;
        vector2_3 = vector2_3.normalized;
        v.position = (Vector3) (vector2_2 + vector2_3 * (thickness - num) - this.rtSize * this.rectTransform.pivot);
        v.uv0 = (Vector4) ((Vector2) (v.position + (Vector3) (this.rtSize * this.rectTransform.pivot)) / this.rtSize);
      }
      v.color = (Color32) color;
      vh.AddVert(v);
    }
    for (int index = 0; index < outsideVerts.Length - 1; ++index)
    {
      vh.AddTriangle(currentVertCount1 + index, currentVertCount1 + index + 1, currentVertCount2 + index);
      vh.AddTriangle(currentVertCount1 + index + 1, currentVertCount2 + index + 1, currentVertCount2 + index);
    }
    int currentVertCount3 = vh.currentVertCount;
    return new Vector2((float) currentVertCount1, (float) currentVertCount3);
  }

  private Vector2 FromCenterOff(
    VertexHelper vh,
    Vector2[] outsideVerts,
    float fromEdge,
    Vector2[] dirVerts,
    float thickness,
    Color c,
    bool alpha = false)
  {
    int currentVertCount1 = vh.currentVertCount;
    Vector2 vector2_1 = this.rtSize * (Vector2) new Vector3(0.5f, 0.5f);
    for (int index = 0; index < outsideVerts.Length; ++index)
    {
      UIVertex v = new UIVertex();
      if ((double) Mathf.Abs(this.borderWidth * 0.5f) < (double) this.cornerRadius)
      {
        v.position = (Vector3) (outsideVerts[index] + dirVerts[index] * (fromEdge * -0.5f) - this.rtSize * this.rectTransform.pivot);
        if (index == 0)
          this.centerPosDebug = v.position + (Vector3) (this.rtSize * this.rectTransform.pivot);
        v.uv0 = (Vector4) ((Vector2) (v.position + (Vector3) (this.rtSize * this.rectTransform.pivot)) / this.rtSize);
      }
      else
      {
        Vector2 vector2_2 = outsideVerts[index] + dirVerts[index] * -this.cornerRadius;
        Vector2 vector2_3 = vector2_2 - vector2_1;
        vector2_3 = vector2_3.normalized;
        v.position = (Vector3) (vector2_2 - vector2_3 * (fromEdge * 0.5f - this.cornerRadius) - this.rtSize * this.rectTransform.pivot);
        v.uv0 = (Vector4) ((Vector2) (v.position + (Vector3) (this.rtSize * this.rectTransform.pivot)) / this.rtSize);
        if (index == 0)
          this.centerPosDebug = v.position + (Vector3) (this.rtSize * this.rectTransform.pivot);
      }
      v.color = (Color32) c;
      vh.AddVert(v);
    }
    int currentVertCount2 = vh.currentVertCount;
    Color color = c;
    if (alpha)
      color.a = 0.0f;
    for (int index = 0; index < outsideVerts.Length; ++index)
    {
      UIVertex v = new UIVertex();
      if ((double) Mathf.Abs(this.borderWidth * 0.5f) < (double) this.cornerRadius)
      {
        v.position = (Vector3) (outsideVerts[index] + dirVerts[index] * (fromEdge * -0.5f) - dirVerts[index] * thickness - this.rtSize * this.rectTransform.pivot);
        v.uv0 = (Vector4) ((outsideVerts[index] + dirVerts[index] * thickness) / this.rtSize);
      }
      else
      {
        Vector2 vector2_4 = outsideVerts[index] + dirVerts[index] * -this.cornerRadius;
        Vector2 vector2_5 = vector2_4 - vector2_1;
        vector2_5 = vector2_5.normalized;
        v.position = (Vector3) (vector2_4 - vector2_5 * (fromEdge * 0.5f - this.cornerRadius + thickness) - this.rtSize * this.rectTransform.pivot);
        if (index == 0)
          this.centerPosDebug = v.position + (Vector3) (this.rtSize * this.rectTransform.pivot);
      }
      v.color = (Color32) color;
      vh.AddVert(v);
    }
    for (int index = 0; index < outsideVerts.Length - 1; ++index)
    {
      vh.AddTriangle(currentVertCount1 + index, currentVertCount1 + index + 1, currentVertCount2 + index);
      vh.AddTriangle(currentVertCount1 + index + 1, currentVertCount2 + index + 1, currentVertCount2 + index);
    }
    int currentVertCount3 = vh.currentVertCount;
    return new Vector2((float) currentVertCount1, (float) currentVertCount3);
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
      Color color2 = this.gradientType != AdvancedUIImage.GradientType.horizontal ? color1 * this.gradient.Evaluate(vertex.uv0.y) : color1 * this.gradient.Evaluate(vertex.uv0.x);
      vertex.color = (Color32) color2;
      vh.SetUIVertex(vertex, x + index);
    }
  }

  private void DrawCircle(VertexHelper vh, Vector2 pos, float diameter, Color c)
  {
    if (!this.debugsToggle)
      return;
    Vector2 vector2_1 = pos;
    Vector2 vector2_2 = Vector2.up * (diameter * 0.5f);
    this.vert.color = (Color32) c;
    this.vert.position = (Vector3) vector2_1;
    this.vert.color = (Color32) c;
    int currentVertCount1 = vh.currentVertCount;
    vh.AddVert(this.vert);
    int currentVertCount2 = vh.currentVertCount;
    int num1 = 36;
    float num2 = 360f / (float) num1;
    for (int index = 0; index < num1; ++index)
    {
      Vector2 vector2_3 = (Vector2) (Quaternion.Euler(0.0f, 0.0f, num2 * (float) index) * (Vector3) (Vector2.up * (diameter * 0.5f)));
      this.vert.position = (Vector3) (vector2_1 + vector2_3);
      this.vert.color = (Color32) c;
      vh.AddVert(this.vert);
    }
    for (int index = 0; index < num1; ++index)
    {
      if (index == num1 - 1)
        vh.AddTriangle(currentVertCount1, currentVertCount2, currentVertCount2 + index);
      else
        vh.AddTriangle(currentVertCount1, currentVertCount2 + index + 1, currentVertCount2 + index);
    }
  }

  public enum GradientType
  {
    none,
    vertical,
    horizontal,
  }

  public enum CornerType
  {
    Uniform,
    Free,
    Circle,
  }
}
