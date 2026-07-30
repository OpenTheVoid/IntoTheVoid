// Decompiled with JetBrains decompiler
// Type: ImageUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ImageUtil
{
  public static bool Contains(Vector2 p, List<Vector2> vertices)
  {
    int num = 0;
    int index = 0;
    for (int count = vertices.Count; index < count; ++index)
    {
      Vector2 vertex1 = vertices[index];
      Vector2 vertex2 = vertices[(index + 1) % count];
      if (((double) vertex1.y <= (double) p.y && (double) vertex2.y > (double) p.y || (double) vertex1.y > (double) p.y && (double) vertex2.y <= (double) p.y) && (double) p.x < (double) vertex1.x + ((double) p.y - (double) vertex1.y) / ((double) vertex2.y - (double) vertex1.y) * ((double) vertex2.x - (double) vertex1.x))
        ++num;
    }
    return (num & 1) == 1;
  }

  public static bool Between(float a, float X0, float X1)
  {
    float num1 = a - X0;
    float num2 = a - X1;
    return (double) num1 < 1E-08 && (double) num2 > -1E-08 || (double) num2 < 1E-06 && (double) num1 > -1E-08;
  }

  public static bool GetIntersection(
    Vector2 p1,
    Vector2 p2,
    Vector2 p3,
    Vector2 p4,
    out Vector2 interPoint)
  {
    interPoint = Vector2.zero;
    if ((double) Mathf.Abs(p1.x - p2.x) < 1E-06 && (double) Mathf.Abs(p3.x - p4.x) < 1E-06)
      return false;
    if ((double) Mathf.Abs(p1.x - p2.x) < 1E-06)
    {
      if (!ImageUtil.Between(p1.x, p3.x, p4.x))
        return false;
      double num1 = ((double) p4.y - (double) p3.y) / ((double) p4.x - (double) p3.x);
      float x = p1.x;
      double num2 = (double) x - (double) p3.x;
      float a = (float) (num1 * num2) + p3.y;
      if (!ImageUtil.Between(a, p1.y, p2.y))
        return false;
      interPoint.x = x;
      interPoint.y = a;
      return true;
    }
    if ((double) Mathf.Abs(p3.x - p4.x) < 1E-06)
    {
      if (!ImageUtil.Between(p3.x, p1.x, p2.x))
        return false;
      double num3 = ((double) p2.y - (double) p1.y) / ((double) p2.x - (double) p1.x);
      float x = p3.x;
      double num4 = (double) x - (double) p2.x;
      float a = (float) (num3 * num4) + p2.y;
      if (!ImageUtil.Between(a, p3.y, p4.y))
        return false;
      interPoint.x = x;
      interPoint.y = a;
      return true;
    }
    float num5 = (float) (((double) p2.y - (double) p1.y) / ((double) p2.x - (double) p1.x));
    float num6 = (float) (((double) p4.y - (double) p3.y) / ((double) p4.x - (double) p3.x));
    if ((double) Mathf.Abs(num5 - num6) < 1E-06)
      return false;
    float a1 = (float) (((double) p3.y - (double) p1.y - ((double) num6 * (double) p3.x - (double) num5 * (double) p1.x)) / ((double) num5 - (double) num6));
    float num7 = num5 * (a1 - p1.x) + p1.y;
    if (!ImageUtil.Between(a1, p1.x, p2.x) || !ImageUtil.Between(a1, p3.x, p4.x))
      return false;
    interPoint.x = a1;
    interPoint.y = num7;
    return true;
  }

  public static bool PolygonClip(
    List<Vector2> poly1,
    List<Vector2> poly2,
    out List<Vector2> interPoly)
  {
    interPoly = new List<Vector2>();
    if (poly1.Count < 3 || poly2.Count < 3)
      return false;
    for (int index1 = 0; index1 < poly1.Count; ++index1)
    {
      int index2 = (index1 + 1) % poly1.Count;
      for (int index3 = 0; index3 < poly2.Count; ++index3)
      {
        int index4 = (index3 + 1) % poly2.Count;
        Vector2 interPoint;
        if (ImageUtil.GetIntersection(poly1[index1], poly1[index2], poly2[index3], poly2[index4], out interPoint))
          interPoly.Add(interPoint);
      }
    }
    for (int index = 0; index < poly1.Count; ++index)
    {
      if (ImageUtil.Contains(poly1[index], poly2))
        interPoly.Add(poly1[index]);
    }
    for (int index = 0; index < poly2.Count; ++index)
    {
      if (ImageUtil.Contains(poly2[index], poly1))
        interPoly.Add(poly2[index]);
    }
    if (interPoly.Count <= 0)
      return false;
    interPoly = EdgeUtil.CreateConvexOutside(interPoly);
    return true;
  }
}
