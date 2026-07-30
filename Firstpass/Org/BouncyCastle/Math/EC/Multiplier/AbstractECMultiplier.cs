// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Multiplier.AbstractECMultiplier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Multiplier;

public abstract class AbstractECMultiplier : ECMultiplier
{
  public virtual ECPoint Multiply(ECPoint p, BigInteger k)
  {
    int signValue = k.SignValue;
    if (signValue == 0 || p.IsInfinity)
      return p.Curve.Infinity;
    ECPoint ecPoint = this.MultiplyPositive(p, k.Abs());
    return ECAlgorithms.ValidatePoint(signValue > 0 ? ecPoint : ecPoint.Negate());
  }

  protected abstract ECPoint MultiplyPositive(ECPoint p, BigInteger k);
}
