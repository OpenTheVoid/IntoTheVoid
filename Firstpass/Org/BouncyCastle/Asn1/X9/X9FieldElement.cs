// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.X9.X9FieldElement
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

#nullable disable
namespace Org.BouncyCastle.Asn1.X9;

public class X9FieldElement : Asn1Encodable
{
  private ECFieldElement f;

  public X9FieldElement(ECFieldElement f) => this.f = f;

  public X9FieldElement(BigInteger p, Asn1OctetString s)
    : this((ECFieldElement) new FpFieldElement(p, new BigInteger(1, s.GetOctets())))
  {
  }

  public X9FieldElement(int m, int k1, int k2, int k3, Asn1OctetString s)
    : this((ECFieldElement) new F2mFieldElement(m, k1, k2, k3, new BigInteger(1, s.GetOctets())))
  {
  }

  public ECFieldElement Value => this.f;

  public override Asn1Object ToAsn1Object()
  {
    int byteLength = X9IntegerConverter.GetByteLength(this.f);
    return (Asn1Object) new DerOctetString(X9IntegerConverter.IntegerToBytes(this.f.ToBigInteger(), byteLength));
  }
}
