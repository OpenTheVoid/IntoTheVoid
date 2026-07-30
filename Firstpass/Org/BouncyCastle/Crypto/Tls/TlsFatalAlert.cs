// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsFatalAlert
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsFatalAlert : IOException
{
  private readonly byte alertDescription;

  public TlsFatalAlert(byte alertDescription)
    : this(alertDescription, (Exception) null)
  {
  }

  public TlsFatalAlert(byte alertDescription, Exception alertCause)
    : base(Org.BouncyCastle.Crypto.Tls.AlertDescription.GetText(alertDescription), alertCause)
  {
    this.alertDescription = alertDescription;
  }

  public virtual byte AlertDescription => this.alertDescription;
}
