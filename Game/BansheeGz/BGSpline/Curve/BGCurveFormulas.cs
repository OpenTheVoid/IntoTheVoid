// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurveFormulas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

public static class BGCurveFormulas
{
  public static Vector3 BezierCubic(
    float t,
    Vector3 from,
    Vector3 fromControl,
    Vector3 toControl,
    Vector3 to)
  {
    float num1 = 1f - t;
    float num2 = num1 * num1;
    float num3 = t * t;
    return num1 * num2 * from + 3f * num2 * t * fromControl + 3f * num1 * num3 * toControl + t * num3 * to;
  }

  public static Vector3 BezierQuadratic(float t, Vector3 from, Vector3 control, Vector3 to)
  {
    float num1 = 1f - t;
    double num2 = (double) num1 * (double) num1;
    float num3 = t * t;
    Vector3 vector3 = from;
    return (float) num2 * vector3 + 2f * num1 * t * control + num3 * to;
  }

  public static Vector3 BezierCubicDerivative(
    float t,
    Vector3 from,
    Vector3 fromControl,
    Vector3 toControl,
    Vector3 to)
  {
    float num = 1f - t;
    return (float) (3.0 * ((double) num * (double) num)) * (fromControl - from) + 6f * num * t * (toControl - fromControl) + (float) (3.0 * ((double) t * (double) t)) * (to - toControl);
  }

  public static Vector3 BezierQuadraticDerivative(
    float t,
    Vector3 from,
    Vector3 control,
    Vector3 to)
  {
    return 2f * (1f - t) * (control - from) + 2f * t * (to - control);
  }
}
