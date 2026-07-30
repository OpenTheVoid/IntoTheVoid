// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadMath
{
  public static readonly Vector3 InfinityVector3 = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

  public static Vector2 SmoothDampVector2(
    Vector2 current,
    Vector2 target,
    ref Vector2 currentVelocity,
    float time)
  {
    float x1 = currentVelocity.x;
    float y1 = currentVelocity.y;
    double x2 = (double) Mathf.SmoothDamp(current.x, target.x, ref x1, time);
    float num = Mathf.SmoothDamp(current.y, target.y, ref y1, time);
    currentVelocity.x = x1;
    currentVelocity.y = y1;
    double y2 = (double) num;
    return new Vector2((float) x2, (float) y2);
  }

  public static Vector2 ClosestPoint(Rect rect, Vector2 point)
  {
    if (rect.Contains(point))
      return point;
    float x = point.x;
    float y = point.y;
    if ((double) x < (double) rect.xMin)
      x = rect.xMin;
    else if ((double) x > (double) rect.xMax)
      x = rect.xMax;
    if ((double) y < (double) rect.yMin)
      y = rect.yMin;
    else if ((double) y > (double) rect.yMax)
      y = rect.yMax;
    return new Vector2(x, y);
  }

  public static Vector2 ClosestPoint(Bounds bounds, Vector2 point)
  {
    if (bounds.Contains((Vector3) point))
      return point;
    float x = point.x;
    float y = point.y;
    if ((double) x < (double) bounds.min.x)
      x = bounds.min.x;
    else if ((double) x > (double) bounds.max.x)
      x = bounds.max.x;
    if ((double) y < (double) bounds.min.y)
      y = bounds.min.y;
    else if ((double) y > (double) bounds.max.y)
      y = bounds.max.y;
    return new Vector2(x, y);
  }

  public static Vector3 Round(Vector3 v)
  {
    return new Vector3(Mathf.Round(v.x), Mathf.Round(v.y), Mathf.Round(v.z));
  }

  public static Rect Expand(Rect a, Rect b)
  {
    return new Rect(Mathf.Min(a.x, b.y), Mathf.Min(a.y, b.y), Mathf.Max(a.xMax, b.xMax) - Mathf.Min(a.xMin, b.xMin), Mathf.Max(a.yMax, b.yMax) - Mathf.Min(a.yMin, b.yMin));
  }

  public static Rect Translate(Rect r, Vector2 delta)
  {
    return new Rect(r.x + delta.x, r.y + delta.y, r.width, r.height);
  }

  public static Rect Scale(Rect r, Vector2 scale)
  {
    return new Rect(r.x * scale.x, r.y * scale.y, r.width * scale.x, r.height * scale.y);
  }

  public static bool Overlaps(Rect a, Rect b)
  {
    return (double) a.xMin < (double) b.xMax && (double) a.xMax > (double) b.xMin && (double) a.yMin < (double) b.yMax && (double) a.yMax > (double) b.yMin;
  }

  public static bool Approximately(Vector3 a, Vector3 b)
  {
    return Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y) && Mathf.Approximately(a.z, b.z);
  }

  public static bool Approximately(Vector4 a, Vector4 b)
  {
    return Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y) && Mathf.Approximately(a.z, b.z) && Mathf.Approximately(a.w, b.w);
  }

  public static bool Approximately(Quaternion a, Quaternion b)
  {
    return Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y) && Mathf.Approximately(a.z, b.z) && Mathf.Approximately(a.w, b.w);
  }

  public static string ToRoman(int number)
  {
    string[][] strArray = new string[4][]
    {
      new string[10]
      {
        "",
        "I",
        "II",
        "III",
        "IV",
        "V",
        "VI",
        "VII",
        "VIII",
        "IX"
      },
      new string[10]
      {
        "",
        "X",
        "XX",
        "XXX",
        "XL",
        "L",
        "LX",
        "LXX",
        "LXXX",
        "XC"
      },
      new string[10]
      {
        "",
        "C",
        "CC",
        "CCC",
        "CD",
        "D",
        "DC",
        "DCC",
        "DCCC",
        "CM"
      },
      new string[4]{ "", "M", "MM", "MMM" }
    };
    char[] array = MadMath.ToArray(MadMath.Reverse(number.ToString()));
    int length = array.Length;
    string roman = "";
    int index = length;
    while (index-- > 0)
      roman += strArray[index][int.Parse(array[index].ToString())];
    return roman;
  }

  private static string Reverse(string str)
  {
    string str1 = "";
    for (int index = str.Length - 1; index >= 0; --index)
      str1 += str[index].ToString();
    return str1;
  }

  private static char[] ToArray(string str)
  {
    char[] array = new char[str.Length];
    for (int index = 0; index < str.Length; ++index)
      array[index] = str[index];
    return array;
  }
}
