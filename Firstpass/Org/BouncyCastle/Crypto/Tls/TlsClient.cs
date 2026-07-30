// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsClient
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsClient : TlsPeer
{
  List<string> HostNames { get; set; }

  void Init(TlsClientContext context);

  TlsSession GetSessionToResume();

  ProtocolVersion ClientHelloRecordLayerVersion { get; }

  ProtocolVersion ClientVersion { get; }

  bool IsFallback { get; }

  int[] GetCipherSuites();

  byte[] GetCompressionMethods();

  IDictionary GetClientExtensions();

  void NotifyServerVersion(ProtocolVersion selectedVersion);

  void NotifySessionID(byte[] sessionID);

  void NotifySelectedCipherSuite(int selectedCipherSuite);

  void NotifySelectedCompressionMethod(byte selectedCompressionMethod);

  void ProcessServerExtensions(IDictionary serverExtensions);

  void ProcessServerSupplementalData(IList serverSupplementalData);

  TlsKeyExchange GetKeyExchange();

  TlsAuthentication GetAuthentication();

  IList GetClientSupplementalData();

  void NotifyNewSessionTicket(NewSessionTicket newSessionTicket);
}
