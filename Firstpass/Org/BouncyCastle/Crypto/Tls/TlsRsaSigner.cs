// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsRsaSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsRsaSigner : AbstractTlsSigner
{
  public override byte[] GenerateRawSignature(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey,
    byte[] hash)
  {
    ISigner signer = this.MakeSigner(algorithm, true, true, (ICipherParameters) new ParametersWithRandom((ICipherParameters) privateKey, this.mContext.SecureRandom));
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
    signer.BlockUpdate(hash, 0, hash.Length);
    return signer.VerifySignature(sigBytes);
  }

  public override ISigner CreateSigner(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey)
  {
    return this.MakeSigner(algorithm, false, true, (ICipherParameters) new ParametersWithRandom((ICipherParameters) privateKey, this.mContext.SecureRandom));
  }

  public override ISigner CreateVerifyer(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter publicKey)
  {
    return this.MakeSigner(algorithm, false, false, (ICipherParameters) publicKey);
  }

  public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
  {
    return publicKey is RsaKeyParameters && !publicKey.IsPrivate;
  }

  protected virtual ISigner MakeSigner(
    SignatureAndHashAlgorithm algorithm,
    bool raw,
    bool forSigning,
    ICipherParameters cp)
  {
    if (algorithm != null != TlsUtilities.IsTlsV12(this.mContext))
      throw new InvalidOperationException();
    if (algorithm != null && algorithm.Signature != (byte) 1)
      throw new InvalidOperationException();
    IDigest digest = !raw ? (algorithm != null ? TlsUtilities.CreateHash(algorithm.Hash) : (IDigest) new CombinedHash()) : (IDigest) new NullDigest();
    ISigner signer = algorithm == null ? (ISigner) new GenericSigner(this.CreateRsaImpl(), digest) : (ISigner) new RsaDigestSigner(digest, TlsUtilities.GetOidForHashAlgorithm(algorithm.Hash));
    signer.Init(forSigning, cp);
    return signer;
  }

  protected virtual IAsymmetricBlockCipher CreateRsaImpl()
  {
    return (IAsymmetricBlockCipher) new Pkcs1Encoding((IAsymmetricBlockCipher) new RsaBlindedEngine());
  }
}
