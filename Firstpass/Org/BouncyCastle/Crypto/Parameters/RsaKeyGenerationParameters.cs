// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Parameters.RsaKeyGenerationParameters
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

#nullable disable
namespace Org.BouncyCastle.Crypto.Parameters;

public class RsaKeyGenerationParameters : KeyGenerationParameters
{
  private readonly BigInteger publicExponent;
  private readonly int certainty;

  public RsaKeyGenerationParameters(
    BigInteger publicExponent,
    SecureRandom random,
    int strength,
    int certainty)
    : base(random, strength)
  {
    this.publicExponent = publicExponent;
    this.certainty = certainty;
  }

  public BigInteger PublicExponent => this.publicExponent;

  public int Certainty => this.certainty;

  public override bool Equals(object obj)
  {
    return obj is RsaKeyGenerationParameters generationParameters && this.certainty == generationParameters.certainty && this.publicExponent.Equals((object) generationParameters.publicExponent);
  }

  public override int GetHashCode()
  {
    return this.certainty.GetHashCode() ^ this.publicExponent.GetHashCode();
  }
}
