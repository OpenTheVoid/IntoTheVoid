// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerVisibleString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerVisibleString : DerStringBase
{
  private readonly string str;

  public static DerVisibleString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerVisibleString _:
        return (DerVisibleString) obj;
      case Asn1OctetString _:
        return new DerVisibleString(((Asn1OctetString) obj).GetOctets());
      case Asn1TaggedObject _:
        return DerVisibleString.GetInstance((object) ((Asn1TaggedObject) obj).GetObject());
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerVisibleString GetInstance(Asn1TaggedObject obj, bool explicitly)
  {
    return DerVisibleString.GetInstance((object) obj.GetObject());
  }

  public DerVisibleString(byte[] str)
    : this(Strings.FromAsciiByteArray(str))
  {
  }

  public DerVisibleString(string str)
  {
    this.str = str != null ? str : throw new ArgumentNullException(nameof (str));
  }

  public override string GetString() => this.str;

  public byte[] GetOctets() => Strings.ToAsciiByteArray(this.str);

  internal override void Encode(DerOutputStream derOut)
  {
    derOut.WriteEncoded(26, this.GetOctets());
  }

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerVisibleString derVisibleString && this.str.Equals(derVisibleString.str);
  }

  protected override int Asn1GetHashCode() => this.str.GetHashCode();
}
