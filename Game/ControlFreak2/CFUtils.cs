// Decompiled with JetBrains decompiler
// Type: ControlFreak2.CFUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace ControlFreak2;

public static class CFUtils
{
  public const float SqrtOf2 = 1.41421354f;
  public const float SqrtOf3 = 1.73205078f;
  public const float OneOverSqrtOf2 = 0.707106769f;
  public const float OneOverSqrtOf3 = 0.577350259f;
  public const float TanLenFor45Tri = 0.765366852f;
  public const float TanLenFor90Tri = 1.41421354f;
  public const float MAX_DELTA_TIME = 0.5f;
  private const float MAX_LEFT_FACTOR = 0.75f;

  public static float realDeltaTime
  {
    get => Time.captureFramerate > 0 ? 1f / (float) Time.captureFramerate : Time.unscaledDeltaTime;
  }

  public static float realDeltaTimeClamped => Mathf.Min(CFUtils.realDeltaTime, 0.5f);

  public static bool editorStopped => false;

  public static bool forcedMobileModeEnabled => false;

  public static string LogPrefixFull() => $"[{Time.frameCount.ToString()}] ";

  public static string LogPrefix() => $"[{Time.frameCount.ToString()}] ";

  public static float ApplyDeltaInput(float accum, float delta)
  {
    if ((double) accum >= 0.0 && (double) delta >= 0.0)
      return Mathf.Max(accum, delta);
    return (double) accum < 0.0 && (double) delta < 0.0 ? Mathf.Min(accum, delta) : accum + delta;
  }

  public static int ApplyDeltaInputInt(int accum, int delta)
  {
    if (accum >= 0 && delta >= 0)
      return Mathf.Max(accum, delta);
    return accum < 0 && delta < 0 ? Mathf.Min(accum, delta) : accum + delta;
  }

  public static float ApplyPositveDeltaInput(float positiveAccum, float delta)
  {
    return (double) delta <= 0.0 || (double) delta <= (double) positiveAccum ? positiveAccum : delta;
  }

  public static float ApplyNegativeDeltaInput(float negativeAccum, float delta)
  {
    return (double) delta >= 0.0 || (double) delta >= (double) negativeAccum ? negativeAccum : delta;
  }

  public static void ApplySignedDeltaInput(float v, ref float plusAccum, ref float minusAccum)
  {
    if ((double) v >= 0.0)
    {
      if ((double) v <= (double) plusAccum)
        return;
      plusAccum = v;
    }
    else
    {
      if ((double) v >= (double) minusAccum)
        return;
      minusAccum = v;
    }
  }

  public static void ApplySignedDeltaInputInt(int v, ref int plusAccum, ref int minusAccum)
  {
    if (v >= 0)
    {
      if (v <= plusAccum)
        return;
      plusAccum = v;
    }
    else
    {
      if (v >= minusAccum)
        return;
      minusAccum = v;
    }
  }

  public static int GetScrollValue(float drag, int prevScroll, float thresh, float magnet)
  {
    int num1 = (double) drag < 0.0 ? 1 : 0;
    if (num1 != 0)
    {
      drag = -drag;
      prevScroll = -prevScroll;
    }
    int num2 = Mathf.FloorToInt(drag / thresh);
    return num1 == 0 ? num2 : -num2;
  }

  public static float MoveTowards(
    float a,
    float b,
    float secondsPerUnit,
    float deltaTime,
    float epsilon)
  {
    return (double) Mathf.Abs(b - a) <= (double) epsilon || (double) secondsPerUnit < 1.0 / 1000.0 || (double) secondsPerUnit <= (double) deltaTime ? b : Mathf.MoveTowards(a, b, deltaTime / secondsPerUnit);
  }

  private static float GetLerpFactor(float smoothingTime, float deltaTime, float maxLerpFactor)
  {
    return Mathf.Min(maxLerpFactor, (double) smoothingTime <= (double) deltaTime ? 1f : deltaTime / smoothingTime);
  }

