// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.DefaultTlsClient
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Crypto.Parameters;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class DefaultTlsClient : AbstractTlsClient
{
  public DefaultTlsClient()
  {
  }

  public DefaultTlsClient(TlsCipherFactory cipherFactory)
    : base(cipherFactory)
  {
  }

  public override int[] GetCipherSuites()
  {
    return new int[15]
    {
      49195,
      49187,
      49161,
      49199,
      49191,
      49171,
      162,
      64 /*0x40*/,
      50,
      158,
      103,
      51,
      156,
      60,
      47
    };
  }

  public override TlsKeyExchange GetKeyExchange()
  {
    int exchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
    switch (exchangeAlgorithm)
    {
      case 1:
        return this.CreateRsaKeyExchange();
      case 3:
      case 5:
        return this.CreateDheKeyExchange(exchangeAlgorithm);
      case 7:
      case 9:
        return this.CreateDHKeyExchange(exchangeAlgorithm);
      case 16 /*0x10*/:
      case 18:
      case 20:
        return this.CreateECDHKeyExchange(exchangeAlgorithm);
      case 17:
      case 19:
        return this.CreateECDheKeyExchange(exchangeAlgorithm);
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
  }

  protected virtual TlsKeyExchange CreateDHKeyExchange(int keyExchange)
  {
    return (TlsKeyExchange) new TlsDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, (DHParameters) null);
  }

  protected virtual TlsKeyExchange CreateDheKeyExchange(int keyExchange)
  {
    return (TlsKeyExchange) new TlsDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, (DHParameters) null);
  }

  protected virtual TlsKeyExchange CreateECDHKeyExchange(int keyExchange)
  {
    return (TlsKeyExchange) new TlsECDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
  }

  protected virtual TlsKeyExchange CreateECDheKeyExchange(int keyExchange)
  {
    return (TlsKeyExchange) new TlsECDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
  }

  protected virtual TlsKeyExchange CreateRsaKeyExchange()
  {
    return (TlsKeyExchange) new TlsRsaKeyExchange(this.mSupportedSignatureAlgorithms);
  }
}
