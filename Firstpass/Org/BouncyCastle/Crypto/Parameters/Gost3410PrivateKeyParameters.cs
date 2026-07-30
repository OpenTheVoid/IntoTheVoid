// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.Gost3410PrivateKeyParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410PrivateKeyParameters : Gost3410KeyParameters
{
  private readonly BigInteger x;

  public Gost3410PrivateKeyParameters(BigInteger x, Gost3410Parameters parameters)
    : base(true, parameters)
  {
    if (x.SignValue < 1 || x.BitLength > 256 /*0x0100*/ || x.CompareTo(this.Parameters.Q) >= 0)
      throw new ArgumentException("Invalid x for GOST3410 private key", nameof (x));
    this.x = x;
  }

  public Gost3410PrivateKeyParameters(BigInteger x, DerObjectIdentifier publicKeyParamSet)
    : base(true, publicKeyParamSet)
  {
    if (x.SignValue < 1 || x.BitLength > 256 /*0x0100*/ || x.CompareTo(this.Parameters.Q) >= 0)
      throw new ArgumentException("Invalid x for GOST3410 private key", nameof (x));
    this.x = x;
  }

  public BigInteger X => this.x;
}
