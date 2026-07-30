// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Endo.GlvTypeBEndomorphism
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Math.EC.Endo;

public class GlvTypeBEndomorphism : GlvEndomorphism, ECEndomorphism
{
  protected readonly ECCurve m_curve;
  protected readonly GlvTypeBParameters m_parameters;
  protected readonly ECPointMap m_pointMap;

  public GlvTypeBEndomorphism(ECCurve curve, GlvTypeBParameters parameters)
  {
    this.m_curve = curve;
    this.m_parameters = parameters;
    this.m_pointMap = (ECPointMap) new ScaleXPointMap(curve.FromBigInteger(parameters.Beta));
  }

  public virtual BigInteger[] DecomposeScalar(BigInteger k)
  {
    int bits = this.m_parameters.Bits;
    BigInteger b1 = this.CalculateB(k, this.m_parameters.G1, bits);
    BigInteger b2 = this.CalculateB(k, this.m_parameters.G2, bits);
    BigInteger[] v1 = this.m_parameters.V1;
    BigInteger[] v2 = this.m_parameters.V2;
    return new BigInteger[2]
    {
      k.Subtract(b1.Multiply(v1[0]).Add(b2.Multiply(v2[0]))),
      b1.Multiply(v1[1]).Add(b2.Multiply(v2[1])).Negate()
    };
  }

  public virtual ECPointMap PointMap => this.m_pointMap;

  public virtual bool HasEfficientPointMap => true;

  protected virtual BigInteger CalculateB(BigInteger k, BigInteger g, int t)
  {
    int num1 = g.SignValue < 0 ? 1 : 0;
    BigInteger bigInteger1 = k.Multiply(g.Abs());
    int num2 = bigInteger1.TestBit(t - 1) ? 1 : 0;
    BigInteger bigInteger2 = bigInteger1.ShiftRight(t);
    if (num2 != 0)
      bigInteger2 = bigInteger2.Add(BigInteger.One);
    return num1 == 0 ? bigInteger2 : bigInteger2.Negate();
  }
}
