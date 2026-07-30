// Decompiled with JetBrains decompiler
// Type: IntWeightedRandomizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class IntWeightedRandomizer
{
  private readonly Random random = new Random();
  private readonly List<Tuple<int, double>> items = new List<Tuple<int, double>>();
  private readonly double[] prefixSum;
  private double totalWeight;
  private readonly ObjectPool<double> randomWeightPool;
  private readonly ObjectPool<int> indexPool;

  public IntWeightedRandomizer(
    IEnumerable<Tuple<int, double>> items,
    int maxRandomWeightPoolSize = 1000,
    int maxIndexPoolSize = 1000)
  {
    this.items.AddRange(items);
    this.prefixSum = new double[this.items.Count];
    for (int index = 0; index < this.items.Count; ++index)
    {
      double num = this.items[index].Item2;
      if (num <= 0.0)
        throw new ArgumentException("Weight cannot be negative or zero.");
      this.totalWeight += num;
      this.prefixSum[index] = this.totalWeight;
    }
    this.randomWeightPool = new ObjectPool<double>((Func<double>) (() => this.random.NextDouble() * this.totalWeight), maxRandomWeightPoolSize);
    this.indexPool = new ObjectPool<int>((Func<int>) (() => -1), maxIndexPoolSize);
  }

  public int GetRandom()
  {
    if (this.items.Count == 0)
      throw new InvalidOperationException("There are no items in the weighted randomizer.");
    double num = this.randomWeightPool.GetObject();
    int index = this.indexPool.GetObject() >= 0 ? ~Array.BinarySearch<double>(this.prefixSum, num, (IComparer<double>) Comparer<double>.Create((Comparison<double>) ((x, y) => x.CompareTo(y) > 0 ? 1 : -1))) : ~Array.BinarySearch<double>(this.prefixSum, num);
    if (index >= this.items.Count)
      index = this.items.Count - 1;
    int random = this.items[index].Item1;
    this.randomWeightPool.PutObject(num);
    this.indexPool.PutObject(index);
    return random;
  }
}
