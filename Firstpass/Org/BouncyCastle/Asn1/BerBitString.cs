// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerBitString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerBitString : DerBitString
{
  public BerBitString(byte[] data, int padBits)
    : base(data, padBits)
  {
  }

  public BerBitString(byte[] data)
    : base(data)
  {
  }

  public BerBitString(int namedBits)
    : base(namedBits)
  {
  }

  public BerBitString(Asn1Encodable obj)
    : base(obj)
  {
  }

  internal override void Encode(DerOutputStream derOut)
  {
    switch (derOut)
    {
      case Asn1OutputStream _:
      case BerOutputStream _:
        derOut.WriteEncoded(3, (byte) this.mPadBits, this.mData);
        break;
      default:
        base.Encode(derOut);
        break;
    }
  }
}
