// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsRsaKeyExchange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsRsaKeyExchange(IList supportedSignatureAlgorithms) : AbstractTlsKeyExchange(1, supportedSignatureAlgorithms)
{
  protected AsymmetricKeyParameter mServerPublicKey;
  protected RsaKeyParameters mRsaServerPublicKey;
  protected TlsEncryptionCredentials mServerCredentials;
  protected byte[] mPremasterSecret;

  public override void SkipServerCredentials() => throw new TlsFatalAlert((byte) 10);

  public override void ProcessServerCredentials(TlsCredentials serverCredentials)
  {
    if (!(serverCredentials is TlsEncryptionCredentials))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.ProcessServerCertificate(serverCredentials.Certificate);
    this.mServerCredentials = (TlsEncryptionCredentials) serverCredentials;
  }

  public override void ProcessServerCertificate(Certificate serverCertificate)
  {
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
    this.mRsaServerPublicKey = !this.mServerPublicKey.IsPrivate ? this.ValidateRsaPublicKey((RsaKeyParameters) this.mServerPublicKey) : throw new TlsFatalAlert((byte) 80 /*0x50*/);
    TlsUtilities.ValidateKeyUsage(c, 32 /*0x20*/);
    base.ProcessServerCertificate(serverCertificate);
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
          continue;
        default:
          throw new TlsFatalAlert((byte) 47);
      }
    }
  }

  public override void ProcessClientCredentials(TlsCredentials clientCredentials)
  {
    if (!(clientCredentials is TlsSignerCredentials))
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
  }

  public override void GenerateClientKeyExchange(Stream output)
  {
    this.mPremasterSecret = TlsRsaUtilities.GenerateEncryptedPreMasterSecret(this.mContext, this.mRsaServerPublicKey, output);
  }

  public override void ProcessClientKeyExchange(Stream input)
  {
    this.mPremasterSecret = this.mServerCredentials.DecryptPreMasterSecret(!TlsUtilities.IsSsl(this.mContext) ? TlsUtilities.ReadOpaque16(input) : Streams.ReadAll(input));
  }

  public override byte[] GeneratePremasterSecret()
  {
    byte[] premasterSecret = this.mPremasterSecret != null ? this.mPremasterSecret : throw new TlsFatalAlert((byte) 80 /*0x50*/);
    this.mPremasterSecret = (byte[]) null;
    return premasterSecret;
  }

  protected virtual RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key)
  {
    return key.Exponent.IsProbablePrime(2) ? key : throw new TlsFatalAlert((byte) 47);
  }
}
