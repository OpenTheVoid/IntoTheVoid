// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaKeyParameters : AsymmetricKeyParameter
{
  private readonly BigInteger modulus;
  private readonly BigInteger exponent;

  public RsaKeyParameters(bool isPrivate, BigInteger modulus, BigInteger exponent)
    : base(isPrivate)
  {
    if (modulus == null)
      throw new ArgumentNullException(nameof (modulus));
    if (exponent == null)
      throw new ArgumentNullException(nameof (exponent));
    if (modulus.SignValue <= 0)
      throw new ArgumentException("Not a valid RSA modulus", nameof (modulus));
    if (exponent.SignValue <= 0)
      throw new ArgumentException("Not a valid RSA exponent", nameof (exponent));
    this.modulus = modulus;
    this.exponent = exponent;
  }

  public BigInteger Modulus => this.modulus;

  public BigInteger Exponent => this.exponent;

  public override bool Equals(object obj)
  {
    return obj is RsaKeyParameters rsaKeyParameters && rsaKeyParameters.IsPrivate == this.IsPrivate && rsaKeyParameters.Modulus.Equals((object) this.modulus) && rsaKeyParameters.Exponent.Equals((object) this.exponent);
  }

  public override int GetHashCode()
  {
    return this.modulus.GetHashCode() ^ this.exponent.GetHashCode() ^ this.IsPrivate.GetHashCode();
  }
}
