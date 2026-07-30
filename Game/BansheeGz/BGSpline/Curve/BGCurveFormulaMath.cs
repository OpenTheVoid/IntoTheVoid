// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurveFormulaMath
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

[Obsolete("Use BGCurveBaseMath. This class is for testing purpose only")]
public class BGCurveFormulaMath(BGCurve curve, BGCurveBaseMath.Config config) : BGCurveBaseMath(curve, config)
{
  private float[] bakedT;
  private float[] bakedT2;
  private float[] bakedTr2;
  private float[] bakedT3;
  private float[] bakedTr3;
  private float[] bakedTr2xTx3;
  private float[] bakedT2xTrx3;
  private float[] bakedTxTrx2;
  private float[] bakedTr2x3;
  private float[] bakedTxTrx6;
  private float[] bakedT2x3;
  private float[] bakedTx2;
  private float[] bakedTrx2;

  protected override void AfterInit(BGCurveBaseMath.Config config)
  {
    int parts = config.Parts;
    int newSize = parts + 1;
    Array.Resize<float>(ref this.bakedT, newSize);
    Array.Resize<float>(ref this.bakedT2, newSize);
    Array.Resize<float>(ref this.bakedTr2, newSize);
    Array.Resize<float>(ref this.bakedT3, newSize);
    Array.Resize<float>(ref this.bakedTr3, newSize);
    Array.Resize<float>(ref this.bakedTr2xTx3, newSize);
    Array.Resize<float>(ref this.bakedT2xTrx3, newSize);
    Array.Resize<float>(ref this.bakedTxTrx2, newSize);
    if (this.NeedTangentFormula)
    {
      Array.Resize<float>(ref this.bakedTr2x3, newSize);
      Array.Resize<float>(ref this.bakedTxTrx6, newSize);
      Array.Resize<float>(ref this.bakedT2x3, newSize);
      Array.Resize<float>(ref this.bakedTx2, newSize);
      Array.Resize<float>(ref this.bakedTrx2, newSize);
    }
    for (int index = 0; index <= parts; ++index)
    {
      float num1 = (float) index / (float) parts;
      float num2 = 1f - num1;
      float num3 = num1 * num1;
      float num4 = num2 * num2;
      this.bakedT[index] = num1;
      this.bakedT2[index] = num3;
      this.bakedTr2[index] = num4;
      this.bakedT3[index] = num3 * num1;
      this.bakedTr3[index] = num4 * num2;
      this.bakedTr2xTx3[index] = 3f * num4 * num1;
      this.bakedT2xTrx3[index] = 3f * num2 * num3;
      this.bakedTxTrx2[index] = 2f * num2 * num1;
      if (this.NeedTangentFormula)
      {
        this.bakedTr2x3[index] = 3f * num4;
        this.bakedTxTrx6[index] = 6f * num2 * num1;
        this.bakedT2x3[index] = 3f * num3;
        this.bakedTx2[index] = 2f * num1;
        this.bakedTrx2[index] = 2f * num2;
      }
    }
  }

  public override void Dispose()
  {
    base.Dispose();
    float[] numArray = new float[0];
    this.bakedT = numArray;
    this.bakedT2 = numArray;
    this.bakedTr2 = numArray;
    this.bakedT3 = numArray;
    this.bakedTr3 = numArray;
    this.bakedTr2xTx3 = numArray;
    this.bakedT2xTrx3 = numArray;
    this.bakedTxTrx2 = numArray;
    this.bakedTr2x3 = numArray;
    this.bakedTxTrx6 = numArray;
    this.bakedT2x3 = numArray;
    this.bakedTx2 = numArray;
    this.bakedTrx2 = numArray;
  }

