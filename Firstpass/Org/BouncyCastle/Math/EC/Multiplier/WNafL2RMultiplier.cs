// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.WNafL2RMultiplier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafL2RMultiplier : AbstractECMultiplier
{
  protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
  {
    int width = System.Math.Max(2, System.Math.Min(16 /*0x10*/, this.GetWindowSize(k.BitLength)));
    WNafPreCompInfo wnafPreCompInfo = WNafUtilities.Precompute(p, width, true);
    ECPoint[] preComp = wnafPreCompInfo.PreComp;
    ECPoint[] preCompNeg = wnafPreCompInfo.PreCompNeg;
    int[] compactWindowNaf = WNafUtilities.GenerateCompactWindowNaf(width, k);
    ECPoint ecPoint1 = p.Curve.Infinity;
    int length = compactWindowNaf.Length;
    if (length > 1)
    {
      int num1 = compactWindowNaf[--length];
      int num2 = num1 >> 16 /*0x10*/;
      int e = num1 & (int) ushort.MaxValue;
      int index = System.Math.Abs(num2);
      ECPoint[] ecPointArray = num2 < 0 ? preCompNeg : preComp;
      ECPoint ecPoint2;
      if (index << 2 < 1 << width)
      {
        int bitLength = (int) LongArray.BitLengths[index];
        int num3 = width - bitLength;
        int num4 = index ^ 1 << bitLength - 1;
        int num5 = (1 << width - 1) - 1;
        int num6 = num3 & 31 /*0x1F*/;
        int num7 = (num4 << num6) + 1;
        ecPoint2 = ecPointArray[num5 >> 1].Add(ecPointArray[num7 >> 1]);
        e -= num3;
      }
      else
        ecPoint2 = ecPointArray[index >> 1];
      ecPoint1 = ecPoint2.TimesPow2(e);
    }
    while (length > 0)
    {
      int num8 = compactWindowNaf[--length];
      int num9 = num8 >> 16 /*0x10*/;
      int e = num8 & (int) ushort.MaxValue;
      int num10 = System.Math.Abs(num9);
      ECPoint b = (num9 < 0 ? preCompNeg : preComp)[num10 >> 1];
      ecPoint1 = ecPoint1.TwicePlus(b).TimesPow2(e);
    }
    return ecPoint1;
  }

  protected virtual int GetWindowSize(int bits) => WNafUtilities.GetWindowSize(bits);
}
