// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.RsaBlindingParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaBlindingParameters : ICipherParameters
{
  private readonly RsaKeyParameters publicKey;
  private readonly BigInteger blindingFactor;

  public RsaBlindingParameters(RsaKeyParameters publicKey, BigInteger blindingFactor)
  {
    this.publicKey = !publicKey.IsPrivate ? publicKey : throw new ArgumentException("RSA parameters should be for a public key");
    this.blindingFactor = blindingFactor;
  }

  public RsaKeyParameters PublicKey => this.publicKey;

  public BigInteger BlindingFactor => this.blindingFactor;
}
