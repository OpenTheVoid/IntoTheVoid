// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGPolylineSplitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

public class BGPolylineSplitter
{
  private BGPolylineSplitter.PositionsProvider positionsProvider;
  private bool[] straightBits;
  private BGPolylineSplitter.PositionsProviderMath providerMath;
  private BGPolylineSplitter.PositionsProviderPartsPerSection providerPartsPerSection;
  private BGPolylineSplitter.PositionsProviderTotalParts providerTotalParts;

  public void Bind(
    List<Vector3> positions,
    BGCcMath math,
    BGPolylineSplitter.Config config,
    List<BGCcSplitterPolyline.PolylinePoint> points)
  {
    positions.Clear();
    points.Clear();
    bool flag = math.IsCalculated(BGCurveBaseMath.Field.Tangent);
    BGCurveBaseMath math1 = math.Math;
    int sectionsCount = math1.SectionsCount;
    int straightLinesCount = 0;
    if (!config.DoNotOptimizeStraightLines)
    {
      if (this.straightBits == null || this.straightBits.Length < sectionsCount)
        Array.Resize<bool>(ref this.straightBits, sectionsCount);
      straightLinesCount = BGPolylineSplitter.CountStraightLines(math1, this.straightBits);
    }
    this.InitProvider(ref this.positionsProvider, math, config).Build(positions, straightLinesCount, this.straightBits, points);
    if (!config.UseLocal)
      return;
    Matrix4x4 worldToLocalMatrix = config.Transform.worldToLocalMatrix;
    int count = positions.Count;
    for (int index = 0; index < count; ++index)
    {
      Vector3 position = worldToLocalMatrix.MultiplyPoint(positions[index]);
      positions[index] = position;
      BGCcSplitterPolyline.PolylinePoint point = points[index];
      points[index] = new BGCcSplitterPolyline.PolylinePoint(position, point.Distance, flag ? config.Transform.InverseTransformDirection(point.Tangent) : Vector3.zero);
    }
  }

  public static int CountStraightLines(BGCurveBaseMath math, bool[] straight)
  {
    BGCurve curve = math.Curve;
    BGCurvePointI[] points = curve.Points;
    if (points.Length == 0)
      return 0;
    int count = math.SectionInfos.Count;
    bool flag1 = straight != null;
    int num = 0;
    bool flag2 = points[0].ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    for (int index = 0; index < count; ++index)
    {
      bool flag3 = (!curve.Closed || index != count - 1 ? points[index + 1] : points[0]).ControlType == BGCurvePoint.ControlTypeEnum.Absent;
      if (flag2 & flag3)
      {
        if (flag1)
          straight[index] = true;
        ++num;
      }
      else if (flag1)
        straight[index] = false;
      flag2 = flag3;
    }
    return num;
  }

  private BGPolylineSplitter.PositionsProvider InitProvider(
    ref BGPolylineSplitter.PositionsProvider positionsProvider,
    BGCcMath math,
    BGPolylineSplitter.Config config)
  {
    BGCcSplitterPolyline.SplitModeEnum splitMode = config.SplitMode;
    bool flag = positionsProvider == null || !positionsProvider.Comply(splitMode);
    switch (splitMode)
    {
      case BGCcSplitterPolyline.SplitModeEnum.PartsTotal:
        if (flag)
        {
          if (this.providerTotalParts == null)
            this.providerTotalParts = new BGPolylineSplitter.PositionsProviderTotalParts();
          positionsProvider = (BGPolylineSplitter.PositionsProvider) this.providerTotalParts;
        }
        this.providerTotalParts.Init(math, config.PartsTotal);
        break;
      case BGCcSplitterPolyline.SplitModeEnum.PartsPerSection:
        if (flag)
        {
          if (this.providerPartsPerSection == null)
            this.providerPartsPerSection = new BGPolylineSplitter.PositionsProviderPartsPerSection();
          positionsProvider = (BGPolylineSplitter.PositionsProvider) this.providerPartsPerSection;
        }
        this.providerPartsPerSection.Init(math, config.PartsPerSection);
        break;
      default:
        if (flag)
        {
          if (this.providerMath == null)
            this.providerMath = new BGPolylineSplitter.PositionsProviderMath();
          positionsProvider = (BGPolylineSplitter.PositionsProvider) this.providerMath;
        }
        this.providerMath.Init(math);
        break;
    }
    if ((double) config.DistanceMin > 0.0 || (double) config.DistanceMax > 0.0)
    {
      if (splitMode != BGCcSplitterPolyline.SplitModeEnum.UseMathData)
        throw new Exception("DistanceMin and DistanceMax supported by SplitModeEnum.UseMathData mode only");
      positionsProvider.DistanceMin = config.DistanceMin;
      positionsProvider.DistanceMax = config.DistanceMax;
    }
    return positionsProvider;
  }

