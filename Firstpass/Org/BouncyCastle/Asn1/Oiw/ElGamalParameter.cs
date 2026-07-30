// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Oiw.ElGamalParameter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1.Oiw;

public class ElGamalParameter : Asn1Encodable
{
  internal DerInteger p;
  internal DerInteger g;

  public ElGamalParameter(BigInteger p, BigInteger g)
  {
    this.p = new DerInteger(p);
    this.g = new DerInteger(g);
  }

  public ElGamalParameter(Asn1Sequence seq)
  {
    this.p = seq.Count == 2 ? DerInteger.GetInstance((object) seq[0]) : throw new ArgumentException("Wrong number of elements in sequence", nameof (seq));
    this.g = DerInteger.GetInstance((object) seq[1]);
  }

  public BigInteger P => this.p.PositiveValue;

  public BigInteger G => this.g.PositiveValue;

  public override Asn1Object ToAsn1Object()
  {
    return (Asn1Object) new DerSequence(new Asn1Encodable[2]
    {
      (Asn1Encodable) this.p,
      (Asn1Encodable) this.g
    });
  }
}
