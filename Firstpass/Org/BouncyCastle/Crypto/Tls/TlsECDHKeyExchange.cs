// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsECDHKeyExchange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDHKeyExchange : AbstractTlsKeyExchange
{
  protected TlsSigner mTlsSigner;
  protected int[] mNamedCurves;
  protected byte[] mClientECPointFormats;
  protected byte[] mServerECPointFormats;
  protected AsymmetricKeyParameter mServerPublicKey;
  protected TlsAgreementCredentials mAgreementCredentials;
  protected ECPrivateKeyParameters mECAgreePrivateKey;
  protected ECPublicKeyParameters mECAgreePublicKey;

  public TlsECDHKeyExchange(
    int keyExchange,
    IList supportedSignatureAlgorithms,
    int[] namedCurves,
    byte[] clientECPointFormats,
    byte[] serverECPointFormats)
    : base(keyExchange, supportedSignatureAlgorithms)
  {
    switch (keyExchange)
    {
      case 16 /*0x10*/:
      case 18:
      case 20:
        this.mTlsSigner = (TlsSigner) null;
        break;
      case 17:
        this.mTlsSigner = (TlsSigner) new TlsECDsaSigner();
        break;
      case 19:
        this.mTlsSigner = (TlsSigner) new TlsRsaSigner();
        break;
      default:
        throw new InvalidOperationException("unsupported key exchange algorithm");
    }
    this.mNamedCurves = namedCurves;
    this.mClientECPointFormats = clientECPointFormats;
    this.mServerECPointFormats = serverECPointFormats;
  }

  public override void Init(TlsContext context)
  {
    base.Init(context);
    if (this.mTlsSigner == null)
      return;
    this.mTlsSigner.Init(context);
  }

  public override void SkipServerCredentials()
  {
    if (this.mKeyExchange != 20)
      throw new TlsFatalAlert((byte) 10);
  }

  public override void ProcessServerCertificate(Certificate serverCertificate)
  {
    if (this.mKeyExchange == 20)
      throw new TlsFatalAlert((byte) 10);
    X509CertificateStructure c = !serverCertificate.IsEmpty ? serverCertificate.GetCertificateAt(0) : throw new TlsFatalAlert((byte) 42);
    SubjectPublicKeyInfo subjectPublicKeyInfo = c.SubjectPublicKeyInfo;
    try
    {
      this.mServerPublicKey = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
    }
    catch (Exception ex)
    {
      throw new TlsFatalAlert((byte) 43, ex);
    }
    if (this.mTlsSigner == null)
    {
      try
      {
        this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey((ECPublicKeyParameters) this.mServerPublicKey);
      }
      catch (InvalidCastException ex)
      {
        throw new TlsFatalAlert((byte) 46, (Exception) ex);
      }
      TlsUtilities.ValidateKeyUsage(c, 8);
    }
    else
    {
      if (!this.mTlsSigner.IsValidPublicKey(this.mServerPublicKey))
        throw new TlsFatalAlert((byte) 46);
      TlsUtilities.ValidateKeyUsage(c, 128 /*0x80*/);
    }
    base.ProcessServerCertificate(serverCertificate);
  }

  public override bool RequiresServerKeyExchange
  {
    get
    {
      switch (this.mKeyExchange)
      {
        case 17:
        case 19:
        case 20:
          return true;
        default:
          return false;
      }
    }
  }

  public override byte[] GenerateServerKeyExchange()
  {
    if (!this.RequiresServerKeyExchange)
      return (byte[]) null;
    MemoryStream output = new MemoryStream();
    this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralServerKeyExchange(this.mContext.SecureRandom, this.mNamedCurves, this.mClientECPointFormats, (Stream) output);
    return output.ToArray();
  }

  public override void ProcessServerKeyExchange(Stream input)
  {
    if (!this.RequiresServerKeyExchange)
      throw new TlsFatalAlert((byte) 10);
    this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey(TlsEccUtilities.DeserializeECPublicKey(this.mClientECPointFormats, TlsEccUtilities.ReadECParameters(this.mNamedCurves, this.mClientECPointFormats, input), TlsUtilities.ReadOpaque8(input)));
  }

  public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
  {
    foreach (byte certificateType in certificateRequest.CertificateTypes)
    {
      switch (certificateType)
      {
        case 1:
        case 2:
        case 64 /*0x40*/:
        case 65:
        case 66:
          continue;
        default:
          throw new TlsFatalAlert((byte) 47);
      }
    }
  }

  public override void ProcessClientCredentials(TlsCredentials clientCredentials)
  {
    if (this.mKeyExchange == 20)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    switch (clientCredentials)
    {
      case TlsAgreementCredentials _:
        this.mAgreementCredentials = (TlsAgreementCredentials) clientCredentials;
        break;
      case TlsSignerCredentials _:
        break;
      default:
        throw new TlsFatalAlert((byte) 80 /*0x50*/);
    }
  }

  public override void GenerateClientKeyExchange(Stream output)
  {
    if (this.mAgreementCredentials != null)
      return;
    this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralClientKeyExchange(this.mContext.SecureRandom, this.mServerECPointFormats, this.mECAgreePublicKey.Parameters, output);
  }

  public override void ProcessClientCertificate(Certificate clientCertificate)
  {
    if (this.mKeyExchange == 20)
      throw new TlsFatalAlert((byte) 10);
  }

  public override void ProcessClientKeyExchange(Stream input)
  {
    if (this.mECAgreePublicKey != null)
      return;
    this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey(TlsEccUtilities.DeserializeECPublicKey(this.mServerECPointFormats, this.mECAgreePrivateKey.Parameters, TlsUtilities.ReadOpaque8(input)));
  }

  public override byte[] GeneratePremasterSecret()
  {
    if (this.mAgreementCredentials != null)
      return this.mAgreementCredentials.GenerateAgreement((AsymmetricKeyParameter) this.mECAgreePublicKey);
    return this.mECAgreePrivateKey != null ? TlsEccUtilities.CalculateECDHBasicAgreement(this.mECAgreePublicKey, this.mECAgreePrivateKey) : throw new TlsFatalAlert((byte) 80 /*0x50*/);
  }
}
