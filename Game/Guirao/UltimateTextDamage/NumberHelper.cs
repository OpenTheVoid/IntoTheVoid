// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.NumberHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Text;
using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public static class NumberHelper
{
  public static Dictionary<int, string> numExponentialTable;
  private static string periodString = ".";
  private static string whiteSpaceString = " ";
  private static string dashString = "-";
  private static string zeroString = "0";
  private static StringBuilder builder = new StringBuilder();
  private static string[] optimizedNumberToStringArray;

  public static string ToStringScientific(this float number)
  {
    NumberHelper.InitializeToString();
    return NumberHelper.FormatNumber(number);
  }

  public static string FormatNumber(float num)
  {
    int num1 = 3;
    int num2 = 0;
    if (NumberHelper.numExponentialTable == null)
    {
      NumberHelper.numExponentialTable = new Dictionary<int, string>();
      NumberHelper.numExponentialTable.Add(3, "K");
      NumberHelper.numExponentialTable.Add(6, "M");
      NumberHelper.numExponentialTable.Add(9, "B");
      NumberHelper.numExponentialTable.Add(12, "T");
      NumberHelper.numExponentialTable.Add(15, "aa");
      NumberHelper.numExponentialTable.Add(18, "bb");
      NumberHelper.numExponentialTable.Add(21, "cc");
      NumberHelper.numExponentialTable.Add(24, "dd");
      NumberHelper.numExponentialTable.Add(27, "ee");
      NumberHelper.numExponentialTable.Add(30, "ff");
      NumberHelper.numExponentialTable.Add(33, "gg");
      NumberHelper.numExponentialTable.Add(36, "hh");
      NumberHelper.numExponentialTable.Add(39, "ii");
      NumberHelper.numExponentialTable.Add(42, "jj");
      NumberHelper.numExponentialTable.Add(45, "kk");
      NumberHelper.numExponentialTable.Add(48 /*0x30*/, "ll");
      NumberHelper.numExponentialTable.Add(51, "mm");
      NumberHelper.numExponentialTable.Add(54, "nn");
      NumberHelper.numExponentialTable.Add(57, "oo");
      NumberHelper.numExponentialTable.Add(60, "pp");
      NumberHelper.numExponentialTable.Add(63 /*0x3F*/, "qq");
      NumberHelper.numExponentialTable.Add(66, "rr");
      NumberHelper.numExponentialTable.Add(69, "ss");
      NumberHelper.numExponentialTable.Add(72, "tt");
    }
    NumberHelper.builder.Length = 0;
    bool flag = (double) num < 0.0;
    float num3 = Mathf.Abs(Mathf.Floor(num));
    int num4 = (int) Mathf.Floor(Mathf.Log10(num3));
    if (num4 < num1)
    {
      if (num2 == 0)
        return NumberHelper.GetNumberOptimized((int) num3);
      int num5 = num2 * 10;
      return NumberHelper.builder.Append(NumberHelper.GetNumberOptimized((int) num3)).Append(NumberHelper.periodString).Append(NumberHelper.GetNumberOptimized((int) Mathf.Ceil(num * (float) num5) % num5)).ToString();
    }
    int num6 = Mathf.FloorToInt((float) (num4 / num1)) * num1;
    int num7 = Mathf.FloorToInt(num3 / Mathf.Pow(10f, (float) num6));
    int num8 = Mathf.FloorToInt((float) (100.0 * ((double) num3 / (double) Mathf.Pow(10f, (float) num6) - (double) num7)));
    return (double) Mathf.Floor(Mathf.Log10((float) num7) + 1f) >= 4.0 ? NumberHelper.builder.Append(flag ? NumberHelper.dashString : string.Empty).Append(NumberHelper.GetNumberOptimized(num7)).Append(NumberHelper.whiteSpaceString).Append(NumberHelper.numExponentialTable[num6]).ToString() : NumberHelper.builder.Append(flag ? NumberHelper.dashString : string.Empty).Append(NumberHelper.GetNumberOptimized(num7)).Append(NumberHelper.periodString).Append(num8 < 10 ? NumberHelper.zeroString : string.Empty).Append(num8.ToString() + NumberHelper.whiteSpaceString + NumberHelper.numExponentialTable[num6]).ToString();
  }

  private static void InitializeToString()
  {
    if (NumberHelper.optimizedNumberToStringArray != null)
      return;
    NumberHelper.optimizedNumberToStringArray = new string[1000];
    for (int index = 0; index < NumberHelper.optimizedNumberToStringArray.Length; ++index)
      NumberHelper.optimizedNumberToStringArray[index] = index.ToString();
  }

  private static string GetNumberOptimized(int number)
  {
    return number >= 0 && number < NumberHelper.optimizedNumberToStringArray.Length ? NumberHelper.optimizedNumberToStringArray[number] : string.Empty;
  }
}
