// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.ElGamalPrivateKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalPrivateKeyParameters : ElGamalKeyParameters
{
  private readonly BigInteger x;

  public ElGamalPrivateKeyParameters(BigInteger x, ElGamalParameters parameters)
    : base(true, parameters)
  {
    this.x = x != null ? x : throw new ArgumentNullException(nameof (x));
  }

  public BigInteger X => this.x;

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    return obj is ElGamalPrivateKeyParameters other && this.Equals(other);
  }

  protected bool Equals(ElGamalPrivateKeyParameters other)
  {
    return other.x.Equals((object) this.x) && this.Equals((ElGamalKeyParameters) other);
  }

  public override int GetHashCode() => this.x.GetHashCode() ^ base.GetHashCode();
}
