// Decompiled with JetBrains decompiler
// Type: NumberExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public static class NumberExtension
{
  public static int ToPrecision(this float num, int precisionLevel)
  {
    int precisionFactor = NumberExtension.GetPrecisionFactor(precisionLevel);
    if ((double) num > 2147483648.0 / (double) precisionFactor)
      return int.MaxValue;
    return (double) num < (double) int.MinValue / (double) precisionFactor ? int.MinValue : (int) Math.Round((double) num * (double) precisionFactor);
  }

  private static int GetPrecisionFactor(int precision)
  {
    switch (precision)
    {
      case 0:
        return 1;
      case 1:
        return 10;
      case 2:
        return 100;
      case 3:
        return 1000;
      case 4:
        return 10000;
      case 5:
        return 100000;
      default:
        return 100;
    }
  }

  public static int Precision0(this int num) => ((float) num).ToInt();

  public static int Precision1(this int num) => ((float) num).ToPrecision(1);

  public static int Precision2(this int num) => num.Hundred();

  public static int Precision3(this int num) => ((float) num).ToPrecision(3);

  public static int Precision4(this int num) => ((float) num).ToPrecision(4);

  public static int Precision5(this int num) => ((float) num).ToPrecision(5);

  public static int Precision0(this float num) => num.ToInt();

  public static int Precision1(this float num) => num.ToPrecision(1);

  public static int Precision2(this float num) => num.Hundred();

  public static int Precision3(this float num) => num.ToPrecision(3);

  public static int Precision4(this float num) => num.ToPrecision(4);

  public static int Precision5(this float num) => num.ToPrecision(5);

  public static float FromPrecision(this int num, int precisionLevel)
  {
    float precisionFactor = (float) NumberExtension.GetPrecisionFactor(precisionLevel);
    return (float) Math.Round((double) num / (double) precisionFactor, precisionLevel);
  }

  public static float FromPrecision0(this int num) => (float) num;

  public static float FromPrecision1(this int num) => num.FromPrecision(1);

  public static float FromPrecision2(this int num) => num.DivideHundred();

  public static float FromPrecision3(this int num) => num.FromPrecision(3);

  public static float FromPrecision4(this int num) => num.FromPrecision(4);

  public static float FromPrecision5(this int num) => num.FromPrecision(5);

  private static int ToInt(this float num)
  {
    if ((double) num >= 2147483648.0)
      return int.MaxValue;
    return (double) num <= (double) int.MinValue ? int.MinValue : (int) Math.Round((double) num);
  }

  public static int Hundred(this float num)
  {
    if ((double) num > 21474836.0)
      return int.MaxValue;
    return (double) num < -21474836.0 ? int.MinValue : (int) Math.Round((double) num * 100.0);
  }

  private static int Hundred(this int num) => num * 100;

  public static float DivideHundred(this int num) => (float) Math.Round((double) num / 100.0, 2);

  public static float DivideHundred(this long num) => (float) num / 100f;
}
