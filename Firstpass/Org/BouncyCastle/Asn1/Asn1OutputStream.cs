// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1OutputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class Asn1OutputStream(Stream os) : DerOutputStream(os)
{
  [Obsolete("Use version taking an Asn1Encodable arg instead")]
  public override void WriteObject(object obj)
  {
    switch (obj)
    {
      case null:
        this.WriteNull();
        break;
      case Asn1Object _:
        ((Asn1Object) obj).Encode((DerOutputStream) this);
        break;
      case Asn1Encodable _:
        ((Asn1Encodable) obj).ToAsn1Object().Encode((DerOutputStream) this);
        break;
      default:
        throw new IOException("object not Asn1Encodable");
    }
  }
}
