// Decompiled with JetBrains decompiler
// Type: QuickSortEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class QuickSortEx
{
  public static void QuickSortBeUnitsByDistanceWith0(this List<BeUnit> beUnits, int start, int end)
  {
    if (start >= end)
      return;
    BeUnit beUnit = beUnits[start];
    int index1 = start;
    int index2 = end;
    while (index1 < index2)
    {
      while (index1 < index2 && (double) DistanceWith0(beUnits[index2]) >= (double) DistanceWith0(beUnit))
        --index2;
      beUnits[index1] = beUnits[index2];
      while (index1 < index2 && (double) DistanceWith0(beUnits[index1]) <= (double) DistanceWith0(beUnit))
        ++index1;
      beUnits[index2] = beUnits[index1];
    }
    beUnits[index1] = beUnit;
    beUnits.QuickSortBeUnitsByDistanceWith0(start, index1 - 1);
    beUnits.QuickSortBeUnitsByDistanceWith0(index1 + 1, end);

    float DistanceWith0(BeUnit beUnit)
    {
      return (beUnit.beObject.CachedTransform.position - beUnits[0].beObject.CachedTransform.position).sqrMagnitude;
    }
  }
}
