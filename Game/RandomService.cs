// Decompiled with JetBrains decompiler
// Type: RandomService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class RandomService
{
  private static RandomHandel s_onRandomCreat;
  private static bool s_isFixedRandom = false;
  private static List<int> s_randomList = new List<int>();

  public static RandomHandel OnRandomCreat
  {
    get => RandomService.s_onRandomCreat;
    set => RandomService.s_onRandomCreat = value;
  }

  public static void SetRandomList(List<int> list)
  {
    RandomService.s_isFixedRandom = true;
    RandomService.s_randomList = list;
  }

  public static int GetRandomListCount() => RandomService.s_randomList.Count;

  public static int GetRand(int min, int max) => RandomService.Range(min, max);

  public static int GetRandReal(int min, int max) => RandomService.Range(min, max + 1);

  public static int Range(int min, int max)
  {
    if (RandomService.s_isFixedRandom)
      return RandomService.GetFixedRandom();
    int random = UnityEngine.Random.Range(min, max);
    RandomService.DispatchRandom(random);
    return random;
  }

  public static float Range01()
  {
    int random;
    if (RandomService.s_isFixedRandom)
    {
      random = RandomService.GetFixedRandom();
    }
    else
    {
      random = UnityEngine.Random.Range(0, 10001);
      RandomService.DispatchRandom(random);
    }
    return (float) random / 10000f;
  }

  private static void DispatchRandom(int random)
  {
    if (RandomService.s_onRandomCreat == null)
      return;
    RandomService.s_onRandomCreat(random);
  }

  private static int GetFixedRandom()
  {
    int fixedRandom = RandomService.s_randomList != null && RandomService.s_randomList.Count > 0 ? RandomService.s_randomList[0] : throw new Exception("RandomService Exception no RandomList!");
    RandomService.s_randomList.RemoveAt(0);
    return fixedRandom;
  }

  public class FixRandom
  {
    public int m_RandomSeed;
    private int m_randomA = 9301;
    private int m_randomB = 49297;
    private int m_randomC = 233280;

    public FixRandom(int seed) => this.SetFixRandomSeed(seed);

    public void SetFixRandomSeed(int seed) => this.m_RandomSeed = seed;

    public void SetFixRandomParm(int a, int b, int c)
    {
      this.m_randomA = a;
      this.m_randomB = b;
      this.m_randomC = c;
    }

    public int GetFixRandom()
    {
      this.m_RandomSeed = Math.Abs((this.m_RandomSeed * this.m_randomA + this.m_randomB) % this.m_randomC);
      return this.m_RandomSeed;
    }

    public int Range(int min, int max)
    {
      return max <= min ? min : this.GetFixRandom() % (max - min) + min;
    }
  }
}
