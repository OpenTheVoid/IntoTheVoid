// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.Gost3410PublicKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410PublicKeyParameters : Gost3410KeyParameters
{
  private readonly BigInteger y;

  public Gost3410PublicKeyParameters(BigInteger y, Gost3410Parameters parameters)
    : base(false, parameters)
  {
    if (y.SignValue < 1 || y.CompareTo(this.Parameters.P) >= 0)
      throw new ArgumentException("Invalid y for GOST3410 public key", nameof (y));
    this.y = y;
  }

  public Gost3410PublicKeyParameters(BigInteger y, DerObjectIdentifier publicKeyParamSet)
    : base(false, publicKeyParamSet)
  {
    if (y.SignValue < 1 || y.CompareTo(this.Parameters.P) >= 0)
      throw new ArgumentException("Invalid y for GOST3410 public key", nameof (y));
    this.y = y;
  }

  public BigInteger Y => this.y;
}
