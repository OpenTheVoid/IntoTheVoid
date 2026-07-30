// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.TbsCertificateList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class TbsCertificateList : Asn1Encodable
{
  internal Asn1Sequence seq;
  internal DerInteger version;
  internal AlgorithmIdentifier signature;
  internal X509Name issuer;
  internal Time thisUpdate;
  internal Time nextUpdate;
  internal Asn1Sequence revokedCertificates;
  internal X509Extensions crlExtensions;

  public static TbsCertificateList GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return TbsCertificateList.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static TbsCertificateList GetInstance(object obj)
  {
    TbsCertificateList instance = obj as TbsCertificateList;
    if (obj == null || instance != null)
      return instance;
    return obj is Asn1Sequence ? new TbsCertificateList((Asn1Sequence) obj) : throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), nameof (obj));
  }

  internal TbsCertificateList(Asn1Sequence seq)
  {
    if (seq.Count < 3 || seq.Count > 7)
      throw new ArgumentException("Bad sequence size: " + seq.Count.ToString());
    int index1 = 0;
    this.seq = seq;
    this.version = !(seq[index1] is DerInteger) ? new DerInteger(0) : DerInteger.GetInstance((object) seq[index1++]);
    Asn1Sequence asn1Sequence1 = seq;
    int index2 = index1;
    int num1 = index2 + 1;
    this.signature = AlgorithmIdentifier.GetInstance((object) asn1Sequence1[index2]);
    Asn1Sequence asn1Sequence2 = seq;
    int index3 = num1;
    int num2 = index3 + 1;
    this.issuer = X509Name.GetInstance((object) asn1Sequence2[index3]);
    Asn1Sequence asn1Sequence3 = seq;
    int index4 = num2;
    int index5 = index4 + 1;
    this.thisUpdate = Time.GetInstance((object) asn1Sequence3[index4]);
    if (index5 < seq.Count && (seq[index5] is DerUtcTime || seq[index5] is DerGeneralizedTime || seq[index5] is Time))
      this.nextUpdate = Time.GetInstance((object) seq[index5++]);
    if (index5 < seq.Count && !(seq[index5] is DerTaggedObject))
      this.revokedCertificates = Asn1Sequence.GetInstance((object) seq[index5++]);
    if (index5 >= seq.Count || !(seq[index5] is DerTaggedObject))
      return;
    this.crlExtensions = X509Extensions.GetInstance((object) seq[index5]);
  }

  public int Version => this.version.Value.IntValue + 1;

  public DerInteger VersionNumber => this.version;

  public AlgorithmIdentifier Signature => this.signature;

  public X509Name Issuer => this.issuer;

  public Time ThisUpdate => this.thisUpdate;

  public Time NextUpdate => this.nextUpdate;

  public CrlEntry[] GetRevokedCertificates()
  {
    if (this.revokedCertificates == null)
      return new CrlEntry[0];
    CrlEntry[] revokedCertificates = new CrlEntry[this.revokedCertificates.Count];
    for (int index = 0; index < revokedCertificates.Length; ++index)
      revokedCertificates[index] = new CrlEntry(Asn1Sequence.GetInstance((object) this.revokedCertificates[index]));
    return revokedCertificates;
  }

  public IEnumerable GetRevokedCertificateEnumeration()
  {
    return this.revokedCertificates == null ? EmptyEnumerable.Instance : (IEnumerable) new TbsCertificateList.RevokedCertificatesEnumeration((IEnumerable) this.revokedCertificates);
  }

  public X509Extensions Extensions => this.crlExtensions;

  public override Asn1Object ToAsn1Object() => (Asn1Object) this.seq;

  private class RevokedCertificatesEnumeration : IEnumerable
  {
    private readonly IEnumerable en;

    internal RevokedCertificatesEnumeration(IEnumerable en) => this.en = en;

    public IEnumerator GetEnumerator()
    {
      return (IEnumerator) new TbsCertificateList.RevokedCertificatesEnumeration.RevokedCertificatesEnumerator(this.en.GetEnumerator());
    }

    private class RevokedCertificatesEnumerator : IEnumerator
    {
      private readonly IEnumerator e;

      internal RevokedCertificatesEnumerator(IEnumerator e) => this.e = e;

      public bool MoveNext() => this.e.MoveNext();

      public void Reset() => this.e.Reset();

      public object Current => (object) new CrlEntry(Asn1Sequence.GetInstance(this.e.Current));
    }
  }
}
