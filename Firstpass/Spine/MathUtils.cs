// Decompiled with JetBrains decompiler
// Type: Spine.MathUtils
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

public static class MathUtils
{
  public const float PI = 3.14159274f;
  public const float PI2 = 6.28318548f;
  public const float RadDeg = 57.2957764f;
  public const float DegRad = 0.0174532924f;
  private const int SIN_BITS = 14;
  private const int SIN_MASK = 16383 /*0x3FFF*/;
  private const int SIN_COUNT = 16384 /*0x4000*/;
  private const float RadFull = 6.28318548f;
  private const float DegFull = 360f;
  private const float RadToIndex = 2607.59448f;
  private const float DegToIndex = 45.5111122f;
  private static float[] sin = new float[16384 /*0x4000*/];
  private static Random random = new Random();

  static MathUtils()
  {
    for (int index = 0; index < 16384 /*0x4000*/; ++index)
      MathUtils.sin[index] = (float) Math.Sin(((double) index + 0.5) / 16384.0 * 6.2831854820251465);
    for (int index = 0; index < 360; index += 90)
      MathUtils.sin[(int) ((double) index * 45.511112213134766) & 16383 /*0x3FFF*/] = (float) Math.Sin((double) index * (Math.PI / 180.0));
  }

  public static float Sin(float radians)
  {
    return MathUtils.sin[(int) ((double) radians * 2607.594482421875) & 16383 /*0x3FFF*/];
  }

  public static float Cos(float radians)
  {
    return MathUtils.sin[(int) (((double) radians + 1.5707963705062866) * 2607.594482421875) & 16383 /*0x3FFF*/];
  }

  public static float SinDeg(float degrees)
  {
    return MathUtils.sin[(int) ((double) degrees * 45.511112213134766) & 16383 /*0x3FFF*/];
  }

  public static float CosDeg(float degrees)
  {
    return MathUtils.sin[(int) (((double) degrees + 90.0) * 45.511112213134766) & 16383 /*0x3FFF*/];
  }

  public static float Atan2(float y, float x)
  {
    if ((double) x == 0.0)
    {
      if ((double) y > 0.0)
        return 1.57079637f;
      return (double) y == 0.0 ? 0.0f : -1.57079637f;
    }
    float num1 = y / x;
    if ((double) Math.Abs(num1) < 1.0)
    {
      float num2 = num1 / (float) (1.0 + 0.2800000011920929 * (double) num1 * (double) num1);
      return (double) x < 0.0 ? num2 + ((double) y < 0.0 ? -3.14159274f : 3.14159274f) : num2;
    }
    float num3 = (float) (1.5707963705062866 - (double) num1 / ((double) num1 * (double) num1 + 0.2800000011920929));
    return (double) y >= 0.0 ? num3 : num3 - 3.14159274f;
  }

  public static float Clamp(float value, float min, float max)
  {
    if ((double) value < (double) min)
      return min;
    return (double) value > (double) max ? max : value;
  }

  public static float RandomTriangle(float min, float max)
  {
    return MathUtils.RandomTriangle(min, max, (float) (((double) min + (double) max) * 0.5));
  }

  public static float RandomTriangle(float min, float max, float mode)
  {
    float num1 = (float) MathUtils.random.NextDouble();
    float num2 = max - min;
    return (double) num1 <= ((double) mode - (double) min) / (double) num2 ? min + (float) Math.Sqrt((double) num1 * (double) num2 * ((double) mode - (double) min)) : max - (float) Math.Sqrt((1.0 - (double) num1) * (double) num2 * ((double) max - (double) mode));
  }
}
