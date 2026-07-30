// Decompiled with JetBrains decompiler
// Type: Exploder.Utils.Hull2D
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Exploder.Utils;

internal class Hull2D
{
  public static void Sort(Vector2[] array)
  {
    Array.Sort<Vector2>(array, (Comparison<Vector2>) ((value0, value1) =>
    {
      int num = value0.x.CompareTo(value1.x);
      return num != 0 ? num : value0.y.CompareTo(value1.y);
    }));
  }

  public static void DumpArray(Vector2[] array)
  {
    foreach (Vector2 vector2 in array)
      Debug.Log((object) ("V: " + vector2.ToString()));
  }

  public static Vector2[] ChainHull2D(Vector2[] Pnts)
  {
    int length1 = Pnts.Length;
    int length2 = 0;
    Hull2D.Sort(Pnts);
    Vector2[] vector2Array1 = new Vector2[2 * length1];
    for (int index = 0; index < length1; ++index)
    {
      while (length2 >= 2 && (double) Hull2D.Hull2DCross(ref vector2Array1[length2 - 2], ref vector2Array1[length2 - 1], ref Pnts[index]) <= 0.0)
        --length2;
      vector2Array1[length2++] = Pnts[index];
    }
    int index1 = length1 - 2;
    int num = length2 + 1;
    for (; index1 >= 0; --index1)
    {
      while (length2 >= num && (double) Hull2D.Hull2DCross(ref vector2Array1[length2 - 2], ref vector2Array1[length2 - 1], ref Pnts[index1]) <= 0.0)
        --length2;
      vector2Array1[length2++] = Pnts[index1];
    }
    Vector2[] vector2Array2 = new Vector2[length2];
    for (int index2 = 0; index2 < length2; ++index2)
      vector2Array2[index2] = vector2Array1[index2];
    return vector2Array2;
  }

  private static float Hull2DCross(ref Vector2 O, ref Vector2 A, ref Vector2 B)
  {
    return (float) (((double) A.x - (double) O.x) * ((double) B.y - (double) O.y) - ((double) A.y - (double) O.y) * ((double) B.x - (double) O.x));
  }
}
