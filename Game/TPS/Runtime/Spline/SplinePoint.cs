// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplinePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[Serializable]
public struct SplinePoint(Vector3 position, Quaternion rotation, Vector3 scale)
{
  public Vector3 position = position;
  public Quaternion rotation = rotation;
  public Vector3 scale = scale;

  public override bool Equals(object obj)
  {
    SplinePoint splinePoint = (SplinePoint) obj;
    Vector3 vector3 = this.position - splinePoint.position;
    int num1 = (double) vector3.sqrMagnitude < 1.0 / 1000.0 ? 1 : 0;
    vector3 = this.rotation.eulerAngles - splinePoint.rotation.eulerAngles;
    bool flag1 = (double) vector3.sqrMagnitude < 1.0 / 1000.0;
    vector3 = this.scale - splinePoint.scale;
    bool flag2 = (double) vector3.sqrMagnitude < 1.0 / 1000.0;
    int num2 = flag1 ? 1 : 0;
    return (num1 & num2 & (flag2 ? 1 : 0)) != 0;
  }

  public override int GetHashCode()
  {
    return ((unchecked(-1285106862 * -1521134295) + this.position.GetHashCode()) * -1521134295 + this.rotation.GetHashCode()) * -1521134295 + this.scale.GetHashCode();
  }

  public static bool IsHandle(SplineMode mode, int index)
  {
    return mode == SplineMode.Bezier && index % 3 != 0;
  }

  public static int GetAnchorIndex(SplineMode mode, int index)
  {
    if (mode != SplineMode.Bezier)
      return index;
    switch (index % 3)
    {
      case 1:
        return index - 1;
      case 2:
        return index + 1;
      default:
        return index;
    }
  }

  public static void GetHandleIndexes(
    SplineMode mode,
    bool isClosed,
    int pointCount,
    int index,
    out int handleIndex0,
    out int handleIndex1)
  {
    if (mode != SplineMode.Bezier)
    {
      handleIndex0 = index;
      handleIndex1 = index;
    }
    else
    {
      int anchorIndex = SplinePoint.GetAnchorIndex(mode, index);
      handleIndex0 = anchorIndex - 1;
      handleIndex1 = anchorIndex + 1;
      if (!isClosed)
        return;
      if (handleIndex0 == -1)
        handleIndex0 = pointCount - 1;
      if (handleIndex1 != pointCount)
        return;
      handleIndex1 = 1;
    }
  }
}
