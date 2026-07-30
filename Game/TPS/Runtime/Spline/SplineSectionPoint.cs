// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Spline.SplineSectionPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Collections;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Spline;

[Serializable]
public struct SplineSectionPoint
{
  public SplinePoint sectionPoint;
  public Vector3 tangent;
  public float distanceFromStart;

  public override bool Equals(object obj)
  {
    SplineSectionPoint splineSectionPoint = (SplineSectionPoint) obj;
    return (double) (this.tangent - splineSectionPoint.tangent).sqrMagnitude < 1.0 / 1000.0 & (double) this.distanceFromStart - (double) splineSectionPoint.distanceFromStart < 1.0 / 1000.0 && this.sectionPoint.Equals((object) splineSectionPoint.sectionPoint);
  }

  public override int GetHashCode()
  {
    return ((unchecked(-1285106862 * -1521134295) + this.sectionPoint.GetHashCode()) * -1521134295 + this.tangent.GetHashCode()) * -1521134295 + this.distanceFromStart.GetHashCode();
  }

  public static SplinePoint JobSafe_CalcPositionByRatio(
    NativeArray<SplineSectionPoint> SectionPoints,
    float ratio,
    byte splineClosed,
    out Vector3 tangent)
  {
    ratio = splineClosed != (byte) 1 ? Mathf.Clamp01(ratio) : Mathf.Repeat(ratio, 1f);
    float length = 1f / (float) SectionPoints.Length;
    float t = Mathf.Repeat(ratio, length) / length;
    int num1 = Mathf.FloorToInt(ratio * (float) SectionPoints.Length);
    int num2 = num1 + 1;
    int index1 = Mathf.Clamp(num1, 0, SectionPoints.Length - 1);
    tangent = SectionPoints[index1].tangent;
    if (index1 == SectionPoints.Length - 1)
      return SectionPoints[index1].sectionPoint;
    int index2 = Mathf.Clamp(num2, 0, SectionPoints.Length - 1);
    SplineSectionPoint splineSectionPoint1 = SectionPoints[index1];
    SplineSectionPoint splineSectionPoint2 = SectionPoints[index2];
    return new SplinePoint()
    {
      position = Vector3.Lerp(splineSectionPoint1.sectionPoint.position, splineSectionPoint2.sectionPoint.position, t),
      rotation = Quaternion.Slerp(splineSectionPoint1.sectionPoint.rotation, splineSectionPoint2.sectionPoint.rotation, t),
      scale = Vector3.Lerp(splineSectionPoint1.sectionPoint.scale, splineSectionPoint2.sectionPoint.scale, t)
    };
  }

  public static SplinePoint JobSafe_CalcPositionByDistance(
    NativeArray<SplineSectionPoint> SectionPoints,
    float distance,
    byte splineClosed,
    out Vector3 tangent,
    out int index)
  {
    float distanceFromStart = SectionPoints[SectionPoints.Length - 1].distanceFromStart;
    float num = 0.0f;
    if (splineClosed == (byte) 1)
    {
      distance = Mathf.Repeat(distance, distanceFromStart);
    }
    else
    {
      distance = Mathf.Clamp(distance, 0.0f, distanceFromStart);
      num = Mathf.Max(distance - distanceFromStart, 0.0f);
    }
    double f = (double) Mathf.Clamp(distance / distanceFromStart * (float) (SectionPoints.Length - 1), 0.0f, (float) (SectionPoints.Length - 1));
    int index1 = Mathf.FloorToInt((float) f);
    if (index1 < 0)
      index1 = 0;
    if (index1 >= SectionPoints.Length - 1)
      index1 = SectionPoints.Length - 2;
    int index2 = index1 + 1;
    float t = (float) f - (float) index1;
    index = index1;
    tangent = SectionPoints[index1].tangent;
    if (index1 == SectionPoints.Length - 1)
      return SectionPoints[index1].sectionPoint;
    SplineSectionPoint splineSectionPoint1 = SectionPoints[index1];
    SplineSectionPoint splineSectionPoint2 = SectionPoints[index2];
    SplinePoint splinePoint = new SplinePoint();
    splinePoint.position = Vector3.Lerp(splineSectionPoint1.sectionPoint.position, splineSectionPoint2.sectionPoint.position, t);
    splinePoint.rotation = Quaternion.Slerp(splineSectionPoint1.sectionPoint.rotation, splineSectionPoint2.sectionPoint.rotation, t);
    splinePoint.scale = Vector3.Lerp(splineSectionPoint1.sectionPoint.scale, splineSectionPoint2.sectionPoint.scale, t);
    tangent = Vector3.Lerp(splineSectionPoint1.tangent, splineSectionPoint2.tangent, t);
    if ((double) num > 0.0)
      splinePoint.position += tangent * num;
    return splinePoint;
  }
}
