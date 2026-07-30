// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveMath
{
  public MathTypeEnum mathType;
  private TPS.RunTime.Curve.Curve curve;
  private Config config;
  internal UnsafeList<SectionInfo> CachedSectionInfos;
  private UnsafeList<SectionInfo> poolSectionInfos;
  private NativeList<SectionPointInfo> poolPointInfos;
  private float cachedLength;
  private byte cachePosition;
  private byte cacheTangent;
  private int recalculatedAtFrame;
  private int createdAtFrame;
  private byte ignoreSectionChangedCheck;
  private double h;
  private double h2;
  private double h3;
  public byte bInited;
  public const float MinTolerance = 0.1f;
  public const float MaxTolerance = 0.999975f;
  public const float DistanceTolerance = 0.01f;
  private const int RecursionLimit = 24;
  private byte ignoreSectionChangedCheckOverride;
  private float toleranceRatio;
  private float toleranceRatioSquared;
  private float tolerance;

  public TPS.RunTime.Curve.Curve Curve
  {
    get => this.curve;
    set => this.curve = value;
  }

  public Config Configuration => this.config;

  private byte NeedTangentFormula
  {
    get => (byte) ((uint) this.config.UsePointPositionsToCalcTangents & (uint) this.cacheTangent);
  }

  public int PointsCount
  {
    get
    {
      if (this.CachedSectionInfos.Length == 0)
        return 0;
      int pointsCount = 0;
      int length = this.CachedSectionInfos.Length;
      for (int index = 0; index < length; ++index)
        pointsCount += this.CachedSectionInfos[index].PointsCount;
      return pointsCount;
    }
  }

  public void Init(TPS.RunTime.Curve.Curve curve, Config config, int recalculatedAtFrame = -1)
  {
    this.curve = curve;
    this.recalculatedAtFrame = recalculatedAtFrame;
    this.CachedSectionInfos = new UnsafeList<SectionInfo>();
    this.poolSectionInfos = new UnsafeList<SectionInfo>();
    this.poolPointInfos = new NativeList<SectionPointInfo>((Allocator.Persistent));
    if (this.mathType == MathTypeEnum.Adaptive)
    {
      this.tolerance = Mathf.Clamp(config.Tolerance, 0.1f, 0.999975f);
      this.tolerance *= this.tolerance;
      this.tolerance *= this.tolerance;
      this.toleranceRatio = (float) (1.0 / (1.0 - (double) this.tolerance));
      this.toleranceRatioSquared = this.toleranceRatio * this.toleranceRatio;
      this.ignoreSectionChangedCheckOverride = config.bInited == (byte) 0 || (double) Math.Abs(this.config.Tolerance - this.tolerance) > 9.9999997473787516E-06 ? (byte) 1 : (byte) 0;
    }
    this.ignoreSectionChangedCheck = config.bInited != (byte) 1 ? (byte) 0 : (this.config.Fields != Fields.Position || config.Fields != Fields.PositionAndTangent ? (byte) 0 : (byte) 1);
    this.config = config;
    config.Parts = Mathf.Clamp(config.Parts, 1, 1000);
    this.createdAtFrame = Time.frameCount;
    this.cachePosition = (Fields.Position & config.Fields) != (Fields) 0 ? (byte) 1 : (byte) 0;
    this.cacheTangent = ((Fields) 2 & config.Fields) != (Fields) 0 ? (byte) 1 : (byte) 0;
    if (this.cachePosition == (byte) 0 && this.cacheTangent == (byte) 0)
    {
      Debug.LogError((object) "No fields were chosen. Create math like this: new CurveMath(curve, new Config(Fields.Position))");
    }
    else
    {
      this.Recalculate(true);
      this.bInited = (byte) 1;
    }
  }

  public void Dispose()
  {
    if (this.bInited != (byte) 1)
      return;
    this.curve.Changed.Callback -= new Action(this.CurveChanged);
    foreach (SectionInfo cachedSectionInfo in this.CachedSectionInfos)
      cachedSectionInfo.Dispose();
    foreach (SectionInfo poolSectionInfo in this.poolSectionInfos)
      poolSectionInfo.Dispose();
    this.CachedSectionInfos.Dispose();
    this.poolSectionInfos.Dispose();
    this.poolPointInfos.Dispose();
  }

  public Vector3 CalcByDistanceRatio(float distanceRatio, out Vector3 tangent, byte useLocal = 1)
  {
    return this.CalcByDistance(this.cachedLength * distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcByDistance(float distance, out Vector3 tangent, byte useLocal = 1)
  {
    Vector3 position;
    this.BinarySearchByDistance(distance, out position, out tangent, (byte) 1, (byte) 1);
    if (useLocal == (byte) 1)
    {
      position = this.curve.InverseTransformPoint(position);
      tangent = this.curve.InverseTransformDirection(tangent);
    }
    return position;
  }

  public Vector3 CalcByDistanceRatio(Field field, float distanceRatio, byte useLocal = 1)
  {
    return this.CalcByDistance(field, this.cachedLength * distanceRatio, useLocal);
  }

  public Vector3 CalcByDistance(Field field, float distance, byte useLocal = 1)
  {
    byte calculatePosition = field == Field.Position ? (byte) 1 : (byte) 0;
    Vector3 position;
    Vector3 tangent;
    this.BinarySearchByDistance(distance, out position, out tangent, calculatePosition, (byte) ((uint) ~calculatePosition & 1U));
    if (useLocal == (byte) 1)
    {
      switch (field)
      {
        case Field.Position:
          position = this.curve.InverseTransformPoint(position);
          break;
        case Field.Tangent:
          tangent = this.curve.InverseTransformDirection(tangent);
          break;
      }
    }
    return calculatePosition != (byte) 1 ? tangent : position;
  }

  public Vector3 CalcPositionAndTangentByDistanceRatio(
    float distanceRatio,
    out Vector3 tangent,
    byte useLocal = 1)
  {
    return this.CalcByDistanceRatio(distanceRatio, out tangent, useLocal);
  }

  public Vector3 CalcPositionAndTangentByDistance(
    float distance,
    out Vector3 tangent,
    byte useLocal = 1)
  {
    return this.CalcByDistance(distance, out tangent, useLocal);
  }

  public Vector3 CalcPositionByDistanceRatio(float distanceRatio, byte useLocal = 1)
  {
    return this.CalcByDistanceRatio(Field.Position, distanceRatio, useLocal);
  }

  public Vector3 CalcPositionByDistance(float distance, byte useLocal = 1)
  {
    return this.CalcByDistance(Field.Position, distance, useLocal);
  }

  public Vector3 CalcTangentByDistanceRatio(float distanceRatio, byte useLocal = 1)
  {
    return this.CalcByDistanceRatio(Field.Tangent, distanceRatio, useLocal);
  }

  public Vector3 CalcTangentByDistance(float distance, byte useLocal = 1)
  {
    return this.CalcByDistance(Field.Tangent, distance, useLocal);
  }

  public int CalcSectionIndexByDistance(float distance)
  {
    return this.FindSectionIndexByDistance(this.ClampDistance(distance));
  }

  public int CalcSectionIndexByDistanceRatio(float ratio)
  {
    return this.FindSectionIndexByDistance(this.DistanceByRatio(ratio));
  }

  public float GetDistance(int pointIndex = -1)
  {
    if (pointIndex < 0)
      return this.cachedLength;
    return pointIndex == 0 ? 0.0f : this.CachedSectionInfos[pointIndex - 1].DistanceFromEndToOrigin;
  }

  public Vector3 GetPosition(int pointIndex)
  {
    int length = this.CachedSectionInfos.Length;
    if (length == 0 || length <= pointIndex)
      return this.curve.Points[pointIndex].PositionWorld;
    return pointIndex >= length ? this.CachedSectionInfos[pointIndex - 1].OriginalTo : this.CachedSectionInfos[pointIndex].OriginalFrom;
  }

  public Vector3 GetControlFirst(int pointIndex)
  {
    int length = this.CachedSectionInfos.Length;
    if (length == 0)
      return this.curve.Points[pointIndex].ControlFirstWorld;
    if (pointIndex != 0)
      return this.CachedSectionInfos[pointIndex - 1].OriginalToControl;
    return this.curve.Closed != (byte) 1 ? this.curve.Points[0].ControlFirstWorld : this.CachedSectionInfos[length - 1].OriginalToControl;
  }

  public Vector3 GetControlSecond(int pointIndex)
  {
    int length = this.CachedSectionInfos.Length;
    if (length == 0)
      return this.curve.Points[pointIndex].ControlSecondWorld;
    if (pointIndex != length)
      return this.CachedSectionInfos[pointIndex].OriginalFromControl;
    return this.curve.Closed != (byte) 1 ? this.curve.Points[pointIndex].ControlSecondWorld : this.CachedSectionInfos[length - 1].OriginalFromControl;
  }

  public byte IsCalculated(Field field)
  {
    return (field & (Field) this.config.Fields) == (Field) 0 ? (byte) 0 : (byte) 1;
  }

  public Bounds GetBoundingBox(int sectionIndex, SectionInfo section)
  {
    int num1 = section.OriginalFromControlType == ControlTypeEnum.Absent ? 1 : 0;
    bool flag = section.OriginalToControlType == ControlTypeEnum.Absent;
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

  public void Recalculate(bool force = false)
  {
    int length1 = this.CachedSectionInfos.Length;
    if (this.curve.Points.Length < 2)
    {
      this.cachedLength = 0.0f;
      if (length1 <= 0)
        return;
      this.CachedSectionInfos.Clear();
    }
    else
    {
      int frameCount = Time.frameCount;
      if (this.recalculatedAtFrame == frameCount && frameCount != this.createdAtFrame)
        Debug.LogWarning((object) "[CurveMath] Warning! We noticed you are updating math more than once per frame. This is not optimal. If you use curve.ImmediateChangeEvents by some reason, try to use curve.Transaction to wrap all the changes to one single event.");
      this.recalculatedAtFrame = frameCount;
      int length2 = this.curve.Points.Length;
      int num1 = this.curve.Closed == (byte) 1 ? length2 : length2 - 1;
      this.h = 1.0 / (double) this.config.Parts;
      this.h2 = this.h * this.h;
      this.h3 = this.h2 * this.h;
      if (length1 != num1)
      {
        if (length1 < num1)
        {
          int num2 = num1 - length1;
          int length3 = this.poolSectionInfos.Length;
          int num3 = num2;
          SectionInfo sectionInfo;
          for (int index = length3 - 1; index >= 0 && num2 > 0; --num2)
          {
            ref UnsafeList<SectionInfo> local1 = ref this.CachedSectionInfos;
            sectionInfo = this.poolSectionInfos[index];
            ref SectionInfo local2 = ref sectionInfo;
            local1.Add(ref local2);
            --index;
          }
          int num4 = num3 - num2;
          if (num4 != 0)
            this.poolSectionInfos.RemoveRange(this.poolSectionInfos.Length - num4, num4);
          if (num2 > 0)
          {
            for (int index = 0; index < num2; ++index)
            {
              ref UnsafeList<SectionInfo> local3 = ref this.CachedSectionInfos;
              sectionInfo = new SectionInfo();
              ref SectionInfo local4 = ref sectionInfo;
              local3.Add(ref local4);
            }
          }
        }
        else
        {
          int num5 = length1 - num1;
          for (int index = num1; index < length1; ++index)
          {
            ref UnsafeList<SectionInfo> local5 = ref this.poolSectionInfos;
            SectionInfo cachedSectionInfo = this.CachedSectionInfos[index];
            ref SectionInfo local6 = ref cachedSectionInfo;
            local5.Add(ref local6);
          }
          this.CachedSectionInfos.RemoveRange(length1 - num5, num5);
        }
      }
      for (int index = 0; index < length2 - 1; ++index)
        this.CalculateSection(index, this.CachedSectionInfos[index], index == 0 ? new SectionInfo() : this.CachedSectionInfos.ElementAt(index - 1), this.curve.Points[index], this.curve.Points[index + 1]);
      SectionInfo cachedSectionInfo1 = this.CachedSectionInfos[num1 - 1];
      if (this.curve.Closed == (byte) 1)
      {
        this.CalculateSection(num1 - 1, cachedSectionInfo1, this.CachedSectionInfos[num1 - 2], this.curve.Points[length2 - 1], this.curve.Points[0]);
        if (this.cacheTangent == (byte) 1)
          this.AdjustBoundaryPointsTangents(this.CachedSectionInfos[0], cachedSectionInfo1);
      }
      this.cachedLength = cachedSectionInfo1.DistanceFromEndToOrigin;
    }
  }

  public float ClampDistance(float distance) => Mathf.Clamp(distance, 0.0f, this.GetDistance());

  private void CalculateSection(
    int index,
    SectionInfo section,
    SectionInfo prevSection,
    CurvePoint from,
    CurvePoint to)
  {
    if (section.bInited == (byte) 0)
      section.Init();
    section.DistanceFromStartToOrigin = prevSection.bInited == (byte) 0 ? 0.0f : prevSection.DistanceFromEndToOrigin;
    bool flag = this.config.OptimizeStraightLines == (byte) 1 && from.ControlType == ControlTypeEnum.Absent && to.ControlType == ControlTypeEnum.Absent;
    int pointsCount = flag ? 2 : this.config.Parts + 1;
    if (this.Reset(section, from, to, pointsCount) == (byte) 1)
    {
      if (flag)
      {
        this.Resize(section.Points, 2);
        SectionPointInfo point1 = section.Points[0];
        SectionPointInfo point2 = section.Points[1];
        point1.Position = section.OriginalFrom;
        point2.Position = section.OriginalTo;
        point2.DistanceToSectionStart = Vector3.Distance(section.OriginalFrom, section.OriginalTo);
        if (this.cacheTangent == (byte) 1)
        {
          ref SectionPointInfo local1 = ref point1;
          ref SectionPointInfo local2 = ref point2;
          Vector3 vector3_1 = point2.Position - point1.Position;
          Vector3 normalized;
          vector3_1 = normalized = vector3_1.normalized;
          local2.Tangent = normalized;
          Vector3 vector3_2 = vector3_1;
          local1.Tangent = vector3_2;
        }
      }
      else
        this.CalculateSplitSection(section, from, to);
      if (this.cacheTangent == (byte) 1)
      {
        section.OriginalFirstPointTangent = section.ElementAt(0).Tangent;
        section.OriginalLastPointTangent = section.ElementAt(section.PointsCount - 1).Tangent;
      }
    }
    if (this.cacheTangent == (byte) 1 && prevSection.bInited == (byte) 1)
      this.AdjustBoundaryPointsTangents(section, prevSection);
    section.DistanceFromEndToOrigin = section.DistanceFromStartToOrigin + section.ElementAt(section.PointsCount - 1).DistanceToSectionStart;
  }

  private void AdjustBoundaryPointsTangents(SectionInfo section, SectionInfo prevSection)
  {
    if (this.IsUseDistanceToAdjustTangents(section, prevSection) == (byte) 1)
    {
      float num1 = Vector3.SqrMagnitude(section.ElementAt(0).Position - section.ElementAt(1).Position);
      float num2 = Vector3.SqrMagnitude(prevSection.ElementAt(prevSection.PointsCount - 1).Position - prevSection.ElementAt(prevSection.PointsCount - 2).Position);
      float num3 = num1 + num2;
      if ((double) Math.Abs(num3) < 9.9999997473787516E-06)
        return;
      float num4 = num1 / num3;
      float num5 = 1f - num4;
      section.ElementAt(0).Tangent = prevSection.ElementAt(prevSection.PointsCount - 1).Tangent = Vector3.Normalize(new Vector3((float) ((double) section.OriginalFirstPointTangent.x * (double) num4 + (double) prevSection.OriginalLastPointTangent.x * (double) num5), (float) ((double) section.OriginalFirstPointTangent.y * (double) num4 + (double) prevSection.OriginalLastPointTangent.y * (double) num5), (float) ((double) section.OriginalFirstPointTangent.z * (double) num4 + (double) prevSection.OriginalLastPointTangent.z * (double) num5)));
    }
    else
      section.ElementAt(0).Tangent = prevSection.ElementAt(prevSection.PointsCount - 1).Tangent = Vector3.Normalize(new Vector3(section.OriginalFirstPointTangent.x + prevSection.OriginalLastPointTangent.x, section.OriginalFirstPointTangent.y + prevSection.OriginalLastPointTangent.y, section.OriginalFirstPointTangent.z + prevSection.OriginalLastPointTangent.z));
  }

  private byte IsUseDistanceToAdjustTangents(SectionInfo section, SectionInfo prevSection)
  {
    return this.mathType == MathTypeEnum.Adaptive || this.config.OptimizeStraightLines == (byte) 1 && section.OriginalFromControlType == ControlTypeEnum.Absent && (section.OriginalToControlType == ControlTypeEnum.Absent || prevSection.OriginalFromControlType == ControlTypeEnum.Absent) ? (byte) 1 : (byte) 0;
  }

  private byte Reset(SectionInfo section, CurvePoint from, CurvePoint to, int pointsCount)
  {
    return this.mathType == MathTypeEnum.Adaptive ? section.Reset(from, to, section.PointsCount, (byte) ((uint) this.ignoreSectionChangedCheck | (uint) this.ignoreSectionChangedCheckOverride)) : section.Reset(from, to, pointsCount, this.ignoreSectionChangedCheck);
  }

  private void CalculateSplitSection(SectionInfo section, CurvePoint from, CurvePoint to)
  {
    if (this.mathType == MathTypeEnum.Adaptive)
    {
      this.CalculateSplitSectionAdaptive(section, from, to);
    }
    else
    {
      int parts = this.config.Parts;
      this.Resize(section.Points, parts + 1);
      UnsafeList<SectionPointInfo> points = section.Points;
      Vector3 originalFrom = section.OriginalFrom;
      Vector3 originalTo = section.OriginalTo;
      Vector3 vector3_1 = section.OriginalFromControl;
      Vector3 originalToControl = section.OriginalToControl;
      bool flag1 = from.ControlType == ControlTypeEnum.Absent;
      bool flag2 = to.ControlType == ControlTypeEnum.Absent;
      int num1 = flag1 & flag2 ? 1 : 0;
      bool flag3 = !flag1 && !flag2;
      if (((num1 != 0 ? 0 : (!flag3 ? 1 : 0)) & (flag1 ? 1 : 0)) != 0)
        vector3_1 = originalToControl;
      SectionPointInfo sectionPointInfo1 = points.ElementAt(0) with
      {
        Position = originalFrom
      };
      SectionPointInfo sectionPointInfo2 = points.ElementAt(parts) with
      {
        Position = originalTo
      };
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
        if (this.cacheTangent == (byte) 1)
        {
          vector3_3 = originalTo - originalFrom;
          vector3_2 = vector3_3.normalized;
        }
        sectionPointInfo2.DistanceToSectionStart = Vector3.Distance(originalTo, originalFrom);
        float num5 = sectionPointInfo2.DistanceToSectionStart / (float) parts;
        for (int index = 1; index < parts; ++index)
        {
          SectionPointInfo sectionPointInfo3 = points[index];
          x += num2;
          y += num3;
          z += num4;
          Vector3 vector3_4 = new Vector3((float) x, (float) y, (float) z);
          sectionPointInfo3.Position = vector3_4;
          if (this.cacheTangent == (byte) 1)
          {
            if (this.config.UsePointPositionsToCalcTangents == (byte) 1)
            {
              SectionPointInfo sectionPointInfo4 = section.ElementAt(index - 1);
              Vector3 position = sectionPointInfo4.Position;
              Vector3 vector3_5 = new Vector3(vector3_4.x - position.x, vector3_4.y - position.y, vector3_4.z - position.z);
              float num6 = (float) Math.Sqrt((double) vector3_5.x * (double) vector3_5.x + (double) vector3_5.y * (double) vector3_5.y + (double) vector3_5.z * (double) vector3_5.z);
              vector3_5 = (double) num6 > 9.99999974737875E-06 ? new Vector3(vector3_5.x / num6, vector3_5.y / num6, vector3_5.z / num6) : Vector3.zero;
              ref SectionPointInfo local = ref sectionPointInfo4;
              sectionPointInfo3.Tangent = vector3_3 = vector3_5;
              Vector3 vector3_6 = vector3_3;
              local.Tangent = vector3_6;
            }
            else
              sectionPointInfo3.Tangent = vector3_2;
          }
          sectionPointInfo3.DistanceToSectionStart = num5 * (float) index;
        }
        if (this.cacheTangent == (byte) 1)
        {
          ref SectionPointInfo local = ref sectionPointInfo1;
          sectionPointInfo2.Tangent = vector3_3 = vector3_2;
          Vector3 vector3_7 = vector3_3;
          local.Tangent = vector3_7;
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
          if (this.cacheTangent == (byte) 1 && this.config.UsePointPositionsToCalcTangents == (byte) 0)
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
            SectionPointInfo sectionPointInfo5 = points[index];
            x += num31;
            y += num32;
            z += num33;
            num31 += num34;
            num32 += num35;
            num33 += num36;
            num34 += num37;
            num35 += num38;
            num36 += num39;
            Vector3 vector3_8 = new Vector3((float) x, (float) y, (float) z);
            sectionPointInfo5.Position = vector3_8;
            if (this.cacheTangent == (byte) 1)
            {
              if (this.config.UsePointPositionsToCalcTangents == (byte) 1)
              {
                SectionPointInfo sectionPointInfo6 = section.ElementAt(index - 1);
                Vector3 position = sectionPointInfo6.Position;
                Vector3 vector3_9 = new Vector3(vector3_8.x - position.x, vector3_8.y - position.y, vector3_8.z - position.z);
                float num53 = (float) Math.Sqrt((double) vector3_9.x * (double) vector3_9.x + (double) vector3_9.y * (double) vector3_9.y + (double) vector3_9.z * (double) vector3_9.z);
                vector3_9 = (double) num53 > 9.99999974737875E-06 ? new Vector3(vector3_9.x / num53, vector3_9.y / num53, vector3_9.z / num53) : Vector3.zero;
                sectionPointInfo6.Tangent = sectionPointInfo5.Tangent = vector3_9;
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
                sectionPointInfo5.Tangent = num54 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num54), (float) (num8 / num54), (float) (num9 / num54)) : Vector3.zero;
              }
            }
            Vector3 position1 = section.ElementAt(index - 1).Position;
            double num55 = (double) vector3_8.x - (double) position1.x;
            double num56 = (double) vector3_8.y - (double) position1.y;
            double num57 = (double) vector3_8.z - (double) position1.z;
            sectionPointInfo5.DistanceToSectionStart = section.ElementAt(index - 1).DistanceToSectionStart + (float) Math.Sqrt(num55 * num55 + num56 * num56 + num57 * num57);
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
          if (this.cacheTangent == (byte) 1 && this.config.UsePointPositionsToCalcTangents == (byte) 0)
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
            SectionPointInfo sectionPointInfo7 = points[index];
            x += num64;
            y += num65;
            z += num66;
            num64 += num67;
            num65 += num68;
            num66 += num69;
            Vector3 vector3_10 = new Vector3((float) x, (float) y, (float) z);
            sectionPointInfo7.Position = vector3_10;
            if (this.cacheTangent == (byte) 1)
            {
              if (this.config.UsePointPositionsToCalcTangents == (byte) 1)
              {
                SectionPointInfo sectionPointInfo8 = section.ElementAt(index - 1);
                Vector3 position = sectionPointInfo8.Position;
                Vector3 vector3_11 = new Vector3(vector3_10.x - position.x, vector3_10.y - position.y, vector3_10.z - position.z);
                float num74 = (float) Math.Sqrt((double) vector3_11.x * (double) vector3_11.x + (double) vector3_11.y * (double) vector3_11.y + (double) vector3_11.z * (double) vector3_11.z);
                vector3_11 = (double) num74 > 9.99999974737875E-06 ? new Vector3(vector3_11.x / num74, vector3_11.y / num74, vector3_11.z / num74) : Vector3.zero;
                sectionPointInfo8.Tangent = sectionPointInfo7.Tangent = vector3_11;
              }
              else
              {
                num7 += num10;
                num8 += num11;
                num9 += num12;
                double num75 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
                sectionPointInfo7.Tangent = num75 > 9.99999974737875E-06 ? new Vector3((float) (num7 / num75), (float) (num8 / num75), (float) (num9 / num75)) : Vector3.zero;
              }
            }
            Vector3 position2 = section.ElementAt(index - 1).Position;
            double num76 = (double) vector3_10.x - (double) position2.x;
            double num77 = (double) vector3_10.y - (double) position2.y;
            double num78 = (double) vector3_10.z - (double) position2.z;
            sectionPointInfo7.DistanceToSectionStart = section.ElementAt(index - 1).DistanceToSectionStart + (float) Math.Sqrt(num76 * num76 + num77 * num77 + num78 * num78);
          }
        }
        if (this.cacheTangent == (byte) 1 && this.config.UsePointPositionsToCalcTangents == (byte) 0)
        {
          double num79 = num7 + num10;
          double num80 = num8 + num11;
          double num81 = num9 + num12;
          double num82 = Math.Sqrt(num79 * num79 + num80 * num80 + num81 * num81);
          sectionPointInfo2.Tangent = num82 > 9.99999974737875E-06 ? new Vector3((float) (num79 / num82), (float) (num80 / num82), (float) (num81 / num82)) : Vector3.zero;
        }
      }
      SectionPointInfo sectionPointInfo9 = section.ElementAt(parts - 1);
      Vector3 position3 = sectionPointInfo9.Position;
      Vector3 position4 = sectionPointInfo2.Position;
      double x1 = (double) position4.x - (double) position3.x;
      double y1 = (double) position4.y - (double) position3.y;
      double z1 = (double) position4.z - (double) position3.z;
      sectionPointInfo2.DistanceToSectionStart = sectionPointInfo9.DistanceToSectionStart + (float) Math.Sqrt(x1 * x1 + y1 * y1 + z1 * z1);
      if (this.cacheTangent != (byte) 1 || this.config.UsePointPositionsToCalcTangents != (byte) 1)
        return;
      Vector3 vector3_12 = new Vector3((float) x1, (float) y1, (float) z1);
      float num83 = (float) Math.Sqrt((double) vector3_12.x * (double) vector3_12.x + (double) vector3_12.y * (double) vector3_12.y + (double) vector3_12.z * (double) vector3_12.z);
      Vector3 vector3_13 = (double) num83 > 9.99999974737875E-06 ? new Vector3(vector3_12.x / num83, vector3_12.y / num83, vector3_12.z / num83) : Vector3.zero;
      sectionPointInfo2.Tangent = vector3_13;
    }
  }

  private void CalculateSplitSectionAdaptive(SectionInfo section, CurvePoint from, CurvePoint to)
  {
    byte calcTangents = (byte) ((uint) this.cacheTangent & (uint) this.config.UsePointPositionsToCalcTangents);
    UnsafeList<SectionPointInfo> points = section.Points;
    int length = points.Length;
    for (int index = 0; index < length; ++index)
    {
      ref NativeList<SectionPointInfo> local1 = ref this.poolPointInfos;
      SectionPointInfo sectionPointInfo = points[index];
      ref SectionPointInfo local2 = ref sectionPointInfo;
      local1.Add(ref local2);
    }
    points.Clear();
    Vector3 originalFrom = section.OriginalFrom;
    Vector3 originalFromControl = section.OriginalFromControl;
    Vector3 originalToControl = section.OriginalToControl;
    Vector3 originalTo = section.OriginalTo;
    int num1 = (section.OriginalFromControlType != ControlTypeEnum.Absent ? 2 : 0) + (section.OriginalToControlType != ControlTypeEnum.Absent ? 1 : 0);
    int num2 = this.poolPointInfos.Length - 1;
    SectionPointInfo sectionPointInfo1;
    if (num2 >= 0)
    {
      sectionPointInfo1 = this.poolPointInfos[num2];
      this.poolPointInfos.RemoveAt(num2);
    }
    else
      sectionPointInfo1 = new SectionPointInfo();
    sectionPointInfo1.Position = originalFrom;
    sectionPointInfo1.DistanceToSectionStart = 0.0f;
    points.Add(ref sectionPointInfo1);
    switch (num1)
    {
      case 1:
        this.RecursiveQuadraticSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalToControl.x, (double) originalToControl.y, (double) originalToControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, (byte) 1, calcTangents, 0.0, 1.0);
        break;
      case 2:
        this.RecursiveQuadraticSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalFromControl.x, (double) originalFromControl.y, (double) originalFromControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, (byte) 0, calcTangents, 0.0, 1.0);
        break;
      case 3:
        this.RecursiveCubicSplit(section, (double) originalFrom.x, (double) originalFrom.y, (double) originalFrom.z, (double) originalFromControl.x, (double) originalFromControl.y, (double) originalFromControl.z, (double) originalToControl.x, (double) originalToControl.y, (double) originalToControl.z, (double) originalTo.x, (double) originalTo.y, (double) originalTo.z, 0, calcTangents, 0.0, 1.0);
        break;
    }
    int num3 = this.poolPointInfos.Length - 1;
    SectionPointInfo sectionPointInfo2;
    if (num3 >= 0)
    {
      sectionPointInfo2 = this.poolPointInfos[num3];
      this.poolPointInfos.RemoveAt(num3);
    }
    else
      sectionPointInfo2 = new SectionPointInfo();
    sectionPointInfo2.Position = originalTo;
    points.Add(ref sectionPointInfo2);
    byte num4 = (byte) ((uint) this.cacheTangent & (uint) this.config.UsePointPositionsToCalcTangents);
    SectionPointInfo sectionPointInfo3 = points[0];
    for (int index = 1; index < points.Length; ++index)
    {
      SectionPointInfo sectionPointInfo4 = points[index];
      Vector3 position1 = sectionPointInfo4.Position;
      Vector3 position2 = sectionPointInfo3.Position;
      double num5 = (double) position1.x - (double) position2.x;
      double num6 = (double) position1.y - (double) position2.y;
      double num7 = (double) position1.z - (double) position2.z;
      sectionPointInfo4.DistanceToSectionStart = sectionPointInfo3.DistanceToSectionStart + (float) Math.Sqrt(num5 * num5 + num6 * num6 + num7 * num7);
      if (num4 == (byte) 1)
        sectionPointInfo4.Tangent = Vector3.Normalize(position1 - position2);
      sectionPointInfo3 = sectionPointInfo4;
    }
    if (this.cacheTangent != (byte) 1)
      return;
    if (this.config.UsePointPositionsToCalcTangents == (byte) 1)
    {
      sectionPointInfo1.Tangent = (points[1].Position - sectionPointInfo1.Position).normalized;
      sectionPointInfo2.Tangent = points[points.Length - 2].Tangent;
    }
    else
    {
      switch (num1)
      {
        case 0:
          ref SectionPointInfo local3 = ref sectionPointInfo1;
          ref SectionPointInfo local4 = ref sectionPointInfo2;
          Vector3 vector3_1 = sectionPointInfo2.Position - sectionPointInfo1.Position;
          Vector3 normalized;
          Vector3 vector3_2 = normalized = vector3_1.normalized;
          local4.Tangent = normalized;
          Vector3 vector3_3 = vector3_2;
          local3.Tangent = vector3_3;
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
    SectionInfo section,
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
    byte useSecond,
    byte calcTangents,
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
    double num17 = calcTangents == (byte) 1 ? (fromT + toT) * 0.5 : 0.0;
    Vector3 vector3_1 = new Vector3((float) num14, (float) num15, (float) num16);
    this.RecursiveQuadraticSplit(section, x0, y0, z0, x1_1, y1_1, z1_1, num14, num15, num16, level + 1, useSecond, calcTangents, fromT, num17);
    int num18 = this.poolPointInfos.Length - 1;
    SectionPointInfo sectionPointInfo;
    if (num18 >= 0)
    {
      sectionPointInfo = this.poolPointInfos[num18];
      this.poolPointInfos.RemoveAt(num18);
    }
    else
      sectionPointInfo = new SectionPointInfo();
    sectionPointInfo.Position = vector3_1;
    section.Points.Add(ref sectionPointInfo);
    if (calcTangents == (byte) 1)
    {
      Vector3 vector3_2 = useSecond == (byte) 1 ? section.OriginalToControl : section.OriginalFromControl;
      sectionPointInfo.Tangent = Vector3.Normalize((float) (2.0 * (1.0 - num17)) * (vector3_2 - section.OriginalFrom) + 2f * (float) num17 * (section.OriginalTo - vector3_2));
    }
    this.RecursiveQuadraticSplit(section, num14, num15, num16, x1_2, y1_2, z1_2, x2, y2, z2, level + 1, useSecond, calcTangents, num17, toT);
  }

  private void RecursiveCubicSplit(
    SectionInfo section,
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
    byte calcTangents,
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
    double num23 = calcTangents == (byte) 1 ? (fromT + toT) * 0.5 : 0.0;
    Vector3 vector3 = new Vector3((float) num20, (float) num21, (float) num22);
    this.RecursiveCubicSplit(section, x0, y0, z0, x1_1, y1_1, z1_1, x2_2, y2_2, z2_2, num20, num21, num22, level + 1, calcTangents, fromT, num23);
    int num24 = this.poolPointInfos.Length - 1;
    SectionPointInfo sectionPointInfo;
    if (num24 >= 0)
    {
      sectionPointInfo = this.poolPointInfos[num24];
      this.poolPointInfos.RemoveAt(num24);
    }
    else
      sectionPointInfo = new SectionPointInfo();
    sectionPointInfo.Position = vector3;
    section.Points.Add(ref sectionPointInfo);
    if (calcTangents == (byte) 1)
    {
      double num25 = 1.0 - num23;
      sectionPointInfo.Tangent = Vector3.Normalize(3f * (float) (num25 * num25) * (section.OriginalFromControl - section.OriginalFrom) + 6f * (float) (num25 * num23) * (section.OriginalToControl - section.OriginalFromControl) + 3f * (float) (num23 * num23) * (section.OriginalTo - section.OriginalToControl));
    }
    this.RecursiveCubicSplit(section, num20, num21, num22, x1_2, y1_2, z1_2, x2_1, y2_1, z2_1, x3, y3, z3, level + 1, calcTangents, num23, toT);
  }

  private void BinarySearchByDistance(
    float distance,
    out Vector3 position,
    out Vector3 tangent,
    byte calculatePosition,
    byte calculateTangent)
  {
    switch (this.curve.Points.Length)
    {
      case 0:
        position = Vector3.zero;
        tangent = Vector3.zero;
        break;
      case 1:
        position = this.curve.Points[0].PositionWorld;
        tangent = Vector3.zero;
        break;
      default:
        if (this.CachedSectionInfos.Length == 0)
        {
          position = Vector3.zero;
          tangent = Vector3.zero;
          break;
        }
        if ((double) distance < 0.0)
          distance = 0.0f;
        else if ((double) distance > (double) this.cachedLength)
          distance = this.cachedLength;
        if (calculateTangent == (byte) 1 && ((Fields) 2 & this.config.Fields) == (Fields) 0)
        {
          Debug.LogError((object) "Can not calculate tangent, cause it was not included in the 'fields' constructor parameter. For example, use new BGLiCurveBaseMath(curve, new CurveMath.Config(BGLiCurveBaseMath.Fields.PositionAndTangent))to calculate world's position and tangent");
          position = Vector3.negativeInfinity;
          tangent = Vector3.negativeInfinity;
          break;
        }
        SectionInfo cachedSectionInfo = this.CachedSectionInfos[this.FindSectionIndexByDistance(distance)];
        cachedSectionInfo.CalcByDistance(distance - cachedSectionInfo.DistanceFromStartToOrigin, out position, out tangent, calculatePosition, calculateTangent);
        break;
    }
  }

  private int FindSectionIndexByDistance(float distance)
  {
    int num1 = 0;
    int sectionIndexByDistance = 0;
    int num2 = this.CachedSectionInfos.Length;
    int num3 = 0;
    while (num1 < num2)
    {
      sectionIndexByDistance = num1 + num2 >> 1;
      SectionInfo cachedSectionInfo = this.CachedSectionInfos[sectionIndexByDistance];
      if ((double) distance < (double) cachedSectionInfo.DistanceFromStartToOrigin || (double) distance > (double) cachedSectionInfo.DistanceFromEndToOrigin)
      {
        if ((double) distance < (double) cachedSectionInfo.DistanceFromStartToOrigin)
          num2 = sectionIndexByDistance;
        else
          num1 = sectionIndexByDistance + 1;
        if (num3++ > 100)
        {
          Debug.LogError((object) "Something wrong: more than 100 iterations inside BinarySearch");
          return -1;
        }
      }
      else
        break;
    }
    return sectionIndexByDistance;
  }

  private float DistanceByRatio(float distanceRatio)
  {
    return this.GetDistance() * Mathf.Clamp01(distanceRatio);
  }

  private void Resize(UnsafeList<SectionPointInfo> points, int size)
  {
    int length = points.Length;
    if (length == size)
      return;
    if (length < size)
    {
      int num = this.poolPointInfos.Length - 1;
      for (int index = length; index < size; ++index)
      {
        ref UnsafeList<SectionPointInfo> local1 = ref points;
        SectionPointInfo sectionPointInfo = num >= 0 ? this.poolPointInfos[num--] : new SectionPointInfo();
        ref SectionPointInfo local2 = ref sectionPointInfo;
        local1.Add(ref local2);
      }
      if (num == this.poolPointInfos.Length - 1)
        return;
      this.poolPointInfos.RemoveRange(num + 1, this.poolPointInfos.Length - 1 - num);
    }
    else
    {
      for (int index = size; index < length; ++index)
      {
        ref NativeList<SectionPointInfo> local3 = ref this.poolPointInfos;
        SectionPointInfo point = points[index];
        ref SectionPointInfo local4 = ref point;
        local3.Add(ref local4);
      }
      points.RemoveRange(size, length - size);
    }
  }

  private void CurveChanged() => this.Recalculate();
}
