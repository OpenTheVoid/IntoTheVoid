// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsKeyExchange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsKeyExchange
{
  void Init(TlsContext context);

  void SkipServerCredentials();

  void ProcessServerCredentials(TlsCredentials serverCredentials);

  void ProcessServerCertificate(Certificate serverCertificate);

  bool RequiresServerKeyExchange { get; }

  byte[] GenerateServerKeyExchange();

  void SkipServerKeyExchange();

  void ProcessServerKeyExchange(Stream input);

  void ValidateCertificateRequest(CertificateRequest certificateRequest);

  void SkipClientCredentials();

  void ProcessClientCredentials(TlsCredentials clientCredentials);

  void ProcessClientCertificate(Certificate clientCertificate);

  void GenerateClientKeyExchange(Stream output);

  void ProcessClientKeyExchange(Stream input);

  byte[] GeneratePremasterSecret();
}
