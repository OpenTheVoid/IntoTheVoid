// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveClosestPointCalc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CurveClosestPointCalc
{
  private static float MaxDistance(SectionInfo section, Vector3 position)
  {
    double num1 = (double) section.OriginalFrom.x - (double) position.x;
    float num2 = section.OriginalFrom.y - position.y;
    float num3 = section.OriginalFrom.z - position.z;
    float a = (float) (num1 * num1 + (double) num2 * (double) num2 + (double) num3 * (double) num3);
    double num4 = (double) section.OriginalTo.x - (double) position.x;
    float num5 = section.OriginalTo.y - position.y;
    float num6 = section.OriginalTo.z - position.z;
    float b1 = (float) (num4 * num4 + (double) num5 * (double) num5 + (double) num6 * (double) num6);
    bool flag1 = section.OriginalFromControlType == ControlTypeEnum.Absent;
    bool flag2 = section.OriginalToControlType == ControlTypeEnum.Absent;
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
