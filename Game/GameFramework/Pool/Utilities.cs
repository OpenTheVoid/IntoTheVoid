// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.Utilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace GameFramework.Pool;

internal static class Utilities
{
  internal static int SelectBucketIndex(int bufferSize)
  {
    uint num1 = (uint) (bufferSize - 1 >>> 4);
    int num2 = 0;
    if (num1 > (uint) ushort.MaxValue)
    {
      num1 >>= 16 /*0x10*/;
      num2 = 16 /*0x10*/;
    }
    if (num1 > (uint) byte.MaxValue)
    {
      num1 >>= 8;
      num2 += 8;
    }
    if (num1 > 15U)
    {
      num1 >>= 4;
      num2 += 4;
    }
    if (num1 > 3U)
    {
      num1 >>= 2;
      num2 += 2;
    }
    if (num1 > 1U)
    {
      num1 >>= 1;
      ++num2;
    }
    return num2 + (int) num1;
  }

  internal static int GetMaxSizeForBucket(int binIndex) => 16 /*0x10*/ << binIndex;
}
