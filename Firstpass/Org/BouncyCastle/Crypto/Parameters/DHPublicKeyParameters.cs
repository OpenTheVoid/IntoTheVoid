// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.DHPublicKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class DHPublicKeyParameters : DHKeyParameters
{
  private readonly BigInteger y;

  public DHPublicKeyParameters(BigInteger y, DHParameters parameters)
    : base(false, parameters)
  {
    this.y = y != null ? y : throw new ArgumentNullException(nameof (y));
  }

  public DHPublicKeyParameters(
    BigInteger y,
    DHParameters parameters,
    DerObjectIdentifier algorithmOid)
    : base(false, parameters, algorithmOid)
  {
    this.y = y != null ? y : throw new ArgumentNullException(nameof (y));
  }

  public BigInteger Y => this.y;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is DHPublicKeyParameters other && this.Equals(other);
  }

  protected bool Equals(DHPublicKeyParameters other)
  {
    return this.y.Equals((object) other.y) && this.Equals((DHKeyParameters) other);
  }

  public override int GetHashCode() => this.y.GetHashCode() ^ base.GetHashCode();
}
