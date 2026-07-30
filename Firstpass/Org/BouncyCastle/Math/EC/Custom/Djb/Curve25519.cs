// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Math.EC.Custom.Djb.Curve25519
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities.Encoders;

#nullable disable
namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519 : AbstractFpCurve
{
  public static readonly BigInteger q = Nat256.ToBigInteger(Curve25519Field.P);
  private const int Curve25519_DEFAULT_COORDS = 4;
  protected readonly Curve25519Point m_infinity;

  public Curve25519()
    : base(Curve25519.q)
  {
    this.m_infinity = new Curve25519Point((ECCurve) this, (ECFieldElement) null, (ECFieldElement) null);
    this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("2AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA984914A144")));
    this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("7B425ED097B425ED097B425ED097B425ED097B425ED097B4260B5E9C7710C864")));
    this.m_order = new BigInteger(1, Hex.Decode("1000000000000000000000000000000014DEF9DEA2F79CD65812631A5CF5D3ED"));
    this.m_cofactor = BigInteger.ValueOf(8L);
    this.m_coord = 4;
  }

  protected override ECCurve CloneCurve() => (ECCurve) new Curve25519();

  public override bool SupportsCoordinateSystem(int coord) => coord == 4;

  public virtual BigInteger Q => Curve25519.q;

  public override ECPoint Infinity => (ECPoint) this.m_infinity;

  public override int FieldSize => Curve25519.q.BitLength;

  public override ECFieldElement FromBigInteger(BigInteger x)
  {
    return (ECFieldElement) new Curve25519FieldElement(x);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    bool withCompression)
  {
    return (ECPoint) new Curve25519Point((ECCurve) this, x, y, withCompression);
  }

  protected internal override ECPoint CreateRawPoint(
    ECFieldElement x,
    ECFieldElement y,
    ECFieldElement[] zs,
    bool withCompression)
  {
    return (ECPoint) new Curve25519Point((ECCurve) this, x, y, zs, withCompression);
  }
}
