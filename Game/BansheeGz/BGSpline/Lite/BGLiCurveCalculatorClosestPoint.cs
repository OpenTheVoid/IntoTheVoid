// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveCalculatorClosestPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurveCalculatorClosestPoint
{
  private static readonly int[] TransitionsForPartitions = new int[27]
  {
    29870079,
    17238015,
    18817023,
    18619647,
    24935679,
    24146175,
    32633343,
    29475327,
    13092807 /*0xC7C7C7*/,
    460551,
    2039583 /*0x1F1F1F*/,
    1842204 /*0x1C1C1C*/,
    8158332 /*0x7C7C7C*/,
    7368816 /*0x707070*/,
    15856113 /*0xF1F1F1*/,
    12698049 /*0xC1C1C1*/,
    83871687,
    83822343,
    83828511,
    83827740,
    83852412,
    83849328,
    83882481,
    83870145,
    16777471 /*0x010000FF*/,
    0,
    83820544 /*0x04FF0000*/
  };
  private readonly BGLiCurveBaseMath math;
  private bool[] excludedSections;
  private float[] minSectionDistances;

  public BGLiCurveCalculatorClosestPoint(BGLiCurveBaseMath math) => this.math = math;

  public Vector3 CalcPositionByClosestPoint(
    Vector3 targetPoint,
    out float distance,
    out Vector3 tangent,
    bool skipSectionsOptimization = false,
    bool skipPointsOptimization = false)
  {
    List<BGLiCurveBaseMath.SectionInfo> sectionInfos = this.math.SectionInfos;
    int count1 = sectionInfos.Count;
    if (count1 == 0)
    {
      distance = 0.0f;
      tangent = Vector3.zero;
      return this.math.Curve.PointsCount != 1 ? Vector3.zero : this.math.Curve[0].PositionWorld;
    }
    bool flag1 = !skipSectionsOptimization && this.math.Configuration.Parts > 8;
    int index1 = 0;
    float num1 = float.MaxValue;
    if (flag1)
    {
      Array.Resize<bool>(ref this.excludedSections, count1);
      Array.Resize<float>(ref this.minSectionDistances, count1);
      float num2 = float.MaxValue;
      for (int index2 = 0; index2 < count1; ++index2)
      {
        float num3 = this.math.GetBoundingBox(index2, sectionInfos[index2]).SqrDistance(targetPoint);
        this.excludedSections[index2] = false;
        this.minSectionDistances[index2] = num3;
        if ((double) num2 > (double) num3)
        {
          num2 = num3;
          index1 = index2;
        }
      }
      num1 = BGLiCurveCalculatorClosestPoint.MaxDistance(sectionInfos[index1], targetPoint) - 1E-05f;
      int num4 = 0;
      bool flag2 = false;
      int num5 = index1;
      int num6 = Mathf.Max(num5 + 1, count1 - num5);
      for (int index3 = 1; index3 < num6; ++index3)
      {
        int index4 = num5 + index3;
        if (index4 < count1)
        {
          BGLiCurveBaseMath.SectionInfo section = sectionInfos[index4];
          if ((double) this.minSectionDistances[index4] > (double) num1)
          {
            this.excludedSections[index4] = true;
          }
          else
          {
            float num7 = BGLiCurveCalculatorClosestPoint.MaxDistance(section, targetPoint);
            if ((double) num1 > (double) num7)
            {
              num1 = num7;
              flag2 = true;
            }
            ++num4;
          }
        }
        int index5 = num5 - index3;
        if (index5 >= 0)
        {
          BGLiCurveBaseMath.SectionInfo section = sectionInfos[index5];
          if ((double) this.minSectionDistances[index5] > (double) num1)
          {
            this.excludedSections[index5] = true;
          }
          else
          {
            float num8 = BGLiCurveCalculatorClosestPoint.MaxDistance(section, targetPoint);
            if ((double) num1 > (double) num8)
            {
              num1 = num8;
              flag2 = true;
            }
            ++num4;
          }
        }
      }
      if (flag2 && num4 > 1)
      {
        for (int index6 = 0; index6 < count1; ++index6)
        {
          if (!this.excludedSections[index6] && (double) this.minSectionDistances[index6] > (double) num1)
            this.excludedSections[index6] = true;
        }
      }
    }
    bool flag3 = !skipPointsOptimization;
    float d = float.MaxValue;
    float num9 = float.MaxValue;
    bool flag4 = true;
    bool flag5 = true;
    if (flag3)
    {
      for (int index7 = 0; index7 < count1; ++index7)
      {
        if (flag1 && this.excludedSections[index7])
        {
          flag5 = true;
        }
        else
        {
          BGLiCurveBaseMath.SectionInfo sectionInfo = sectionInfos[index7];
          List<BGLiCurveBaseMath.SectionPointInfo> points = sectionInfo.Points;
          int count2 = points.Count;
          if (flag5)
          {
            flag5 = false;
            num9 = Vector3.SqrMagnitude(sectionInfo[0].Position - targetPoint);
            flag4 = (double) num9 <= (double) d;
          }
          for (int index8 = 1; index8 < count2; ++index8)
          {
            Vector3 position = points[index8].Position;
            float num10 = position.x - targetPoint.x;
            float num11 = position.y - targetPoint.y;
            float num12 = position.z - targetPoint.z;
            float num13 = (float) ((double) num10 * (double) num10 + (double) num11 * (double) num11 + (double) num12 * (double) num12);
            bool flag6 = (double) num13 <= (double) d;
            if (flag4 & flag6)
              d = (double) num9 > (double) num13 ? num9 : num13;
            flag4 = flag6;
            num9 = num13;
          }
        }
      }
      if (flag1 && (double) d < (double) num1)
      {
        for (int index9 = 0; index9 < count1; ++index9)
        {
          if (!this.excludedSections[index9] && (double) this.minSectionDistances[index9] > (double) d)
            this.excludedSections[index9] = true;
        }
      }
    }
    BGLiCurveBaseMath.SectionPointInfo sectionPointInfo1 = sectionInfos[0][0];
    Vector3 position1 = sectionPointInfo1.Position;
    float num14 = Vector3.SqrMagnitude(targetPoint - sectionPointInfo1.Position);
    int index10 = 0;
    int i = 0;
    float t = 0.0f;
    int index11 = -1;
    bool flag7 = true;
    Vector3 vector3_1 = Vector3.zero;
    Vector3 vector3_2 = Vector3.zero;
    if (flag3)
    {
      float num15 = (float) Math.Sqrt((double) d);
      vector3_1 = new Vector3(targetPoint.x - num15, targetPoint.y - num15, targetPoint.z - num15);
      vector3_2 = new Vector3(targetPoint.x + num15, targetPoint.y + num15, targetPoint.z + num15);
    }
    for (int index12 = 0; index12 < count1; ++index12)
    {
      if (flag1 && this.excludedSections[index12])
      {
        flag7 = true;
      }
      else
      {
        BGLiCurveBaseMath.SectionInfo sectionInfo = sectionInfos[index12];
        List<BGLiCurveBaseMath.SectionPointInfo> points = sectionInfo.Points;
        if (flag7)
        {
          flag7 = false;
          sectionPointInfo1 = sectionInfo[0];
          if (flag3)
          {
            Vector3 position2 = sectionPointInfo1.Position;
            bool flag8 = false;
            if ((double) position2.x < (double) vector3_1.x)
              index11 = (double) position2.y >= (double) vector3_1.y ? ((double) position2.y <= (double) vector3_2.y ? 1 : 2) : 0;
            else if ((double) position2.x > (double) vector3_2.x)
              index11 = (double) position2.y >= (double) vector3_1.y ? ((double) position2.y <= (double) vector3_2.y ? 5 : 4) : 6;
            else if ((double) position2.y < (double) vector3_1.y)
              index11 = 7;
            else if ((double) position2.y > (double) vector3_2.y)
            {
              index11 = 3;
            }
            else
            {
              index11 = (double) position2.z <= (double) vector3_2.z ? ((double) position2.z >= (double) vector3_1.z ? 25 : 24) : 26;
              flag8 = true;
            }
            if (!flag8)
            {
              if ((double) position2.z > (double) vector3_2.z)
                index11 |= 16 /*0x10*/;
              else if ((double) position2.z > (double) vector3_1.z)
                index11 |= 8;
            }
          }
        }
        int count3 = points.Count;
        for (int index13 = 1; index13 < count3; ++index13)
        {
          BGLiCurveBaseMath.SectionPointInfo sectionPointInfo2 = points[index13];
          Vector3 position3 = sectionPointInfo2.Position;
          bool flag9 = false;
          int num16 = -1;
          if (flag3)
          {
            bool flag10 = false;
            if ((double) position3.x < (double) vector3_1.x)
              num16 = (double) position3.y >= (double) vector3_1.y ? ((double) position3.y <= (double) vector3_2.y ? 1 : 2) : 0;
            else if ((double) position3.x > (double) vector3_2.x)
              num16 = (double) position3.y >= (double) vector3_1.y ? ((double) position3.y <= (double) vector3_2.y ? 5 : 4) : 6;
            else if ((double) position3.y < (double) vector3_1.y)
              num16 = 7;
            else if ((double) position3.y > (double) vector3_2.y)
            {
              num16 = 3;
            }
            else
            {
              num16 = (double) position3.z <= (double) vector3_2.z ? ((double) position3.z >= (double) vector3_1.z ? 25 : 24) : 26;
              flag10 = true;
            }
            if (!flag10)
            {
              if ((double) position3.z > (double) vector3_2.z)
                num16 |= 16 /*0x10*/;
              else if ((double) position3.z > (double) vector3_1.z)
                num16 |= 8;
            }
            flag9 = (BGLiCurveCalculatorClosestPoint.TransitionsForPartitions[index11] & 1 << num16) != 0;
          }
          if (!flag9)
          {
            bool flag11 = false;
            Vector3 position4 = sectionPointInfo1.Position;
            Vector3 position5 = sectionPointInfo2.Position;
            double num17 = (double) targetPoint.x - (double) position4.x;
            double num18 = (double) targetPoint.y - (double) position4.y;
            double num19 = (double) targetPoint.z - (double) position4.z;
            double num20 = (double) position5.x - (double) position4.x;
            double num21 = (double) position5.y - (double) position4.y;
            double num22 = (double) position5.z - (double) position4.z;
            float num23 = (float) (num20 * num20 + num21 * num21 + num22 * num22);
            float num24;
            double num25;
            double num26;
            double num27;
            if ((double) Math.Abs(num23) < 9.9999997473787516E-06)
            {
              flag11 = true;
              num24 = 1f;
              num25 = (double) position5.x;
              num26 = (double) position5.y;
              num27 = (double) position5.z;
            }
            else
            {
              float num28 = (float) (num17 * num20 + num18 * num21 + num19 * num22);
              if ((double) num28 < 0.0)
              {
                num24 = 0.0f;
                num25 = (double) position4.x;
                num26 = (double) position4.y;
                num27 = (double) position4.z;
              }
              else if ((double) num28 > (double) num23)
              {
                flag11 = true;
                num24 = 1f;
                num25 = (double) position5.x;
                num26 = (double) position5.y;
                num27 = (double) position5.z;
              }
              else
              {
                float num29 = num28 / num23;
                num24 = num29;
                num25 = (double) position4.x + num20 * (double) num29;
                num26 = (double) position4.y + num21 * (double) num29;
                num27 = (double) position4.z + num22 * (double) num29;
              }
            }
            double num30 = (double) targetPoint.x - num25;
            double num31 = (double) targetPoint.y - num26;
            double num32 = (double) targetPoint.z - num27;
            float num33 = (float) (num30 * num30 + num31 * num31 + num32 * num32);
            if ((double) num33 < (double) num14)
            {
              num14 = num33;
              position1.x = (float) num25;
              position1.y = (float) num26;
              position1.z = (float) num27;
              index10 = index12;
              if (flag11)
              {
                if (index13 == count3 - 1 && index12 < count1 - 1)
                {
                  index10 = index12 + 1;
                  i = 0;
                }
                else
                  i = index13;
                t = 0.0f;
              }
              else
              {
                i = index13 - 1;
                t = num24;
              }
            }
          }
          sectionPointInfo1 = sectionPointInfo2;
          index11 = num16;
        }
      }
    }
    BGLiCurveBaseMath.SectionInfo sectionInfo1 = sectionInfos[index10];
    if ((double) t >= 0.0 && (double) t <= 1.0 && i < sectionInfo1.PointsCount - 1)
    {
      BGLiCurveBaseMath.SectionPointInfo sectionPointInfo3 = sectionInfo1[i];
      BGLiCurveBaseMath.SectionPointInfo sectionPointInfo4 = sectionInfo1[i + 1];
      tangent = Vector3.Lerp(sectionPointInfo3.Tangent, sectionPointInfo4.Tangent, t);
      distance = sectionInfos[index10].DistanceFromStartToOrigin + Mathf.Lerp(sectionPointInfo3.DistanceToSectionStart, sectionPointInfo4.DistanceToSectionStart, t);
    }
    else
    {
      BGLiCurveBaseMath.SectionPointInfo sectionPointInfo5 = sectionInfos[index10][i];
      tangent = sectionPointInfo5.Tangent;
      distance = sectionInfos[index10].DistanceFromStartToOrigin + sectionPointInfo5.DistanceToSectionStart;
    }
    return position1;
  }

  private static float MaxDistance(BGLiCurveBaseMath.SectionInfo section, Vector3 position)
  {
    double num1 = (double) section.OriginalFrom.x - (double) position.x;
    float num2 = section.OriginalFrom.y - position.y;
    float num3 = section.OriginalFrom.z - position.z;
    float a = (float) (num1 * num1 + (double) num2 * (double) num2 + (double) num3 * (double) num3);
    double num4 = (double) section.OriginalTo.x - (double) position.x;
    float num5 = section.OriginalTo.y - position.y;
    float num6 = section.OriginalTo.z - position.z;
    float b1 = (float) (num4 * num4 + (double) num5 * (double) num5 + (double) num6 * (double) num6);
    bool flag1 = section.OriginalFromControlType == BGCurvePoint.ControlTypeEnum.Absent;
    bool flag2 = section.OriginalToControlType == BGCurvePoint.ControlTypeEnum.Absent;
    float num7;
    if (flag1 & flag2)
      num7 = Mathf.Max(a, b1);
    else if (flag1)
    {
      double num8 = (double) section.OriginalToControl.x - (double) position.x;
      float num9 = section.OriginalToControl.y - position.y;
      float num10 = section.OriginalToControl.z - position.z;
      float b2 = (float) (num8 * num8 + (double) num9 * (double) num9 + (double) num10 * (double) num10);
      num7 = Mathf.Max(Mathf.Max(a, b1), b2);
    }
    else if (flag2)
    {
      double num11 = (double) section.OriginalFromControl.x - (double) position.x;
      float num12 = section.OriginalFromControl.y - position.y;
      float num13 = section.OriginalFromControl.z - position.z;
      float b3 = (float) (num11 * num11 + (double) num12 * (double) num12 + (double) num13 * (double) num13);
      num7 = Mathf.Max(Mathf.Max(a, b1), b3);
    }
    else
    {
      double num14 = (double) section.OriginalFromControl.x - (double) position.x;
      float num15 = section.OriginalFromControl.y - position.y;
      float num16 = section.OriginalFromControl.z - position.z;
      float b4 = (float) (num14 * num14 + (double) num15 * (double) num15 + (double) num16 * (double) num16);
      double num17 = (double) section.OriginalToControl.x - (double) position.x;
      float num18 = section.OriginalToControl.y - position.y;
      float num19 = section.OriginalToControl.z - position.z;
      float b5 = (float) (num17 * num17 + (double) num18 * (double) num18 + (double) num19 * (double) num19);
      num7 = Mathf.Max(Mathf.Max(Mathf.Max(a, b1), b4), b5);
    }
    return num7;
  }
}
