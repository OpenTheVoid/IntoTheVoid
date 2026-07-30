// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsSigner
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSigner
{
  void Init(TlsContext context);

  byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1);

  byte[] GenerateRawSignature(
    SignatureAndHashAlgorithm algorithm,
    AsymmetricKeyParameter privateKey,
    byte[] hash);

  bool VerifyRawSignature(byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] md5AndSha1);

  bool VerifyRawSignature(
    SignatureAndHashAlgorithm algorithm,
    byte[] sigBytes,
    AsymmetricKeyParameter publicKey,
    byte[] hash);

  ISigner CreateSigner(AsymmetricKeyParameter privateKey);

  ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey);

  ISigner CreateVerifyer(AsymmetricKeyParameter publicKey);

  ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey);

  bool IsValidPublicKey(AsymmetricKeyParameter publicKey);
}
