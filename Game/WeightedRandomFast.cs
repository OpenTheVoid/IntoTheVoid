// Decompiled with JetBrains decompiler
// Type: WeightedRandomFast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public static class WeightedRandomFast
{
  private static Dictionary<int, int> _probabilities;
  private static int _totalProbability;

  public static void Reset()
  {
    if (WeightedRandomFast._probabilities == null)
      WeightedRandomFast._probabilities = new Dictionary<int, int>();
    WeightedRandomFast._probabilities.Clear();
  }

  public static void AddInt(int key, int value) => WeightedRandomFast._probabilities[key] = value;

  public static int GetInt()
  {
    WeightedRandomFast.UpdateTotalProbability();
    return WeightedRandomFast.GetValue();
  }

  public static int GetInt(Dictionary<int, int> probabilities)
  {
    WeightedRandomFast._probabilities = probabilities;
    WeightedRandomFast.UpdateTotalProbability();
    return WeightedRandomFast.GetValue();
  }

  public static int GetValue()
  {
    if (WeightedRandomFast._totalProbability <= 0)
      throw new ArgumentException(" 不能在没有几率的情况下获取随机数 ");
    return WeightedRandomFast.GetValueByCurrentProbability(WeightedRandomFast.GetCurrentProbability());
  }

  private static int GetCurrentProbability()
  {
    return UnityEngine.Random.Range(0, WeightedRandomFast._totalProbability);
  }

  private static int GetValueByCurrentProbability(int randomProbability)
  {
    foreach (KeyValuePair<int, int> probability in WeightedRandomFast._probabilities)
    {
      if ((randomProbability -= probability.Value) < 0)
        return probability.Key;
    }
    throw new ArgumentOutOfRangeException(" 随机几率超出了总几率范围 ");
  }

  public static void SetProbability(int value, int probability)
  {
    if (!WeightedRandomFast._probabilities.ContainsKey(value))
      WeightedRandomFast.DoSetProbability(value, probability);
    else
      WeightedRandomFast.UpdateProbability(value, probability);
    WeightedRandomFast.UpdateTotalProbability();
  }

  private static void DoSetProbability(int value, int probability)
  {
    WeightedRandomFast._probabilities.Add(value, probability);
  }

  private static void UpdateProbability(int value, int probability)
  {
    if (probability > 0)
      WeightedRandomFast.DoUpdateProbability(value, probability);
    else
      WeightedRandomFast.RemoveProbability(value);
  }

  private static void DoUpdateProbability(int value, int probability)
  {
    WeightedRandomFast._probabilities[value] = probability;
  }

  private static void UpdateTotalProbability()
  {
    WeightedRandomFast._totalProbability = 0;
    try
    {
      foreach (int num in WeightedRandomFast._probabilities.Values)
        checked { WeightedRandomFast._totalProbability += num; }
    }
    catch (OverflowException ex)
    {
      throw new OverflowException(" 所有值的几率总和超出了 int 型的范围 ");
    }
  }

  public static bool RemoveProbability(int value)
  {
    int num = WeightedRandomFast._probabilities.Remove(value) ? 1 : 0;
    WeightedRandomFast.UpdateTotalProbability();
    return num != 0;
  }
}
