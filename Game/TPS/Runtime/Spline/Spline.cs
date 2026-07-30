// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.Spline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Spline
{
  internal const byte False = 0;
  internal const byte True = 1;

  public static float JobSafe_AnimationCurveEvaluate(Keyframe keyframe, float ratio)
  {
    return TPS.RunTime.Spline.Spline.JobSafe_AnimationCurveEvaluate(keyframe, ratio, out Keyframe _);
  }

  public static float JobSafe_AnimationCurveEvaluate(
    Keyframe keyframe,
    float ratio,
    out Keyframe lastFrame)
  {
    lastFrame = keyframe;
    if ((double) math.abs(ratio - keyframe.time) < 9.9999997473787516E-05)
      return keyframe.value;
    if ((double) ratio < (double) keyframe.time)
    {
      float num = keyframe.time - ratio;
      return keyframe.value - keyframe.inTangent * num;
    }
    float num1 = ratio - keyframe.time;
    return keyframe.value + keyframe.outTangent * num1;
  }

  public static float JobSafe_AnimationCurveEvaluate(
    NativeParallelMultiHashMap<int, Keyframe>.Enumerator frames,
    float ratio,
    out Keyframe lastFrame)
  {
    Keyframe keyframe1 = new Keyframe();
    Keyframe keyframe2 = new Keyframe();
    Keyframe former = new Keyframe();
    Keyframe later = new Keyframe();
    keyframe1.time = later.time = float.PositiveInfinity;
    keyframe2.time = former.time = float.NegativeInfinity;
    while (frames.MoveNext())
    {
      Keyframe current = frames.Current;
      if ((double) current.time < (double) keyframe1.time)
        keyframe1 = frames.Current;
      current = frames.Current;
      if ((double) current.time > (double) keyframe2.time)
        keyframe2 = frames.Current;
      current = frames.Current;
      if ((double) current.time <= (double) ratio)
      {
        current = frames.Current;
        if ((double) current.time > (double) former.time)
          former = frames.Current;
      }
      current = frames.Current;
      if ((double) current.time >= (double) ratio)
      {
        current = frames.Current;
        if ((double) current.time < (double) later.time)
          later = frames.Current;
      }
    }
    lastFrame = keyframe2;
    if (float.IsNegativeInfinity(former.time))
      return keyframe1.value;
    return float.IsPositiveInfinity(later.time) ? keyframe2.value : TPS.RunTime.Spline.Spline.AnimationCurveEvaluate(ratio, former, later);
  }

  private static float AnimationCurveEvaluate(float ratio, Keyframe former, Keyframe later)
  {
    if ((double) later.time - (double) former.time == 0.0)
      return former.value;
    float num1 = former.time * former.time;
    float num2 = num1 * former.time;
    float num3 = later.time * later.time;
    float num4 = num3 * later.time;
    double num5 = ((double) former.time * (double) former.outTangent + (double) former.time * (double) later.inTangent - (double) later.time * (double) former.outTangent - (double) later.time * (double) later.inTangent - 2.0 * (double) former.value + 2.0 * (double) later.value) / ((double) num2 - (double) num4 + 3.0 * (double) former.time * (double) num3 - 3.0 * (double) num1 * (double) later.time);
    float num6 = (float) ((-(double) num1 * (double) former.outTangent - 2.0 * (double) num1 * (double) later.inTangent + 2.0 * (double) num3 * (double) former.outTangent + (double) num3 * (double) later.inTangent - (double) former.time * (double) later.time * (double) former.outTangent + (double) former.time * (double) later.time * (double) later.inTangent + 3.0 * (double) former.time * (double) former.value - 3.0 * (double) former.time * (double) later.value + 3.0 * (double) former.value * (double) later.time - 3.0 * (double) later.time * (double) later.value) / ((double) num1 * (double) former.time - (double) num3 * (double) later.time + 3.0 * (double) former.time * (double) num3 - 3.0 * (double) num1 * (double) later.time));
    float num7 = (float) (((double) num2 * (double) later.inTangent - (double) num4 * (double) former.outTangent - (double) former.time * (double) num3 * (double) former.outTangent - 2.0 * (double) former.time * (double) num3 * (double) later.inTangent + 2.0 * (double) num1 * (double) later.time * (double) former.outTangent + (double) num1 * (double) later.time * (double) later.inTangent - 6.0 * (double) former.time * (double) former.value * (double) later.time + 6.0 * (double) former.time * (double) later.time * (double) later.value) / ((double) num1 * (double) former.time - (double) num3 * (double) later.time + 3.0 * (double) former.time * (double) num3 - 3.0 * (double) num1 * (double) later.time));
    float num8 = (float) (((double) former.time * (double) num4 * (double) former.outTangent - (double) num1 * (double) num3 * (double) former.outTangent + (double) num1 * (double) num3 * (double) later.inTangent - (double) num2 * (double) later.time * (double) later.inTangent - (double) former.value * (double) num3 * (double) later.time + (double) num2 * (double) later.value + 3.0 * (double) former.time * (double) former.value * (double) num3 - 3.0 * (double) num1 * (double) later.time * (double) later.value) / ((double) num1 * (double) former.time - (double) num3 * (double) later.time + 3.0 * (double) former.time * (double) num3 - 3.0 * (double) num1 * (double) later.time));
    double num9 = (double) ratio;
    return (float) (num5 * num9 * (double) ratio * (double) ratio + (double) num6 * (double) ratio * (double) ratio + (double) num7 * (double) ratio) + num8;
  }

  private static Vector3 QuadraticFirstDerivative(
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    float t)
  {
    t = Mathf.Clamp01(t);
    float num = 1f - t;
    return 3f * num * num * (point1 - point0) + 6f * num * t * (point2 - point1) + 3f * t * t * (point3 - point2);
  }

  private static Vector3 BSplineInterpolate(
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    float t)
  {
    return ((-point0 + point2) * 0.5f + ((point0 - 2f * point1 + point2) * 0.5f + (-point0 + 3f * point1 - 3f * point2 + point3) * 0.166666f * t) * t) * t + (point0 + 4f * point1 + point2) * 0.166666f;
  }

  private static Vector3 QuadraticInterpolate(
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    float t)
  {
    float num = 1f - t;
    return num * num * num * point0 + 3f * num * num * t * point1 + 3f * num * t * t * point2 + t * t * t * point3;
  }

  private static Quaternion QuadraticInterpolate(
    Quaternion point0,
    Quaternion point1,
    Quaternion point2,
    Quaternion point3,
    float t)
  {
    Quaternion a1 = Quaternion.Slerp(point0, point1, t);
    Quaternion a2 = Quaternion.Slerp(point1, point2, t);
    Quaternion b1 = Quaternion.Slerp(point2, point3, t);
    Quaternion b2 = a2;
    double t1 = (double) t;
    return Quaternion.Slerp(Quaternion.Slerp(a1, b2, (float) t1), Quaternion.Slerp(a2, b1, t), t);
  }

  public static void JobSafe_CurveCubicInterpolate(
    NativeArray<SplineSectionPoint> SplineSectionList,
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    int startIndex,
    int partsCount)
  {
    double num1 = 1.0 / (double) partsCount;
    double num2 = num1 * num1;
    double num3 = num2 * num1;
    double num4 = 3.0 * ((double) point1.x - (double) point0.x);
    double num5 = 3.0 * ((double) point1.y - (double) point0.y);
    double num6 = 3.0 * ((double) point1.z - (double) point0.z);
    double num7 = 3.0 * ((double) point2.x - (double) point1.x) - num4;
    double num8 = 3.0 * ((double) point2.y - (double) point1.y) - num5;
    double num9 = 3.0 * ((double) point2.z - (double) point1.z) - num6;
    double num10 = (double) point3.x - (double) point0.x - num4 - num7;
    double num11 = (double) point3.y - (double) point0.y - num5 - num8;
    double num12 = (double) point3.z - (double) point0.z - num6 - num9;
    double x = (double) point0.x;
    double y = (double) point0.y;
    double z = (double) point0.z;
    double num13 = num10 * num3;
    double num14 = 6.0 * num13;
    double num15 = num11 * num3;
    double num16 = 6.0 * num15;
    double num17 = num3;
    double num18 = num12 * num17;
    double num19 = 6.0 * num18;
    double num20 = num7 * num2;
    double num21 = num8 * num2;
    double num22 = num9 * num2;
    double num23 = num13 + num20 + num4 * num1;
    double num24 = num15 + num21 + num5 * num1;
    double num25 = num18 + num22 + num6 * num1;
    double num26 = num14 + 2.0 * num20;
    double num27 = num16 + 2.0 * num21;
    double num28 = num19 + 2.0 * num22;
    double num29 = num14;
    double num30 = num16;
    double num31 = num19;
    double num32 = 6.0 * ((double) point0.x - 2.0 * (double) point1.x + (double) point2.x);
    double num33 = 6.0 * ((double) point0.y - 2.0 * (double) point1.y + (double) point2.y);
    double num34 = 6.0 * ((double) point0.z - 2.0 * (double) point1.z + (double) point2.z);
    double num35 = 3.0 * (-(double) point0.x + 3.0 * (double) point1.x - 3.0 * (double) point2.x + (double) point3.x);
    double num36 = 3.0 * (-(double) point0.y + 3.0 * (double) point1.y - 3.0 * (double) point2.y + (double) point3.y);
    double num37 = 3.0 * (-(double) point0.z + 3.0 * (double) point1.z - 3.0 * (double) point2.z + (double) point3.z);
    double num38 = num35 * num2;
    double num39 = num36 * num2;
    double num40 = num2;
    double num41 = num37 * num40;
    double num42 = num38 + num32 * num1;
    double num43 = num39 + num33 * num1;
    double num44 = num41 + num34 * num1;
    double num45 = 2.0 * num38;
    double num46 = 2.0 * num39;
    double num47 = 2.0 * num41;
    double num48 = num4;
    double num49 = num5;
    double num50 = num6;
    for (int index = 0; index < partsCount - 1; ++index)
    {
      x += num23;
      y += num24;
      z += num25;
      num23 += num26;
      num24 += num27;
      num25 += num28;
      num26 += num29;
      num27 += num30;
      num28 += num31;
      num48 += num42;
      num49 += num43;
      num50 += num44;
      num42 += num45;
      num43 += num46;
      num44 += num47;
      double num51 = Math.Sqrt(num48 * num48 + num49 * num49 + num50 * num50);
      Vector3 vector3 = num51 > 9.99999974737875E-06 ? new Vector3((float) (num48 / num51), (float) (num49 / num51), (float) (num50 / num51)) : Vector3.zero;
      SplineSectionList[startIndex + index] = (new SplineSectionPoint()
      {
        sectionPoint = new SplinePoint()
        {
          position = new Vector3((float) x, (float) y, (float) z)
        },
        tangent = vector3
      });
    }
    double num52 = num48 + num42;
    double num53 = num49 + num43;
    double num54 = num50 + num44;
    double num55 = Math.Sqrt(num52 * num52 + num53 * num53 + num54 * num54);
    Vector3 vector3_1 = num55 > 9.99999974737875E-06 ? new Vector3((float) (num52 / num55), (float) (num53 / num55), (float) (num54 / num55)) : SplineSectionList[startIndex + partsCount - 2].tangent;
    SplineSectionList[startIndex + partsCount - 1] = (new SplineSectionPoint()
    {
      sectionPoint = new SplinePoint() { position = point3 },
      tangent = vector3_1
    });
  }

  private static SplinePoint CalculateBezierPoint(
    SplinePoint point0,
    SplinePoint point1,
    SplinePoint point2,
    SplinePoint point3,
    float t)
  {
    return new SplinePoint()
    {
      position = TPS.RunTime.Spline.Spline.QuadraticInterpolate(point0.position, point1.position, point2.position, point3.position, t),
      rotation = TPS.RunTime.Spline.Spline.QuadraticInterpolate(point0.rotation, point1.rotation, point2.rotation, point3.rotation, t),
      scale = TPS.RunTime.Spline.Spline.QuadraticInterpolate(point0.scale, point1.scale, point2.scale, point3.scale, t)
    };
  }

  private static SplinePoint CalculateBSplinePoint(
    SplinePoint point0,
    SplinePoint point1,
    SplinePoint point2,
    SplinePoint point3,
    float t)
  {
    SplinePoint bsplinePoint = new SplinePoint();
    bsplinePoint.position = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0.position, point1.position, point2.position, point3.position, t);
    bsplinePoint.scale = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0.scale, point1.scale, point2.scale, point3.scale, t);
    Vector3 point0_1 = point0.rotation * Vector3.forward;
    Vector3 point1_1 = point1.rotation * Vector3.forward;
    Vector3 point2_1 = point2.rotation * Vector3.forward;
    Vector3 point3_1 = point3.rotation * Vector3.forward;
    Vector3 point0_2 = point0.rotation * Vector3.up;
    Vector3 vector3_1 = point1.rotation * Vector3.up;
    Vector3 vector3_2 = point2.rotation * Vector3.up;
    Vector3 vector3_3 = point3.rotation * Vector3.up;
    Vector3 forward = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0_1, point1_1, point2_1, point3_1, t);
    Vector3 point1_2 = vector3_1;
    Vector3 point2_2 = vector3_2;
    Vector3 point3_2 = vector3_3;
    double t1 = (double) t;
    Vector3 upwards = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0_2, point1_2, point2_2, point3_2, (float) t1);
    bsplinePoint.rotation = Quaternion.LookRotation(forward, upwards);
    return bsplinePoint;
  }

  private static float QuadraticProject(
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Vector3 projectPoint)
  {
    int num1 = 128 /*0x80*/;
    int num2 = 0;
    float num3 = 0.5f;
    float num4 = 1f;
    float num5 = 1E-05f;
    while (num2 < num1)
    {
      float num6 = num3 - num4;
      float num7 = num3 + num4;
      float t1 = Mathf.Clamp01(num6);
      float t2 = Mathf.Clamp01(num7);
      Vector3 vector3_1 = TPS.RunTime.Spline.Spline.QuadraticInterpolate(point0, point1, point2, point3, t1);
      Vector3 vector3_2 = TPS.RunTime.Spline.Spline.QuadraticInterpolate(point0, point1, point2, point3, t2);
      Vector3 vector3_3 = projectPoint;
      Vector3 vector3_4 = vector3_1 - vector3_3;
      double sqrMagnitude1 = (double) vector3_4.sqrMagnitude;
      vector3_4 = vector3_2 - projectPoint;
      double sqrMagnitude2 = (double) vector3_4.sqrMagnitude;
      num3 = sqrMagnitude1 >= sqrMagnitude2 ? t2 : t1;
      ++num2;
      num4 *= 0.6f;
      if ((double) num4 < (double) num5)
        break;
    }
    return Mathf.Clamp01(num3);
  }

  private static float BSplineProject(
    Vector3 point0,
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Vector3 projectPoint)
  {
    int num1 = 128 /*0x80*/;
    int num2 = 0;
    float num3 = 0.5f;
    float num4 = 1f;
    float num5 = 1E-05f;
    while (num2 < num1)
    {
      float num6 = num3 - num4;
      float num7 = num3 + num4;
      float t1 = Mathf.Clamp01(num6);
      float t2 = Mathf.Clamp01(num7);
      Vector3 vector3_1 = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0, point1, point2, point3, t1);
      Vector3 vector3_2 = TPS.RunTime.Spline.Spline.BSplineInterpolate(point0, point1, point2, point3, t2);
      Vector3 vector3_3 = projectPoint;
      Vector3 vector3_4 = vector3_1 - vector3_3;
      double sqrMagnitude1 = (double) vector3_4.sqrMagnitude;
      vector3_4 = vector3_2 - projectPoint;
      double sqrMagnitude2 = (double) vector3_4.sqrMagnitude;
      num3 = sqrMagnitude1 >= sqrMagnitude2 ? t2 : t1;
      ++num2;
      num4 *= 0.6f;
      if ((double) num4 < (double) num5)
        break;
    }
    return Mathf.Clamp01(num3);
  }

  private static Vector3 InterpolatePosition(
    SplinePoint a,
    SplinePoint b,
    SplineMode mode,
    float t)
  {
    return Vector3.Lerp(a.position, b.position, t);
  }

  private static Quaternion InterpolateRotation(
    SplinePoint a,
    SplinePoint b,
    SplineMode mode,
    float t)
  {
    return Quaternion.Slerp(a.rotation, b.rotation, t);
  }

  public static Vector3 VectorProject(Vector3 a, Vector3 b)
  {
    return math.dot((float3) a, (float3) b) / math.length((float3) b) * b;
  }

  private static Vector3 ProjectLinear(SplinePoint a, SplinePoint b, Vector3 point)
  {
    Vector3 b1 = b.position - a.position;
    Vector3 vector3 = point - a.position;
    b1 = b1.normalized;
    return TPS.RunTime.Spline.Spline.VectorProject(point - a.position, b1) + a.position;
  }

  private static float GetPercentageLinear(SplinePoint a, SplinePoint b, Vector3 point)
  {
    float magnitude = (b.position - a.position).magnitude;
    return (point - a.position).magnitude / magnitude;
  }

  public static SplinePoint JobSafe_TransformSplinePoint(
    SplinePoint point,
    Matrix4x4 localToWorldMatrix)
  {
    Vector3 position = localToWorldMatrix.MultiplyPoint3x4(point.position);
    Vector3 normalized1 = localToWorldMatrix.MultiplyVector(Vector3.forward).normalized;
    Vector3 normalized2 = Vector3.Cross(localToWorldMatrix.MultiplyVector(Vector3.up).normalized, normalized1).normalized;
    Vector3 upwards = Vector3.Cross(normalized1, normalized2);
    Quaternion quaternion = Quaternion.LookRotation(normalized1, upwards) * point.rotation;
    Vector3 vector3_1 = default;
    ref Vector3 local = ref vector3_1;
    Vector3 vector3_2 = localToWorldMatrix.MultiplyVector(Vector3.right * point.scale.x);
    double magnitude1 = (double) vector3_2.magnitude;
    vector3_2 = localToWorldMatrix.MultiplyVector(Vector3.up * point.scale.y);
    double magnitude2 = (double) vector3_2.magnitude;
    vector3_2 = localToWorldMatrix.MultiplyVector(Vector3.forward * point.scale.z);
    double magnitude3 = (double) vector3_2.magnitude;
    local = new Vector3((float) magnitude1, (float) magnitude2, (float) magnitude3);
    Quaternion rotation = quaternion;
    Vector3 scale = vector3_1;
    return new SplinePoint(position, rotation, scale);
  }

  public static SplinePoint JobSafe_InverseTransformSplinePoint(
    SplinePoint point,
    Matrix4x4 worldToLocalMatrix)
  {
    Matrix4x4 matrix4x4 = worldToLocalMatrix;
    point.position = matrix4x4.MultiplyPoint(point.position);
    point.rotation = matrix4x4.rotation * point.rotation;
    point.scale = matrix4x4.MultiplyVector(point.scale);
    return point;
  }

  public static float JobSafe_ProjectOnSpline_t(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 worldToLocalMatrix,
    bool ClosedSpline,
    Vector3 position)
  {
    if (SplineSpace == UnityEngine.Space.Self)
      position = worldToLocalMatrix.MultiplyPoint(position);
    if (Points.Length == 0 || Points.Length == 1)
      return 0.0f;
    int length1 = Points.Length;
    switch (Mode)
    {
      case SplineMode.Linear:
        float num1 = float.MaxValue;
        int num2 = -1;
        for (int index = 0; index < length1; ++index)
        {
          float magnitude = (Points[index].position - position).magnitude;
          if ((double) magnitude < (double) num1)
          {
            num1 = magnitude;
            num2 = index;
          }
        }
        SplinePoint splinePoint1 = new SplinePoint();
        SplinePoint splinePoint2 = new SplinePoint();
        SplinePoint a1;
        SplinePoint b1;
        if (num2 <= 0)
        {
          int index1 = num2;
          int index2 = num2 + 1;
          a1 = Points[index1];
          b1 = Points[index2];
        }
        else if (num2 == Points.Length - 1)
        {
          int index3 = num2;
          int index4 = num2 - 1;
          a1 = Points[index3];
          b1 = Points[index4];
        }
        else
        {
          int index5 = num2;
          int index6 = num2 - 1;
          int index7 = num2 + 1;
          SplinePoint a2 = Points[index5];
          SplinePoint b2 = Points[index6];
          SplinePoint b3 = Points[index7];
          Vector3 b4 = TPS.RunTime.Spline.Spline.ProjectLinear(a2, b2, position);
          Vector3 b5 = TPS.RunTime.Spline.Spline.ProjectLinear(a2, b3, position);
          if ((double) Vector3.Distance(position, b4) < (double) Vector3.Distance(position, b5))
          {
            a1 = b2;
            b1 = a2;
          }
          else
          {
            a1 = a2;
            b1 = b3;
          }
        }
        Vector3 point = TPS.RunTime.Spline.Spline.ProjectLinear(a1, b1, position);
        float percentageLinear = TPS.RunTime.Spline.Spline.GetPercentageLinear(a1, b1, point);
        return (float) ((double) num2 / (double) Points.Length + (double) percentageLinear * (1.0 / (double) Points.Length));
      case SplineMode.Bezier:
        float num3 = float.MaxValue;
        float num4 = 0.0f;
        int num5 = -1;
        for (int index = 0; index < length1 - 3; index += 3)
        {
          SplinePoint splinePoint3 = Points[index];
          SplinePoint splinePoint4 = Points[index + 1];
          SplinePoint splinePoint5 = Points[index + 2];
          SplinePoint splinePoint6 = Points[index + 3];
          float t = TPS.RunTime.Spline.Spline.QuadraticProject(splinePoint3.position, splinePoint4.position, splinePoint5.position, splinePoint6.position, position);
          float num6 = Vector3.Distance(TPS.RunTime.Spline.Spline.QuadraticInterpolate(splinePoint3.position, splinePoint4.position, splinePoint5.position, splinePoint6.position, t), position);
          if ((double) num6 < (double) num3)
          {
            num3 = num6;
            num5 = index;
            num4 = t;
          }
        }
        return (float) ((double) num5 / (double) Points.Length + (double) num4 * (3.0 / (double) Points.Length));
      case SplineMode.BSpline:
        float num7 = float.MaxValue;
        float num8 = 0.0f;
        int num9 = -1;
        for (int index8 = 0; index8 < length1; ++index8)
        {
          int num10 = Mathf.Clamp(index8, 0, Points.Length) - 1;
          int index9;
          int index10;
          int index11;
          int index12;
          if (ClosedSpline)
          {
            int length2 = Points.Length;
            index9 = (num10 % length2 + length2) % length2;
            index10 = ((num10 + 1) % length2 + length2) % length2;
            index11 = ((num10 + 2) % length2 + length2) % length2;
            index12 = ((num10 + 3) % length2 + length2) % length2;
          }
          else
          {
            int num11 = num10;
            int num12 = num10 + 1;
            int num13 = num10 + 2;
            int num14 = num10 + 3;
            index9 = Mathf.Clamp(num11, 0, Points.Length - 1);
            index10 = Mathf.Clamp(num12, 0, Points.Length - 1);
            index11 = Mathf.Clamp(num13, 0, Points.Length - 1);
            index12 = Mathf.Clamp(num14, 0, Points.Length - 1);
          }
          SplinePoint splinePoint7 = Points[index9];
          SplinePoint splinePoint8 = Points[index10];
          SplinePoint splinePoint9 = Points[index11];
          SplinePoint splinePoint10 = Points[index12];
          float t = TPS.RunTime.Spline.Spline.BSplineProject(splinePoint7.position, splinePoint8.position, splinePoint9.position, splinePoint10.position, position);
          float num15 = Vector3.Distance(TPS.RunTime.Spline.Spline.BSplineInterpolate(splinePoint7.position, splinePoint8.position, splinePoint9.position, splinePoint10.position, t), position);
          if ((double) num15 < (double) num7)
          {
            num7 = num15;
            num9 = index8;
            num8 = t;
          }
        }
        return (float) ((double) num9 / (double) Points.Length + (double) num8 * (1.0 / (double) Points.Length));
      default:
        return 0.0f;
    }
  }

  public static SplinePoint JobSafe_GetPoint(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 localToWorldMatrix,
    bool ClosedSpline,
    float t)
  {
    if (Points.Length == 0)
      return new SplinePoint();
    t = !ClosedSpline ? Mathf.Clamp01(t) : Mathf.Repeat(t, 1f);
    switch (Mode)
    {
      case SplineMode.Linear:
        float length1 = 1f / (float) Points.Length;
        float t1 = Mathf.Repeat(t, length1) / length1;
        int num1 = Mathf.FloorToInt(t * (float) Points.Length);
        int num2 = num1 + 1;
        int index1 = Mathf.Clamp(num1, 0, Points.Length - 1);
        int index2 = Mathf.Clamp(num2, 0, Points.Length - 1);
        if (index1 == Points.Length - 1)
        {
          SplinePoint point = Points[index1];
          if (SplineSpace == UnityEngine.Space.Self)
            point = TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(point, localToWorldMatrix);
          return point;
        }
        SplinePoint splinePoint1 = Points[index1];
        SplinePoint splinePoint2 = Points[index2];
        SplinePoint point1 = new SplinePoint();
        point1.position = Vector3.Lerp(splinePoint1.position, splinePoint2.position, t1);
        point1.rotation = Quaternion.Slerp(splinePoint1.rotation, splinePoint2.rotation, t1);
        point1.scale = Vector3.Lerp(splinePoint1.scale, splinePoint2.scale, t1);
        return SplineSpace == UnityEngine.Space.Self ? TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(point1, localToWorldMatrix) : point1;
      case SplineMode.Bezier:
        float length2 = 3f / (float) Points.Length;
        float num3 = Mathf.Repeat(t, length2) / length2;
        int num4 = Mathf.Clamp(Mathf.FloorToInt(t * (float) Points.Length), 0, Points.Length - 1);
        int index3 = num4 - num4 % 3;
        int index4 = index3 + 1;
        int index5 = index3 + 2;
        int index6 = index3 + 3;
        if (index3 > Points.Length - 4)
        {
          SplinePoint point2 = Points[Points.Length - 1];
          if (SplineSpace == UnityEngine.Space.Self)
            point2 = TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(point2, localToWorldMatrix);
          return point2;
        }
        SplinePoint point0_1 = Points[index3];
        SplinePoint splinePoint3 = Points[index4];
        SplinePoint splinePoint4 = Points[index5];
        SplinePoint splinePoint5 = Points[index6];
        SplinePoint point1_1 = splinePoint3;
        SplinePoint point2_1 = splinePoint4;
        SplinePoint point3_1 = splinePoint5;
        double t2 = (double) num3;
        SplinePoint bezierPoint = TPS.RunTime.Spline.Spline.CalculateBezierPoint(point0_1, point1_1, point2_1, point3_1, (float) t2);
        return SplineSpace == UnityEngine.Space.Self ? TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(bezierPoint, localToWorldMatrix) : bezierPoint;
      case SplineMode.BSpline:
        float length3 = 1f / (float) Points.Length;
        float t3 = Mathf.Repeat(t, length3) / length3;
        int length4 = Points.Length;
        int num5 = Mathf.Clamp(Mathf.FloorToInt(t * (float) length4), 0, length4) - 1;
        int index7;
        int index8;
        int index9;
        int index10;
        if (ClosedSpline)
        {
          int length5 = Points.Length;
          index7 = (num5 % length5 + length5) % length5;
          index8 = ((num5 + 1) % length5 + length5) % length5;
          index9 = ((num5 + 2) % length5 + length5) % length5;
          index10 = ((num5 + 3) % length5 + length5) % length5;
        }
        else
        {
          int num6 = num5;
          int num7 = num5 + 1;
          int num8 = num5 + 2;
          int num9 = num5 + 3;
          index7 = Mathf.Clamp(num6, 0, Points.Length - 1);
          index8 = Mathf.Clamp(num7, 0, Points.Length - 1);
          index9 = Mathf.Clamp(num8, 0, Points.Length - 1);
          index10 = Mathf.Clamp(num9, 0, Points.Length - 1);
        }
        SplinePoint point0_2 = Points[index7];
        SplinePoint point1_2 = Points[index8];
        SplinePoint point2_2 = Points[index9];
        SplinePoint point3_2 = Points[index10];
        if (!ClosedSpline)
        {
          if (num5 < 0)
            point0_2.position = point1_2.position + (point1_2.position - point2_2.position);
          if (num5 >= length4 - 2)
            point2_2.position = point1_2.position + (point1_2.position - point0_2.position).normalized * 0.01f;
          if (num5 >= length4 - 3)
            point3_2.position = point2_2.position + (point2_2.position - point1_2.position).normalized * 0.01f;
        }
        SplinePoint bsplinePoint = TPS.RunTime.Spline.Spline.CalculateBSplinePoint(point0_2, point1_2, point2_2, point3_2, t3);
        return SplineSpace == UnityEngine.Space.Self ? TPS.RunTime.Spline.Spline.JobSafe_TransformSplinePoint(bsplinePoint, localToWorldMatrix) : bsplinePoint;
      default:
        return new SplinePoint();
    }
  }

  public static Vector3 JobSafe_GetForward(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 localToWorldMatrix,
    bool ClosedSpline,
    float t)
  {
    int length = Points.Length;
    float num = 0.0001f;
    SplinePoint point = TPS.RunTime.Spline.Spline.JobSafe_GetPoint(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t - num);
    Vector3 vector3 = TPS.RunTime.Spline.Spline.JobSafe_GetPoint(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t + num).position - point.position;
    return (double) vector3.sqrMagnitude <= 0.0 ? Vector3.forward : vector3.normalized;
  }

  public static Vector3 JobSafe_GetForward_FromRotation(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 localToWorldMatrix,
    bool ClosedSpline,
    float t)
  {
    return (TPS.RunTime.Spline.Spline.JobSafe_GetPoint(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t).rotation * Vector3.forward).normalized;
  }

  public static Matrix4x4 GetLocalToWorldAtT(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 localToWorldMatrix,
    bool ClosedSpline,
    float t)
  {
    SplinePoint point = TPS.RunTime.Spline.Spline.JobSafe_GetPoint(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t);
    Vector3 up = Vector3.up;
    Quaternion q = Quaternion.LookRotation(TPS.RunTime.Spline.Spline.JobSafe_GetForward(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t), up);
    return Matrix4x4.TRS(point.position, q, point.scale);
  }

  public static Matrix4x4 GetLocalToWorldAtT_FromRotation(
    NativeArray<SplinePoint> Points,
    SplineMode Mode,
    UnityEngine.Space SplineSpace,
    Matrix4x4 localToWorldMatrix,
    bool ClosedSpline,
    float t)
  {
    SplinePoint point = TPS.RunTime.Spline.Spline.JobSafe_GetPoint(Points, Mode, SplineSpace, localToWorldMatrix, ClosedSpline, t);
    return Matrix4x4.TRS(point.position, point.rotation, point.scale).inverse;
  }
}
