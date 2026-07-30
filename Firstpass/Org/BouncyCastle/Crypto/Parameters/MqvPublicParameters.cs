// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.MqvPublicParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class MqvPublicParameters : ICipherParameters
{
  private readonly ECPublicKeyParameters staticPublicKey;
  private readonly ECPublicKeyParameters ephemeralPublicKey;

  public MqvPublicParameters(
    ECPublicKeyParameters staticPublicKey,
    ECPublicKeyParameters ephemeralPublicKey)
  {
    if (staticPublicKey == null)
      throw new ArgumentNullException(nameof (staticPublicKey));
    if (ephemeralPublicKey == null)
      throw new ArgumentNullException(nameof (ephemeralPublicKey));
    if (!staticPublicKey.Parameters.Equals((object) ephemeralPublicKey.Parameters))
      throw new ArgumentException("Static and ephemeral public keys have different domain parameters");
    this.staticPublicKey = staticPublicKey;
    this.ephemeralPublicKey = ephemeralPublicKey;
  }

  public virtual ECPublicKeyParameters StaticPublicKey => this.staticPublicKey;

  public virtual ECPublicKeyParameters EphemeralPublicKey => this.ephemeralPublicKey;
}
