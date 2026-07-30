// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerOctetString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerOctetString : Asn1OctetString
{
  public DerOctetString(byte[] str)
    : base(str)
  {
  }

  public DerOctetString(Asn1Encodable obj)
    : base(obj)
  {
  }

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(4, this.str);

  internal static void Encode(DerOutputStream derOut, byte[] bytes, int offset, int length)
  {
    derOut.WriteEncoded(4, bytes, offset, length);
  }
}
