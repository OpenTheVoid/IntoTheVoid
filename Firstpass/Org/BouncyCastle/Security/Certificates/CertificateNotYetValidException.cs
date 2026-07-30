// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Security.Certificates.CertificateNotYetValidException
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Security.Certificates;

[Serializable]
public class CertificateNotYetValidException : CertificateException
{
  public CertificateNotYetValidException()
  {
  }

  public CertificateNotYetValidException(string message)
    : base(message)
  {
  }

  public CertificateNotYetValidException(string message, Exception exception)
    : base(message, exception)
  {
  }
}
