// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerTaggedObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerTaggedObject : DerTaggedObject
{
  public BerTaggedObject(int tagNo, Asn1Encodable obj)
    : base(tagNo, obj)
  {
  }

  public BerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
    : base(explicitly, tagNo, obj)
  {
  }

  public BerTaggedObject(int tagNo)
    : base(false, tagNo, (Asn1Encodable) BerSequence.Empty)
  {
  }

  internal override void Encode(DerOutputStream derOut)
  {
    switch (derOut)
    {
      case Asn1OutputStream _:
      case BerOutputStream _:
        derOut.WriteTag(160 /*0xA0*/, this.tagNo);
        derOut.WriteByte((byte) 128 /*0x80*/);
        if (!this.IsEmpty())
        {
          if (!this.explicitly)
          {
            IEnumerable enumerable;
            if (this.obj is Asn1OctetString)
              enumerable = !(this.obj is BerOctetString) ? (IEnumerable) new BerOctetString(((Asn1OctetString) this.obj).GetOctets()) : (IEnumerable) this.obj;
            else if (this.obj is Asn1Sequence)
              enumerable = (IEnumerable) this.obj;
            else
              enumerable = this.obj is Asn1Set ? (IEnumerable) this.obj : throw Platform.CreateNotImplementedException(Platform.GetTypeName((object) this.obj));
            foreach (Asn1Encodable asn1Encodable in enumerable)
              derOut.WriteObject(asn1Encodable);
          }
          else
            derOut.WriteObject(this.obj);
        }
        derOut.WriteByte((byte) 0);
        derOut.WriteByte((byte) 0);
        break;
      default:
        base.Encode(derOut);
        break;
    }
  }
}
