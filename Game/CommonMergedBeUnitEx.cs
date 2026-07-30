// Decompiled with JetBrains decompiler
// Type: CommonMergedBeUnitEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class CommonMergedBeUnitEx
{
  public static void SafeSetReferenceID(this CommonMergedBeUnit.IBeUnitGroup[] beUnits, int uid)
  {
    if (beUnits == null)
      return;
    foreach (CommonMergedBeUnit.IBeUnitGroup beUnit in beUnits)
      beUnit?.SafeSetReferenceID(uid);
  }

  public static CommonMergedBeUnit.IBeUnitGroup[] Copy(
    this CommonMergedBeUnit.IBeUnitGroup[] beUnits)
  {
    if (beUnits == null)
      return (CommonMergedBeUnit.IBeUnitGroup[]) null;
    CommonMergedBeUnit.IBeUnitGroup[] beUnitGroupArray = new CommonMergedBeUnit.IBeUnitGroup[beUnits.Length];
    for (int index = 0; index < beUnits.Length; ++index)
    {
      if (beUnits[index] != null)
        beUnitGroupArray[index] = beUnits[index]?.Copy();
    }
    return beUnitGroupArray;
  }

  public static void Release(this CommonMergedBeUnit.IBeUnitGroup[] beUnits)
  {
    if (beUnits == null)
      return;
    for (int index = 0; index < beUnits.Length; ++index)
    {
      if (beUnits[index] != null)
      {
        CommonMergedBeUnit.IBeUnitGroup beUnit = beUnits[index];
        if (beUnit != null)
          ((IReference) beUnit).Release();
      }
    }
  }

  public static List<BeUnit> ToList(this CommonMergedBeUnit.IBeUnitGroup[] beUnits)
  {
    List<BeUnit> list = new List<BeUnit>(beUnits.Length);
    foreach (CommonMergedBeUnit.IBeUnitGroup beUnit in beUnits)
    {
      if (beUnit.GetBeUnit() != null)
        list.AddRange((IEnumerable<BeUnit>) beUnit.GetBeUnit());
    }
    return list;
  }
}
