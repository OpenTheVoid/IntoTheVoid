// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Custom.Sec.SecT409K1Curve
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT409K1Curve : AbstractF2mCurve
{
  private const int SecT409K1_DEFAULT_COORDS = 6;
  protected readonly SecT409K1Point m_infinity;

  public SecT409K1Curve()
    : base(409, 87, 0, 0)
  {
    this.m_infinity = new SecT409K1Point((ECCurve) this, (ECFieldElement) null, (ECFieldElement) null);
    this.m_a = this.FromBigInteger(BigInteger.Zero);
    this.m_b = this.FromBigInteger(BigInteger.One);
    this.m_order = new BigInteger(1, Hex.Decode("7FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFE5F83B2D4EA20400EC4557D5ED3E3E7CA5B4B5C83B8E01E5FCF"));
    this.m_cofactor = BigInteger.ValueOf(4L);
    this.m_coord = 6;
  }

  protected override ECCurve CloneCurve() => (ECCurve) new SecT409K1Curve();

  public override bool SupportsCoordinateSystem(int coord) => coord == 6;

  protected override ECMultiplier CreateDefaultMultiplier()
  {
    return (ECMultiplier) new WTauNafMultiplier();
  }

  public override ECPoint Infinity => (ECPoint) this.m_infinity;

  public override int FieldSize => 409;

  public override ECFieldElement FromBigInteger(BigInteger x)
  {
    return (ECFieldElement) new SecT409FieldElement(x);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    bool withCompression)
  {
    return (ECPoint) new SecT409K1Point((ECCurve) this, x, y, withCompression);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    ECFieldElement[] zs,
    bool withCompression)
  {
    return (ECPoint) new SecT409K1Point((ECCurve) this, x, y, zs, withCompression);
  }

  public override bool IsKoblitz => true;

  public virtual int M => 409;

  public virtual bool IsTrinomial => true;

  public virtual int K1 => 87;

  public virtual int K2 => 0;

  public virtual int K3 => 0;
}
