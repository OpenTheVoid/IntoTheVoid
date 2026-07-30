// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.CertificateStatusRequest
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatusRequest
{
  protected readonly byte mStatusType;
  protected readonly object mRequest;

  public CertificateStatusRequest(byte statusType, object request)
  {
    this.mStatusType = CertificateStatusRequest.IsCorrectType(statusType, request) ? statusType : throw new ArgumentException("not an instance of the correct type", nameof (request));
    this.mRequest = request;
  }

  public virtual byte StatusType => this.mStatusType;

  public virtual object Request => this.mRequest;

  public virtual OcspStatusRequest GetOcspStatusRequest()
  {
    return CertificateStatusRequest.IsCorrectType((byte) 1, this.mRequest) ? (OcspStatusRequest) this.mRequest : throw new InvalidOperationException("'request' is not an OCSPStatusRequest");
  }

  public virtual void Encode(Stream output)
  {
    TlsUtilities.WriteUint8(this.mStatusType, output);
    if (this.mStatusType != (byte) 1)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    ((OcspStatusRequest) this.mRequest).Encode(output);
  }

  public static CertificateStatusRequest Parse(Stream input)
  {
    int statusType = (int) TlsUtilities.ReadUint8(input);
    return statusType == 1 ? new CertificateStatusRequest((byte) statusType, (object) OcspStatusRequest.Parse(input)) : throw new TlsFatalAlert((byte) 50);
  }

  protected static bool IsCorrectType(byte statusType, object request)
  {
    if (statusType == (byte) 1)
      return request is OcspStatusRequest;
    throw new ArgumentException("unsupported value", nameof (statusType));
  }
}
