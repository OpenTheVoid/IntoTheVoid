// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIGradient
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
[RequireComponent(typeof (Image))]
[AddComponentMenu("Hex UI/Effects/UI Gradient")]
public class UIGradient : BaseMeshEffect
{
  [SerializeField]
  private UIGradient.Type _gradientType;
  [SerializeField]
  private UIGradient.Blend _blendMode = UIGradient.Blend.Multiply;
  [SerializeField]
  private bool _modifyVertices = true;
  [SerializeField]
  [Range(-1f, 1f)]
  private float _offset;
  [SerializeField]
  [Range(0.1f, 10f)]
  private float _zoom = 1f;
  [SerializeField]
  private Gradient _effectGradient = new Gradient()
  {
    colorKeys = new GradientColorKey[2]
    {
      new GradientColorKey(Color.black, 0.0f),
      new GradientColorKey(Color.white, 1f)
    }
  };

  public UIGradient.Blend BlendMode
  {
    get => this._blendMode;
    set
    {
      this._blendMode = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public Gradient EffectGradient
  {
    get => this._effectGradient;
    set
    {
      this._effectGradient = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public UIGradient.Type GradientType
  {
    get => this._gradientType;
    set
    {
      this._gradientType = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public bool ModifyVertices
  {
    get => this._modifyVertices;
    set
    {
      this._modifyVertices = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public float Offset
  {
    get => this._offset;
    set
    {
      this._offset = Mathf.Clamp(value, -1f, 1f);
      this.graphic.SetVerticesDirty();
    }
  }

  public float Zoom
  {
    get => this._zoom;
    set
    {
      this._zoom = Mathf.Clamp(value, 0.1f, 10f);
      this.graphic.SetVerticesDirty();
    }
  }

  public override void ModifyMesh(VertexHelper helper)
  {
    if (!this.IsActive() || helper.currentVertCount == 0)
      return;
    List<UIVertex> uiVertexList = new List<UIVertex>();
    helper.GetUIVertexStream(uiVertexList);
    int count = uiVertexList.Count;
    switch (this.GradientType)
    {
      case UIGradient.Type.Horizontal:
      case UIGradient.Type.Vertical:
        Rect bounds1 = this.GetBounds(uiVertexList);
        float num1 = bounds1.xMin;
        float num2 = bounds1.width;
        Func<UIVertex, float> func = (Func<UIVertex, float>) (v => v.position.x);
        if (this.GradientType == UIGradient.Type.Vertical)
        {
          num1 = bounds1.yMin;
          num2 = bounds1.height;
          func = (Func<UIVertex, float>) (v => v.position.y);
        }
        float num3 = (double) num2 == 0.0 ? 0.0f : 1f / num2 / this.Zoom;
        float zoomOffset = (float) ((1.0 - 1.0 / (double) this.Zoom) * 0.5);
        float num4 = this.Offset * (1f - zoomOffset) - zoomOffset;
        if (this.ModifyVertices)
          this.SplitTrianglesAtGradientStops(uiVertexList, bounds1, zoomOffset, helper);
        UIVertex vertex1 = new UIVertex();
        for (int i = 0; i < helper.currentVertCount; ++i)
        {
          helper.PopulateUIVertex(ref vertex1, i);
          vertex1.color = (Color32) this.BlendColor((Color) vertex1.color, this.EffectGradient.Evaluate((func(vertex1) - num1) * num3 - num4));
          helper.SetUIVertex(vertex1, i);
        }
        break;
      case UIGradient.Type.Diamond:
        Rect bounds2 = this.GetBounds(uiVertexList);
        float num5 = (double) bounds2.height == 0.0 ? 0.0f : 1f / bounds2.height / this.Zoom;
        Vector3 b = (Vector3.right + Vector3.up) * (bounds2.center.y / 2f) + Vector3.forward * uiVertexList[0].position.z;
        if (this.ModifyVertices)
        {
          helper.Clear();
          for (int index = 0; index < count; ++index)
            helper.AddVert(uiVertexList[index]);
          helper.AddVert(new UIVertex()
          {
            position = b,
            normal = uiVertexList[0].normal,
            uv0 = (Vector4) new Vector2(0.5f, 0.5f),
            color = (Color32) Color.white
          });
          for (int idx1 = 1; idx1 < count; ++idx1)
            helper.AddTriangle(idx1 - 1, idx1, count);
          helper.AddTriangle(0, count - 1, count);
        }
        UIVertex vertex2 = new UIVertex();
        for (int i = 0; i < helper.currentVertCount; ++i)
        {
          helper.PopulateUIVertex(ref vertex2, i);
          vertex2.color = (Color32) this.BlendColor((Color) vertex2.color, this.EffectGradient.Evaluate(Vector3.Distance(vertex2.position, b) * num5 - this.Offset));
          helper.SetUIVertex(vertex2, i);
        }
        break;
    }
  }

  private Rect GetBounds(List<UIVertex> vertices)
  {
    float x1 = vertices[0].position.x;
    float num1 = x1;
    float y1 = vertices[0].position.y;
    float num2 = y1;
    for (int index = vertices.Count - 1; index >= 1; --index)
    {
      float x2 = vertices[index].position.x;
      float y2 = vertices[index].position.y;
      if ((double) x2 > (double) num1)
        num1 = x2;
      else if ((double) x2 < (double) x1)
        x1 = x2;
      if ((double) y2 > (double) num2)
        num2 = y2;
      else if ((double) y2 < (double) y1)
        y1 = y2;
    }
    return new Rect(x1, y1, num1 - x1, num2 - y1);
  }

  private void SplitTrianglesAtGradientStops(
    List<UIVertex> _vertexList,
    Rect bounds,
    float zoomOffset,
    VertexHelper helper)
  {
    List<float> stops = this.FindStops(zoomOffset, bounds);
    if (stops.Count <= 0)
      return;
    helper.Clear();
    int count = _vertexList.Count;
    for (int index1 = 0; index1 < count; index1 += 3)
    {
      float[] positions = this.GetPositions(_vertexList, index1);
      List<int> intList = new List<int>(3);
      List<UIVertex> uiVertexList1 = new List<UIVertex>(3);
      List<UIVertex> uiVertexList2 = new List<UIVertex>(2);
      for (int index2 = 0; index2 < stops.Count; ++index2)
      {
        int currentVertCount1 = helper.currentVertCount;
        bool flag1 = uiVertexList2.Count > 0;
        bool flag2 = false;
        for (int index3 = 0; index3 < 3; ++index3)
        {
          if (!intList.Contains(index3) && (double) positions[index3] < (double) stops[index2])
          {
            int index4 = (index3 + 1) % 3;
            UIVertex vertex = _vertexList[index3 + index1];
            if ((double) positions[index4] > (double) stops[index2])
            {
              intList.Insert(0, index3);
              uiVertexList1.Insert(0, vertex);
              flag2 = true;
            }
            else
            {
              intList.Add(index3);
              uiVertexList1.Add(vertex);
            }
          }
        }
        if (intList.Count != 0)
        {
          if (intList.Count != 3)
          {
            foreach (UIVertex v in uiVertexList1)
              helper.AddVert(v);
            uiVertexList2.Clear();
            foreach (int num in intList)
            {
              int index5 = (num + 1) % 3;
              if ((double) positions[index5] < (double) stops[index2])
                index5 = (index5 + 1) % 3;
              uiVertexList2.Add(this.CreateSplitVertex(_vertexList[num + index1], _vertexList[index5 + index1], stops[index2]));
            }
            if (uiVertexList2.Count == 1)
            {
              int num = (intList[0] + 2) % 3;
              uiVertexList2.Add(this.CreateSplitVertex(_vertexList[intList[0] + index1], _vertexList[num + index1], stops[index2]));
            }
            foreach (UIVertex v in uiVertexList2)
              helper.AddVert(v);
            if (flag1)
            {
              helper.AddTriangle(currentVertCount1 - 2, currentVertCount1, currentVertCount1 + 1);
              helper.AddTriangle(currentVertCount1 - 2, currentVertCount1 + 1, currentVertCount1 - 1);
              if (uiVertexList1.Count > 0)
              {
                if (flag2)
                  helper.AddTriangle(currentVertCount1 - 2, currentVertCount1 + 3, currentVertCount1);
                else
                  helper.AddTriangle(currentVertCount1 + 1, currentVertCount1 + 3, currentVertCount1 - 1);
              }
            }
            else
            {
              int currentVertCount2 = helper.currentVertCount;
              helper.AddTriangle(currentVertCount1, currentVertCount2 - 2, currentVertCount2 - 1);
              if (uiVertexList1.Count > 1)
                helper.AddTriangle(currentVertCount1, currentVertCount2 - 1, currentVertCount1 + 1);
            }
            uiVertexList1.Clear();
          }
          else
            break;
        }
      }
      if (uiVertexList2.Count > 0)
      {
        if (uiVertexList1.Count == 0)
        {
          for (int index6 = 0; index6 < 3; ++index6)
          {
            if (!intList.Contains(index6) && (double) positions[index6] > (double) stops[stops.Count - 1])
            {
              int index7 = (index6 + 1) % 3;
              UIVertex vertex = _vertexList[index6 + index1];
              if ((double) positions[index7] > (double) stops[stops.Count - 1])
                uiVertexList1.Insert(0, vertex);
              else
                uiVertexList1.Add(vertex);
            }
          }
        }
        foreach (UIVertex v in uiVertexList1)
          helper.AddVert(v);
        int currentVertCount = helper.currentVertCount;
        if (uiVertexList1.Count > 1)
        {
          helper.AddTriangle(currentVertCount - 4, currentVertCount - 2, currentVertCount - 1);
          helper.AddTriangle(currentVertCount - 4, currentVertCount - 1, currentVertCount - 3);
        }
        else if (uiVertexList1.Count > 0)
          helper.AddTriangle(currentVertCount - 3, currentVertCount - 1, currentVertCount - 2);
      }
      else
      {
        helper.AddVert(_vertexList[index1]);
        helper.AddVert(_vertexList[index1 + 1]);
        helper.AddVert(_vertexList[index1 + 2]);
        int currentVertCount = helper.currentVertCount;
        helper.AddTriangle(currentVertCount - 3, currentVertCount - 2, currentVertCount - 1);
      }
    }
  }

  private float[] GetPositions(List<UIVertex> _vertexList, int index)
  {
    float[] positions = new float[3];
    if (this.GradientType == UIGradient.Type.Horizontal)
    {
      positions[0] = _vertexList[index].position.x;
      positions[1] = _vertexList[index + 1].position.x;
      positions[2] = _vertexList[index + 2].position.x;
    }
    else
    {
      positions[0] = _vertexList[index].position.y;
      positions[1] = _vertexList[index + 1].position.y;
      positions[2] = _vertexList[index + 2].position.y;
    }
    return positions;
  }

  private List<float> FindStops(float zoomOffset, Rect bounds)
  {
    List<float> stops = new List<float>();
    float num1 = this.Offset * (1f - zoomOffset);
    float num2 = zoomOffset - num1;
    float num3 = 1f - zoomOffset - num1;
    foreach (GradientColorKey colorKey in this.EffectGradient.colorKeys)
    {
      if ((double) colorKey.time < (double) num3)
      {
        if ((double) colorKey.time > (double) num2)
          stops.Add((colorKey.time - num2) * this.Zoom);
      }
      else
        break;
    }
    foreach (GradientAlphaKey alphaKey in this.EffectGradient.alphaKeys)
    {
      if ((double) alphaKey.time < (double) num3)
      {
        if ((double) alphaKey.time > (double) num2)
          stops.Add((alphaKey.time - num2) * this.Zoom);
      }
      else
        break;
    }
    float num4 = bounds.xMin;
    float num5 = bounds.width;
    if (this.GradientType == UIGradient.Type.Vertical)
    {
      num4 = bounds.yMin;
      num5 = bounds.height;
    }
    stops.Sort();
    for (int index = 0; index < stops.Count; ++index)
    {
      stops[index] = stops[index] * num5 + num4;
      if (index > 0 && (double) Math.Abs(stops[index] - stops[index - 1]) < 2.0)
      {
        stops.RemoveAt(index);
        --index;
      }
    }
    return stops;
  }

  private UIVertex CreateSplitVertex(UIVertex vertex1, UIVertex vertex2, float stop)
  {
    if (this.GradientType == UIGradient.Type.Horizontal)
    {
      double num1 = (double) vertex1.position.x - (double) stop;
      float num2 = vertex1.position.x - vertex2.position.x;
      float num3 = vertex1.position.y - vertex2.position.y;
      float num4 = vertex1.uv0.x - vertex2.uv0.x;
      float num5 = vertex1.uv0.y - vertex2.uv0.y;
      double num6 = (double) num2;
      float num7 = (float) (num1 / num6);
      float y = vertex1.position.y - num3 * num7;
      return new UIVertex()
      {
        position = new Vector3(stop, y, vertex1.position.z),
        normal = vertex1.normal,
        uv0 = (Vector4) new Vector2(vertex1.uv0.x - num4 * num7, vertex1.uv0.y - num5 * num7),
        color = (Color32) Color.white
      };
    }
    double num8 = (double) vertex1.position.y - (double) stop;
    float num9 = vertex1.position.y - vertex2.position.y;
    float num10 = vertex1.position.x - vertex2.position.x;
    float num11 = vertex1.uv0.x - vertex2.uv0.x;
    float num12 = vertex1.uv0.y - vertex2.uv0.y;
    double num13 = (double) num9;
    float num14 = (float) (num8 / num13);
    float x = vertex1.position.x - num10 * num14;
    return new UIVertex()
    {
      position = new Vector3(x, stop, vertex1.position.z),
      normal = vertex1.normal,
      uv0 = (Vector4) new Vector2(vertex1.uv0.x - num11 * num14, vertex1.uv0.y - num12 * num14),
      color = (Color32) Color.white
    };
  }

  private Color BlendColor(Color colorA, Color colorB)
  {
    switch (this.BlendMode)
    {
      case UIGradient.Blend.Add:
        return colorA + colorB;
      case UIGradient.Blend.Multiply:
        return colorA * colorB;
      default:
        return colorB;
    }
  }

  public enum Type
  {
    Horizontal,
    Vertical,
    Diamond,
  }

  public enum Blend
  {
    Override,
    Add,
    Multiply,
  }
}
