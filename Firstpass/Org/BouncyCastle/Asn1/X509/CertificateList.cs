// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.CertificateList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class CertificateList : Asn1Encodable
{
  private readonly TbsCertificateList tbsCertList;
  private readonly AlgorithmIdentifier sigAlgID;
  private readonly DerBitString sig;

  public static CertificateList GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return CertificateList.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static CertificateList GetInstance(object obj)
  {
    if (obj is CertificateList)
      return (CertificateList) obj;
    return obj != null ? new CertificateList(Asn1Sequence.GetInstance(obj)) : (CertificateList) null;
  }

  private CertificateList(Asn1Sequence seq)
  {
    this.tbsCertList = seq.Count == 3 ? TbsCertificateList.GetInstance((object) seq[0]) : throw new ArgumentException("sequence wrong size for CertificateList", nameof (seq));
    this.sigAlgID = AlgorithmIdentifier.GetInstance((object) seq[1]);
    this.sig = DerBitString.GetInstance((object) seq[2]);
  }

  public TbsCertificateList TbsCertList => this.tbsCertList;

  public CrlEntry[] GetRevokedCertificates() => this.tbsCertList.GetRevokedCertificates();

  public IEnumerable GetRevokedCertificateEnumeration()
  {
    return this.tbsCertList.GetRevokedCertificateEnumeration();
  }

  public AlgorithmIdentifier SignatureAlgorithm => this.sigAlgID;

  public DerBitString Signature => this.sig;

  public byte[] GetSignatureOctets() => this.sig.GetOctets();

  public int Version => this.tbsCertList.Version;

  public X509Name Issuer => this.tbsCertList.Issuer;

  public Time ThisUpdate => this.tbsCertList.ThisUpdate;

  public Time NextUpdate => this.tbsCertList.NextUpdate;

  public override Asn1Object ToAsn1Object()
  {
    return (Asn1Object) new DerSequence(new Asn1Encodable[3]
    {
      (Asn1Encodable) this.tbsCertList,
      (Asn1Encodable) this.sigAlgID,
      (Asn1Encodable) this.sig
    });
  }
}
