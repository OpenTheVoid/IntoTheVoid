// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.LegacyTlsClient
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public sealed class LegacyTlsClient : DefaultTlsClient
{
  private readonly Uri TargetUri;
  private readonly ICertificateVerifyer verifyer;
  private readonly IClientCredentialsProvider credProvider;

  public LegacyTlsClient(
    Uri targetUri,
    ICertificateVerifyer verifyer,
    IClientCredentialsProvider prov,
    List<string> hostNames)
  {
    this.TargetUri = targetUri;
    this.verifyer = verifyer;
    this.credProvider = prov;
    this.HostNames = hostNames;
  }

  public override TlsAuthentication GetAuthentication()
  {
    return (TlsAuthentication) new LegacyTlsAuthentication(this.TargetUri, this.verifyer, this.credProvider);
  }
}
