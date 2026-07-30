// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.DefaultTlsCipherFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class DefaultTlsCipherFactory : AbstractTlsCipherFactory
{
  public override TlsCipher CreateCipher(
    TlsContext context,
    int encryptionAlgorithm,
    int macAlgorithm)
  {
    switch (encryptionAlgorithm)
    {
      case 0:
        return (TlsCipher) this.CreateNullCipher(context, macAlgorithm);
      case 2:
        return (TlsCipher) this.CreateRC4Cipher(context, 16 /*0x10*/, macAlgorithm);
      case 7:
        return (TlsCipher) this.CreateDesEdeCipher(context, macAlgorithm);
      case 8:
        return (TlsCipher) this.CreateAESCipher(context, 16 /*0x10*/, macAlgorithm);
      case 9:
        return (TlsCipher) this.CreateAESCipher(context, 32 /*0x20*/, macAlgorithm);
      case 10:
        return (TlsCipher) this.CreateCipher_Aes_Gcm(context, 16 /*0x10*/, 16 /*0x10*/);
      case 11:
        return (TlsCipher) this.CreateCipher_Aes_Gcm(context, 32 /*0x20*/, 16 /*0x10*/);
      case 12:
        return (TlsCipher) this.CreateCamelliaCipher(context, 16 /*0x10*/, macAlgorithm);
      case 13:
        return (TlsCipher) this.CreateCamelliaCipher(context, 32 /*0x20*/, macAlgorithm);
      case 14:
        return (TlsCipher) this.CreateSeedCipher(context, macAlgorithm);
      case 15:
        return (TlsCipher) this.CreateCipher_Aes_Ccm(context, 16 /*0x10*/, 16 /*0x10*/);
      case 16 /*0x10*/:
        return (TlsCipher) this.CreateCipher_Aes_Ccm(context, 16 /*0x10*/, 8);
      case 17:
        return (TlsCipher) this.CreateCipher_Aes_Ccm(context, 32 /*0x20*/, 16 /*0x10*/);
      case 18:
        return (TlsCipher) this.CreateCipher_Aes_Ccm(context, 32 /*0x20*/, 8);
      case 19:
        return (TlsCipher) this.CreateCipher_Camellia_Gcm(context, 16 /*0x10*/, 16 /*0x10*/);
      case 20:
        return (TlsCipher) this.CreateCipher_Camellia_Gcm(context, 32 /*0x20*/, 16 /*0x10*/);
      case 102:
        return this.CreateChaCha20Poly1305(context);
      case 103:
        return (TlsCipher) this.CreateCipher_Aes_Ocb(context, 16 /*0x10*/, 12);
      case 104:
        return (TlsCipher) this.CreateCipher_Aes_Ocb(context, 32 /*0x20*/, 12);
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
  }

  protected virtual TlsBlockCipher CreateAESCipher(
    TlsContext context,
    int cipherKeySize,
    int macAlgorithm)
  {
    return new TlsBlockCipher(context, this.CreateAesBlockCipher(), this.CreateAesBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize);
  }

  protected virtual TlsBlockCipher CreateCamelliaCipher(
    TlsContext context,
    int cipherKeySize,
    int macAlgorithm)
  {
    return new TlsBlockCipher(context, this.CreateCamelliaBlockCipher(), this.CreateCamelliaBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize);
  }

  protected virtual TlsCipher CreateChaCha20Poly1305(TlsContext context)
  {
    return (TlsCipher) new Chacha20Poly1305(context);
  }

  protected virtual TlsAeadCipher CreateCipher_Aes_Ccm(
    TlsContext context,
    int cipherKeySize,
    int macSize)
  {
    return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Aes_Ccm(), this.CreateAeadBlockCipher_Aes_Ccm(), cipherKeySize, macSize);
  }

  protected virtual TlsAeadCipher CreateCipher_Aes_Gcm(
    TlsContext context,
    int cipherKeySize,
    int macSize)
  {
    return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Aes_Gcm(), this.CreateAeadBlockCipher_Aes_Gcm(), cipherKeySize, macSize);
  }

  protected virtual TlsAeadCipher CreateCipher_Aes_Ocb(
    TlsContext context,
    int cipherKeySize,
    int macSize)
  {
    return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Aes_Ocb(), this.CreateAeadBlockCipher_Aes_Ocb(), cipherKeySize, macSize, 2);
  }

  protected virtual TlsAeadCipher CreateCipher_Camellia_Gcm(
    TlsContext context,
    int cipherKeySize,
    int macSize)
  {
    return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Camellia_Gcm(), this.CreateAeadBlockCipher_Camellia_Gcm(), cipherKeySize, macSize);
  }

  protected virtual TlsBlockCipher CreateDesEdeCipher(TlsContext context, int macAlgorithm)
  {
    return new TlsBlockCipher(context, this.CreateDesEdeBlockCipher(), this.CreateDesEdeBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), 24);
  }

  protected virtual TlsNullCipher CreateNullCipher(TlsContext context, int macAlgorithm)
  {
    return new TlsNullCipher(context, this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm));
  }

  protected virtual TlsStreamCipher CreateRC4Cipher(
    TlsContext context,
    int cipherKeySize,
    int macAlgorithm)
  {
    return new TlsStreamCipher(context, this.CreateRC4StreamCipher(), this.CreateRC4StreamCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize, false);
  }

  protected virtual TlsBlockCipher CreateSeedCipher(TlsContext context, int macAlgorithm)
  {
    return new TlsBlockCipher(context, this.CreateSeedBlockCipher(), this.CreateSeedBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), 16 /*0x10*/);
  }

  protected virtual IBlockCipher CreateAesEngine() => (IBlockCipher) new AesEngine();

  protected virtual IBlockCipher CreateCamelliaEngine() => (IBlockCipher) new CamelliaEngine();

  protected virtual IBlockCipher CreateAesBlockCipher()
  {
    return (IBlockCipher) new CbcBlockCipher(this.CreateAesEngine());
  }

  protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Ccm()
  {
    return (IAeadBlockCipher) new CcmBlockCipher(this.CreateAesEngine());
  }

  protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Gcm()
  {
    return (IAeadBlockCipher) new GcmBlockCipher(this.CreateAesEngine());
  }

  protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Ocb()
  {
    return (IAeadBlockCipher) new OcbBlockCipher(this.CreateAesEngine(), this.CreateAesEngine());
  }

  protected virtual IAeadBlockCipher CreateAeadBlockCipher_Camellia_Gcm()
  {
    return (IAeadBlockCipher) new GcmBlockCipher(this.CreateCamelliaEngine());
  }

  protected virtual IBlockCipher CreateCamelliaBlockCipher()
  {
    return (IBlockCipher) new CbcBlockCipher(this.CreateCamelliaEngine());
  }

  protected virtual IBlockCipher CreateDesEdeBlockCipher()
  {
    return (IBlockCipher) new CbcBlockCipher((IBlockCipher) new DesEdeEngine());
  }

  protected virtual IStreamCipher CreateRC4StreamCipher() => (IStreamCipher) new RC4Engine();

  protected virtual IBlockCipher CreateSeedBlockCipher()
  {
    return (IBlockCipher) new CbcBlockCipher((IBlockCipher) new SeedEngine());
  }

  protected virtual IDigest CreateHMacDigest(int macAlgorithm)
  {
    switch (macAlgorithm)
    {
      case 0:
        return (IDigest) null;
      case 1:
        return TlsUtilities.CreateHash((byte) 1);
      case 2:
        return TlsUtilities.CreateHash((byte) 2);
      case 3:
        return TlsUtilities.CreateHash((byte) 4);
      case 4:
        return TlsUtilities.CreateHash((byte) 5);
      case 5:
        return TlsUtilities.CreateHash((byte) 6);
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
  }
}
