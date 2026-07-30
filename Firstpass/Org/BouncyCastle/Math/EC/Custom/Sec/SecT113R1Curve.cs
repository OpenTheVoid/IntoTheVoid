// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Custom.Sec.SecT113R1Curve
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Encoders;
using System;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT113R1Curve : AbstractF2mCurve
{
  private const int SecT113R1_DEFAULT_COORDS = 6;
  protected readonly SecT113R1Point m_infinity;

  public SecT113R1Curve()
    : base(113, 9, 0, 0)
  {
    this.m_infinity = new SecT113R1Point((ECCurve) this, (ECFieldElement) null, (ECFieldElement) null);
    this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("003088250CA6E7C7FE649CE85820F7")));
    this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("00E8BEE4D3E2260744188BE0E9C723")));
    this.m_order = new BigInteger(1, Hex.Decode("0100000000000000D9CCEC8A39E56F"));
    this.m_cofactor = BigInteger.Two;
    this.m_coord = 6;
  }

  protected override ECCurve CloneCurve() => (ECCurve) new SecT113R1Curve();

  public override bool SupportsCoordinateSystem(int coord) => coord == 6;

  public override ECPoint Infinity => (ECPoint) this.m_infinity;

  public override int FieldSize => 113;

  public override ECFieldElement FromBigInteger(BigInteger x)
  {
    return (ECFieldElement) new SecT113FieldElement(x);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    bool withCompression)
  {
    return (ECPoint) new SecT113R1Point((ECCurve) this, x, y, withCompression);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    ECFieldElement[] zs,
    bool withCompression)
  {
    return (ECPoint) new SecT113R1Point((ECCurve) this, x, y, zs, withCompression);
  }

  public override bool IsKoblitz => false;

  protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
  {
    ECFieldElement ecFieldElement1 = this.FromBigInteger(X1);
    ECFieldElement y = (ECFieldElement) null;
    if (ecFieldElement1.IsZero)
    {
      y = this.B.Sqrt();
    }
    else
    {
      ECFieldElement ecFieldElement2 = this.SolveQuadraticEquation(ecFieldElement1.Square().Invert().Multiply(this.B).Add(this.A).Add(ecFieldElement1));
      if (ecFieldElement2 != null)
      {
        if (ecFieldElement2.TestBitZero() != (yTilde == 1))
          ecFieldElement2 = ecFieldElement2.AddOne();
        switch (this.CoordinateSystem)
        {
          case 5:
          case 6:
            y = ecFieldElement2.Add(ecFieldElement1);
            break;
          default:
            y = ecFieldElement2.Multiply(ecFieldElement1);
            break;
        }
      }
    }
    return y != null ? this.CreateRawPoint(ecFieldElement1, y, true) : throw new ArgumentException("Invalid point compression");
  }

  private ECFieldElement SolveQuadraticEquation(ECFieldElement beta)
  {
    if (beta.IsZero)
      return beta;
    ECFieldElement ecFieldElement1 = this.FromBigInteger(BigInteger.Zero);
    Random random = new Random();
    ECFieldElement b1;
    do
    {
      ECFieldElement b2 = this.FromBigInteger(new BigInteger(113, random));
      b1 = ecFieldElement1;
      ECFieldElement ecFieldElement2 = beta;
      for (int index = 1; index < 113; ++index)
      {
        ECFieldElement ecFieldElement3 = ecFieldElement2.Square();
        b1 = b1.Square().Add(ecFieldElement3.Multiply(b2));
        ecFieldElement2 = ecFieldElement3.Add(beta);
      }
      if (!ecFieldElement2.IsZero)
        return (ECFieldElement) null;
    }
    while (b1.Square().Add(b1).IsZero);
    return b1;
  }

  public virtual int M => 113;

  public virtual bool IsTrinomial => true;

  public virtual int K1 => 9;

  public virtual int K2 => 0;

  public virtual int K3 => 0;
}
