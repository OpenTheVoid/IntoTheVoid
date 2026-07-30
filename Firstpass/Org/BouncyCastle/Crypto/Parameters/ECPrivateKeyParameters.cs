// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ECPrivateKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ECPrivateKeyParameters : ECKeyParameters
{
  private readonly BigInteger d;

  public ECPrivateKeyParameters(BigInteger d, ECDomainParameters parameters)
    : this("EC", d, parameters)
  {
  }

  [Obsolete("Use version with explicit 'algorithm' parameter")]
  public ECPrivateKeyParameters(BigInteger d, DerObjectIdentifier publicKeyParamSet)
    : base("ECGOST3410", true, publicKeyParamSet)
  {
    this.d = d != null ? d : throw new ArgumentNullException(nameof (d));
  }

  public ECPrivateKeyParameters(string algorithm, BigInteger d, ECDomainParameters parameters)
    : base(algorithm, true, parameters)
  {
    this.d = d != null ? d : throw new ArgumentNullException(nameof (d));
  }

  public ECPrivateKeyParameters(
    string algorithm,
    BigInteger d,
    DerObjectIdentifier publicKeyParamSet)
    : base(algorithm, true, publicKeyParamSet)
  {
    this.d = d != null ? d : throw new ArgumentNullException(nameof (d));
  }

  public BigInteger D => this.d;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ECPrivateKeyParameters other && this.Equals(other);
  }

  protected bool Equals(ECPrivateKeyParameters other)
  {
    return this.d.Equals((object) other.d) && this.Equals((ECKeyParameters) other);
  }

  public override int GetHashCode() => this.d.GetHashCode() ^ base.GetHashCode();
}
