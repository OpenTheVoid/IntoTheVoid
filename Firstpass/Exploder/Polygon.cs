// Decompiled with JetBrains decompiler
// Type: Exploder.Polygon
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using PrimitivesPro.ThirdParty.P2T;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

public class Polygon
{
  public Vector2[] Points;
  public readonly float Area;
  public Vector2 Min;
  public Vector2 Max;
  private readonly List<Polygon> holes;

  public Polygon(Vector2[] pnts)
  {
    this.Points = pnts;
    this.Area = this.GetArea();
    this.holes = new List<Polygon>();
  }

  public float GetArea()
  {
    this.Min.x = float.MaxValue;
    this.Min.y = float.MaxValue;
    this.Max.x = float.MinValue;
    this.Max.y = float.MinValue;
    int length = this.Points.Length;
    float num = 0.0f;
    int index1 = length - 1;
    for (int index2 = 0; index2 < length; index1 = index2++)
    {
      Vector2 point1 = this.Points[index1];
      Vector2 point2 = this.Points[index2];
      num += (float) ((double) point1.x * (double) point2.y - (double) point2.x * (double) point1.y);
      if ((double) point1.x < (double) this.Min.x)
        this.Min.x = point1.x;
      if ((double) point1.y < (double) this.Min.y)
        this.Min.y = point1.y;
      if ((double) point1.x > (double) this.Max.x)
        this.Max.x = point1.x;
      if ((double) point1.y > (double) this.Max.y)
        this.Max.y = point1.y;
    }
    return num * 0.5f;
  }

  public bool IsPointInside(Vector3 p)
  {
    int length = this.Points.Length;
    Vector2 vector2 = this.Points[length - 1];
    bool flag1 = (double) vector2.y >= (double) p.y;
    Vector2 zero = Vector2.zero;
    bool flag2 = false;
    for (int index = 0; index < length; ++index)
    {
      Vector2 point = this.Points[index];
      bool flag3 = (double) point.y >= (double) p.y;
      if (flag1 != flag3 && ((double) point.y - (double) p.y) * ((double) vector2.x - (double) point.x) >= ((double) point.x - (double) p.x) * ((double) vector2.y - (double) point.y) == flag3)
        flag2 = !flag2;
      flag1 = flag3;
      vector2 = point;
    }
    return flag2;
  }

  public bool IsPolygonInside(Polygon polygon)
  {
    return (double) this.Area > (double) polygon.Area && this.IsPointInside((Vector3) polygon.Points[0]);
  }

  public void AddHole(Polygon polygon) => this.holes.Add(polygon);

  public bool Triangulate(Array<int> indicesArray)
  {
    if (this.holes.Count == 0)
    {
      indicesArray.Initialize(this.Points.Length * 3);
      int length = this.Points.Length;
      if (length < 3)
        return true;
      int[] V = new int[length];
      if ((double) this.Area > 0.0)
      {
        for (int index = 0; index < length; ++index)
          V[index] = index;
      }
      else
      {
        for (int index = 0; index < length; ++index)
          V[index] = length - 1 - index;
      }
      int n = length;
      int num1 = 2 * n;
      int num2 = 0;
      int v = n - 1;
      while (n > 2)
      {
        if (num1-- <= 0)
          return true;
        int u = v;
        if (n <= u)
          u = 0;
        v = u + 1;
        if (n <= v)
          v = 0;
        int w = v + 1;
        if (n <= w)
          w = 0;
        if (this.Snip(u, v, w, n, V))
        {
          int data1 = V[u];
          int data2 = V[v];
          int data3 = V[w];
          indicesArray.Add(data1);
          indicesArray.Add(data2);
          indicesArray.Add(data3);
          ++num2;
          int index1 = v;
          for (int index2 = v + 1; index2 < n; ++index2)
          {
            V[index1] = V[index2];
            ++index1;
          }
          --n;
          num1 = 2 * n;
        }
      }
      indicesArray.Reverse();
      return true;
    }
    List<PolygonPoint> polygonPointList1 = new List<PolygonPoint>(this.Points.Length);
    foreach (Vector2 point in this.Points)
      polygonPointList1.Add(new PolygonPoint((double) point.x, (double) point.y));
    PrimitivesPro.ThirdParty.P2T.Polygon polygon = new PrimitivesPro.ThirdParty.P2T.Polygon((IList<PolygonPoint>) polygonPointList1);
    foreach (Polygon hole in this.holes)
    {
      List<PolygonPoint> polygonPointList2 = new List<PolygonPoint>(hole.Points.Length);
      foreach (Vector2 point in hole.Points)
        polygonPointList2.Add(new PolygonPoint((double) point.x, (double) point.y));
      polygon.AddHole(new PrimitivesPro.ThirdParty.P2T.Polygon((IList<PolygonPoint>) polygonPointList2));
    }
    try
    {
      PrimitivesPro.ThirdParty.P2T.P2T.Triangulate(polygon);
    }
    catch (Exception ex)
    {
      return false;
    }
    int count = polygon.Triangles.Count;
    indicesArray.Initialize(count * 3);
    this.Points = new Vector2[count * 3];
    int data = 0;
    this.Min.x = float.MaxValue;
    this.Min.y = float.MaxValue;
    this.Max.x = float.MinValue;
    this.Max.y = float.MinValue;
    for (int index3 = 0; index3 < count; ++index3)
    {
      indicesArray.Add(data);
      indicesArray.Add(data + 1);
      indicesArray.Add(data + 2);
      this.Points[data + 2].x = (float) ((Point2D) polygon.Triangles[index3].Points._0).X;
      this.Points[data + 2].y = (float) ((Point2D) polygon.Triangles[index3].Points._0).Y;
      this.Points[data + 1].x = (float) ((Point2D) polygon.Triangles[index3].Points._1).X;
      this.Points[data + 1].y = (float) ((Point2D) polygon.Triangles[index3].Points._1).Y;
      this.Points[data].x = (float) ((Point2D) polygon.Triangles[index3].Points._2).X;
      this.Points[data].y = (float) ((Point2D) polygon.Triangles[index3].Points._2).Y;
      for (int index4 = 0; index4 < 3; ++index4)
      {
        if ((double) this.Points[data + index4].x < (double) this.Min.x)
          this.Min.x = this.Points[data + index4].x;
        if ((double) this.Points[data + index4].y < (double) this.Min.y)
          this.Min.y = this.Points[data + index4].y;
        if ((double) this.Points[data + index4].x > (double) this.Max.x)
          this.Max.x = this.Points[data + index4].x;
        if ((double) this.Points[data + index4].y > (double) this.Max.y)
          this.Max.y = this.Points[data + index4].y;
      }
      data += 3;
    }
    return true;
  }