  public class Config
  {
    public bool DoNotOptimizeStraightLines;
    public BGCcSplitterPolyline.SplitModeEnum SplitMode;
    public int PartsTotal;
    public int PartsPerSection;
    public bool UseLocal;
    public Transform Transform;
    public float DistanceMin;
    public float DistanceMax;
  }

  public abstract class PositionsProvider
  {
    protected BGCcMath Math;
    private float distanceMin = -1f;
    private float distanceMax = -1f;
    protected bool LastPointAdded;
    protected bool DistanceMinConstrained;
    protected bool DistanceMaxConstrained;
    protected bool calculatingTangents;

    public float DistanceMin
    {
      get => this.distanceMin;
      set
      {
        this.distanceMin = value;
        this.DistanceMinConstrained = (double) value > 0.0;
      }
    }

    public float DistanceMax
    {
      get => this.distanceMax;
      set
      {
        this.distanceMax = value;
        this.DistanceMaxConstrained = (double) value > 0.0;
      }
    }

    public virtual void Init(BGCcMath math)
    {
      this.Math = math;
      this.LastPointAdded = false;
      this.calculatingTangents = this.Math.IsCalculated(BGCurveBaseMath.Field.Tangent);
    }

    public abstract bool Comply(BGCcSplitterPolyline.SplitModeEnum splitMode);

