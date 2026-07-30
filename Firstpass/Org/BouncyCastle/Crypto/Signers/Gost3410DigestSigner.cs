// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Signers.Gost3410DigestSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Signers;

public class Gost3410DigestSigner : ISigner
{
  private readonly IDigest digest;
  private readonly IDsa dsaSigner;
  private bool forSigning;

  public Gost3410DigestSigner(IDsa signer, IDigest digest)
  {
    this.dsaSigner = signer;
    this.digest = digest;
  }

  public virtual string AlgorithmName
  {
    get => $"{this.digest.AlgorithmName}with{this.dsaSigner.AlgorithmName}";
  }

  public virtual void Init(bool forSigning, ICipherParameters parameters)
  {
    this.forSigning = forSigning;
    AsymmetricKeyParameter asymmetricKeyParameter = !(parameters is ParametersWithRandom) ? (AsymmetricKeyParameter) parameters : (AsymmetricKeyParameter) ((ParametersWithRandom) parameters).Parameters;
    if (forSigning && !asymmetricKeyParameter.IsPrivate)
      throw new InvalidKeyException("Signing Requires Private Key.");
    if (!forSigning && asymmetricKeyParameter.IsPrivate)
      throw new InvalidKeyException("Verification Requires Public Key.");
    this.Reset();
    this.dsaSigner.Init(forSigning, parameters);
  }

  public virtual void Update(byte input) => this.digest.Update(input);

  public virtual void BlockUpdate(byte[] input, int inOff, int length)
  {
    this.digest.BlockUpdate(input, inOff, length);
  }

  public virtual byte[] GenerateSignature()
  {
    if (!this.forSigning)
      throw new InvalidOperationException("GOST3410DigestSigner not initialised for signature generation.");
    byte[] numArray = new byte[this.digest.GetDigestSize()];
    this.digest.DoFinal(numArray, 0);
    try
    {
      BigInteger[] signature1 = this.dsaSigner.GenerateSignature(numArray);
      byte[] signature2 = new byte[64 /*0x40*/];
      byte[] byteArrayUnsigned1 = signature1[0].ToByteArrayUnsigned();
      byte[] byteArrayUnsigned2 = signature1[1].ToByteArrayUnsigned();
      byteArrayUnsigned2.CopyTo((Array) signature2, 32 /*0x20*/ - byteArrayUnsigned2.Length);
      byteArrayUnsigned1.CopyTo((Array) signature2, 64 /*0x40*/ - byteArrayUnsigned1.Length);
      return signature2;
    }
    catch (Exception ex)
    {
      throw new SignatureException(ex.Message, ex);
    }
  }

  public virtual bool VerifySignature(byte[] signature)
  {
    if (this.forSigning)
      throw new InvalidOperationException("DSADigestSigner not initialised for verification");
    byte[] numArray = new byte[this.digest.GetDigestSize()];
    this.digest.DoFinal(numArray, 0);
    BigInteger r;
    BigInteger s;
    try
    {
      r = new BigInteger(1, signature, 32 /*0x20*/, 32 /*0x20*/);
      s = new BigInteger(1, signature, 0, 32 /*0x20*/);
    }
    catch (Exception ex)
    {
      throw new SignatureException("error decoding signature bytes.", ex);
    }
    return this.dsaSigner.VerifySignature(numArray, r, s);
  }

  public virtual void Reset() => this.digest.Reset();
}
