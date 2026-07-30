// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveAdaptiveMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurveAdaptiveMath(BGLiCurve curve, BGLiCurveAdaptiveMath.ConfigAdaptive config) : 
  BGLiCurveBaseMath(curve, (BGLiCurveBaseMath.Config) config)
{
  public const float MinTolerance = 0.1f;
  public const float MaxTolerance = 0.999975f;
  public const float DistanceTolerance = 0.01f;
  private const int RecursionLimit = 24;
  private bool ignoreSectionChangedCheckOverride;
  private float toleranceRatio;
  private float toleranceRatioSquared;
  private float tolerance;

  public override void Init(BGLiCurveBaseMath.Config config)
  {
    this.tolerance = Mathf.Clamp(((BGLiCurveAdaptiveMath.ConfigAdaptive) config).Tolerance, 0.1f, 0.999975f);
    this.tolerance *= this.tolerance;
    this.tolerance *= this.tolerance;
    this.toleranceRatio = (float) (1.0 / (1.0 - (double) this.tolerance));
    this.toleranceRatioSquared = this.toleranceRatio * this.toleranceRatio;
    this.ignoreSectionChangedCheckOverride = this.config == null || (double) Math.Abs(((BGLiCurveAdaptiveMath.ConfigAdaptive) this.config).Tolerance - this.tolerance) > 9.9999997473787516E-06;
    base.Init(config);
  }

  protected override bool Reset(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurvePoint from,
    BGLiCurvePoint to,
    int pointsCount)
  {
    return section.Reset(from, to, section.PointsCount, this.ignoreSectionChangedCheck || this.ignoreSectionChangedCheckOverride);
  }

  protected override bool IsUseDistanceToAdjustTangents(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurveBaseMath.SectionInfo prevSection)
  {
    return true;
  }

  protected override void CalculateSplitSection(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurvePoint from,
    BGLiCurvePoint to)
  {
    bool calcTangents = this.cacheTangent && !this.config.UsePointPositionsToCalcTangents;
    List<BGLiCurveBaseMath.SectionPointInfo> points = section.points;
    int count = points.Count;
    for (int index = 0; index < count; ++index)
      this.poolPointInfos.Add(points[index]);
    points.Clear();
    Vector3 originalFrom = section.OriginalFrom;
    Vector3 originalFromControl = section.OriginalFromControl;
    Vector3 originalToControl = section.OriginalToControl;
    Vector3 originalTo = section.OriginalTo;
    int num1 = (section.OriginalFromControlType != BGCurvePoint.ControlTypeEnum.Absent ? 2 : 0) + (section.OriginalToControlType != BGCurvePoint.ControlTypeEnum.Absent ? 1 : 0);
    int index1 = this.poolPointInfos.Count - 1;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo1;
    if (index1 >= 0)
    {
      sectionPointInfo1 = this.poolPointInfos[index1];
      this.poolPointInfos.RemoveAt(index1);
    }
    else
      sectionPointInfo1 = new BGLiCurveBaseMath.SectionPointInfo();
    sectionPointInfo1.Position = originalFrom;
    sectionPointInfo1.DistanceToSectionStart = 0.0f;
    points.Add(sectionPointInfo1);
    switch (num1)
    {
      case 1:
        this.RecursiveQuadraticSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalToControl.x, (double) originalToControl.y, (double) originalToControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, true, calcTangents, 0.0, 1.0);
        break;
      case 2:
        this.RecursiveQuadraticSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalFromControl.x, (double) originalFromControl.y, (double) originalFromControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, false, calcTangents, 0.0, 1.0);
        break;
      case 3:
        this.RecursiveCubicSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalFromControl.x, (double) originalFromControl.y, (double) originalFromControl.z, (double) originalToControl.x, (double) originalToControl.y, (double) originalToControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, calcTangents, 0.0, 1.0);
        break;
    }
    int index2 = this.poolPointInfos.Count - 1;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo2;
    if (index2 >= 0)
    {
      sectionPointInfo2 = this.poolPointInfos[index2];
      this.poolPointInfos.RemoveAt(index2);
    }
    else
      sectionPointInfo2 = new BGLiCurveBaseMath.SectionPointInfo();
    sectionPointInfo2.Position = originalTo;
    points.Add(sectionPointInfo2);
    bool flag = this.cacheTangent && this.config.UsePointPositionsToCalcTangents;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo3 = points[0];
    for (int index3 = 1; index3 < points.Count; ++index3)
    {
      BGLiCurveBaseMath.SectionPointInfo sectionPointInfo4 = points[index3];
      Vector3 position1 = sectionPointInfo4.Position;
      Vector3 position2 = sectionPointInfo3.Position;
      double num2 = (double) position1.x - (double) position2.x;
      double num3 = (double) position1.y - (double) position2.y;
      double num4 = (double) position1.z - (double) position2.z;
      sectionPointInfo4.DistanceToSectionStart = sectionPointInfo3.DistanceToSectionStart + (float) Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4);
      if (flag)
        sectionPointInfo4.Tangent = Vector3.Normalize(position1 - position2);
      sectionPointInfo3 = sectionPointInfo4;
    }
    if (!this.cacheTangent)
      return;
    if (this.config.UsePointPositionsToCalcTangents)
    {
      sectionPointInfo1.Tangent = (points[1].Position - sectionPointInfo1.Position).normalized;
      sectionPointInfo2.Tangent = points[points.Count - 2].Tangent;
    }
    else
    {
      switch (num1)
      {
        case 0:
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo5 = sectionPointInfo1;
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo6 = sectionPointInfo2;
          Vector3 vector3_1 = sectionPointInfo2.Position - sectionPointInfo1.Position;
          Vector3 normalized;
          vector3_1 = normalized = vector3_1.normalized;
          sectionPointInfo6.Tangent = normalized;
          Vector3 vector3_2 = vector3_1;
          sectionPointInfo5.Tangent = vector3_2;
          break;
        case 1:
          sectionPointInfo1.Tangent = Vector3.Normalize(section.OriginalToControl - section.OriginalFrom);
          sectionPointInfo2.Tangent = Vector3.Normalize(section.OriginalTo - section.OriginalToControl);
          break;
        case 2:
          sectionPointInfo1.Tangent = Vector3.Normalize(section.OriginalFromControl - section.OriginalFrom);
          sectionPointInfo2.Tangent = Vector3.Normalize(section.OriginalTo - section.OriginalFromControl);
          break;
        case 3:
          sectionPointInfo1.Tangent = Vector3.Normalize(section.OriginalFromControl - section.OriginalFrom);
          sectionPointInfo2.Tangent = Vector3.Normalize(section.OriginalTo - section.OriginalToControl);
          break;
      }
    }
  }

  private void RecursiveQuadraticSplit(
    BGLiCurveBaseMath.SectionInfo section,
    double x0,
    double y0,
    double z0,
    double x1,
    double y1,
    double z1,
    double x2,
    double y2,
    double z2,
    int level,
    bool useSecond,
    bool calcTangents,
    double fromT,
    double toT)
  {
    if (level > 24)
      return;
    double num1 = x0 - x1;
    double num2 = y0 - y1;
    double num3 = z0 - z1;
    double num4 = x1 - x2;
    double num5 = y1 - y2;
    double num6 = z1 - z2;
    double num7 = x0 - x2;
    double num8 = y0 - y2;
    double num9 = z0 - z2;
    double num10 = num7 * num7 + num8 * num8 + num9 * num9;
    double num11 = num1 * num1 + num2 * num2 + num3 * num3;
    double num12 = num4 * num4 + num5 * num5 + num6 * num6;
    double num13 = num10 * (double) this.toleranceRatioSquared - num11 - num12;
    if (4.0 * num11 * num12 < num13 * num13 || num10 + num11 + num12 < 0.0099999997764825821)
      return;
    double x1_1 = (x0 + x1) * 0.5;
    double y1_1 = (y0 + y1) * 0.5;
    double z1_1 = (z0 + z1) * 0.5;
    double x1_2 = (x1 + x2) * 0.5;
    double y1_2 = (y1 + y2) * 0.5;
    double z1_2 = (z1 + z2) * 0.5;
    double num14 = (x1_1 + x1_2) * 0.5;
    double num15 = (y1_1 + y1_2) * 0.5;
    double num16 = (z1_1 + z1_2) * 0.5;
    double num17 = calcTangents ? (fromT + toT) * 0.5 : 0.0;
    Vector3 pos = new Vector3((float) num14, (float) num15, (float) num16);
    if (this.curve.SnapType == BGLiCurve.SnapTypeEnum.Curve)
      this.curve.ApplySnapping(ref pos);
    this.RecursiveQuadraticSplit(section, x0, y0, z0, x1_1, y1_1, z1_1, num14, num15, num16, level + 1, useSecond, calcTangents, fromT, num17);
    int index = this.poolPointInfos.Count - 1;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo;
    if (index >= 0)
    {
      sectionPointInfo = this.poolPointInfos[index];
      this.poolPointInfos.RemoveAt(index);
    }
    else
      sectionPointInfo = new BGLiCurveBaseMath.SectionPointInfo();
    sectionPointInfo.Position = pos;
    section.points.Add(sectionPointInfo);
    if (calcTangents)
    {
      Vector3 vector3 = useSecond ? section.OriginalToControl : section.OriginalFromControl;
      sectionPointInfo.Tangent = Vector3.Normalize((float) (2.0 * (1.0 - num17)) * (vector3 - section.OriginalFrom) + 2f * (float) num17 * (section.OriginalTo - vector3));
    }
    this.RecursiveQuadraticSplit(section, num14, num15, num16, x1_2, y1_2, z1_2, x2, y2, z2, level + 1, useSecond, calcTangents, num17, toT);
  }

  private void RecursiveCubicSplit(
    BGLiCurveBaseMath.SectionInfo section,
    double x0,
    double y0,
    double z0,
    double x1,
    double y1,
    double z1,
    double x2,
    double y2,
    double z2,
    double x3,
    double y3,
    double z3,
    int level,
    bool calcTangents,
    double fromT,
    double toT)
  {
    if (level > 24)
      return;
    double num1 = x0 - x1;
    double num2 = y0 - y1;
    double num3 = z0 - z1;
    double num4 = x1 - x2;
    double num5 = y1 - y2;
    double num6 = z1 - z2;
    double num7 = x2 - x3;
    double num8 = y2 - y3;
    double num9 = z2 - z3;
    double num10 = x0 - x3;
    double num11 = y0 - y3;
    double num12 = z0 - z3;
    double num13 = num10 * num10 + num11 * num11 + num12 * num12;
    double num14 = num1 * num1 + num2 * num2 + num3 * num3;
    double num15 = num4 * num4 + num5 * num5 + num6 * num6;
    double num16 = num7 * num7 + num8 * num8 + num9 * num9;
    if (Math.Sqrt(num14 * num15) + Math.Sqrt(num15 * num16) + Math.Sqrt(num14 * num16) < (num13 * (double) this.toleranceRatioSquared - num14 - num15 - num16) * 0.5 || num13 + num14 + num15 + num16 < 0.0099999997764825821)
      return;
    double x1_1 = (x0 + x1) * 0.5;
    double y1_1 = (y0 + y1) * 0.5;
    double z1_1 = (z0 + z1) * 0.5;
    double num17 = (x1 + x2) * 0.5;
    double num18 = (y1 + y2) * 0.5;
    double num19 = (z1 + z2) * 0.5;
    double x2_1 = (x2 + x3) * 0.5;
    double y2_1 = (y2 + y3) * 0.5;
    double z2_1 = (z2 + z3) * 0.5;
    double x2_2 = (x1_1 + num17) * 0.5;
    double y2_2 = (y1_1 + num18) * 0.5;
    double z2_2 = (z1_1 + num19) * 0.5;
    double x1_2 = (num17 + x2_1) * 0.5;
    double y1_2 = (num18 + y2_1) * 0.5;
    double z1_2 = (num19 + z2_1) * 0.5;
    double num20 = (x2_2 + x1_2) * 0.5;
    double num21 = (y2_2 + y1_2) * 0.5;
    double num22 = (z2_2 + z1_2) * 0.5;
    double num23 = calcTangents ? (fromT + toT) * 0.5 : 0.0;
    Vector3 pos = new Vector3((float) num20, (float) num21, (float) num22);
    if (this.curve.SnapType == BGLiCurve.SnapTypeEnum.Curve)
      this.curve.ApplySnapping(ref pos);
    this.RecursiveCubicSplit(section, x0, y0, z0, x1_1, y1_1, z1_1, x2_2, y2_2, z2_2, num20, num21, num22, level + 1, calcTangents, fromT, num23);
    int index = this.poolPointInfos.Count - 1;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo;
    if (index >= 0)
    {
      sectionPointInfo = this.poolPointInfos[index];
      this.poolPointInfos.RemoveAt(index);
    }
    else
      sectionPointInfo = new BGLiCurveBaseMath.SectionPointInfo();
    sectionPointInfo.Position = pos;
    section.points.Add(sectionPointInfo);
    if (calcTangents)
    {
      double num24 = 1.0 - num23;
      sectionPointInfo.Tangent = Vector3.Normalize(3f * (float) (num24 * num24) * (section.OriginalFromControl - section.OriginalFrom) + 6f * (float) (num24 * num23) * (section.OriginalToControl - section.OriginalFromControl) + 3f * (float) (num23 * num23) * (section.OriginalTo - section.OriginalToControl));
    }
    this.RecursiveCubicSplit(section, num20, num21, num22, x1_2, y1_2, z1_2, x2_1, y2_1, z2_1, x3, y3, z3, level + 1, calcTangents, num23, toT);
  }

  public override string ToString()
  {
    return $"Adaptive Math for curve ({this.Curve?.ToString()}), sections={this.SectionsCount.ToString()}";
  }

  public class ConfigAdaptive(BGLiCurveBaseMath.Fields fields) : BGLiCurveBaseMath.Config(fields)
  {
    public float Tolerance = 0.2f;
  }
}