    public virtual void Build(
      List<Vector3> positions,
      int straightLinesCount,
      bool[] straightBits,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      BGCurveBaseMath math = this.Math.Math;
      List<BGCurveBaseMath.SectionInfo> sectionInfos = math.SectionInfos;
      int count = sectionInfos.Count;
      if (!this.DistanceMinConstrained)
      {
        BGCurveBaseMath.SectionPointInfo sectionPointInfo = math[0][0];
        positions.Add(sectionPointInfo.Position);
        points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo.Position, 0.0f, sectionPointInfo.Tangent));
      }
      for (int index = 0; index < count; ++index)
      {
        BGCurveBaseMath.SectionInfo section = sectionInfos[index];
        if ((!this.DistanceMinConstrained || (double) section.DistanceFromEndToOrigin >= (double) this.DistanceMin) && (!this.DistanceMaxConstrained || (double) section.DistanceFromStartToOrigin <= (double) this.DistanceMax))
        {
          if (straightLinesCount != 0 && straightBits[index])
          {
            BGCurveBaseMath.SectionPointInfo sectionPointInfo = section[section.PointsCount - 1];
            BGCurveBaseMath.SectionPointInfo previousPoint = section[section.PointsCount - 2];
            if (this.DistanceMinConstrained && positions.Count == 0)
              this.AddFirstPointIfNeeded(positions, section, sectionPointInfo, previousPoint, points);
            if (this.DistanceMaxConstrained && !this.LastPointAdded && (double) sectionPointInfo.DistanceToSectionStart + (double) section.DistanceFromStartToOrigin > (double) this.DistanceMax && this.AddLastPointIfNeeded(positions, section, sectionPointInfo, previousPoint, points))
              break;
            positions.Add(sectionPointInfo.Position);
            points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo.Position, section.DistanceFromEndToOrigin, sectionPointInfo.Tangent));
          }
          else
            this.FillInSplitSection(section, positions, points);
        }
      }
    }

    protected void AddFirstPointIfNeeded(
      List<Vector3> positions,
      BGCurveBaseMath.SectionInfo section,
      BGCurveBaseMath.SectionPointInfo firstPointInRange,
      BGCurveBaseMath.SectionPointInfo previousPoint,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      float num = firstPointInRange.DistanceToSectionStart + section.DistanceFromStartToOrigin - this.DistanceMin;
      if ((double) num <= 9.9999997473787516E-06)
        return;
      float ratio = (float) (1.0 - (double) num / ((double) firstPointInRange.DistanceToSectionStart - (double) previousPoint.DistanceToSectionStart));
      this.Add(section, positions, points, previousPoint, firstPointInRange, ratio);
    }

    protected bool AddLastPointIfNeeded(
      List<Vector3> positions,
      BGCurveBaseMath.SectionInfo section,
      BGCurveBaseMath.SectionPointInfo currentPoint,
      BGCurveBaseMath.SectionPointInfo previousPoint,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      float num1 = currentPoint.DistanceToSectionStart + section.DistanceFromStartToOrigin;
      if ((double) num1 <= (double) this.DistanceMax)
        return false;
      float f = Vector3.SqrMagnitude(positions[positions.Count - 1] - currentPoint.Position);
      float num2 = Vector3.SqrMagnitude(previousPoint.Position - currentPoint.Position);
      if ((double) f > (double) num2)
      {
        double num3 = (double) num1 - (double) this.DistanceMax;
        this.LastPointAdded = true;
        double num4 = (double) currentPoint.DistanceToSectionStart - (double) previousPoint.DistanceToSectionStart;
        float ratio = (float) (num3 / num4);
        this.Add(section, positions, points, previousPoint, currentPoint, ratio);
      }
      else
      {
        float num5 = Mathf.Sqrt(f);
        float ratio = (float) (1.0 - (double) (num1 - this.DistanceMax) / (double) num5);
        this.Add(section, positions, points, points[positions.Count - 1], currentPoint, ratio);
      }
      return true;
    }

    private void Add(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> positions,
      List<BGCcSplitterPolyline.PolylinePoint> points,
      BGCcSplitterPolyline.PolylinePoint previousPoint,
      BGCurveBaseMath.SectionPointInfo nextPoint,
      float ratio)
    {
      Vector3 position = Vector3.Lerp(previousPoint.Position, nextPoint.Position, ratio);
      positions.Add(position);
      points.Add(new BGCcSplitterPolyline.PolylinePoint(position, Mathf.Lerp(previousPoint.Distance, section.DistanceFromStartToOrigin + nextPoint.DistanceToSectionStart, ratio), this.calculatingTangents ? Vector3.Lerp(previousPoint.Tangent, nextPoint.Tangent, ratio) : Vector3.zero));
    }

    private void Add(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> positions,
      List<BGCcSplitterPolyline.PolylinePoint> points,
      BGCurveBaseMath.SectionPointInfo previousPoint,
      BGCurveBaseMath.SectionPointInfo nextPoint,
      float ratio)
    {
      Vector3 position = Vector3.Lerp(previousPoint.Position, nextPoint.Position, ratio);
      positions.Add(position);
      points.Add(new BGCcSplitterPolyline.PolylinePoint(position, section.DistanceFromStartToOrigin + Mathf.Lerp(previousPoint.DistanceToSectionStart, nextPoint.DistanceToSectionStart, ratio), this.calculatingTangents ? Vector3.Lerp(previousPoint.Tangent, nextPoint.Tangent, ratio) : Vector3.zero));
    }

    protected void FillIn(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> result,
      int parts,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      float num = section.Distance / (float) parts;
      for (int index = 1; index <= parts; ++index)
      {
        float distanceWithinSection = num * (float) index;
        Vector3 position;
        Vector3 tangent;
        section.CalcByDistance(distanceWithinSection, out position, out tangent, true, this.calculatingTangents);
        result.Add(position);
        points.Add(new BGCcSplitterPolyline.PolylinePoint(position, section.DistanceFromStartToOrigin + distanceWithinSection, tangent));
      }
    }

    protected abstract void FillInSplitSection(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> result,
      List<BGCcSplitterPolyline.PolylinePoint> points);
  }

  public sealed class PositionsProviderTotalParts : BGPolylineSplitter.PositionsProvider
  {
    private int parts;
    private int reminderForCurved;
    private int partsPerSectionFloor;

    public void Init(BGCcMath math, int parts)
    {
      this.Init(math);
      this.parts = parts;
    }

    public override bool Comply(BGCcSplitterPolyline.SplitModeEnum splitMode)
    {
      return splitMode == BGCcSplitterPolyline.SplitModeEnum.PartsTotal;
    }

    public override void Build(
      List<Vector3> positions,
      int straightLinesCount,
      bool[] straightBits,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      BGCurve curve = this.Math.Curve;
      List<BGCurveBaseMath.SectionInfo> sectionInfos = this.Math.Math.SectionInfos;
      int count = sectionInfos.Count;
      float f = (float) (this.parts - straightLinesCount) / (float) (count - straightLinesCount);
      this.reminderForCurved = (int) ((double) (this.parts - straightLinesCount) % (double) (count - straightLinesCount));
      this.partsPerSectionFloor = Mathf.FloorToInt(f);
      if (this.parts < count)
      {
        float distance = this.Math.GetDistance(-1);
        if (this.parts == 1)
        {
          BGCurveBaseMath.SectionPointInfo sectionPointInfo1 = sectionInfos[0][0];
          positions.Add(sectionPointInfo1.Position);
          points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo1.Position, 0.0f, sectionPointInfo1.Tangent));
          if (curve.Closed)
          {
            Vector3 tangent;
            Vector3 position = this.Math.CalcByDistanceRatio(0.5f, out tangent, false);
            positions.Add(position);
            points.Add(new BGCcSplitterPolyline.PolylinePoint(position, distance * 0.5f, tangent));
          }
          else
          {
            BGCurveBaseMath.SectionInfo sectionInfo = sectionInfos[count - 1];
            BGCurveBaseMath.SectionPointInfo sectionPointInfo2 = sectionInfo[sectionInfo.PointsCount - 1];
            positions.Add(sectionPointInfo2.Position);
            points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo2.Position, sectionInfo.DistanceFromEndToOrigin, sectionPointInfo2.Tangent));
          }
        }
        else if (this.parts == 2 && curve.Closed)
        {
          BGCurveBaseMath.SectionPointInfo sectionPointInfo = sectionInfos[0][0];
          positions.Add(sectionPointInfo.Position);
          points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo.Position, 0.0f, sectionPointInfo.Tangent));
          float distanceRatio1 = 0.333333343f;
          Vector3 tangent1;
          Vector3 position1 = this.Math.CalcByDistanceRatio(distanceRatio1, out tangent1, false);
          positions.Add(position1);
          points.Add(new BGCcSplitterPolyline.PolylinePoint(position1, distance * distanceRatio1, tangent1));
          float distanceRatio2 = 0.6666667f;
          Vector3 tangent2;
          Vector3 position2 = this.Math.CalcByDistanceRatio(distanceRatio2, out tangent2, false);
          positions.Add(position2);
          points.Add(new BGCcSplitterPolyline.PolylinePoint(position2, distance * distanceRatio2, tangent2));
        }
        else
        {
          for (int index = 0; index <= this.parts; ++index)
          {
            float distanceRatio = (float) index / (float) this.parts;
            Vector3 tangent;
            Vector3 position = this.Math.CalcByDistanceRatio(distanceRatio, out tangent, false);
            positions.Add(position);
            points.Add(new BGCcSplitterPolyline.PolylinePoint(position, distance * distanceRatio, tangent));
          }
        }
      }
      else
        base.Build(positions, straightLinesCount, straightBits, points);
    }

    protected override void FillInSplitSection(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> result,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      int partsPerSectionFloor = this.partsPerSectionFloor;
      if (this.reminderForCurved > 0)
      {
        ++partsPerSectionFloor;
        --this.reminderForCurved;
      }
      this.FillIn(section, result, partsPerSectionFloor, points);
    }
  }

  public sealed class PositionsProviderPartsPerSection : BGPolylineSplitter.PositionsProvider
  {
    private int parts;

    public void Init(BGCcMath math, int partsPerSection)
    {
      this.Init(math);
      this.parts = partsPerSection;
    }

    public override bool Comply(BGCcSplitterPolyline.SplitModeEnum splitMode)
    {
      return splitMode == BGCcSplitterPolyline.SplitModeEnum.PartsPerSection;
    }

    protected override void FillInSplitSection(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> result,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      this.FillIn(section, result, this.parts, points);
    }
  }

  public sealed class PositionsProviderMath : BGPolylineSplitter.PositionsProvider
  {
    public override bool Comply(BGCcSplitterPolyline.SplitModeEnum splitMode)
    {
      return splitMode == BGCcSplitterPolyline.SplitModeEnum.UseMathData;
    }

    protected override void FillInSplitSection(
      BGCurveBaseMath.SectionInfo section,
      List<Vector3> result,
      List<BGCcSplitterPolyline.PolylinePoint> points)
    {
      if (this.LastPointAdded)
        return;
      List<BGCurveBaseMath.SectionPointInfo> points1 = section.Points;
      int count = points1.Count;
      for (int index = 1; index < count; ++index)
      {
        BGCurveBaseMath.SectionPointInfo sectionPointInfo = points1[index];
        if (this.DistanceMinConstrained && result.Count == 0)
          this.AddFirstPointIfNeeded(result, section, sectionPointInfo, points1[index - 1], points);
        if (this.DistanceMaxConstrained && this.AddLastPointIfNeeded(result, section, sectionPointInfo, points1[index - 1], points))
          break;
        result.Add(sectionPointInfo.Position);
        points.Add(new BGCcSplitterPolyline.PolylinePoint(sectionPointInfo.Position, section.DistanceFromStartToOrigin + sectionPointInfo.DistanceToSectionStart, this.calculatingTangents ? sectionPointInfo.Tangent : Vector3.zero));
      }
    }
  }
}
