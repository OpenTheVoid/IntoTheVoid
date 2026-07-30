// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X509.AlgorithmIdentifier
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Asn1.X509;

public class AlgorithmIdentifier : Asn1Encodable
{
  private readonly DerObjectIdentifier algorithm;
  private readonly Asn1Encodable parameters;

  public static AlgorithmIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return AlgorithmIdentifier.GetInstance((object) Asn1Sequence.GetInstance(obj, explicitly));
  }

  public static AlgorithmIdentifier GetInstance(object obj)
  {
    if (obj == null)
      return (AlgorithmIdentifier) null;
    return obj is AlgorithmIdentifier ? (AlgorithmIdentifier) obj : new AlgorithmIdentifier(Asn1Sequence.GetInstance(obj));
  }

  public AlgorithmIdentifier(DerObjectIdentifier algorithm) => this.algorithm = algorithm;

  [Obsolete("Use version taking a DerObjectIdentifier")]
  public AlgorithmIdentifier(string algorithm)
  {
    this.algorithm = new DerObjectIdentifier(algorithm);
  }

  public AlgorithmIdentifier(DerObjectIdentifier algorithm, Asn1Encodable parameters)
  {
    this.algorithm = algorithm;
    this.parameters = parameters;
  }

  internal AlgorithmIdentifier(Asn1Sequence seq)
  {
    this.algorithm = seq.Count >= 1 && seq.Count <= 2 ? DerObjectIdentifier.GetInstance((object) seq[0]) : throw new ArgumentException("Bad sequence size: " + seq.Count.ToString());
    this.parameters = seq.Count < 2 ? (Asn1Encodable) null : seq[1];
  }

  public virtual DerObjectIdentifier Algorithm => this.algorithm;

  [Obsolete("Use 'Algorithm' property instead")]
  public virtual DerObjectIdentifier ObjectID => this.algorithm;

  public virtual Asn1Encodable Parameters => this.parameters;

  public override Asn1Object ToAsn1Object()
  {
    Asn1EncodableVector v = new Asn1EncodableVector(new Asn1Encodable[1]
    {
      (Asn1Encodable) this.algorithm
    });
    v.AddOptional(this.parameters);
    return (Asn1Object) new DerSequence(v);
  }
}
