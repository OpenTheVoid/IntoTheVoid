// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.BezeirCurve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct BezeirCurve
{
  public static Vector3 JobSafe_BezeirCurveCalculate(
    NativeArray<long> fac,
    NativeArray<Vector3> points,
    float t)
  {
    Vector3 zero = Vector3.zero;
    int n = points.Length - 1;
    for (int index1 = 0; index1 <= n; ++index1)
    {
      float num = Utility.BurstChoose(n, index1, fac);
      for (int index2 = 0; index2 < n - index1; ++index2)
        num *= 1f - t;
      for (int index3 = 0; index3 < index1; ++index3)
        num *= t;
      zero += num * points[index1];
    }
    return zero;
  }
}
