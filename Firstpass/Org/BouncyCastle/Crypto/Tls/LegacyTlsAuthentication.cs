// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.LegacyTlsAuthentication
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class LegacyTlsAuthentication : TlsAuthentication
{
  protected ICertificateVerifyer verifyer;
  protected IClientCredentialsProvider credProvider;
  protected Uri TargetUri;

  public LegacyTlsAuthentication(
    Uri targetUri,
    ICertificateVerifyer verifyer,
    IClientCredentialsProvider prov)
  {
    this.TargetUri = targetUri;
    this.verifyer = verifyer;
    this.credProvider = prov;
  }

  public virtual void NotifyServerCertificate(Certificate serverCertificate)
  {
    if (!this.verifyer.IsValid(this.TargetUri, serverCertificate.GetCertificateList()))
      throw new TlsFatalAlert((byte) 90);
  }

  public virtual TlsCredentials GetClientCredentials(
    TlsContext context,
    CertificateRequest certificateRequest)
  {
    return this.credProvider != null ? this.credProvider.GetClientCredentials(context, certificateRequest) : (TlsCredentials) null;
  }
}
