// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Pkcs.DHParameter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1.Pkcs;

public class DHParameter : Asn1Encodable
{
  internal DerInteger p;
  internal DerInteger g;
  internal DerInteger l;

  public DHParameter(BigInteger p, BigInteger g, int l)
  {
    this.p = new DerInteger(p);
    this.g = new DerInteger(g);
    if (l == 0)
      return;
    this.l = new DerInteger(l);
  }

  public DHParameter(Asn1Sequence seq)
  {
    IEnumerator enumerator = seq.GetEnumerator();
    enumerator.MoveNext();
    this.p = (DerInteger) enumerator.Current;
    enumerator.MoveNext();
    this.g = (DerInteger) enumerator.Current;
    if (!enumerator.MoveNext())
      return;
    this.l = (DerInteger) enumerator.Current;
  }

  public BigInteger P => this.p.PositiveValue;

  public BigInteger G => this.g.PositiveValue;

  public BigInteger L => this.l != null ? this.l.PositiveValue : (BigInteger) null;

  public override Asn1Object ToAsn1Object()
  {
    Asn1EncodableVector v = new Asn1EncodableVector(new Asn1Encodable[2]
    {
      (Asn1Encodable) this.p,
      (Asn1Encodable) this.g
    });
    if (this.l != null)
      v.Add((Asn1Encodable) this.l);
    return (Asn1Object) new DerSequence(v);
  }
}
