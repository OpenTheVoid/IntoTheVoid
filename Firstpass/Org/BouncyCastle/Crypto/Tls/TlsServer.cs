// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsServer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsServer : TlsPeer
{
  void Init(TlsServerContext context);

  void NotifyClientVersion(ProtocolVersion clientVersion);

  void NotifyFallback(bool isFallback);

  void NotifyOfferedCipherSuites(int[] offeredCipherSuites);

  void NotifyOfferedCompressionMethods(byte[] offeredCompressionMethods);

  void ProcessClientExtensions(IDictionary clientExtensions);

  ProtocolVersion GetServerVersion();

  int GetSelectedCipherSuite();

  byte GetSelectedCompressionMethod();

  IDictionary GetServerExtensions();

  IList GetServerSupplementalData();

  TlsCredentials GetCredentials();

  CertificateStatus GetCertificateStatus();

  TlsKeyExchange GetKeyExchange();

  CertificateRequest GetCertificateRequest();

  void ProcessClientSupplementalData(IList clientSupplementalData);

  void NotifyClientCertificate(Certificate clientCertificate);

  NewSessionTicket GetNewSessionTicket();
}
