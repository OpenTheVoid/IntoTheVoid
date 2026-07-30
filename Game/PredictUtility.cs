// Decompiled with JetBrains decompiler
// Type: PredictUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public static class PredictUtility
{
  public static float FindMinValue(SharedPFloat[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0.0f;
    }
    float minValue = 0.0f;
    if (array[0] != null)
      minValue = array[0].Value;
    if (array.Length == 1)
      return minValue;
    for (int index = 1; index < array.Length; ++index)
    {
      if (array[index] != null && (double) array[index].Value < (double) minValue)
        minValue = array[index].Value;
    }
    return minValue;
  }

  public static int FindMinValue(SharedPInt[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0;
    }
    int minValue = 0;
    if (array[0] != null)
      minValue = array[0].Value;
    if (array.Length == 1)
      return minValue;
    for (int index = 1; index < array.Length; ++index)
    {
      if (array[index] != null && array[index].Value < minValue)
        minValue = array[index].Value;
    }
    return minValue;
  }

  public static int FindMaxValue(SharedPInt[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0;
    }
    if (array[0] == null)
      return 0;
    int maxValue = array[0].Value;
    if (array.Length == 1)
      return maxValue;
    for (int index = 1; index < array.Length; ++index)
    {
      if (array[index] != null && array[index].Value > maxValue)
        maxValue = array[index].Value;
    }
    return maxValue;
  }

  public static float FindMaxValue(SharedPFloat[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0.0f;
    }
    if (array[0] == null)
      return 0.0f;
    float maxValue = array[0].Value;
    if (array.Length == 1)
      return maxValue;
    for (int index = 1; index < array.Length; ++index)
    {
      if (array[index] != null && (double) array[index].Value > (double) maxValue)
        maxValue = array[index].Value;
    }
    return maxValue;
  }

  public static float CalculateSum(SharedPFloat[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0.0f;
    }
    float sum = 0.0f;
    for (int index = 0; index < array.Length; ++index)
    {
      if (array[index] != null)
        sum += array[index].Value;
    }
    return sum;
  }

  public static float CalculateAverage(SharedPFloat[] array)
  {
    return PredictUtility.CalculateSum(array) / (float) array.Length;
  }

  public static int CalculateSum(SharedPInt[] array)
  {
    if (array == null || array.Length == 0)
    {
      LogManager.LogError("Fitter 数组非法");
      return 0;
    }
    int sum = 0;
    for (int index = 0; index < array.Length; ++index)
    {
      if (array[index] != null)
        sum += array[index].Value;
    }
    return sum;
  }

  public static int CalculateAverage(SharedPInt[] array)
  {
    return PredictUtility.CalculateSum(array) / array.Length;
  }
}
