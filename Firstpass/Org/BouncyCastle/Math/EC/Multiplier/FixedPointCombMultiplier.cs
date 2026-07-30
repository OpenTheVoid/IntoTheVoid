// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.FixedPointCombMultiplier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointCombMultiplier : AbstractECMultiplier
{
  protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
  {
    ECCurve curve = p.Curve;
    int combSize = FixedPointUtilities.GetCombSize(curve);
    if (k.BitLength > combSize)
      throw new InvalidOperationException("fixed-point comb doesn't support scalars larger than the curve order");
    int widthForCombSize = this.GetWidthForCombSize(combSize);
    FixedPointPreCompInfo pointPreCompInfo = FixedPointUtilities.Precompute(p, widthForCombSize);
    ECPoint[] preComp = pointPreCompInfo.PreComp;
    int width = pointPreCompInfo.Width;
    int num1 = (combSize + width - 1) / width;
    ECPoint ecPoint = curve.Infinity;
    int num2 = num1 * width - 1;
    for (int index1 = 0; index1 < num1; ++index1)
    {
      int index2 = 0;
      for (int n = num2 - index1; n >= 0; n -= num1)
      {
        index2 <<= 1;
        if (k.TestBit(n))
          index2 |= 1;
      }
      ecPoint = ecPoint.TwicePlus(preComp[index2]);
    }
    return ecPoint;
  }

  protected virtual int GetWidthForCombSize(int combSize) => combSize <= 257 ? 5 : 6;
}
