// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.CertificateStatus
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatus
{
  protected readonly byte mStatusType;
  protected readonly object mResponse;

  public CertificateStatus(byte statusType, object response)
  {
    this.mStatusType = CertificateStatus.IsCorrectType(statusType, response) ? statusType : throw new ArgumentException("not an instance of the correct type", nameof (response));
    this.mResponse = response;
  }

  public virtual byte StatusType => this.mStatusType;

  public virtual object Response => this.mResponse;

  public virtual OcspResponse GetOcspResponse()
  {
    return CertificateStatus.IsCorrectType((byte) 1, this.mResponse) ? (OcspResponse) this.mResponse : throw new InvalidOperationException("'response' is not an OcspResponse");
  }

  public virtual void Encode(Stream output)
  {
    TlsUtilities.WriteUint8(this.mStatusType, output);
    if (this.mStatusType != (byte) 1)
      throw new TlsFatalAlert((byte) 80 /*0x50*/);
    TlsUtilities.WriteOpaque24(((Asn1Encodable) this.mResponse).GetEncoded("DER"), output);
  }

  public static CertificateStatus Parse(Stream input)
  {
    int statusType = (int) TlsUtilities.ReadUint8(input);
    return statusType == 1 ? new CertificateStatus((byte) statusType, (object) OcspResponse.GetInstance((object) TlsUtilities.ReadDerObject(TlsUtilities.ReadOpaque24(input)))) : throw new TlsFatalAlert((byte) 50);
  }

  protected static bool IsCorrectType(byte statusType, object response)
  {
    if (statusType == (byte) 1)
      return response is OcspResponse;
    throw new ArgumentException("unsupported value", nameof (statusType));
  }
}
