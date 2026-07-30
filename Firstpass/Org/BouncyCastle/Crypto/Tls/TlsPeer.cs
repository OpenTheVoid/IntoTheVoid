// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsPeer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsPeer
{
  bool ShouldUseGmtUnixTime();

  void NotifySecureRenegotiation(bool secureRenegotiation);

  TlsCompression GetCompression();

  TlsCipher GetCipher();

  void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause);

  void NotifyAlertReceived(byte alertLevel, byte alertDescription);

  void NotifyHandshakeComplete();
}