  public static float SmoothTowards(
    float a,
    float b,
    float smoothingTime,
    float deltaTime,
    float epsilon,
    float maxLeftFactor = 0.75f)
  {
    return (double) Mathf.Abs(b - a) <= (double) epsilon || (double) smoothingTime < 1.0 / 1000.0 ? b : Mathf.Lerp(a, b, CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor));
  }

  public static float SmoothTowardsAngle(
    float a,
    float b,
    float smoothingTime,
    float deltaTime,
    float epsilon,
    float maxLeftFactor = 0.75f)
  {
    return (double) Mathf.Abs(Mathf.DeltaAngle(b, a)) <= (double) epsilon || (double) smoothingTime < 1.0 / 1000.0 ? b : Mathf.MoveTowardsAngle(a, b, Mathf.Abs(b - a) * CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor));
  }

  public static Vector2 SmoothTowardsVec2(
    Vector2 a,
    Vector2 b,
    float smoothingTime,
    float deltaTime,
    float sqrEpsilon,
    float maxLeftFactor = 0.75f)
  {
    return (double) sqrEpsilon != 0.0 && (double) (b - a).sqrMagnitude <= (double) sqrEpsilon || (double) smoothingTime < 1.0 / 1000.0 ? b : Vector2.Lerp(a, b, CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor));
  }

  public static Vector3 SmoothTowardsVec3(
    Vector3 a,
    Vector3 b,
    float smoothingTime,
    float deltaTime,
    float sqrEpsilon,
    float maxLeftFactor = 0.75f)
  {
    return (double) sqrEpsilon != 0.0 && (double) (b - a).sqrMagnitude <= (double) sqrEpsilon || (double) smoothingTime < 1.0 / 1000.0 ? b : Vector3.Lerp(a, b, CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor));
  }

  public static Color SmoothTowardsColor(
    Color a,
    Color b,
    float smoothingTime,
    float deltaTime,
    float maxLeftFactor = 0.75f)
  {
    return (double) smoothingTime >= 1.0 / 1000.0 ? Color.Lerp(a, b, CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor)) : b;
  }

  public static Quaternion SmoothTowardsQuat(
    Quaternion a,
    Quaternion b,
    float smoothingTime,
    float deltaTime,
    float maxLeftFactor = 0.75f)
  {
    return (double) smoothingTime >= 1.0 / 1000.0 ? Quaternion.Slerp(a, b, CFUtils.GetLerpFactor(smoothingTime, deltaTime, maxLeftFactor)) : b;
  }

  public static float SmoothDamp(
    float valFrom,
    float valTo,
    ref float vel,
    float smoothingTime,
    float deltaTime,
    float epsilon)
  {
    if ((double) smoothingTime >= 1.0 / 1000.0 && (double) Mathf.Abs(valTo - valFrom) > (double) epsilon)
      return Mathf.SmoothDamp(valFrom, valTo, ref vel, smoothingTime, 1E+07f, deltaTime);
    vel = 0.0f;
    return valTo;
  }

  public static Color ScaleColorAlpha(Color color, float alphaScale)
  {
    color.a *= alphaScale;
    return color;
  }

  public static Component GetComponentHereOrInParent(Component comp, System.Type compType)
  {
    if ((UnityEngine.Object) comp == (UnityEngine.Object) null)
      return (Component) null;
    Component component;
    return !((UnityEngine.Object) (component = comp.GetComponent(compType)) != (UnityEngine.Object) null) ? comp.GetComponentInParent(compType) : component;
  }

  public static bool IsStretchyRectTransform(Transform tr)
  {
    RectTransform rectTransform = tr as RectTransform;
    return (UnityEngine.Object) rectTransform != (UnityEngine.Object) null && rectTransform.anchorMax != rectTransform.anchorMin;
  }

  public static Rect TransformRect(Rect r, Matrix4x4 tr, bool round)
  {
    Bounds bounds = CFUtils.TransformRectAsBounds(r, tr, round);
    Vector3 min = bounds.min;
    Vector3 size = bounds.size;
    return new Rect(min.x, min.y, size.x, size.y);
  }

  public static Bounds TransformRectAsBounds(Rect r, Matrix4x4 tr, bool round)
  {
    Vector3 vector3_1 = tr.MultiplyPoint3x4((Vector3) r.center);
    Vector3 vector3_2 = tr.MultiplyVector(new Vector3(1f, 0.0f, 0.0f));
    Vector3 vector3_3 = tr.MultiplyVector(new Vector3(0.0f, 1f, 0.0f));
    float num1 = r.width * 0.5f;
    float num2 = r.height * 0.5f;
    Vector3 vector3_4 = vector3_2 * num1;
    Vector3 vector3_5 = vector3_3 * num2;
    Vector3 vector3_6;
    Vector3 vector3_7;
    if (round)
    {
      Vector3 lhs1 = vector3_5;
      Vector3 lhs2 = Vector3.Min(lhs1, -lhs1);
      Vector3 lhs3 = Vector3.Max(lhs1, -lhs1);
      Vector3 lhs4 = vector3_4 * 0.77f + vector3_5 * 0.77f;
      Vector3 lhs5 = Vector3.Min(lhs2, Vector3.Min(lhs4, -lhs4));
      Vector3 lhs6 = Vector3.Max(lhs3, Vector3.Max(lhs4, -lhs4));
      Vector3 lhs7 = vector3_4;
      Vector3 lhs8 = Vector3.Min(lhs5, Vector3.Min(lhs7, -lhs7));
      Vector3 lhs9 = Vector3.Max(lhs6, Vector3.Max(lhs7, -lhs7));
      Vector3 lhs10 = vector3_4 * -0.77f + vector3_5 * 0.77f;
      vector3_6 = Vector3.Min(lhs8, Vector3.Min(lhs10, -lhs10));
      vector3_7 = Vector3.Max(lhs9, Vector3.Max(lhs10, -lhs10));
    }
    else
    {
      Vector3 lhs11 = vector3_4 + vector3_5;
      Vector3 lhs12 = Vector3.Min(lhs11, -lhs11);
      Vector3 lhs13 = Vector3.Max(lhs11, -lhs11);
      Vector3 lhs14 = vector3_4 - vector3_5;
      vector3_6 = Vector3.Min(lhs12, Vector3.Min(lhs14, -lhs14));
      vector3_7 = Vector3.Max(lhs13, Vector3.Max(lhs14, -lhs14));
    }
    Vector3 vector3_8 = (vector3_6 + vector3_7) * 0.5f;
    return new Bounds(vector3_1 + vector3_8, vector3_7 - vector3_6);
  }

  public static Matrix4x4 ChangeMatrixTranl(Matrix4x4 m, Vector3 newTransl)
  {
    m.SetColumn(3, new Vector4(newTransl.x, newTransl.y, newTransl.z, m.m33));
    return m;
  }

  public static Bounds GetWorldAABB(Matrix4x4 tf, Vector3 center, Vector3 size)
  {
    Vector3 vector3_1 = center - size * 0.5f;
    Vector3 vector3_2 = center + size * 0.5f;
    Vector3 lhs1;
    Vector3 lhs2 = lhs1 = tf.MultiplyPoint3x4(new Vector3(vector3_1.x, vector3_1.y, vector3_1.z));
    Vector3 rhs1 = tf.MultiplyPoint3x4(new Vector3(vector3_1.x, vector3_1.y, vector3_2.z));
    Vector3 lhs3 = Vector3.Min(lhs2, rhs1);
    Vector3 lhs4 = Vector3.Max(lhs1, rhs1);
    Vector3 rhs2 = tf.MultiplyPoint3x4(new Vector3(vector3_1.x, vector3_2.y, vector3_1.z));
    Vector3 lhs5 = Vector3.Min(lhs3, rhs2);
    Vector3 lhs6 = Vector3.Max(lhs4, rhs2);
    Vector3 rhs3 = tf.MultiplyPoint3x4(new Vector3(vector3_1.x, vector3_2.y, vector3_2.z));
    Vector3 lhs7 = Vector3.Min(lhs5, rhs3);
    Vector3 lhs8 = Vector3.Max(lhs6, rhs3);
    Vector3 rhs4 = tf.MultiplyPoint3x4(new Vector3(vector3_2.x, vector3_1.y, vector3_1.z));
    Vector3 lhs9 = Vector3.Min(lhs7, rhs4);
    Vector3 lhs10 = Vector3.Max(lhs8, rhs4);
    Vector3 rhs5 = tf.MultiplyPoint3x4(new Vector3(vector3_2.x, vector3_2.y, vector3_1.z));
    Vector3 lhs11 = Vector3.Min(lhs9, rhs5);
    Vector3 lhs12 = Vector3.Max(lhs10, rhs5);
    Vector3 rhs6 = tf.MultiplyPoint3x4(new Vector3(vector3_2.x, vector3_1.y, vector3_2.z));
    Vector3 lhs13 = Vector3.Min(lhs11, rhs6);
    Vector3 lhs14 = Vector3.Max(lhs12, rhs6);
    Vector3 rhs7 = tf.MultiplyPoint3x4(new Vector3(vector3_2.x, vector3_2.y, vector3_2.z));
    Vector3 vector3_3 = Vector3.Min(lhs13, rhs7);
    Vector3 vector3_4 = Vector3.Max(lhs14, rhs7);
    return new Bounds((vector3_3 + vector3_4) * 0.5f, vector3_4 - vector3_3);
  }

  public static Bounds GetWorldAABB(Matrix4x4 tf, Bounds localBounds)
  {
    return CFUtils.GetWorldAABB(tf, localBounds.center, localBounds.size);
  }

  public static Rect GetWorldRect(Matrix4x4 tf, Bounds localBounds)
  {
    Bounds worldAabb = CFUtils.GetWorldAABB(tf, localBounds);
    Vector3 min = worldAabb.min;
    Vector3 max = worldAabb.max;
    return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
  }

  public static Vector2 ClampRectInside(
    Rect rect,
    bool rectIsRound,
    Rect limiterRect,
    bool limiterIsRound)
  {
    if (!limiterIsRound)
      return CFUtils.ClampRectInsideRect(rect, limiterRect);
    return rectIsRound ? CFUtils.ClampEllipseInsideEllipse(rect, limiterRect) : CFUtils.ClampRectInsideEllipse(rect, limiterRect);
  }

  public static Vector2 ClampRectInsideEllipse(Rect rect, Rect limiterRect)
  {
    return CFUtils.ClampEllipseInsideEllipse(rect, limiterRect);
  }

  public static Vector2 ClampEllipseInsideEllipse(Rect rect, Rect limiterRect)
  {
    Vector2 vector2_1 = rect.size * 0.5f;
    Vector2 vector2_2 = limiterRect.size * 0.5f;
    Vector2 center1 = rect.center;
    Vector2 center2 = limiterRect.center;
    if ((double) vector2_1.x >= (double) vector2_2.x || (double) vector2_1.y >= (double) vector2_2.y)
    {
      Vector2 vector2_3;
      vector2_3.x = (double) vector2_1.x < (double) vector2_2.x ? ((double) center1.x >= (double) center2.x ? Mathf.Min(0.0f, (float) ((double) center2.x + (double) vector2_2.x - ((double) center1.x + (double) vector2_1.x))) : Mathf.Max(0.0f, (float) ((double) center2.x - (double) vector2_2.x - ((double) center1.x - (double) vector2_1.x)))) : center2.x - center1.x;
      vector2_3.y = (double) vector2_1.y < (double) vector2_2.y ? ((double) center1.y >= (double) center2.y ? Mathf.Min(0.0f, (float) ((double) center2.y + (double) vector2_2.y - ((double) center1.y + (double) vector2_1.y))) : Mathf.Max(0.0f, (float) ((double) center2.y - (double) vector2_2.y - ((double) center1.y - (double) vector2_1.y)))) : center2.y - center1.y;
      return vector2_3;
    }
    Vector2 vector2_4 = vector2_2 - vector2_1;
    Vector2 vector2_5 = center1 - center2;
    Vector2 vector2_6 = vector2_5;
    vector2_6.x /= vector2_4.x;
    vector2_6.y /= vector2_4.y;
    if ((double) vector2_6.sqrMagnitude < 1.0)
      return Vector2.zero;
    vector2_6.Normalize();
    vector2_6.x *= vector2_4.x;
    vector2_6.y *= vector2_4.y;
    return vector2_6 - vector2_5;
  }

  public static Vector2 ClampRectInsideRect(Rect rect, Rect limiterRect)
  {
    Vector2 center1 = rect.center;
    Vector2 center2 = limiterRect.center;
    Vector2 vector2_1 = rect.size * 0.5f;
    Vector2 vector2_2 = limiterRect.size * 0.5f;
    Vector2 vector2_3 = center1 - vector2_1;
    Vector2 vector2_4 = center1 + vector2_1;
    Vector2 vector2_5 = center2 - vector2_2;
    Vector2 vector2_6 = center2 + vector2_2;
    Vector2 zero = Vector2.zero;
    if ((double) vector2_1.x >= (double) vector2_2.x)
      zero.x = center2.x - center1.x;
    else if ((double) vector2_4.x > (double) vector2_6.x)
      zero.x = vector2_6.x - vector2_4.x;
    else if ((double) vector2_3.x < (double) vector2_5.x)
      zero.x = vector2_5.x - vector2_3.x;
    if ((double) vector2_1.y >= (double) vector2_2.y)
      zero.y = center2.y - center1.y;
    else if ((double) vector2_4.y > (double) vector2_6.y)
      zero.y = vector2_6.y - vector2_4.y;
    else if ((double) vector2_3.y < (double) vector2_5.y)
      zero.y = vector2_5.y - vector2_3.y;
    return zero;
  }

  public static Vector2 ClampInsideUnitCircle(Vector2 np)
  {
    return (double) np.sqrMagnitude >= 1.0 ? np.normalized : np;
  }

  public static Vector2 ClampInsideUnitSquare(Vector2 np)
  {
    float a = 1f;
    if ((double) np.x > 1.0 || (double) np.x < -1.0)
      a = Mathf.Abs(1f / np.x);
    if ((double) np.y > 1.0 || (double) np.y < -1.0)
      a = Mathf.Min(a, Mathf.Abs(1f / np.y));
    return (double) a >= 1.0 ? np : np * a;
  }

  public static Vector2 ClampPerAxisInsideUnitSquare(Vector2 np)
  {
    np.x = Mathf.Clamp(np.x, -1f, 1f);
    np.y = Mathf.Clamp(np.y, -1f, 1f);
    return np;
  }

  public static Vector2 ClampInsideRect(Vector2 v, Rect r)
  {
    if (r.Contains(v))
      return v;
    Vector2 center = r.center;
    Vector2 vector2 = r.size * 0.5f;
    v -= center;
    float a = 1f;
    if ((double) v.x > (double) vector2.x || (double) v.x < -(double) vector2.x)
      a = Mathf.Abs(vector2.x / v.x);
    if ((double) v.y > (double) vector2.y || (double) v.y < -(double) vector2.y)
      a = Mathf.Min(a, Mathf.Abs(vector2.y / v.y));
    return center + v * a;
  }

  public static bool IsDirDiagonal(Dir dir) => (dir - 1 & Dir.U) == Dir.U;

  public static float VecToAngle(Vector2 vec)
  {
    return CFUtils.NormalizeAnglePositive(Mathf.Atan2(vec.x, vec.y) * 57.29578f);
  }

  public static float VecToAngle(Vector2 vec, float defaultAngle, float deadZoneSq)
  {
    float sqrMagnitude = vec.sqrMagnitude;
    if ((double) sqrMagnitude < (double) deadZoneSq)
      return defaultAngle;
    if ((double) Mathf.Abs(sqrMagnitude - 1f) > 9.9999997473787516E-05)
      vec.Normalize();
    return CFUtils.NormalizeAnglePositive(Mathf.Atan2(vec.x, vec.y) * 57.29578f);
  }

  public static float DirToAngle(Dir d) => d < Dir.U || d > Dir.UL ? 0.0f : (float) (d - 1) * 45f;

  public static Dir DirFromAngle(float ang, bool as8way)
  {
    ang += as8way ? 22.5f : 45f;
    ang = CFUtils.NormalizeAnglePositive(ang);
    return !as8way ? ((double) ang >= 90.0 ? ((double) ang >= 180.0 ? ((double) ang >= 270.0 ? Dir.L : Dir.D) : Dir.R) : Dir.U) : ((double) ang >= 45.0 ? ((double) ang >= 90.0 ? ((double) ang >= 135.0 ? ((double) ang >= 180.0 ? ((double) ang >= 225.0 ? ((double) ang >= 270.0 ? ((double) ang >= 315.0 ? Dir.UL : Dir.L) : Dir.DL) : Dir.D) : Dir.DR) : Dir.R) : Dir.UR) : Dir.U);
  }

  public static Dir DirFromAngleEx(float ang, bool as8way, Dir lastDir, float magnetPow)
  {
    return lastDir != Dir.N && (double) magnetPow > 1.0 / 1000.0 && (double) Mathf.Abs(Mathf.DeltaAngle(ang, CFUtils.DirToAngle(lastDir))) < (1.0 + (double) Mathf.Clamp01(magnetPow) * 0.5) * (as8way ? 22.5 : 45.0) ? lastDir : CFUtils.DirFromAngle(ang, as8way);
  }

  public static int DirDeltaAngle(Dir dirFrom, Dir dirTo)
  {
    return dirFrom == Dir.N || dirTo == Dir.N ? 0 : Mathf.RoundToInt(Mathf.DeltaAngle(CFUtils.DirToAngle(dirFrom), CFUtils.DirToAngle(dirTo)));
  }

  public static Vector2 DirToNormal(Dir dir)
  {
    switch (dir)
    {
      case Dir.U:
        return new Vector2(0.0f, 1f);
      case Dir.UR:
        return new Vector2(0.707106769f, 0.707106769f);
      case Dir.R:
        return new Vector2(1f, 0.0f);
      case Dir.DR:
        return new Vector2(0.707106769f, -0.707106769f);
      case Dir.D:
        return new Vector2(0.0f, -1f);
      case Dir.DL:
        return new Vector2(-0.707106769f, -0.707106769f);
      case Dir.L:
        return new Vector2(-1f, 0.0f);
      case Dir.UL:
        return new Vector2(-0.707106769f, 0.707106769f);
      default:
        return Vector2.zero;
    }
  }

  public static Vector2 DirToTangent(Dir dir)
  {
    switch (dir)
    {
      case Dir.U:
        return new Vector2(1f, 0.0f);
      case Dir.UR:
        return new Vector2(0.707106769f, -0.707106769f);
      case Dir.R:
        return new Vector2(0.0f, -1f);
      case Dir.DR:
        return new Vector2(-0.707106769f, -0.707106769f);
      case Dir.D:
        return new Vector2(-1f, 0.0f);
      case Dir.DL:
        return new Vector2(-0.707106769f, 0.707106769f);
      case Dir.L:
        return new Vector2(0.0f, 1f);
      case Dir.UL:
        return new Vector2(0.707106769f, 0.707106769f);
      default:
        return Vector2.zero;
    }
  }

  public static Dir GetOppositeDir(Dir dir)
  {
    switch (dir)
    {
      case Dir.U:
        return Dir.D;
      case Dir.UR:
        return Dir.DL;
      case Dir.R:
        return Dir.L;
      case Dir.DR:
        return Dir.UL;
      case Dir.D:
        return Dir.U;
      case Dir.DL:
        return Dir.UR;
      case Dir.L:
        return Dir.R;
      case Dir.UL:
        return Dir.DR;
      default:
        return Dir.N;
    }
  }

  public static Vector2 DirToVector(Dir dir, bool circular)
  {
    switch (dir)
    {
      case Dir.U:
        return new Vector2(0.0f, 1f);
      case Dir.UR:
        return !circular ? new Vector2(1f, 1f) : new Vector2(0.707106769f, 0.707106769f).normalized;
      case Dir.R:
        return new Vector2(1f, 0.0f);
      case Dir.DR:
        return !circular ? new Vector2(1f, -1f) : new Vector2(0.707106769f, -0.707106769f).normalized;
      case Dir.D:
        return new Vector2(0.0f, -1f);
      case Dir.DL:
        return !circular ? new Vector2(-1f, -1f) : new Vector2(-0.707106769f, -0.707106769f).normalized;
      case Dir.L:
        return new Vector2(-1f, 0.0f);
      case Dir.UL:
        return !circular ? new Vector2(-1f, 1f) : new Vector2(-0.707106769f, 0.707106769f).normalized;
      default:
        return Vector2.zero;
    }
  }

  public static Dir VecToDir(Vector2 vec, bool as8way)
  {
    return CFUtils.DirFromAngle(CFUtils.VecToAngle(vec), as8way);
  }

  public static Dir VecToDir(Vector2 vec, Dir defaultDir, float deadZoneSq, bool as8way)
  {
    float sqrMagnitude = vec.sqrMagnitude;
    if ((double) sqrMagnitude <= (double) deadZoneSq)
      return defaultDir;
    if ((double) Mathf.Abs(sqrMagnitude - 1f) > 9.9999997473787516E-06)
      vec.Normalize();
    return CFUtils.DirFromAngle(CFUtils.VecToAngle(vec), as8way);
  }

  public static float NormalizeAnglePositive(float a)
  {
    if ((double) a >= 360.0)
      return Mathf.Repeat(a, 360f);
    if ((double) a >= 0.0)
      return a;
    if ((double) a <= -360.0)
      a = Mathf.Repeat(a, 360f);
    return 360f + a;
  }

  public static float SmartDeltaAngle(float startAngle, float curAngle, float lastDelta)
  {
    float num = Mathf.DeltaAngle(startAngle + lastDelta, curAngle);
    return lastDelta + num;
  }

  public static Dir DigitalToDir(bool digiU, bool digiR, bool digiD, bool digiL)
  {
    if (digiU & digiD)
      digiU = digiD = false;
    if (digiR & digiL)
      digiR = digiL = false;
    if (digiU)
    {
      if (digiR)
        return Dir.UR;
      return !digiL ? Dir.U : Dir.UL;
    }
    if (digiD)
    {
      if (digiR)
        return Dir.DR;
      return !digiL ? Dir.D : Dir.DL;
    }
    if (digiR)
      return Dir.R;
    return !digiL ? Dir.N : Dir.L;
  }

  public static Vector2 CircularToSquareJoystickVec(Vector2 circularVec)
  {
    if ((double) circularVec.sqrMagnitude < 9.9999997473787516E-06)
      return Vector2.zero;
    Vector2 vector2 = circularVec;
    Vector2 normalized = circularVec.normalized;
    Vector2 squareJoystickVec = vector2 * (Mathf.Abs(normalized.x) + Mathf.Abs(normalized.y));
    squareJoystickVec.x = Mathf.Clamp(squareJoystickVec.x, -1f, 1f);
    squareJoystickVec.y = Mathf.Clamp(squareJoystickVec.y, -1f, 1f);
    return squareJoystickVec;
  }

  public static Vector2 SquareToCircularJoystickVec(Vector2 squareVec)
  {
    if ((double) squareVec.sqrMagnitude < 9.9999997473787516E-06)
      return Vector2.zero;
    Vector2 vector2 = squareVec;
    Vector2 normalized = squareVec.normalized;
    Vector2 circularJoystickVec = vector2 / (Mathf.Abs(normalized.x) + Mathf.Abs(normalized.y));
    circularJoystickVec.x = Mathf.Clamp(circularJoystickVec.x, -1f, 1f);
    circularJoystickVec.y = Mathf.Clamp(circularJoystickVec.y, -1f, 1f);
    return circularJoystickVec;
  }

  public static int GetLineNumber(string str, int index)
  {
    int lineNumber = 1;
    int startIndex = 0;
    int num;
    for (; (num = str.IndexOf('\n', startIndex)) >= 0 && num < index; startIndex = num + 1)
      ++lineNumber;
    return lineNumber;
  }

  public static int GetEnumMaxValue(System.Type enumType)
  {
    int a = 0;
    foreach (int b in Enum.GetValues(enumType))
      a = a == 0 ? b : Mathf.Max(a, b);
    return a;
  }

  public static int CycleInt(int curId, int dir, int maxId)
  {
    curId += dir;
    if (curId < 0)
      curId = maxId;
    else if (curId > maxId)
      curId = 0;
    return curId;
  }

  public static void SetEventSystemSelectedObject(GameObject o)
  {
    EventSystem current = EventSystem.current;
    if (!((UnityEngine.Object) current != (UnityEngine.Object) null))
      return;
    current.firstSelectedGameObject = o;
    if (!(current.currentInputModule is GamepadInputModule))
      return;
    current.SetSelectedGameObject((GameObject) null, (BaseEventData) null);
    current.SetSelectedGameObject(o, (BaseEventData) null);
  }
}
