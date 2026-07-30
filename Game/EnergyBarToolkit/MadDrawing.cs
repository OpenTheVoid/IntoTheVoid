// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadDrawing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public static class MadDrawing
{
  private static Texture2D _aaLineTex;
  private static Texture2D _lineTex;

  private static Texture2D adLineTex
  {
    get
    {
      if (!(bool) (UnityEngine.Object) MadDrawing._aaLineTex)
      {
        MadDrawing._aaLineTex = new Texture2D(1, 3, TextureFormat.ARGB32, true);
        MadDrawing._aaLineTex.SetPixel(0, 0, new Color(1f, 1f, 1f, 0.0f));
        MadDrawing._aaLineTex.SetPixel(0, 1, Color.white);
        MadDrawing._aaLineTex.SetPixel(0, 2, new Color(1f, 1f, 1f, 0.0f));
        MadDrawing._aaLineTex.Apply();
      }
      return MadDrawing._aaLineTex;
    }
  }

  private static Texture2D lineTex
  {
    get
    {
      if (!(bool) (UnityEngine.Object) MadDrawing._lineTex)
      {
        MadDrawing._lineTex = new Texture2D(1, 1, TextureFormat.ARGB32, true);
        MadDrawing._lineTex.SetPixel(0, 1, Color.white);
        MadDrawing._lineTex.Apply();
      }
      return MadDrawing._lineTex;
    }
  }

  private static void DrawLineMac(
    Vector2 pointA,
    Vector2 pointB,
    Color color,
    float width,
    bool antiAlias)
  {
    Color color1 = GUI.color;
    Matrix4x4 matrix = GUI.matrix;
    float num = width;
    if (antiAlias)
      width *= 3f;
    float angle = Vector3.Angle((Vector3) (pointB - pointA), (Vector3) Vector2.right) * ((double) pointA.y <= (double) pointB.y ? 1f : -1f);
    float magnitude = (pointB - pointA).magnitude;
    if ((double) magnitude > 0.0099999997764825821)
    {
      Vector3 v = new Vector3(pointA.x, pointA.y, 0.0f);
      Vector3 vector3_1 = new Vector3((float) (((double) pointB.x - (double) pointA.x) * 0.5), (float) (((double) pointB.y - (double) pointA.y) * 0.5), 0.0f);
      Vector3 vector3_2 = Vector3.zero;
      vector3_2 = !antiAlias ? new Vector3((float) (-(double) num * 0.5) * Mathf.Sin(angle * ((float) Math.PI / 180f)), num * 0.5f * Mathf.Cos(angle * ((float) Math.PI / 180f))) : new Vector3((float) (-(double) num * 1.5) * Mathf.Sin(angle * ((float) Math.PI / 180f)), num * 1.5f * Mathf.Cos(angle * ((float) Math.PI / 180f)));
      GUI.color = color;
      GUI.matrix = MadDrawing.translationMatrix(v) * GUI.matrix;
      GUIUtility.ScaleAroundPivot(new Vector2(magnitude, width), new Vector2(-0.5f, 0.0f));
      GUI.matrix = MadDrawing.translationMatrix(-v) * GUI.matrix;
      GUIUtility.RotateAroundPivot(angle, Vector2.zero);
      GUI.matrix = MadDrawing.translationMatrix(v - vector3_2 - vector3_1) * GUI.matrix;
      GUI.DrawTexture(new Rect(0.0f, 0.0f, 1f, 1f), antiAlias ? (Texture) MadDrawing.adLineTex : (Texture) MadDrawing.lineTex);
    }
    GUI.matrix = matrix;
    GUI.color = color1;
  }

  private static void DrawLineWindows(
    Vector2 pointA,
    Vector2 pointB,
    Color color,
    float width,
    bool antiAlias)
  {
    Color color1 = GUI.color;
    Matrix4x4 matrix = GUI.matrix;
    if (antiAlias)
      width *= 3f;
    float angle = Vector3.Angle((Vector3) (pointB - pointA), (Vector3) Vector2.right) * ((double) pointA.y <= (double) pointB.y ? 1f : -1f);
    float magnitude = (pointB - pointA).magnitude;
    Vector3 v = new Vector3(pointA.x, pointA.y, 0.0f);
    GUI.color = color;
    GUI.matrix = MadDrawing.translationMatrix(v) * GUI.matrix;
    GUIUtility.ScaleAroundPivot(new Vector2(magnitude, width), new Vector2(-0.5f, 0.0f));
    GUI.matrix = MadDrawing.translationMatrix(-v) * GUI.matrix;
    GUIUtility.RotateAroundPivot(angle, new Vector2(0.0f, 0.0f));
    GUI.matrix = MadDrawing.translationMatrix(v + new Vector3(width / 2f, (float) (-(double) magnitude / 2.0)) * Mathf.Sin(angle * ((float) Math.PI / 180f))) * GUI.matrix;
    GUI.DrawTexture(new Rect(0.0f, 0.0f, 1f, 1f), !antiAlias ? (Texture) MadDrawing.lineTex : (Texture) MadDrawing.adLineTex);
    GUI.matrix = matrix;
    GUI.color = color1;
  }

  public static void DrawLine(
    Vector2 pointA,
    Vector2 pointB,
    Color color,
    float width,
    bool antiAlias)
  {
    if (Application.platform == RuntimePlatform.WindowsEditor)
    {
      MadDrawing.DrawLineWindows(pointA, pointB, color, width, antiAlias);
    }
    else
    {
      if (Application.platform != RuntimePlatform.OSXEditor)
        return;
      MadDrawing.DrawLineMac(pointA, pointB, color, width, antiAlias);
    }
  }

  public static void BezierLine(
    Vector2 start,
    Vector2 startTangent,
    Vector2 end,
    Vector2 endTangent,
    Color color,
    float width,
    bool antiAlias,
    int segments)
  {
    Vector2 pointA = MadDrawing.cubeBezier(start, startTangent, end, endTangent, 0.0f);
    for (int index = 1; index <= segments; ++index)
    {
      Vector2 pointB = MadDrawing.cubeBezier(start, startTangent, end, endTangent, (float) index / (float) segments);
      MadDrawing.DrawLine(pointA, pointB, color, width, antiAlias);
      pointA = pointB;
    }
  }

  private static Vector2 cubeBezier(Vector2 s, Vector2 st, Vector2 e, Vector2 et, float t)
  {
    float num = 1f - t;
    return s * num * num * num + 3f * st * num * num * t + 3f * et * num * t * t + e * t * t * t;
  }

  private static Matrix4x4 translationMatrix(Vector3 v)
  {
    return Matrix4x4.TRS(v, Quaternion.identity, Vector3.one);
  }
}
