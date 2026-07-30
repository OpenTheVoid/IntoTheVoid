// Decompiled with JetBrains decompiler
// Type: EdgeUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class EdgeUtil
{
  private static Dictionary<Vector2, bool> pointCheckFlags;

  public static List<Vector2> GetPoints(Texture2D t2d)
  {
    List<Vector2> corners = new List<Vector2>();
    for (int x = 0; x < t2d.width; ++x)
    {
      for (int y = 0; y < t2d.height; ++y)
      {
        if ((double) t2d.GetPixel(x, y).a > 0.0)
          corners.Add(new Vector2((float) x, (float) y));
      }
    }
    return EdgeUtil.CreateConcaveOutside(corners);
  }

  public static List<Vector2> CreateConcaveOutside(List<Vector2> corners)
  {
    List<Vector2> concaveOutside = new List<Vector2>();
    Vector2 vector2_1 = corners.OrderBy<Vector2, float>((Func<Vector2, float>) (a => a.x)).ToList<Vector2>()[0];
    Vector2 vector2_2 = Vector2.zero;
    Vector2 from = new Vector2(0.0f, 1f);
    Vector2 to = Vector2.zero;
    concaveOutside.Add(vector2_1);
    corners.Remove(vector2_1);
    do
    {
      float num1 = 360f;
      bool flag = false;
      int num2 = 0;
      while (!flag)
      {
        ++num2;
        foreach (Vector2 corner in corners)
        {
          if (!(corner == vector2_1) && (double) Vector2.SqrMagnitude(corner - vector2_1) <= (double) num2)
          {
            to.x = corner.x - vector2_1.x;
            to.y = corner.y - vector2_1.y;
            float num3 = Vector3.Angle((Vector3) from, (Vector3) to);
            if ((double) num3 < (double) num1)
            {
              num1 = num3;
              vector2_2 = corner;
              flag = true;
            }
          }
        }
      }
      if (concaveOutside.Count >= 2)
      {
        from = vector2_2 - concaveOutside[concaveOutside.Count - 2];
        to = concaveOutside[concaveOutside.Count - 1] - concaveOutside[concaveOutside.Count - 2];
        if ((double) Vector3.Angle((Vector3) from, (Vector3) to) == 0.0)
          concaveOutside.RemoveAt(concaveOutside.Count - 1);
      }
      concaveOutside.Add(vector2_2);
      corners.Remove(vector2_2);
      from.x = vector2_2.x - vector2_1.x;
      from.y = vector2_2.y - vector2_1.y;
      vector2_1 = vector2_2;
      vector2_2 = Vector2.zero;
    }
    while (corners.Count > 0);
    return concaveOutside;
  }

  public static List<Vector2> CreateConvexOutside(List<Vector2> corners)
  {
    List<Vector2> convexOutside = new List<Vector2>();
    Vector2 vector2_1 = corners.OrderBy<Vector2, float>((Func<Vector2, float>) (a => a.x)).ToList<Vector2>()[0];
    Vector2 vector2_2 = Vector2.zero;
    Vector2 vector2_3 = vector2_1;
    Vector2 from = new Vector2(0.0f, 1f);
    Vector2 to = Vector2.zero;
    convexOutside.Add(vector2_1);
    do
    {
      float num1 = 360f;
      foreach (Vector2 corner in corners)
      {
        if (!(corner == vector2_1))
        {
          to.x = corner.x - vector2_1.x;
          to.y = corner.y - vector2_1.y;
          float num2 = Vector3.Angle((Vector3) from, (Vector3) to);
          if ((double) num2 < (double) num1)
          {
            num1 = num2;
            vector2_2 = corner;
          }
        }
      }
      if (convexOutside.Count >= 2)
      {
        from = vector2_2 - convexOutside[convexOutside.Count - 2];
        to = convexOutside[convexOutside.Count - 1] - convexOutside[convexOutside.Count - 2];
        if ((double) Vector3.Angle((Vector3) from, (Vector3) to) == 0.0)
          convexOutside.RemoveAt(convexOutside.Count - 1);
      }
      convexOutside.Add(vector2_2);
      corners.Remove(vector2_2);
      from.x = vector2_2.x - vector2_1.x;
      from.y = vector2_2.y - vector2_1.y;
      vector2_1 = vector2_2;
      vector2_2 = Vector2.zero;
    }
    while (vector2_1 != vector2_3);
    return convexOutside;
  }
}
