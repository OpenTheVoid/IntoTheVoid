// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AbstractTlsPeer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsPeer : TlsPeer
{
  public virtual bool ShouldUseGmtUnixTime() => false;

  public virtual void NotifySecureRenegotiation(bool secureRenegotiation)
  {
    if (!secureRenegotiation)
      throw new TlsFatalAlert((byte) 40);
  }

  public abstract TlsCompression GetCompression();

  public abstract TlsCipher GetCipher();

  public virtual void NotifyAlertRaised(
    byte alertLevel,
    byte alertDescription,
    string message,
    Exception cause)
  {
  }

  public virtual void NotifyAlertReceived(byte alertLevel, byte alertDescription)
  {
  }

  public virtual void NotifyHandshakeComplete()
  {
  }
}
