// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.AbstractTlsSignerCredentials
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsSignerCredentials : 
  AbstractTlsCredentials,
  TlsSignerCredentials,
  TlsCredentials
{
  public abstract byte[] GenerateCertificateSignature(byte[] hash);

  public virtual SignatureAndHashAlgorithm SignatureAndHashAlgorithm
  {
    get
    {
      throw new InvalidOperationException("TlsSignerCredentials implementation does not support (D)TLS 1.2+");
    }
  }
}
