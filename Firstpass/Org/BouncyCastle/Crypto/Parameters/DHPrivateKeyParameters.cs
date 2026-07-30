// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.DHPrivateKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class DHPrivateKeyParameters : DHKeyParameters
{
  private readonly BigInteger x;

  public DHPrivateKeyParameters(BigInteger x, DHParameters parameters)
    : base(true, parameters)
  {
    this.x = x;
  }

  public DHPrivateKeyParameters(
    BigInteger x,
    DHParameters parameters,
    DerObjectIdentifier algorithmOid)
    : base(true, parameters, algorithmOid)
  {
    this.x = x;
  }

  public BigInteger X => this.x;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is DHPrivateKeyParameters other && this.Equals(other);
  }

  protected bool Equals(DHPrivateKeyParameters other)
  {
    return this.x.Equals((object) other.x) && this.Equals((DHKeyParameters) other);
  }

  public override int GetHashCode() => this.x.GetHashCode() ^ base.GetHashCode();
}
