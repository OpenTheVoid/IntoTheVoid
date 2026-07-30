// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadNaturalSortComparer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#nullable disable
namespace EnergyBarToolkit;

public class MadNaturalSortComparer : IComparer<string>, IDisposable
{
  private readonly bool isAscending;
  private Dictionary<string, string[]> table = new Dictionary<string, string[]>();

  public MadNaturalSortComparer(bool inAscendingOrder = true)
  {
    this.isAscending = inAscendingOrder;
  }

  public int Compare(string x, string y) => throw new NotImplementedException();

  int IComparer<string>.Compare(string x, string y)
  {
    if (x == y)
      return 0;
    string[] strArray1;
    if (!this.table.TryGetValue(x, out strArray1))
    {
      strArray1 = Regex.Split(x.Replace(" ", ""), "([0-9]+)");
      this.table.Add(x, strArray1);
    }
    string[] strArray2;
    if (!this.table.TryGetValue(y, out strArray2))
    {
      strArray2 = Regex.Split(y.Replace(" ", ""), "([0-9]+)");
      this.table.Add(y, strArray2);
    }
    for (int index = 0; index < strArray1.Length && index < strArray2.Length; ++index)
    {
      if (strArray1[index] != strArray2[index])
      {
        int num = MadNaturalSortComparer.PartCompare(strArray1[index], strArray2[index]);
        return !this.isAscending ? -num : num;
      }
    }
    int num1 = strArray2.Length <= strArray1.Length ? (strArray1.Length <= strArray2.Length ? 0 : -1) : 1;
    return !this.isAscending ? -num1 : num1;
  }

  private static int PartCompare(string left, string right)
  {
    int result1;
    int result2;
    return !int.TryParse(left, out result1) || !int.TryParse(right, out result2) ? left.CompareTo(right) : result1.CompareTo(result2);
  }

  public void Dispose()
  {
    this.table.Clear();
    this.table = (Dictionary<string, string[]>) null;
  }
}
