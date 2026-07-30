// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ECPublicKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math.EC;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ECPublicKeyParameters : ECKeyParameters
{
  private readonly ECPoint q;

  public ECPublicKeyParameters(ECPoint q, ECDomainParameters parameters)
    : this("EC", q, parameters)
  {
  }

  [Obsolete("Use version with explicit 'algorithm' parameter")]
  public ECPublicKeyParameters(ECPoint q, DerObjectIdentifier publicKeyParamSet)
    : base("ECGOST3410", false, publicKeyParamSet)
  {
    this.q = q != null ? q.Normalize() : throw new ArgumentNullException(nameof (q));
  }

  public ECPublicKeyParameters(string algorithm, ECPoint q, ECDomainParameters parameters)
    : base(algorithm, false, parameters)
  {
    this.q = q != null ? q.Normalize() : throw new ArgumentNullException(nameof (q));
  }

  public ECPublicKeyParameters(string algorithm, ECPoint q, DerObjectIdentifier publicKeyParamSet)
    : base(algorithm, false, publicKeyParamSet)
  {
    this.q = q != null ? q.Normalize() : throw new ArgumentNullException(nameof (q));
  }

  public ECPoint Q => this.q;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ECPublicKeyParameters other && this.Equals(other);
  }

  protected bool Equals(ECPublicKeyParameters other)
  {
    return this.q.Equals(other.q) && this.Equals((ECKeyParameters) other);
  }

  public override int GetHashCode() => this.q.GetHashCode() ^ base.GetHashCode();
}
