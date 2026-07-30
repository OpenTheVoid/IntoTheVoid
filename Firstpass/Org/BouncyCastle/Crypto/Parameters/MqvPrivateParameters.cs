// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.MqvPrivateParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class MqvPrivateParameters : ICipherParameters
{
  private readonly ECPrivateKeyParameters staticPrivateKey;
  private readonly ECPrivateKeyParameters ephemeralPrivateKey;
  private readonly ECPublicKeyParameters ephemeralPublicKey;

  public MqvPrivateParameters(
    ECPrivateKeyParameters staticPrivateKey,
    ECPrivateKeyParameters ephemeralPrivateKey)
    : this(staticPrivateKey, ephemeralPrivateKey, (ECPublicKeyParameters) null)
  {
  }

  public MqvPrivateParameters(
    ECPrivateKeyParameters staticPrivateKey,
    ECPrivateKeyParameters ephemeralPrivateKey,
    ECPublicKeyParameters ephemeralPublicKey)
  {
    if (staticPrivateKey == null)
      throw new ArgumentNullException(nameof (staticPrivateKey));
    if (ephemeralPrivateKey == null)
      throw new ArgumentNullException(nameof (ephemeralPrivateKey));
    ECDomainParameters parameters = staticPrivateKey.Parameters;
    if (!parameters.Equals((object) ephemeralPrivateKey.Parameters))
      throw new ArgumentException("Static and ephemeral private keys have different domain parameters");
    if (ephemeralPublicKey == null)
      ephemeralPublicKey = new ECPublicKeyParameters(parameters.G.Multiply(ephemeralPrivateKey.D), parameters);
    else if (!parameters.Equals((object) ephemeralPublicKey.Parameters))
      throw new ArgumentException("Ephemeral public key has different domain parameters");
    this.staticPrivateKey = staticPrivateKey;
    this.ephemeralPrivateKey = ephemeralPrivateKey;
    this.ephemeralPublicKey = ephemeralPublicKey;
  }

  public virtual ECPrivateKeyParameters StaticPrivateKey => this.staticPrivateKey;

  public virtual ECPrivateKeyParameters EphemeralPrivateKey => this.ephemeralPrivateKey;

  public virtual ECPublicKeyParameters EphemeralPublicKey => this.ephemeralPublicKey;
}
