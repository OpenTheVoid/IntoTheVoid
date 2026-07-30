// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.GlvMultiplier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.EC.Endo;
using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public class GlvMultiplier : AbstractECMultiplier
{
  protected readonly ECCurve curve;
  protected readonly GlvEndomorphism glvEndomorphism;

  public GlvMultiplier(ECCurve curve, GlvEndomorphism glvEndomorphism)
  {
    this.curve = curve != null && curve.Order != null ? curve : throw new ArgumentException("Need curve with known group order", nameof (curve));
    this.glvEndomorphism = glvEndomorphism;
  }

  protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
  {
    if (!this.curve.Equals(p.Curve))
      throw new InvalidOperationException();
    BigInteger order = p.Curve.Order;
    BigInteger[] bigIntegerArray = this.glvEndomorphism.DecomposeScalar(k.Mod(order));
    BigInteger k1 = bigIntegerArray[0];
    BigInteger l = bigIntegerArray[1];
    ECPointMap pointMap = this.glvEndomorphism.PointMap;
    return this.glvEndomorphism.HasEfficientPointMap ? ECAlgorithms.ImplShamirsTrickWNaf(p, k1, pointMap, l) : ECAlgorithms.ImplShamirsTrickWNaf(p, k1, pointMap.Map(p), l);
  }
}
