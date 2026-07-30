// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Agreement.ECDHBasicAgreement
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Agreement;

public class ECDHBasicAgreement : IBasicAgreement
{
  protected internal ECPrivateKeyParameters privKey;

  public virtual void Init(ICipherParameters parameters)
  {
    if (parameters is ParametersWithRandom)
      parameters = ((ParametersWithRandom) parameters).Parameters;
    this.privKey = (ECPrivateKeyParameters) parameters;
  }

  public virtual int GetFieldSize() => (this.privKey.Parameters.Curve.FieldSize + 7) / 8;

  public virtual BigInteger CalculateAgreement(ICipherParameters pubKey)
  {
    ECPublicKeyParameters publicKeyParameters = (ECPublicKeyParameters) pubKey;
    if (!publicKeyParameters.Parameters.Equals((object) this.privKey.Parameters))
      throw new InvalidOperationException("ECDH public key has wrong domain parameters");
    ECPoint ecPoint = publicKeyParameters.Q.Multiply(this.privKey.D).Normalize();
    return !ecPoint.IsInfinity ? ecPoint.AffineXCoord.ToBigInteger() : throw new InvalidOperationException("Infinity is not a valid agreement value for ECDH");
  }
}
