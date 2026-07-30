// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.Parabola
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Parabola
{
  public static Vector3 JobSafe_ParabolaFixVelocityCalc(
    Vector3 startPosition,
    Vector3 endPosition,
    float fixedSpeed,
    float gravity)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return endPosition - startPosition;
    gravity *= -1f;
    Vector3 vector3 = endPosition - startPosition;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z)) / fixedSpeed;
    if ((double) num1 == 0.0)
      return Vector3.zero;
    double x = (double) vector3.x / (double) num1;
    float num2 = vector3.z / num1;
    double y = (double) vector3.y / (double) num1 - (double) gravity * (double) num1 / 2.0;
    double z = (double) num2;
    return new Vector3((float) x, (float) y, (float) z);
  }

  public static Vector3 JobSafe_ParabolaVelocityCalc(
    Vector3 startPosition,
    Vector3 endPosition,
    float initialAngle,
    float gravity)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return endPosition - startPosition;
    gravity *= -1f;
    Vector3 vector3 = endPosition - startPosition;
    double y1 = (double) vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    double num2 = (double) Mathf.Tan(initialAngle * ((float) Math.PI / 180f)) * (double) num1;
    float num3 = Mathf.Sqrt((float) ((y1 - num2) / (double) gravity * 2.0));
    if ((double) num3 == 0.0)
      return Vector3.zero;
    double x = (double) vector3.x / (double) num3;
    float num4 = vector3.z / num3;
    double y2 = (double) vector3.y / (double) num3 - (double) gravity * (double) num3 / 2.0;
    double z = (double) num4;
    return new Vector3((float) x, (float) y2, (float) z);
  }

  public static Vector3 JobSafe_ParabolaVelocityCalc(
    Vector3 startPosition,
    Vector3 endPosition,
    float initialAngle,
    float gravity,
    float baseSpeed)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return endPosition - startPosition;
    gravity *= -1f;
    Vector3 vector3 = endPosition - startPosition;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    float f = initialAngle * ((float) Math.PI / 180f);
    float num2 = baseSpeed * Mathf.Cos(f);
    double y = (double) vector3.y;
    float num3 = num1 / num2;
    double num4 = 0.5 * (double) gravity * (double) num3 * (double) num3;
    float num5 = (float) (y - num4) / num3;
    if ((double) num1 < 1.0)
      num5 = Mathf.Clamp(num5, (float) (-(double) baseSpeed * 0.5), baseSpeed * 0.5f);
    return new Vector3((double) num1 > 1.0 / 1000.0 ? vector3.x / num1 : 0.0f, 0.0f, (double) num1 > 1.0 / 1000.0 ? vector3.z / num1 : 0.0f) * num2 + Vector3.up * num5;
  }

  public static Vector3 JobSafe_ParabolaVelocityCalc3(
    Vector3 startPosition,
    Vector3 endPosition,
    float initialAngle,
    float gravity)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return endPosition - startPosition;
    gravity *= -1f;
    Vector3 vector3 = endPosition - startPosition;
    double y1 = (double) vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    double num2 = (double) Mathf.Tan(initialAngle * ((float) Math.PI / 180f)) * (double) num1;
    float num3 = Mathf.Sqrt((float) ((y1 - num2) / (double) gravity * 2.0));
    if ((double) num3 == 0.0)
      return Vector3.zero;
    double x = (double) vector3.x / (double) num3;
    float num4 = vector3.z / num3;
    double y2 = (double) vector3.y / (double) num3 - (double) gravity * (double) num3 / 2.0;
    double z = (double) num4;
    return new Vector3((float) x, (float) y2, (float) z);
  }

  public static Vector3 JobSafe_ParabolaVelocityCalc2(
    Vector3 startPositon,
    Vector3 endPosition,
    float height,
    float gravity)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return endPosition - startPositon;
    double num1 = (double) Mathf.Max(startPositon.y, endPosition.y) + (double) height;
    float num2 = (float) num1 - startPositon.y;
    float num3 = (float) num1 - endPosition.y;
    double num4 = 2.0 / (double) gravity;
    float num5 = Mathf.Sqrt((float) num4 * num2);
    float num6 = Mathf.Sqrt((float) num4 * num3);
    float num7 = num5 + num6;
    if ((double) num7 == 0.0)
      return Vector3.zero;
    double x = ((double) endPosition.x - (double) startPositon.x) / (double) num7;
    float num8 = (endPosition.z - startPositon.z) / num7;
    double y = (double) (gravity * num5);
    double z = (double) num8;
    return new Vector3((float) x, (float) y, (float) z);
  }
}
