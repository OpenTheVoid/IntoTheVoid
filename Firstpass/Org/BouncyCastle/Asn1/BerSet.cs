// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerSet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerSet : DerSet
{
  public static readonly BerSet Empty = new BerSet();

  public static BerSet FromVector(Asn1EncodableVector v)
  {
    return v.Count >= 1 ? new BerSet(v) : BerSet.Empty;
  }

  internal static BerSet FromVector(Asn1EncodableVector v, bool needsSorting)
  {
    return v.Count >= 1 ? new BerSet(v, needsSorting) : BerSet.Empty;
  }

  public BerSet()
  {
  }

  public BerSet(Asn1Encodable obj)
    : base(obj)
  {
  }

  public BerSet(Asn1EncodableVector v)
    : base(v, false)
  {
  }

  internal BerSet(Asn1EncodableVector v, bool needsSorting)
    : base(v, needsSorting)
  {
  }

  internal override void Encode(DerOutputStream derOut)
  {
    switch (derOut)
    {
      case Asn1OutputStream _:
      case BerOutputStream _:
        derOut.WriteByte((byte) 49);
        derOut.WriteByte((byte) 128 /*0x80*/);
        foreach (Asn1Encodable asn1Encodable in (Asn1Set) this)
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
