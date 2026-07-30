// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveBaseMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurveBaseMath : IDisposable
{
  protected readonly BGLiCurve curve;
  protected BGLiCurveBaseMath.Config config;
  protected readonly List<BGLiCurveBaseMath.SectionInfo> cachedSectionInfos = new List<BGLiCurveBaseMath.SectionInfo>();
  protected readonly List<BGLiCurveBaseMath.SectionInfo> poolSectionInfos = new List<BGLiCurveBaseMath.SectionInfo>();
  protected readonly List<BGLiCurveBaseMath.SectionPointInfo> poolPointInfos = new List<BGLiCurveBaseMath.SectionPointInfo>();
  protected float cachedLength;
  protected bool cachePosition;
  protected bool cacheTangent;
  protected BGLiCurveCalculatorClosestPoint closestPointCalculator;
  private int recalculatedAtFrame = -1;
  private int createdAtFrame;
  protected bool ignoreSectionChangedCheck;
  private double h;
  private double h2;
  private double h3;

  public event EventHandler ChangeRequested;

  public event EventHandler Changed;

  public bool SuppressWarning { get; set; }

  public BGLiCurve Curve => this.curve;

  public List<BGLiCurveBaseMath.SectionInfo> SectionInfos => this.cachedSectionInfos;

  public BGLiCurveBaseMath.SectionInfo this[int i] => this.cachedSectionInfos[i];

  public int SectionsCount => this.cachedSectionInfos.Count;

  public BGLiCurveBaseMath.Config Configuration => this.config;

  protected bool NeedTangentFormula
  {
    get => !this.config.UsePointPositionsToCalcTangents && this.cacheTangent;
  }

  public int PointsCount
  {
    get
    {
      if (this.SectionsCount == 0)
        return 0;
      int pointsCount = 0;
      int count = this.cachedSectionInfos.Count;
      for (int index = 0; index < count; ++index)
        pointsCount += this.cachedSectionInfos[index].PointsCount;
      return pointsCount;
    }
  }

  public BGLiCurveBaseMath(BGLiCurve curve)
    : this(curve, new BGLiCurveBaseMath.Config(BGLiCurveBaseMath.Fields.Position))
  {
  }

  public BGLiCurveBaseMath(BGLiCurve curve, BGLiCurveBaseMath.Config config)
  {
    this.curve = curve;
    curve.Changed += new EventHandler<BGLiCurveChangedArgs>(this.CurveChanged);
    this.Init(config ?? new BGLiCurveBaseMath.Config(BGLiCurveBaseMath.Fields.Position));
  }

  [Obsolete("Use another constructors")]
  public BGLiCurveBaseMath(
    BGLiCurve curve,
    bool traceChanges,
    int parts = 30,
    bool usePointPositionsToCalcTangents = false)
    : this(curve, new BGLiCurveBaseMath.Config(BGLiCurveBaseMath.Fields.Position)
    {
      Parts = parts,
      UsePointPositionsToCalcTangents = usePointPositionsToCalcTangents
    })
  {
  }

  public virtual void Init(BGLiCurveBaseMath.Config config)
  {
    if (this.config != null)
    {
      this.ignoreSectionChangedCheck = this.config.Fields == BGLiCurveBaseMath.Fields.Position && config.Fields == BGLiCurveBaseMath.Fields.PositionAndTangent;
      this.config.Update -= new EventHandler(this.ConfigOnUpdate);
    }
    else
      this.ignoreSectionChangedCheck = false;
    this.config = config;
    config.Parts = Mathf.Clamp(config.Parts, 1, 1000);
    this.config.Update += new EventHandler(this.ConfigOnUpdate);
    this.createdAtFrame = Time.frameCount;
    this.cachePosition = (BGLiCurveBaseMath.Fields.Position & config.Fields) != 0;
    this.cacheTangent = ((BGLiCurveBaseMath.Fields) 2 & config.Fields) != 0;
    if (!this.cachePosition && !this.cacheTangent)
      throw new UnityException("No fields were chosen. Create math like this: new BGLiCurveBaseMath(curve, new BGLiCurveBaseMath.Config(BGLiCurveBaseMath.Fields.Position))");
    this.AfterInit(config);
    this.Recalculate(true);
  }

  protected virtual void AfterInit(BGLiCurveBaseMath.Config config)
  {
  }

  public virtual Vector3 CalcPositionByT(
    BGLiCurvePoint from,
    BGLiCurvePoint to,
    float t,
    bool useLocal = false)
  {
    t = Mathf.Clamp01(t);
    Vector3 from1 = useLocal ? from.PositionLocal : from.PositionWorld;
    Vector3 to1 = useLocal ? to.PositionLocal : to.PositionWorld;
    Vector3 vector3;
    if (from.ControlType == BGCurvePoint.ControlTypeEnum.Absent && to.ControlType == BGCurvePoint.ControlTypeEnum.Absent)
    {
      vector3 = from1 + (to1 - from1) * t;
    }
    else
    {
      Vector3 fromControl = useLocal ? from.ControlSecondLocal + from1 : from.ControlSecondWorld;
      Vector3 toControl = useLocal ? to.ControlFirstLocal + to1 : to.ControlFirstWorld;
      vector3 = from.ControlType == BGCurvePoint.ControlTypeEnum.Absent || to.ControlType == BGCurvePoint.ControlTypeEnum.Absent ? BGCurveFormulas.BezierQuadratic(t, from1, from.ControlType == BGCurvePoint.ControlTypeEnum.Absent ? toControl : fromControl, to1) : BGCurveFormulas.BezierCubic(t, from1, fromControl, toControl, to1);
    }
    return vector3;
  }

  public virtual Vector3 CalcTangentByT(
    BGLiCurvePoint from,
    BGLiCurvePoint to,
    float t,
    bool useLocal = false)
  {
    if (this.Curve.PointsCount < 2)
      return Vector3.zero;
    t = Mathf.Clamp01(t);
    Vector3 from1 = useLocal ? from.PositionLocal : from.PositionWorld;
    Vector3 to1 = useLocal ? to.PositionLocal : to.PositionWorld;
    Vector3 vector3;
    if (from.ControlType == BGCurvePoint.ControlTypeEnum.Absent && to.ControlType == BGCurvePoint.ControlTypeEnum.Absent)
    {
      vector3 = to1 - from1;
    }
    else
    {
      Vector3 fromControl = useLocal ? from.ControlSecondLocal + from1 : from.ControlSecondWorld;
      Vector3 toControl = useLocal ? to.ControlFirstLocal + to1 : to.ControlFirstWorld;
      vector3 = from.ControlType == BGCurvePoint.ControlTypeEnum.Absent || to.ControlType == BGCurvePoint.ControlTypeEnum.Absent ? BGCurveFormulas.BezierQuadraticDerivative(t, from1, from.ControlType == BGCurvePoint.ControlTypeEnum.Absent ? toControl : fromControl, to1) : BGCurveFormulas.BezierCubicDerivative(t, from1, fromControl, toControl, to1);
    }
    return vector3.normalized;
  }

  public virtual Vector3 CalcByDistanceRatio(
    float distanceRatio,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.CalcByDistance(this.cachedLength * distanceRatio, out tangent, useLocal);
  }

  public virtual Vector3 CalcByDistance(float distance, out Vector3 tangent, bool useLocal = false)
  {
    Vector3 position;
    this.BinarySearchByDistance(distance, out position, out tangent, true, true);
    if (useLocal)
    {
      position = this.curve.InverseTransformPoint(position);
      tangent = this.curve.InverseTransformDirection(tangent);
    }
    return position;
  }

  public virtual Vector3 CalcByDistanceRatio(
    BGLiCurveBaseMath.Field field,
    float distanceRatio,
    bool useLocal = false)
  {
    return this.CalcByDistance(field, this.cachedLength * distanceRatio, useLocal);
  }

  public virtual Vector3 CalcByDistance(
    BGLiCurveBaseMath.Field field,
    float distance,
    bool useLocal = false)
  {
    bool calculatePosition = field == BGLiCurveBaseMath.Field.Position;
    Vector3 position;
    Vector3 tangent;
    this.BinarySearchByDistance(distance, out position, out tangent, calculatePosition, !calculatePosition);
    if (useLocal)
    {
      switch (field)
      {
        case BGLiCurveBaseMath.Field.Position:
          position = this.curve.InverseTransformPoint(position);
          break;
        case BGLiCurveBaseMath.Field.Tangent:
          tangent = this.curve.InverseTransformDirection(tangent);
          break;
      }
    }
    return !calculatePosition ? tangent : position;
  }

  public virtual Vector3 CalcPositionAndTangentByDistanceRatio(
    float distanceRatio,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.CalcByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public virtual Vector3 CalcPositionAndTangentByDistance(
    float distance,
    out Vector3 tangent,
    bool useLocal = false)
  {
    return this.CalcByDistance(distance, out tangent, useLocal);
  }

  public virtual Vector3 CalcPositionByDistanceRatio(float distanceRatio, bool useLocal = false)
  {
    return this.CalcByDistanceRatio(BGLiCurveBaseMath.Field.Position, distanceRatio, useLocal);
  }

  public virtual Vector3 CalcPositionByDistance(float distance, bool useLocal = false)
  {
    return this.CalcByDistance(BGLiCurveBaseMath.Field.Position, distance, useLocal);
  }

  public virtual Vector3 CalcTangentByDistanceRatio(float distanceRatio, bool useLocal = false)
  {
    return this.CalcByDistanceRatio(BGLiCurveBaseMath.Field.Tangent, distanceRatio, useLocal);
  }

  public virtual Vector3 CalcTangentByDistance(float distance, bool useLocal = false)
  {
    return this.CalcByDistance(BGLiCurveBaseMath.Field.Tangent, distance, useLocal);
  }

  public int CalcSectionIndexByDistance(float distance)
  {
    return this.FindSectionIndexByDistance(this.ClampDistance(distance));
  }

  public int CalcSectionIndexByDistanceRatio(float ratio)
  {
    return this.FindSectionIndexByDistance(this.DistanceByRatio(ratio));
  }

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    if (this.closestPointCalculator == null)
      this.closestPointCalculator = new BGLiCurveCalculatorClosestPoint(this);
    return this.closestPointCalculator.CalcPositionByClosestPoint(point, out float _, out Vector3 _, skipSectionsOptimization, skipPointsOptimization);
  }

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    out float distance,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    if (this.closestPointCalculator == null)
      this.closestPointCalculator = new BGLiCurveCalculatorClosestPoint(this);
    return this.closestPointCalculator.CalcPositionByClosestPoint(point, out distance, out Vector3 _, skipSectionsOptimization, skipPointsOptimization);
  }

  public Vector3 CalcPositionByClosestPoint(
    Vector3 point,
    out float distance,
    out Vector3 tangent,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    if (this.closestPointCalculator == null)
      this.closestPointCalculator = new BGLiCurveCalculatorClosestPoint(this);
    return this.closestPointCalculator.CalcPositionByClosestPoint(point, out distance, out tangent, skipSectionsOptimization, skipPointsOptimization);
  }

  public virtual float GetDistance(int pointIndex = -1)
  {
    if (pointIndex < 0)
      return this.cachedLength;
    return pointIndex == 0 ? 0.0f : this.cachedSectionInfos[pointIndex - 1].DistanceFromEndToOrigin;
  }

  public Vector3 GetPosition(int pointIndex)
  {
    int count = this.cachedSectionInfos.Count;
    if (count == 0 || count <= pointIndex)
      return this.curve[pointIndex].PositionWorld;
    return pointIndex >= count ? this.cachedSectionInfos[pointIndex - 1].OriginalTo : this.cachedSectionInfos[pointIndex].OriginalFrom;
  }

  public Vector3 GetControlFirst(int pointIndex)
  {
    int count = this.cachedSectionInfos.Count;
    if (count == 0)
      return this.curve[pointIndex].ControlFirstWorld;
    if (pointIndex != 0)
      return this.cachedSectionInfos[pointIndex - 1].OriginalToControl;
    return !this.curve.Closed ? this.curve[0].ControlFirstWorld : this.cachedSectionInfos[count - 1].OriginalToControl;
  }

  public Vector3 GetControlSecond(int pointIndex)
  {
    int count = this.cachedSectionInfos.Count;
    if (count == 0)
      return this.curve[pointIndex].ControlSecondWorld;
    if (pointIndex != count)
      return this.cachedSectionInfos[pointIndex].OriginalFromControl;
    return !this.curve.Closed ? this.curve[pointIndex].ControlSecondWorld : this.cachedSectionInfos[count - 1].OriginalFromControl;
  }

  public virtual bool IsCalculated(BGLiCurveBaseMath.Field field)
  {
    return (field & (BGLiCurveBaseMath.Field) this.config.Fields) != 0;
  }

  public virtual void Dispose()
  {
    this.curve.Changed -= new EventHandler<BGLiCurveChangedArgs>(this.CurveChanged);
    this.config.Update -= new EventHandler(this.ConfigOnUpdate);
    this.cachedSectionInfos.Clear();
    this.poolSectionInfos.Clear();
  }

  public Bounds GetBoundingBox(int sectionIndex, BGLiCurveBaseMath.SectionInfo section)
  {
    int num1 = section.OriginalFromControlType == BGCurvePoint.ControlTypeEnum.Absent ? 1 : 0;
    bool flag = section.OriginalToControlType == BGCurvePoint.ControlTypeEnum.Absent;
    Vector3 originalFrom = section.OriginalFrom;
    Vector3 originalTo = section.OriginalTo;
    Vector3 originalToControl = section.OriginalToControl;
    float num2 = (double) originalFrom.x > (double) originalTo.x ? originalTo.x : originalFrom.x;
    float num3 = (double) originalFrom.y > (double) originalTo.y ? originalTo.y : originalFrom.y;
    float num4 = (double) originalFrom.z > (double) originalTo.z ? originalTo.z : originalFrom.z;
    float num5 = (double) originalFrom.x < (double) originalTo.x ? originalTo.x : originalFrom.x;
    float num6 = (double) originalFrom.y < (double) originalTo.y ? originalTo.y : originalFrom.y;
    float num7 = (double) originalFrom.z < (double) originalTo.z ? originalTo.z : originalFrom.z;
    float num8;
    float num9;
    float num10;
    float num11;
    float num12;
    float num13;
    if (num1 != 0)
    {
      if (flag)
      {
        num8 = num2;
        num9 = num3;
        num10 = num4;
        num11 = num5;
        num12 = num6;
        num13 = num7;
      }
      else
      {
        num8 = (double) num2 > (double) originalToControl.x ? originalToControl.x : num2;
        num9 = (double) num3 > (double) originalToControl.y ? originalToControl.y : num3;
        num10 = (double) num4 > (double) originalToControl.z ? originalToControl.z : num4;
        num11 = (double) num5 < (double) originalToControl.x ? originalToControl.x : num5;
        num12 = (double) num6 < (double) originalToControl.y ? originalToControl.y : num6;
        num13 = (double) num7 < (double) originalToControl.z ? originalToControl.z : num7;
      }
    }
    else
    {
      Vector3 originalFromControl = section.OriginalFromControl;
      if (flag)
      {
        num8 = (double) num2 > (double) originalFromControl.x ? originalFromControl.x : num2;
        num9 = (double) num3 > (double) originalFromControl.y ? originalFromControl.y : num3;
        num10 = (double) num4 > (double) originalFromControl.z ? originalFromControl.z : num4;
        num11 = (double) num5 < (double) originalFromControl.x ? originalFromControl.x : num5;
        num12 = (double) num6 < (double) originalFromControl.y ? originalFromControl.y : num6;
        num13 = (double) num7 < (double) originalFromControl.z ? originalFromControl.z : num7;
      }
      else
      {
        float num14 = (double) num2 > (double) originalToControl.x ? originalToControl.x : num2;
        float num15 = (double) num3 > (double) originalToControl.y ? originalToControl.y : num3;
        float num16 = (double) num4 > (double) originalToControl.z ? originalToControl.z : num4;
        float num17 = (double) num5 < (double) originalToControl.x ? originalToControl.x : num5;
        float num18 = (double) num6 < (double) originalToControl.y ? originalToControl.y : num6;
        float num19 = (double) num7 < (double) originalToControl.z ? originalToControl.z : num7;
        num8 = (double) num14 > (double) originalFromControl.x ? originalFromControl.x : num14;
        num9 = (double) num15 > (double) originalFromControl.y ? originalFromControl.y : num15;
        num10 = (double) num16 > (double) originalFromControl.z ? originalFromControl.z : num16;
        num11 = (double) num17 < (double) originalFromControl.x ? originalFromControl.x : num17;
        num12 = (double) num18 < (double) originalFromControl.y ? originalFromControl.y : num18;
        num13 = (double) num19 < (double) originalFromControl.z ? originalFromControl.z : num19;
      }
    }
    Vector3 vector3 = new Vector3((num11 - num8) * 0.5f, (num12 - num9) * 0.5f, (num13 - num10) * 0.5f);
    return new Bounds()
    {
      extents = vector3,
      center = new Vector3(num8 + vector3.x, num9 + vector3.y, num10 + vector3.z)
    };
  }

  public virtual void Recalculate(bool force = false)
  {
    if (this.ChangeRequested != null)
      this.ChangeRequested((object) this, (EventArgs) null);
    force = force || this.Curve.SnapType == BGLiCurve.SnapTypeEnum.Curve;
    if (!force && this.config.ShouldUpdate != null && !this.config.ShouldUpdate())
      return;
    int count1 = this.cachedSectionInfos.Count;
    if (this.curve.PointsCount < 2)
    {
      this.cachedLength = 0.0f;
      if (count1 > 0)
        this.cachedSectionInfos.Clear();
      if (this.Changed == null)
        return;
      this.Changed((object) this, (EventArgs) null);
    }
    else
    {
      int frameCount = Time.frameCount;
      if (this.recalculatedAtFrame == frameCount && frameCount != this.createdAtFrame)
        this.Warning("We noticed you are updating math more than once per frame. This is not optimal. If you use curve.ImmediateChangeEvents by some reason, try to use curve.Transaction to wrap all the changes to one single event.");
      this.recalculatedAtFrame = frameCount;
      int pointsCount = this.curve.PointsCount;
      int num1 = this.curve.Closed ? pointsCount : pointsCount - 1;
      this.h = 1.0 / (double) this.config.Parts;
      this.h2 = this.h * this.h;
      this.h3 = this.h2 * this.h;
      if (count1 != num1)
      {
        if (count1 < num1)
        {
          int num2 = num1 - count1;
          int count2 = this.poolSectionInfos.Count;
          int num3 = num2;
          for (int index = count2 - 1; index >= 0 && num2 > 0; --num2)
          {
            this.cachedSectionInfos.Add(this.poolSectionInfos[index]);
            --index;
          }
          int count3 = num3 - num2;
          if (count3 != 0)
            this.poolSectionInfos.RemoveRange(this.poolSectionInfos.Count - count3, count3);
          if (num2 > 0)
          {
            for (int index = 0; index < num2; ++index)
              this.cachedSectionInfos.Add(new BGLiCurveBaseMath.SectionInfo());
          }
        }
        else
        {
          int count4 = count1 - num1;
          for (int index = num1; index < count1; ++index)
            this.poolSectionInfos.Add(this.cachedSectionInfos[index]);
          this.cachedSectionInfos.RemoveRange(count1 - count4, count4);
        }
      }
      for (int index = 0; index < pointsCount - 1; ++index)
        this.CalculateSection(index, this.cachedSectionInfos[index], index == 0 ? (BGLiCurveBaseMath.SectionInfo) null : this.cachedSectionInfos[index - 1], this.curve[index], this.curve[index + 1]);
      BGLiCurveBaseMath.SectionInfo cachedSectionInfo = this.cachedSectionInfos[num1 - 1];
      if (this.curve.Closed)
      {
        this.CalculateSection(num1 - 1, cachedSectionInfo, this.cachedSectionInfos[num1 - 2], this.curve[pointsCount - 1], this.curve[0]);
        if (this.cacheTangent)
          this.AdjustBoundaryPointsTangents(this.cachedSectionInfos[0], cachedSectionInfo);
      }
      this.cachedLength = cachedSectionInfo.DistanceFromEndToOrigin;
      if (this.Changed == null)
        return;
      this.Changed((object) this, (EventArgs) null);
    }
  }

  protected virtual void Warning(string message, bool condition = true, Action callback = null)
  {
    if (!condition || !Application.isPlaying)
      return;
    if (!this.SuppressWarning)
      Debug.Log((object) $"BGLiCurve[BGLiCurveBaseMath] Warning! {message}. You can suppress all warnings by using BGLiCurveBaseMath.SuppressWarning=true;");
    if (callback == null)
      return;
    callback();
  }

  protected virtual void CalculateSection(
    int index,
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurveBaseMath.SectionInfo prevSection,
    BGLiCurvePoint from,
    BGLiCurvePoint to)
  {
    if (section == null)
      section = new BGLiCurveBaseMath.SectionInfo();
    section.DistanceFromStartToOrigin = prevSection == null ? 0.0f : prevSection.DistanceFromEndToOrigin;
    bool flag = this.config.OptimizeStraightLines && from.ControlType == BGCurvePoint.ControlTypeEnum.Absent && to.ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    int pointsCount = flag ? 2 : this.config.Parts + 1;
    if (this.Reset(section, from, to, pointsCount) || this.Curve.SnapType == BGLiCurve.SnapTypeEnum.Curve)
    {
      if (flag)
      {
        this.Resize(section.points, 2);
        BGLiCurveBaseMath.SectionPointInfo point1 = section.points[0];
        BGLiCurveBaseMath.SectionPointInfo point2 = section.points[1];
        point1.Position = section.OriginalFrom;
        point2.Position = section.OriginalTo;
        point2.DistanceToSectionStart = Vector3.Distance(section.OriginalFrom, section.OriginalTo);
        if (this.cacheTangent)
        {
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo1 = point1;
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo2 = point2;
          Vector3 vector3_1 = point2.Position - point1.Position;
          Vector3 normalized;
          vector3_1 = normalized = vector3_1.normalized;
          sectionPointInfo2.Tangent = normalized;
          Vector3 vector3_2 = vector3_1;
          sectionPointInfo1.Tangent = vector3_2;
        }
      }
      else
        this.CalculateSplitSection(section, from, to);
      if (this.cacheTangent)
      {
        section.OriginalFirstPointTangent = section[0].Tangent;
        section.OriginalLastPointTangent = section[section.PointsCount - 1].Tangent;
      }
    }
    if (this.cacheTangent && prevSection != null)
      this.AdjustBoundaryPointsTangents(section, prevSection);
    section.DistanceFromEndToOrigin = section.DistanceFromStartToOrigin + section[section.PointsCount - 1].DistanceToSectionStart;
  }

  private void AdjustBoundaryPointsTangents(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurveBaseMath.SectionInfo prevSection)
  {
    if (this.IsUseDistanceToAdjustTangents(section, prevSection))
    {
      float num1 = Vector3.SqrMagnitude(section[0].Position - section[1].Position);
      float num2 = Vector3.SqrMagnitude(prevSection[prevSection.PointsCount - 1].Position - prevSection[prevSection.PointsCount - 2].Position);
      float num3 = num1 + num2;
      if ((double) Math.Abs(num3) < 9.9999997473787516E-06)
        return;
      float num4 = num1 / num3;
      float num5 = 1f - num4;
      section[0].Tangent = prevSection[prevSection.PointsCount - 1].Tangent = Vector3.Normalize(new Vector3((float) ((double) section.OriginalFirstPointTangent.x * (double) num4 + (double) prevSection.OriginalLastPointTangent.x * (double) num5), (float) ((double) section.OriginalFirstPointTangent.y * (double) num4 + (double) prevSection.OriginalLastPointTangent.y * (double) num5), (float) ((double) section.OriginalFirstPointTangent.z * (double) num4 + (double) prevSection.OriginalLastPointTangent.z * (double) num5)));
    }
    else
      section[0].Tangent = prevSection[prevSection.PointsCount - 1].Tangent = Vector3.Normalize(new Vector3(section.OriginalFirstPointTangent.x + prevSection.OriginalLastPointTangent.x, section.OriginalFirstPointTangent.y + prevSection.OriginalLastPointTangent.y, section.OriginalFirstPointTangent.z + prevSection.OriginalLastPointTangent.z));
  }

  protected virtual bool IsUseDistanceToAdjustTangents(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurveBaseMath.SectionInfo prevSection)
  {
    if (!this.config.OptimizeStraightLines || section.OriginalFromControlType != BGCurvePoint.ControlTypeEnum.Absent)
      return false;
    return section.OriginalToControlType == BGCurvePoint.ControlTypeEnum.Absent || prevSection.OriginalFromControlType == BGCurvePoint.ControlTypeEnum.Absent;
  }

  protected virtual bool Reset(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurvePoint from,
    BGLiCurvePoint to,
    int pointsCount)
  {
    return section.Reset(from, to, pointsCount, this.ignoreSectionChangedCheck);
  }

  protected virtual void CalculateSplitSection(
    BGLiCurveBaseMath.SectionInfo section,
    BGLiCurvePoint from,
    BGLiCurvePoint to)
  {
    int parts = this.config.Parts;
    this.Resize(section.points, parts + 1);
    List<BGLiCurveBaseMath.SectionPointInfo> points = section.points;
    Vector3 originalFrom = section.OriginalFrom;
    Vector3 originalTo = section.OriginalTo;
    Vector3 vector3_1 = section.OriginalFromControl;
    Vector3 originalToControl = section.OriginalToControl;
    bool flag1 = from.ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    bool flag2 = to.ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    int num1 = flag1 & flag2 ? 1 : 0;
    bool flag3 = !flag1 && !flag2;
    if (((num1 != 0 ? 0 : (!flag3 ? 1 : 0)) & (flag1 ? 1 : 0)) != 0)
      vector3_1 = originalToControl;
    bool flag4 = this.curve.SnapType == BGLiCurve.SnapTypeEnum.Curve;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo1 = points[0] ?? (section.points[0] = new BGLiCurveBaseMath.SectionPointInfo());
    sectionPointInfo1.Position = originalFrom;
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo2 = points[parts] ?? (section.points[parts] = new BGLiCurveBaseMath.SectionPointInfo());
    sectionPointInfo2.Position = originalTo;
    if (num1 != 0)
    {
      double x = (double) originalFrom.x;
      double y = (double) originalFrom.y;
      double z = (double) originalFrom.z;
      double num2 = ((double) originalTo.x - (double) originalFrom.x) / (double) parts;
      double num3 = ((double) originalTo.y - (double) originalFrom.y) / (double) parts;
      double num4 = ((double) originalTo.z - (double) originalFrom.z) / (double) parts;
      Vector3 vector3_2 = Vector3.zero;
      Vector3 vector3_3;
      if (this.cacheTangent)
      {
        vector3_3 = originalTo - originalFrom;
        vector3_2 = vector3_3.normalized;
      }
      sectionPointInfo2.DistanceToSectionStart = Vector3.Distance(originalTo, originalFrom);
      float num5 = sectionPointInfo2.DistanceToSectionStart / (float) parts;
      for (int index = 1; index < parts; ++index)
      {
        BGLiCurveBaseMath.SectionPointInfo sectionPointInfo3 = points[index];
        x += num2;
        y += num3;
        z += num4;
        Vector3 pos = new Vector3((float) x, (float) y, (float) z);
        if (flag4)
          this.curve.ApplySnapping(ref pos);
        sectionPointInfo3.Position = pos;
        if (this.cacheTangent)
        {
          if (this.config.UsePointPositionsToCalcTangents)
          {
            BGLiCurveBaseMath.SectionPointInfo sectionPointInfo4 = section[index - 1];
            Vector3 position = sectionPointInfo4.Position;
            Vector3 vector3_4 = new Vector3(pos.x - position.x, pos.y - position.y, pos.z - position.z);
            float num6 = (float) Math.Sqrt((double) vector3_4.x * (double) vector3_4.x + (double) vector3_4.y * (double) vector3_4.y + (double) vector3_4.z * (double) vector3_4.z);
            vector3_4 = (double) num6 > 9.99999974737875E-06 ? new Vector3(vector3_4.x / num6, vector3_4.y / num6, vector3_4.z / num6) : Vector3.zero;
            sectionPointInfo3.Tangent = vector3_3 = vector3_4;
            sectionPointInfo4.Tangent = vector3_3;
          }
          else
            sectionPointInfo3.Tangent = vector3_2;
        }
        sectionPointInfo3.DistanceToSectionStart = num5 * (float) index;
      }
      if (this.cacheTangent)
      {
        BGLiCurveBaseMath.SectionPointInfo sectionPointInfo5 = sectionPointInfo1;
        sectionPointInfo2.Tangent = vector3_3 = vector3_2;
        Vector3 vector3_5 = vector3_3;
        sectionPointInfo5.Tangent = vector3_5;
      }
    }
    else
    {
      double num7 = 0.0;
      double num8 = 0.0;
      double num9 = 0.0;
      double num10 = 0.0;
      double num11 = 0.0;
      double num12 = 0.0;
      if (flag3)
      {
        double num13 = 3.0 * ((double) vector3_1.x - (double) originalFrom.x);
        double num14 = 3.0 * ((double) vector3_1.y - (double) originalFrom.y);
        double num15 = 3.0 * ((double) vector3_1.z - (double) originalFrom.z);
        double num16 = 3.0 * ((double) originalToControl.x - (double) vector3_1.x) - num13;
        double num17 = 3.0 * ((double) originalToControl.y - (double) vector3_1.y) - num14;
        double num18 = 3.0 * ((double) originalToControl.z - (double) vector3_1.z) - num15;
        double num19 = (double) originalTo.x - (double) originalFrom.x - num13 - num16;
        double num20 = (double) originalTo.y - (double) originalFrom.y - num14 - num17;
        double num21 = (double) originalTo.z - (double) originalFrom.z - num15 - num18;
        double x = (double) originalFrom.x;
        double y = (double) originalFrom.y;
        double z = (double) originalFrom.z;
        double h3 = this.h3;
        double num22 = num19 * h3;
        double num23 = 6.0 * num22;
        double num24 = num20 * this.h3;
        double num25 = 6.0 * num24;
        double num26 = num21 * this.h3;
        double num27 = 6.0 * num26;
        double num28 = num16 * this.h2;
        double num29 = num17 * this.h2;
        double num30 = num18 * this.h2;
        double num31 = num22 + num28 + num13 * this.h;
        double num32 = num24 + num29 + num14 * this.h;
        double num33 = num26 + num30 + num15 * this.h;
        double num34 = num23 + 2.0 * num28;
        double num35 = num25 + 2.0 * num29;
        double num36 = num27 + 2.0 * num30;
        double num37 = num23;
        double num38 = num25;
        double num39 = num27;
        double num40 = 0.0;
        double num41 = 0.0;
        double num42 = 0.0;
        if (this.cacheTangent && !this.config.UsePointPositionsToCalcTangents)
        {
          double num43 = 6.0 * ((double) originalFrom.x - 2.0 * (double) vector3_1.x + (double) originalToControl.x);
          double num44 = 6.0 * ((double) originalFrom.y - 2.0 * (double) vector3_1.y + (double) originalToControl.y);
          double num45 = 6.0 * ((double) originalFrom.z - 2.0 * (double) vector3_1.z + (double) originalToControl.z);
          double num46 = 3.0 * (-(double) originalFrom.x + 3.0 * (double) vector3_1.x - 3.0 * (double) originalToControl.x + (double) originalTo.x);
          double num47 = 3.0 * (-(double) originalFrom.y + 3.0 * (double) vector3_1.y - 3.0 * (double) originalToControl.y + (double) originalTo.y);
          double num48 = 3.0 * (-(double) originalFrom.z + 3.0 * (double) vector3_1.z - 3.0 * (double) originalToControl.z + (double) originalTo.z);
          double num49 = num46 * this.h2;
          double num50 = num47 * this.h2;
          double h2 = this.h2;
          double num51 = num48 * h2;
          num10 = num49 + num43 * this.h;
          num11 = num50 + num44 * this.h;
          num12 = num51 + num45 * this.h;
          num40 = 2.0 * num49;
          num41 = 2.0 * num50;
          num42 = 2.0 * num51;
          num7 = num13;
          num8 = num14;
          num9 = num15;
          double num52 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
          sectionPointInfo1.Tangent = num52 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num52), (float) (num8 / num52), (float) (num9 / num52)) : Vector3.zero;
        }
        for (int index = 1; index < parts; ++index)
        {
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo6 = points[index];
          x += num31;
          y += num32;
          z += num33;
          num31 += num34;
          num32 += num35;
          num33 += num36;
          num34 += num37;
          num35 += num38;
          num36 += num39;
          Vector3 pos = new Vector3((float) x, (float) y, (float) z);
          if (flag4)
            this.curve.ApplySnapping(ref pos);
          sectionPointInfo6.Position = pos;
          if (this.cacheTangent)
          {
            if (this.config.UsePointPositionsToCalcTangents)
            {
              BGLiCurveBaseMath.SectionPointInfo sectionPointInfo7 = section[index - 1];
              Vector3 position = sectionPointInfo7.Position;
              Vector3 vector3_6 = new Vector3(pos.x - position.x, pos.y - position.y, pos.z - position.z);
              float num53 = (float) Math.Sqrt((double) vector3_6.x * (double) vector3_6.x + (double) vector3_6.y * (double) vector3_6.y + (double) vector3_6.z * (double) vector3_6.z);
              vector3_6 = (double) num53 > 9.99999974737875E-06 ? new Vector3(vector3_6.x / num53, vector3_6.y / num53, vector3_6.z / num53) : Vector3.zero;
              sectionPointInfo7.Tangent = sectionPointInfo6.Tangent = vector3_6;
            }
            else
            {
              num7 += num10;
              num8 += num11;
              num9 += num12;
              num10 += num40;
              num11 += num41;
              num12 += num42;
              double num54 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
              sectionPointInfo6.Tangent = num54 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num54), (float) (num8 / num54), (float) (num9 / num54)) : Vector3.zero;
            }
          }
          Vector3 position1 = section[index - 1].Position;
          double num55 = (double) pos.x - (double) position1.x;
          double num56 = (double) pos.y - (double) position1.y;
          double num57 = (double) pos.z - (double) position1.z;
          sectionPointInfo6.DistanceToSectionStart = section[index - 1].DistanceToSectionStart + (float) Math.Sqrt(num55 * num55 + num56 * num56 + num57 * num57);
        }
      }
      else
      {
        double num58 = 2.0 * ((double) vector3_1.x - (double) originalFrom.x);
        double num59 = 2.0 * ((double) vector3_1.y - (double) originalFrom.y);
        double num60 = 2.0 * ((double) vector3_1.z - (double) originalFrom.z);
        double num61 = (double) originalFrom.x - 2.0 * (double) vector3_1.x + (double) originalTo.x;
        double num62 = (double) originalFrom.y - 2.0 * (double) vector3_1.y + (double) originalTo.y;
        double num63 = (double) originalFrom.z - 2.0 * (double) vector3_1.z + (double) originalTo.z;
        double num64 = num61 * this.h2 + num58 * this.h;
        double num65 = num62 * this.h2 + num59 * this.h;
        double num66 = num63 * this.h2 + num60 * this.h;
        double num67 = 2.0 * num61 * this.h2;
        double num68 = 2.0 * num62 * this.h2;
        double num69 = 2.0 * num63 * this.h2;
        double x = (double) originalFrom.x;
        double y = (double) originalFrom.y;
        double z = (double) originalFrom.z;
        if (this.cacheTangent && !this.config.UsePointPositionsToCalcTangents)
        {
          double num70 = 2.0 * ((double) originalFrom.x - 2.0 * (double) vector3_1.x + (double) originalTo.x);
          double num71 = 2.0 * ((double) originalFrom.y - 2.0 * (double) vector3_1.y + (double) originalTo.y);
          double num72 = 2.0 * ((double) originalFrom.z - 2.0 * (double) vector3_1.z + (double) originalTo.z);
          num10 = num70 * this.h;
          num11 = num71 * this.h;
          double h = this.h;
          num12 = num72 * h;
          num7 = 2.0 * ((double) vector3_1.x - (double) originalFrom.x);
          num8 = 2.0 * ((double) vector3_1.y - (double) originalFrom.y);
          num9 = 2.0 * ((double) vector3_1.z - (double) originalFrom.z);
          double num73 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
          sectionPointInfo1.Tangent = num73 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num73), (float) (num8 / num73), (float) (num9 / num73)) : Vector3.zero;
        }
        for (int index = 1; index < parts; ++index)
        {
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo8 = points[index];
          x += num64;
          y += num65;
          z += num66;
          num64 += num67;
          num65 += num68;
          num66 += num69;
          Vector3 pos = new Vector3((float) x, (float) y, (float) z);
          if (flag4)
            this.curve.ApplySnapping(ref pos);
          sectionPointInfo8.Position = pos;
          if (this.cacheTangent)
          {
            if (this.config.UsePointPositionsToCalcTangents)
            {
              BGLiCurveBaseMath.SectionPointInfo sectionPointInfo9 = section[index - 1];
              Vector3 position = sectionPointInfo9.Position;
              Vector3 vector3_7 = new Vector3(pos.x - position.x, pos.y - position.y, pos.z - position.z);
              float num74 = (float) Math.Sqrt((double) vector3_7.x * (double) vector3_7.x + (double) vector3_7.y * (double) vector3_7.y + (double) vector3_7.z * (double) vector3_7.z);
              vector3_7 = (double) num74 > 9.99999974737875E-06 ? new Vector3(vector3_7.x / num74, vector3_7.y / num74, vector3_7.z / num74) : Vector3.zero;
              sectionPointInfo9.Tangent = sectionPointInfo8.Tangent = vector3_7;
            }
            else
            {
              num7 += num10;
              num8 += num11;
              num9 += num12;
              double num75 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
              sectionPointInfo8.Tangent = num75 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num75), (float) (num8 / num75), (float) (num9 / num75)) : Vector3.zero;
            }
          }
          Vector3 position2 = section[index - 1].Position;
          double num76 = (double) pos.x - (double) position2.x;
          double num77 = (double) pos.y - (double) position2.y;
          double num78 = (double) pos.z - (double) position2.z;
          sectionPointInfo8.DistanceToSectionStart = section[index - 1].DistanceToSectionStart + (float) Math.Sqrt(num76 * num76 + num77 * num77 + num78 * num78);
        }
      }
      if (this.cacheTangent && !this.config.UsePointPositionsToCalcTangents)
      {
        double num79 = num7 + num10;
        double num80 = num8 + num11;
        double num81 = num9 + num12;
        double num82 = Math.Sqrt(num79 * num79 + num80 * num80 + num81 * num81);
        sectionPointInfo2.Tangent = num82 > 9.99999974737875E-06 ? new Vector3((float) (num79 / num82), (float) (num80 / num82), (float) (num81 / num82)) : Vector3.zero;
      }
    }
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo10 = section[parts - 1];
    Vector3 position3 = sectionPointInfo10.Position;
    Vector3 position4 = sectionPointInfo2.Position;
    double x1 = (double) position4.x - (double) position3.x;
    double y1 = (double) position4.y - (double) position3.y;
    double z1 = (double) position4.z - (double) position3.z;
    sectionPointInfo2.DistanceToSectionStart = sectionPointInfo10.DistanceToSectionStart + (float) Math.Sqrt(x1 * x1 + y1 * y1 + z1 * z1);
    if (!this.cacheTangent || !this.config.UsePointPositionsToCalcTangents)
      return;
    Vector3 vector3_8 = new Vector3((float) x1, (float) y1, (float) z1);
    float num83 = (float) Math.Sqrt((double) vector3_8.x * (double) vector3_8.x + (double) vector3_8.y * (double) vector3_8.y + (double) vector3_8.z * (double) vector3_8.z);
    Vector3 vector3_9 = (double) num83 > 9.99999974737875E-06 ? new Vector3(vector3_8.x / num83, vector3_8.y / num83, vector3_8.z / num83) : Vector3.zero;
    sectionPointInfo2.Tangent = vector3_9;
  }

  protected virtual void BinarySearchByDistance(
    float distance,
    out Vector3 position,
    out Vector3 tangent,
    bool calculatePosition,
    bool calculateTangent)
  {
    switch (this.curve.PointsCount)
    {
      case 0:
        position = Vector3.zero;
        tangent = Vector3.zero;
        break;
      case 1:
        position = this.curve[0].PositionWorld;
        tangent = Vector3.zero;
        break;
      default:
        if (this.cachedSectionInfos.Count == 0)
        {
          position = Vector3.zero;
          tangent = Vector3.zero;
          break;
        }
        if ((double) distance < 0.0)
          distance = 0.0f;
        else if ((double) distance > (double) this.cachedLength)
          distance = this.cachedLength;
        if (calculateTangent && ((BGLiCurveBaseMath.Fields) 2 & this.config.Fields) == (BGLiCurveBaseMath.Fields) 0)
          throw new UnityException("Can not calculate tangent, cause it was not included in the 'fields' constructor parameter. For example, use new BGLiCurveBaseMath(curve, new BGLiCurveBaseMath.Config(BGLiCurveBaseMath.Fields.PositionAndTangent))to calculate world's position and tangent");
        BGLiCurveBaseMath.SectionInfo cachedSectionInfo = this.cachedSectionInfos[this.FindSectionIndexByDistance(distance)];
        cachedSectionInfo.CalcByDistance(distance - cachedSectionInfo.DistanceFromStartToOrigin, out position, out tangent, calculatePosition, calculateTangent);
        break;
    }
  }

  protected int FindSectionIndexByDistance(float distance)
  {
    int num1 = 0;
    int index = 0;
    int num2 = this.cachedSectionInfos.Count;
    int num3 = 0;
    while (num1 < num2)
    {
      index = num1 + num2 >> 1;
      BGLiCurveBaseMath.SectionInfo cachedSectionInfo = this.cachedSectionInfos[index];
      if ((double) distance < (double) cachedSectionInfo.DistanceFromStartToOrigin || (double) distance > (double) cachedSectionInfo.DistanceFromEndToOrigin)
      {
        if ((double) distance < (double) cachedSectionInfo.DistanceFromStartToOrigin)
          num2 = index;
        else
          num1 = index + 1;
        if (num3++ > 100)
          throw new UnityException("Something wrong: more than 100 iterations inside BinarySearch");
      }
      else
        break;
    }
    return index;
  }

  protected float DistanceByRatio(float distanceRatio)
  {
    return this.GetDistance() * Mathf.Clamp01(distanceRatio);
  }

  protected float ClampDistance(float distance) => Mathf.Clamp(distance, 0.0f, this.GetDistance());

  public override string ToString()
  {
    return $"Base Math for curve ({this.Curve?.ToString()}), sections={this.SectionsCount.ToString()}";
  }

  protected void Resize(List<BGLiCurveBaseMath.SectionPointInfo> points, int size)
  {
    int count = points.Count;
    if (count == size)
      return;
    if (count < size)
    {
      int num = this.poolPointInfos.Count - 1;
      for (int index = count; index < size; ++index)
        points.Add(num >= 0 ? this.poolPointInfos[num--] : new BGLiCurveBaseMath.SectionPointInfo());
      if (num == this.poolPointInfos.Count - 1)
        return;
      this.poolPointInfos.RemoveRange(num + 1, this.poolPointInfos.Count - 1 - num);
    }
    else
    {
      for (int index = size; index < count; ++index)
        this.poolPointInfos.Add(points[index]);
      points.RemoveRange(size, count - size);
    }
  }

  private void CurveChanged(object sender, BGLiCurveChangedArgs e)
  {
    this.ignoreSectionChangedCheck = e != null && e.ChangeType == BGLiCurveChangedArgs.ChangeTypeEnum.Snap;
    this.Recalculate();
    this.ignoreSectionChangedCheck = false;
  }

  private void ConfigOnUpdate(object sender, EventArgs eventArgs) => this.Recalculate(true);

  public enum Field
  {
    Position = 1,
    Tangent = 2,
  }

  public enum Fields
  {
    Position = 1,
    PositionAndTangent = 3,
  }

  public class Config
  {
    public BGLiCurveBaseMath.Fields Fields = BGLiCurveBaseMath.Fields.Position;
    public int Parts = 30;
    public bool UsePointPositionsToCalcTangents;
    public bool OptimizeStraightLines;
    public Func<bool> ShouldUpdate;

    public event EventHandler Update;

    public Config()
    {
    }

    public Config(BGLiCurveBaseMath.Fields fields) => this.Fields = fields;

    protected bool Equals(BGLiCurveBaseMath.Config other)
    {
      return this.Fields == other.Fields && this.Parts == other.Parts && this.UsePointPositionsToCalcTangents == other.UsePointPositionsToCalcTangents && this.OptimizeStraightLines == other.OptimizeStraightLines;
    }

    public override bool Equals(object obj)
    {
      if (obj == null)
        return false;
      if (this == obj)
        return true;
      return !(obj.GetType() != this.GetType()) && this.Equals((BGLiCurveBaseMath.Config) obj);
    }

    public override int GetHashCode()
    {
      return (((int) this.Fields * 397 ^ this.Parts) * 397 ^ this.UsePointPositionsToCalcTangents.GetHashCode()) * 397 ^ this.OptimizeStraightLines.GetHashCode();
    }

    public void FireUpdate()
    {
      if (this.Update == null)
        return;
      this.Update((object) this, (EventArgs) null);
    }
  }

  public class SectionInfo
  {
    public float DistanceFromStartToOrigin;
    public float DistanceFromEndToOrigin;
    protected internal readonly List<BGLiCurveBaseMath.SectionPointInfo> points = new List<BGLiCurveBaseMath.SectionPointInfo>();
    public Vector3 OriginalFrom;
    public Vector3 OriginalTo;
    public BGCurvePoint.ControlTypeEnum OriginalFromControlType;
    public BGCurvePoint.ControlTypeEnum OriginalToControlType;
    public Vector3 OriginalFromControl;
    public Vector3 OriginalToControl;
    public Vector3 OriginalFirstPointTangent;
    public Vector3 OriginalLastPointTangent;

    public List<BGLiCurveBaseMath.SectionPointInfo> Points => this.points;

    public int PointsCount => this.points.Count;

    public float Distance => this.DistanceFromEndToOrigin - this.DistanceFromStartToOrigin;

    public override string ToString() => $"Section distance=({this.Distance.ToString()})";

    public BGLiCurveBaseMath.SectionPointInfo this[int i]
    {
      get => this.points[i];
      set => this.points[i] = value;
    }

    protected internal bool Reset(
      BGLiCurvePoint fromPoint,
      BGLiCurvePoint toPoint,
      int pointsCount,
      bool skipCheck)
    {
      Vector3 positionWorld1 = fromPoint.PositionWorld;
      Vector3 positionWorld2 = toPoint.PositionWorld;
      Vector3 controlSecondWorld = fromPoint.ControlSecondWorld;
      Vector3 controlFirstWorld = toPoint.ControlFirstWorld;
      if (!skipCheck && this.points.Count == pointsCount && this.OriginalFromControlType == fromPoint.ControlType && this.OriginalToControlType == toPoint.ControlType && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalFrom.x - positionWorld1.x, this.OriginalFrom.y - positionWorld1.y, this.OriginalFrom.z - positionWorld1.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalTo.x - positionWorld2.x, this.OriginalTo.y - positionWorld2.y, this.OriginalTo.z - positionWorld2.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalFromControl.x - controlSecondWorld.x, this.OriginalFromControl.y - controlSecondWorld.y, this.OriginalFromControl.z - controlSecondWorld.z)) < 9.9999999747524271E-07 && (double) Vector3.SqrMagnitude(new Vector3(this.OriginalToControl.x - controlFirstWorld.x, this.OriginalToControl.y - controlFirstWorld.y, this.OriginalToControl.z - controlFirstWorld.z)) < 9.9999999747524271E-07)
        return false;
      this.OriginalFrom = positionWorld1;
      this.OriginalTo = positionWorld2;
      this.OriginalFromControlType = fromPoint.ControlType;
      this.OriginalToControlType = toPoint.ControlType;
      this.OriginalFromControl = controlSecondWorld;
      this.OriginalToControl = controlFirstWorld;
      return true;
    }

    public int FindPointIndexByDistance(float distanceWithinSection)
    {
      int num1 = this.points.Count - 1;
      int num2 = 0;
      int index = 0;
      int num3 = this.points.Count;
      int num4 = 0;
      while (num2 < num3)
      {
        index = num2 + num3 >> 1;
        BGLiCurveBaseMath.SectionPointInfo point = this.points[index];
        if ((double) distanceWithinSection < (double) point.DistanceToSectionStart || index != num1 && (double) this.points[index + 1].DistanceToSectionStart < (double) distanceWithinSection)
        {
          if ((double) distanceWithinSection < (double) point.DistanceToSectionStart)
            num3 = index;
          else
            num2 = index + 1;
          if (num4++ > 100)
            throw new UnityException("Something wrong: more than 100 iterations inside BinarySearch");
        }
        else
          break;
      }
      return index;
    }

    public void CalcByDistance(
      float distanceWithinSection,
      out Vector3 position,
      out Vector3 tangent,
      bool calculatePosition,
      bool calculateTangent)
    {
      position = Vector3.zero;
      tangent = Vector3.zero;
      if (this.points.Count == 2)
      {
        BGLiCurveBaseMath.SectionPointInfo point1 = this.points[0];
        if ((double) Math.Abs(this.Distance) < 9.9999997473787516E-06)
        {
          if (calculatePosition)
            position = point1.Position;
          if (!calculateTangent)
            return;
          tangent = point1.Tangent;
        }
        else
        {
          float t = distanceWithinSection / this.Distance;
          BGLiCurveBaseMath.SectionPointInfo point2 = this.points[1];
          if (calculatePosition)
            position = Vector3.Lerp(point1.Position, point2.Position, t);
          if (!calculateTangent)
            return;
          tangent = Vector3.Lerp(point1.Tangent, point2.Tangent, t);
        }
      }
      else
      {
        int pointIndexByDistance = this.FindPointIndexByDistance(distanceWithinSection);
        BGLiCurveBaseMath.SectionPointInfo point3 = this.points[pointIndexByDistance];
        if (pointIndexByDistance == this.points.Count - 1)
        {
          if (calculatePosition)
            position = point3.Position;
          if (!calculateTangent)
            return;
          tangent = point3.Tangent;
        }
        else
        {
          BGLiCurveBaseMath.SectionPointInfo point4 = this.points[pointIndexByDistance + 1];
          float num1 = point4.DistanceToSectionStart - point3.DistanceToSectionStart;
          float num2 = distanceWithinSection - point3.DistanceToSectionStart;
          float t = (double) Math.Abs(num1) < 9.9999997473787516E-06 ? 0.0f : num2 / num1;
          if (calculatePosition)
            position = Vector3.Lerp(point3.Position, point4.Position, t);
          if (!calculateTangent)
            return;
          tangent = Vector3.Lerp(point3.Tangent, point4.Tangent, t);
        }
      }
    }
  }

  public class SectionPointInfo
  {
    public Vector3 Position;
    public float DistanceToSectionStart;
    public Vector3 Tangent;

    internal Vector3 GetField(BGLiCurveBaseMath.Field field)
    {
      if (field == BGLiCurveBaseMath.Field.Position)
        return this.Position;
      if (field == BGLiCurveBaseMath.Field.Tangent)
        return this.Tangent;
      throw new UnityException("Unknown field=" + field.ToString());
    }

    internal Vector3 LerpTo(
      BGLiCurveBaseMath.Field field,
      BGLiCurveBaseMath.SectionPointInfo to,
      float ratio)
    {
      return Vector3.Lerp(this.GetField(field), to.GetField(field), ratio);
    }

    public override string ToString() => $"Point at ({this.Position.ToString()})";
  }
}
