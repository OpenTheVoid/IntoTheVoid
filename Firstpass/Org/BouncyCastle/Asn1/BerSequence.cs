// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerSequence
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerSequence : DerSequence
{
  public static readonly BerSequence Empty = new BerSequence();

  public static BerSequence FromVector(Asn1EncodableVector v)
  {
    return v.Count >= 1 ? new BerSequence(v) : BerSequence.Empty;
  }

  public BerSequence()
  {
  }

  public BerSequence(Asn1Encodable obj)
    : base(obj)
  {
  }

  public BerSequence(params Asn1Encodable[] v)
    : base(v)
  {
  }

  public BerSequence(Asn1EncodableVector v)
    : base(v)
  {
  }

  internal override void Encode(DerOutputStream derOut)
  {
    switch (derOut)
    {
      case Asn1OutputStream _:
      case BerOutputStream _:
        derOut.WriteByte((byte) 48 /*0x30*/);
        derOut.WriteByte((byte) 128 /*0x80*/);
        foreach (Asn1Encodable asn1Encodable in (Asn1Sequence) this)
          derOut.WriteObject(asn1Encodable);
        derOut.WriteByte((byte) 0);
        derOut.WriteByte((byte) 0);
        break;
      default:
        base.Encode(derOut);
        break;
    }
  }
}
