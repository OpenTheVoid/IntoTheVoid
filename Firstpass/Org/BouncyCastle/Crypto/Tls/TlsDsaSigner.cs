// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsDsaSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsDsaSigner : AbstractTlsSigner
{
  public override byte[] GenerateRawSignature(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey,
    byte[] hash)
  {
    ISigner signer = this.MakeSigner(algorithm, true, true, (ICipherParameters) new ParametersWithRandom((ICipherParameters) privateKey, this.mContext.SecureRandom));
    if (algorithm == null)
      signer.BlockUpdate(hash, 16 /*0x10*/, 20);
    else
      signer.BlockUpdate(hash, 0, hash.Length);
    return signer.GenerateSignature();
  }

  public override bool VerifyRawSignature(
    SignatureAndHashAlgorithm algorithm,
    byte[] sigBytes,
    AsymmetricKeyParameter publicKey,
    byte[] hash)
  {
    ISigner signer = this.MakeSigner(algorithm, true, false, (ICipherParameters) publicKey);
    if (algorithm == null)
      signer.BlockUpdate(hash, 16 /*0x10*/, 20);
    else
      signer.BlockUpdate(hash, 0, hash.Length);
    return signer.VerifySignature(sigBytes);
  }

  public override ISigner CreateSigner(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey)
  {
    return this.MakeSigner(algorithm, false, true, (ICipherParameters) privateKey);
  }

  public override ISigner CreateVerifyer(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter publicKey)
  {
    return this.MakeSigner(algorithm, false, false, (ICipherParameters) publicKey);
  }

  protected virtual ICipherParameters MakeInitParameters(bool forSigning, ICipherParameters cp)
  {
    return cp;
  }

  protected virtual ISigner MakeSigner(
    SignatureAndHashAlgorithm algorithm,
    bool raw,
    bool forSigning,
    ICipherParameters cp)
  {
    if (algorithm != null != TlsUtilities.IsTlsV12(this.mContext))
      throw new InvalidOperationException();
    if (algorithm != null && (int) algorithm.Signature != (int) this.SignatureAlgorithm)
      throw new InvalidOperationException();
    byte hashAlgorithm = algorithm == null ? (byte) 2 : algorithm.Hash;
    IDigest digest = raw ? (IDigest) new NullDigest() : TlsUtilities.CreateHash(hashAlgorithm);
    DsaDigestSigner dsaDigestSigner = new DsaDigestSigner(this.CreateDsaImpl(hashAlgorithm), digest);
    dsaDigestSigner.Init(forSigning, this.MakeInitParameters(forSigning, cp));
    return (ISigner) dsaDigestSigner;
  }

  protected abstract byte SignatureAlgorithm { get; }

  protected abstract IDsa CreateDsaImpl(byte hashAlgorithm);
}
