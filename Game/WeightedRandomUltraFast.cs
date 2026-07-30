// Decompiled with JetBrains decompiler
// Type: WeightedRandomUltraFast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public static class WeightedRandomUltraFast
{
  private static int[] _cumulativeWeights;
  private static int[] _keys;
  private static int _totalWeight;
  private static int _count;
  private static uint _seed = (uint) DateTime.Now.Ticks;

  public static int GetInt(Dictionary<int, int> probabilities)
  {
    WeightedRandomUltraFast.Initialize(probabilities);
    return WeightedRandomUltraFast.GetValueUltraFast();
  }

  public static void Initialize(Dictionary<int, int> weights)
  {
    WeightedRandomUltraFast._count = weights.Count;
    WeightedRandomUltraFast._cumulativeWeights = new int[WeightedRandomUltraFast._count];
    WeightedRandomUltraFast._keys = new int[WeightedRandomUltraFast._count];
    int index = 0;
    int num = 0;
    foreach (KeyValuePair<int, int> weight in weights)
    {
      num += weight.Value;
      WeightedRandomUltraFast._cumulativeWeights[index] = num;
      WeightedRandomUltraFast._keys[index] = weight.Key;
      ++index;
    }
    WeightedRandomUltraFast._totalWeight = num;
  }

  public static int GetValueUltraFast()
  {
    WeightedRandomUltraFast._seed ^= WeightedRandomUltraFast._seed << 13;
    WeightedRandomUltraFast._seed ^= WeightedRandomUltraFast._seed >> 17;
    WeightedRandomUltraFast._seed ^= WeightedRandomUltraFast._seed << 5;
    int num1 = (int) (WeightedRandomUltraFast._seed % (uint) WeightedRandomUltraFast._totalWeight);
    int index1 = 0;
    int num2 = WeightedRandomUltraFast._count - 1;
    while (index1 < num2)
    {
      int index2 = index1 + num2 >> 1;
      if (WeightedRandomUltraFast._cumulativeWeights[index2] <= num1)
        index1 = index2 + 1;
      else
        num2 = index2;
    }
    return WeightedRandomUltraFast._keys[index1];
  }
}
