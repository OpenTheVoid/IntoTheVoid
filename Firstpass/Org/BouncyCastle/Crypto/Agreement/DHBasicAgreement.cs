// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Agreement.DHBasicAgreement
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Agreement;

public class DHBasicAgreement : IBasicAgreement
{
  private DHPrivateKeyParameters key;
  private DHParameters dhParams;

  public virtual void Init(ICipherParameters parameters)
  {
    if (parameters is ParametersWithRandom)
      parameters = ((ParametersWithRandom) parameters).Parameters;
    this.key = parameters is DHPrivateKeyParameters ? (DHPrivateKeyParameters) parameters : throw new ArgumentException("DHEngine expects DHPrivateKeyParameters");
    this.dhParams = this.key.Parameters;
  }

  public virtual int GetFieldSize() => (this.key.Parameters.P.BitLength + 7) / 8;

  public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
  {
    if (this.key == null)
      throw new InvalidOperationException("Agreement algorithm not initialised");
    DHPublicKeyParameters publicKeyParameters = (DHPublicKeyParameters) pubKey;
    if (!publicKeyParameters.Parameters.Equals((object) this.dhParams))
      throw new ArgumentException("Diffie-Hellman public key has wrong parameters.");
    return publicKeyParameters.Y.ModPow(this.key.X, this.dhParams.P);
  }
}
