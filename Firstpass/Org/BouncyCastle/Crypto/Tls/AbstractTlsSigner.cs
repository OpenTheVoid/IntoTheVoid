// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AbstractTlsSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsSigner : TlsSigner
{
  protected TlsContext mContext;

  public virtual void Init(TlsContext context) => this.mContext = context;

  public virtual byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1)
  {
    return this.GenerateRawSignature((SignatureAndHashAlgorithm) null, privateKey, md5AndSha1);
  }

  public abstract byte[] GenerateRawSignature(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey,
    byte[] hash);

  public virtual bool VerifyRawSignature(
    byte[] sigBytes,
    AsymmetricKeyParameter publicKey,
    byte[] md5AndSha1)
  {
    return this.VerifyRawSignature((SignatureAndHashAlgorithm) null, sigBytes, publicKey, md5AndSha1);
  }

  public abstract bool VerifyRawSignature(
    SignatureAndHashAlgorithm algorithm,
    byte[] sigBytes,
    AsymmetricKeyParameter publicKey,
    byte[] hash);

  public virtual ISigner CreateSigner(AsymmetricKeyParameter privateKey)
  {
    return this.CreateSigner((SignatureAndHashAlgorithm) null, privateKey);
  }

  public abstract ISigner CreateSigner(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey);

  public virtual ISigner CreateVerifyer(AsymmetricKeyParameter publicKey)
  {
    return this.CreateVerifyer((SignatureAndHashAlgorithm) null, publicKey);
  }

  public abstract ISigner CreateVerifyer(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter publicKey);

  public abstract bool IsValidPublicKey(AsymmetricKeyParameter publicKey);
}
