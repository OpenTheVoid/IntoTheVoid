// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerTaggedObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerTaggedObject : Asn1TaggedObject
{
  public DerTaggedObject(int tagNo, Asn1Encodable obj)
    : base(tagNo, obj)
  {
  }

  public DerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
    : base(explicitly, tagNo, obj)
  {
  }

  public DerTaggedObject(int tagNo)
    : base(false, tagNo, (Asn1Encodable) DerSequence.Empty)
  {
  }

  internal override void Encode(DerOutputStream derOut)
  {
    if (!this.IsEmpty())
    {
      byte[] derEncoded = this.obj.GetDerEncoded();
      if (this.explicitly)
      {
        derOut.WriteEncoded(160 /*0xA0*/, this.tagNo, derEncoded);
      }
      else
      {
        int flags = (int) derEncoded[0] & 32 /*0x20*/ | 128 /*0x80*/;
        derOut.WriteTag(flags, this.tagNo);
        derOut.Write(derEncoded, 1, derEncoded.Length - 1);
      }
    }
    else
      derOut.WriteEncoded(160 /*0xA0*/, this.tagNo, new byte[0]);
  }
}
