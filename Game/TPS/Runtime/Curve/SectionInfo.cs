// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.SectionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct SectionInfo
{
  public byte bInited;
  public float DistanceFromStartToOrigin;
  public float DistanceFromEndToOrigin;
  internal UnsafeList<SectionPointInfo> Points;
  public Vector3 OriginalFrom;
  public Vector3 OriginalTo;
  public ControlTypeEnum OriginalFromControlType;
  public ControlTypeEnum OriginalToControlType;
  public Vector3 OriginalFromControl;
  public Vector3 OriginalToControl;
  public Vector3 OriginalFirstPointTangent;
  public Vector3 OriginalLastPointTangent;

  public int PointsCount => this.Points.Length;

  public float Distance => this.DistanceFromEndToOrigin - this.DistanceFromStartToOrigin;

  public ref SectionPointInfo ElementAt(int index) => ref this.Points.ElementAt(index);

  public void Init()
  {
    this.Points = new UnsafeList<SectionPointInfo>();
    this.bInited = (byte) 1;
  }

  public void Dispose()
  {
    if (this.bInited != (byte) 1)
      return;
    this.Points.Dispose();
  }

  internal byte Reset(CurvePoint fromPoint, CurvePoint toPoint, int pointsCount, byte skipCheck)
  {
    Vector3 positionWorld1 = fromPoint.PositionWorld;
    Vector3 positionWorld2 = toPoint.PositionWorld;
    Vector3 controlSecondWorld = fromPoint.ControlSecondWorld;
    Vector3 controlFirstWorld = toPoint.ControlFirstWorld;
    if (skipCheck == (byte) 0 && this.Points.Length == pointsCount && this.OriginalFromControlType == fromPoint.ControlType && this.OriginalToControlType == toPoint.ControlType && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalFrom.x - positionWorld1.x, this.OriginalFrom.y - positionWorld1.y, this.OriginalFrom.z - positionWorld1.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalTo.x - positionWorld2.x, this.OriginalTo.y - positionWorld2.y, this.OriginalTo.z - positionWorld2.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalFromControl.x - controlSecondWorld.x, this.OriginalFromControl.y - controlSecondWorld.y, this.OriginalFromControl.z - controlSecondWorld.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalToControl.x - controlFirstWorld.x, this.OriginalToControl.y - controlFirstWorld.y, this.OriginalToControl.z - controlFirstWorld.z)) < 9.9999999747524271E-07)
      return 0;
    this.OriginalFrom = positionWorld1;
    this.OriginalTo = positionWorld2;
    this.OriginalFromControlType = fromPoint.ControlType;
    this.OriginalToControlType = toPoint.ControlType;
    this.OriginalFromControl = controlSecondWorld;
    this.OriginalToControl = controlFirstWorld;
    return 1;
  }

  public int FindPointIndexByDistance(float distanceWithinSection)
  {
    int num1 = this.Points.Length - 1;
    int num2 = 0;
    int pointIndexByDistance = 0;
    int num3 = this.Points.Length;
    int num4 = 0;
    while (num2 < num3)
    {
      pointIndexByDistance = num2 + num3 >> 1;
      SectionPointInfo point = this.Points[pointIndexByDistance];
      if ((double) distanceWithinSection < (double) point.DistanceToSectionStart || pointIndexByDistance != num1 && (double) this.Points[pointIndexByDistance + 1].DistanceToSectionStart < (double) distanceWithinSection)
      {
        if ((double) distanceWithinSection < (double) point.DistanceToSectionStart)
          num3 = pointIndexByDistance;
        else
          num2 = pointIndexByDistance + 1;
        if (num4++ > 100)
        {
          Debug.LogError((object) "Something wrong: more than 100 iterations inside BinarySearch");
          return -1;
        }
      }
      else
        break;
    }
    return pointIndexByDistance;
  }

  public void CalcByDistance(
    float distanceWithinSection,
    out Vector3 position,
    out Vector3 tangent,
    byte calculatePosition,
    byte calculateTangent)
  {
    position = Vector3.zero;
    tangent = Vector3.zero;
    if (this.Points.Length == 2)
    {
      SectionPointInfo point1 = this.Points[0];
      if ((double) Math.Abs(this.Distance) < 9.9999997473787516E-06)
      {
        if (calculatePosition == (byte) 1)
          position = point1.Position;
        if (calculateTangent != (byte) 1)
          return;
        tangent = point1.Tangent;
      }
      else
      {
        float t = distanceWithinSection / this.Distance;
        SectionPointInfo point2 = this.Points[1];
        if (calculatePosition == (byte) 1)
          position = Vector3.Lerp(point1.Position, point2.Position, t);
        if (calculateTangent != (byte) 1)
          return;
        tangent = Vector3.Lerp(point1.Tangent, point2.Tangent, t);
      }
    }
    else
    {
      int pointIndexByDistance = this.FindPointIndexByDistance(distanceWithinSection);
      SectionPointInfo point3 = this.Points[pointIndexByDistance];
      if (pointIndexByDistance == this.Points.Length - 1)
      {
        if (calculatePosition == (byte) 1)
          position = point3.Position;
        if (calculateTangent != (byte) 1)
          return;
        tangent = point3.Tangent;
      }
      else
      {
        SectionPointInfo point4 = this.Points[pointIndexByDistance + 1];
        float num1 = point4.DistanceToSectionStart - point3.DistanceToSectionStart;
        float num2 = distanceWithinSection - point3.DistanceToSectionStart;
        float t = (double) Math.Abs(num1) < 9.9999997473787516E-06 ? 0.0f : num2 / num1;
        if (calculatePosition == (byte) 1)
          position = Vector3.Lerp(point3.Position, point4.Position, t);
        if (calculateTangent != (byte) 1)
          return;
        tangent = Vector3.Lerp(point3.Tangent, point4.Tangent, t);
      }
    }
  }
}
