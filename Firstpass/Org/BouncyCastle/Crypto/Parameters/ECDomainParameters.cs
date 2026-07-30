// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ECDomainParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ECDomainParameters
{
  internal ECCurve curve;
  internal byte[] seed;
  internal ECPoint g;
  internal BigInteger n;
  internal BigInteger h;

  public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n)
    : this(curve, g, n, BigInteger.One)
  {
  }

  public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h)
    : this(curve, g, n, h, (byte[]) null)
  {
  }

  public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, byte[] seed)
  {
    if (curve == null)
      throw new ArgumentNullException(nameof (curve));
    if (g == null)
      throw new ArgumentNullException(nameof (g));
    if (n == null)
      throw new ArgumentNullException(nameof (n));
    if (h == null)
      throw new ArgumentNullException(nameof (h));
    this.curve = curve;
    this.g = g.Normalize();
    this.n = n;
    this.h = h;
    this.seed = Arrays.Clone(seed);
  }

  public ECCurve Curve => this.curve;

  public ECPoint G => this.g;

  public BigInteger N => this.n;

  public BigInteger H => this.h;

  public byte[] GetSeed() => Arrays.Clone(this.seed);

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ECDomainParameters other && this.Equals(other);
  }

  protected virtual bool Equals(ECDomainParameters other)
  {
    return this.curve.Equals(other.curve) && this.g.Equals(other.g) && this.n.Equals((object) other.n) && this.h.Equals((object) other.h);
  }

  public override int GetHashCode()
  {
    return ((this.curve.GetHashCode() * 37 ^ this.g.GetHashCode()) * 37 ^ this.n.GetHashCode()) * 37 ^ this.h.GetHashCode();
  }
}