  protected override void CalculateSplitSection(
    BGCurveBaseMath.SectionInfo section,
    BGCurvePointI from,
    BGCurvePointI to)
  {
    this.Resize(section.points, this.config.Parts + 1);
    Vector3 originalFrom = section.OriginalFrom;
    Vector3 originalTo = section.OriginalTo;
    Vector3 vector3_1 = section.OriginalFromControl;
    Vector3 originalToControl = section.OriginalToControl;
    bool flag1 = from.ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    bool flag2 = to.ControlType == BGCurvePoint.ControlTypeEnum.Absent;
    bool flag3 = flag1 & flag2;
    bool flag4 = !flag1 && !flag2;
    if (((flag3 ? 0 : (!flag4 ? 1 : 0)) & (flag1 ? 1 : 0)) != 0)
      vector3_1 = originalToControl;
    bool flag5 = this.curve.SnapType == BGCurve.SnapTypeEnum.Curve;
    Vector3 vector3_2 = Vector3.zero;
    Vector3 vector3_3 = Vector3.zero;
    if (flag3)
    {
      vector3_2 = originalTo - originalFrom;
      if (this.cacheTangent)
        vector3_3 = (to.PositionWorld - from.PositionWorld).normalized;
    }
    Vector3 vector3_4 = Vector3.zero;
    Vector3 vector3_5 = Vector3.zero;
    Vector3 vector3_6 = Vector3.zero;
    Vector3 vector3_7 = Vector3.zero;
    if (!this.config.UsePointPositionsToCalcTangents && this.cacheTangent)
    {
      vector3_4 = vector3_1 - originalFrom;
      if (flag4)
      {
        vector3_5 = originalToControl - vector3_1;
        vector3_6 = originalTo - originalToControl;
      }
      else
        vector3_7 = originalTo - vector3_1;
    }
    int length = this.bakedT.Length;
    for (int index = 0; index < length; ++index)
    {
      BGCurveBaseMath.SectionPointInfo sectionPointInfo1 = section.points[index] ?? (section.points[index] = new BGCurveBaseMath.SectionPointInfo());
      Vector3 pos;
      if (flag3)
      {
        float num = this.bakedT[index];
        pos = new Vector3(originalFrom.x + vector3_2.x * num, originalFrom.y + vector3_2.y * num, originalFrom.z + vector3_2.z * num);
        if (flag5)
          this.curve.ApplySnapping(ref pos);
        sectionPointInfo1.Position = pos;
        if (this.cacheTangent)
          sectionPointInfo1.Tangent = vector3_3;
      }
      else
      {
        if (flag4)
        {
          float num1 = this.bakedTr3[index];
          float num2 = this.bakedTr2xTx3[index];
          float num3 = this.bakedT2xTrx3[index];
          float num4 = this.bakedT3[index];
          pos = new Vector3((float) ((double) num1 * (double) originalFrom.x + (double) num2 * (double) vector3_1.x + (double) num3 * (double) originalToControl.x + (double) num4 * (double) originalTo.x), (float) ((double) num1 * (double) originalFrom.y + (double) num2 * (double) vector3_1.y + (double) num3 * (double) originalToControl.y + (double) num4 * (double) originalTo.y), (float) ((double) num1 * (double) originalFrom.z + (double) num2 * (double) vector3_1.z + (double) num3 * (double) originalToControl.z + (double) num4 * (double) originalTo.z));
        }
        else
        {
          float num5 = this.bakedTr2[index];
          float num6 = this.bakedTxTrx2[index];
          float num7 = this.bakedT2[index];
          pos = new Vector3((float) ((double) num5 * (double) originalFrom.x + (double) num6 * (double) vector3_1.x + (double) num7 * (double) originalTo.x), (float) ((double) num5 * (double) originalFrom.y + (double) num6 * (double) vector3_1.y + (double) num7 * (double) originalTo.y), (float) ((double) num5 * (double) originalFrom.z + (double) num6 * (double) vector3_1.z + (double) num7 * (double) originalTo.z));
        }
        if (flag5)
          this.curve.ApplySnapping(ref pos);
        sectionPointInfo1.Position = pos;
        if (this.cacheTangent)
        {
          if (this.config.UsePointPositionsToCalcTangents)
          {
            if (index != 0)
            {
              BGCurveBaseMath.SectionPointInfo sectionPointInfo2 = section[index - 1];
              Vector3 position = sectionPointInfo2.Position;
              Vector3 vector3_8 = new Vector3(pos.x - position.x, pos.y - position.y, pos.z - position.z);
              float num = (float) Math.Sqrt((double) vector3_8.x * (double) vector3_8.x + (double) vector3_8.y * (double) vector3_8.y + (double) vector3_8.z * (double) vector3_8.z);
              vector3_8 = (double) num > 9.99999974737875E-06 ? new Vector3(vector3_8.x / num, vector3_8.y / num, vector3_8.z / num) : Vector3.zero;
              sectionPointInfo2.Tangent = vector3_8;
              if (index == this.config.Parts)
                sectionPointInfo1.Tangent = sectionPointInfo2.Tangent;
            }
          }
          else
          {
            Vector3 vector3_9;
            if (flag4)
            {
              float num8 = this.bakedTr2x3[index];
              float num9 = this.bakedTxTrx6[index];
              float num10 = this.bakedT2x3[index];
              vector3_9 = new Vector3((float) ((double) num8 * (double) vector3_4.x + (double) num9 * (double) vector3_5.x + (double) num10 * (double) vector3_6.x), (float) ((double) num8 * (double) vector3_4.y + (double) num9 * (double) vector3_5.y + (double) num10 * (double) vector3_6.y), (float) ((double) num8 * (double) vector3_4.z + (double) num9 * (double) vector3_5.z + (double) num10 * (double) vector3_6.z));
            }
            else
            {
              float num11 = this.bakedTrx2[index];
              float num12 = this.bakedTx2[index];
              vector3_9 = new Vector3((float) ((double) num11 * (double) vector3_4.x + (double) num12 * (double) vector3_7.x), (float) ((double) num11 * (double) vector3_4.y + (double) num12 * (double) vector3_7.y), (float) ((double) num11 * (double) vector3_4.z + (double) num12 * (double) vector3_7.z));
            }
            float num = (float) Math.Sqrt((double) vector3_9.x * (double) vector3_9.x + (double) vector3_9.y * (double) vector3_9.y + (double) vector3_9.z * (double) vector3_9.z);
            vector3_9 = (double) num > 9.99999974737875E-06 ? new Vector3(vector3_9.x / num, vector3_9.y / num, vector3_9.z / num) : Vector3.zero;
            sectionPointInfo1.Tangent = vector3_9;
          }
        }
      }
      if (index != 0)
      {
        Vector3 position = section[index - 1].Position;
        double num13 = (double) pos.x - (double) position.x;
        double num14 = (double) pos.y - (double) position.y;
        double num15 = (double) pos.z - (double) position.z;
        sectionPointInfo1.DistanceToSectionStart = section[index - 1].DistanceToSectionStart + (float) Math.Sqrt(num13 * num13 + num14 * num14 + num15 * num15);
      }
    }
  }
}