  private bool Snip(int u, int v, int w, int n, int[] V)
  {
    Vector2 point1 = this.Points[V[u]];
    Vector2 point2 = this.Points[V[v]];
    Vector2 point3 = this.Points[V[w]];
    if ((double) Mathf.Epsilon > ((double) point2.x - (double) point1.x) * ((double) point3.y - (double) point1.y) - ((double) point2.y - (double) point1.y) * ((double) point3.x - (double) point1.x))
      return false;
    for (int index = 0; index < n; ++index)
    {
      if (index != u && index != v && index != w)
      {
        Vector2 point4 = this.Points[V[index]];
        float num1 = point3.x - point2.x;
        float num2 = point3.y - point2.y;
        float num3 = point1.x - point3.x;
        float num4 = point1.y - point3.y;
        float num5 = point2.x - point1.x;
        float num6 = point2.y - point1.y;
        float num7 = point4.x - point1.x;
        float num8 = point4.y - point1.y;
        float num9 = point4.x - point2.x;
        float num10 = point4.y - point2.y;
        float num11 = point4.x - point3.x;
        float num12 = point4.y - point3.y;
        double num13 = (double) num1 * (double) num10 - (double) num2 * (double) num9;
        float num14 = (float) ((double) num5 * (double) num8 - (double) num6 * (double) num7);
        float num15 = (float) ((double) num3 * (double) num12 - (double) num4 * (double) num11);
        if ((num13 < 0.0 || (double) num15 < 0.0 ? 0 : ((double) num14 >= 0.0 ? 1 : 0)) != 0)
          return false;
      }
    }
    return true;
  }

  private bool InsideTriangle(Vector2 A, Vector2 B, Vector2 C, Vector2 P)
  {
    double num1 = (double) C.x - (double) B.x;
    float num2 = C.y - B.y;
    float num3 = A.x - C.x;
    float num4 = A.y - C.y;
    float num5 = B.x - A.x;
    float num6 = B.y - A.y;
    float num7 = P.x - A.x;
    float num8 = P.y - A.y;
    float num9 = P.x - B.x;
    float num10 = P.y - B.y;
    float num11 = P.x - C.x;
    float num12 = P.y - C.y;
    double num13 = (double) num10;
    double num14 = num1 * num13 - (double) num2 * (double) num9;
    float num15 = (float) ((double) num5 * (double) num8 - (double) num6 * (double) num7);
    float num16 = (float) ((double) num3 * (double) num12 - (double) num4 * (double) num11);
    return num14 >= 0.0 && (double) num16 >= 0.0 && (double) num15 >= 0.0;
  }
}
