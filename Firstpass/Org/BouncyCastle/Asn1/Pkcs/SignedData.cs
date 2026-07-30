// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Pkcs.SignedData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.Pkcs;

public class SignedData : Asn1Encodable
{
  private readonly DerInteger version;
  private readonly Asn1Set digestAlgorithms;
  private readonly ContentInfo contentInfo;
  private readonly Asn1Set certificates;
  private readonly Asn1Set crls;
  private readonly Asn1Set signerInfos;

  public static SignedData GetInstance(object obj)
  {
    if (obj == null)
      return (SignedData) null;
    return obj is SignedData signedData ? signedData : new SignedData(Asn1Sequence.GetInstance(obj));
  }

  public SignedData(
    DerInteger _version,
    Asn1Set _digestAlgorithms,
    ContentInfo _contentInfo,
    Asn1Set _certificates,
    Asn1Set _crls,
    Asn1Set _signerInfos)
  {
    this.version = _version;
    this.digestAlgorithms = _digestAlgorithms;
    this.contentInfo = _contentInfo;
    this.certificates = _certificates;
    this.crls = _crls;
    this.signerInfos = _signerInfos;
  }

  private SignedData(Asn1Sequence seq)
  {
    IEnumerator enumerator = seq.GetEnumerator();
    enumerator.MoveNext();
    this.version = (DerInteger) enumerator.Current;
    enumerator.MoveNext();
    this.digestAlgorithms = (Asn1Set) enumerator.Current;
    enumerator.MoveNext();
    this.contentInfo = ContentInfo.GetInstance(enumerator.Current);
    while (enumerator.MoveNext())
    {
      Asn1Object current = (Asn1Object) enumerator.Current;
      if (current is DerTaggedObject)
      {
        DerTaggedObject derTaggedObject = (DerTaggedObject) current;
        switch (derTaggedObject.TagNo)
        {
          case 0:
            this.certificates = Asn1Set.GetInstance((Asn1TaggedObject) derTaggedObject, false);
            continue;
          case 1:
            this.crls = Asn1Set.GetInstance((Asn1TaggedObject) derTaggedObject, false);
            continue;
          default:
            throw new ArgumentException("unknown tag value " + derTaggedObject.TagNo.ToString());
        }
      }
      else
        this.signerInfos = (Asn1Set) current;
    }
  }

  public DerInteger Version => this.version;

  public Asn1Set DigestAlgorithms => this.digestAlgorithms;

  public ContentInfo ContentInfo => this.contentInfo;

  public Asn1Set Certificates => this.certificates;

  public Asn1Set Crls => this.crls;

  public Asn1Set SignerInfos => this.signerInfos;

  public override Asn1Object ToAsn1Object()
  {
    Asn1EncodableVector v = new Asn1EncodableVector(new Asn1Encodable[3]
    {
      (Asn1Encodable) this.version,
      (Asn1Encodable) this.digestAlgorithms,
      (Asn1Encodable) this.contentInfo
    });
    if (this.certificates != null)
      v.Add((Asn1Encodable) new DerTaggedObject(false, 0, (Asn1Encodable) this.certificates));
    if (this.crls != null)
      v.Add((Asn1Encodable) new DerTaggedObject(false, 1, (Asn1Encodable) this.crls));
    v.Add((Asn1Encodable) this.signerInfos);
    return (Asn1Object) new BerSequence(v);
  }
}
