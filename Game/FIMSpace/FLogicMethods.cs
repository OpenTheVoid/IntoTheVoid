// Decompiled with JetBrains decompiler
// Type: FIMSpace.FLogicMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace;

public static class FLogicMethods
{
  public static float Lerp(this float from, float to, float value)
  {
    return (double) to != (double) from ? Mathf.Clamp((float) (((double) value - (double) from) / ((double) to - (double) from)), -1f, 1f) : 0.0f;
  }

  public static float InverseLerp(float from, float to, float value)
  {
    return (double) to != (double) from ? Mathf.Clamp((float) (((double) value - (double) from) / ((double) to - (double) from)), -1f, 1f) : 0.0f;
  }

  public static float InverseLerpUnclamped(float xx, float yy, float value)
  {
    return (double) yy - (double) xx == 0.0 ? 0.0f : (float) (((double) value - (double) xx) / ((double) yy - (double) xx));
  }

  public static float FLerp(float a, float b, float t, float factor = 0.01f)
  {
    float num1 = b;
    if ((double) num1 > (double) a)
      b += factor;
    else
      b -= factor;
    float num2 = Mathf.LerpUnclamped(a, b, t);
    if ((double) num1 > (double) a)
    {
      if ((double) num2 >= (double) num1)
        return num1;
    }
    else if ((double) num2 <= (double) num1)
      return num1;
    return num2;
  }

  public static int IntLerp(int a, int b, float t)
  {
    int source = 0;
    FLogicMethods.IntLerp(ref source, a, b, t);
    return source;
  }

  public static void IntLerp(ref int source, int a, int b, float t)
  {
    source = Mathf.RoundToInt((float) a * (1f - t)) + Mathf.RoundToInt((float) b * t);
  }

  public static void IntLerp(ref int source, int b, float t)
  {
    FLogicMethods.IntLerp(ref source, source, b, t);
  }

  public static float FAbs(this float value)
  {
    if ((double) value < 0.0)
      value = -value;
    return value;
  }

  public static float HyperCurve(this float value)
  {
    return (float) (-(1.0 / (3.2000000476837158 * (double) value - 4.0)) - 0.25);
  }

  public static float TopDownDistanceManhattan(this Vector3 a, Vector3 b)
  {
    return 0.0f + (a.x - b.x).FAbs() + (a.z - b.z).FAbs();
  }

  public static float TopDownDistance(this Vector3 a, Vector3 b)
  {
    a.y = a.z;
    b.y = b.z;
    return Vector2.Distance((Vector2) a, (Vector2) b);
  }

  public static float DistanceManhattan(this Vector3 a, Vector3 b)
  {
    return 0.0f + (a.x - b.x).FAbs() + (a.y - b.y).FAbs() + (a.z - b.z).FAbs();
  }

  public static float WrapAngle(float angle)
  {
    angle %= 360f;
    return (double) angle > 180.0 ? angle - 360f : angle;
  }

  public static Vector3 WrapVector(Vector3 angles)
  {
    return new Vector3(FLogicMethods.WrapAngle(angles.x), FLogicMethods.WrapAngle(angles.y), FLogicMethods.WrapAngle(angles.z));
  }

  public static float UnwrapAngle(float angle)
  {
    if ((double) angle >= 0.0)
      return angle;
    angle = (float) (-(double) angle % 360.0);
    return 360f - angle;
  }

  public static Vector3 UnwrapVector(Vector3 angles)
  {
    return new Vector3(FLogicMethods.UnwrapAngle(angles.x), FLogicMethods.UnwrapAngle(angles.y), FLogicMethods.UnwrapAngle(angles.z));
  }

  public static bool IsAlmostEqual(float val, float to, int afterComma = 2, float addRange = 0.0f)
  {
    float num = 1f / Mathf.Pow(10f, (float) afterComma) + addRange;
    return (double) val > (double) to - (double) num && (double) val < (double) to + (double) num || (double) val == (double) to;
  }

  public static Quaternion TopDownAngle(Vector3 from, Vector3 to)
  {
    from.y = 0.0f;
    to.y = 0.0f;
    return Quaternion.LookRotation(to - from);
  }

  public static Quaternion TopDownAnglePosition2D(Vector2 from, Vector2 to, float offset = 0.0f)
  {
    Vector2 vector2 = to - from;
    return Quaternion.AngleAxis(Mathf.Atan2(vector2.y, vector2.x) * 57.29578f + offset, Vector3.forward);
  }
}
