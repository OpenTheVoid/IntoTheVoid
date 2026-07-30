// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerBmpString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerBmpString : DerStringBase
{
  private readonly string str;

  public static DerBmpString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerBmpString _:
        return (DerBmpString) obj;
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerBmpString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerBmpString ? DerBmpString.GetInstance((object) asn1Object) : new DerBmpString(Asn1OctetString.GetInstance((object) asn1Object).GetOctets());
  }

  public DerBmpString(byte[] str)
  {
    char[] chArray = str != null ? new char[str.Length / 2] : throw new ArgumentNullException(nameof (str));
    for (int index = 0; index != chArray.Length; ++index)
      chArray[index] = (char) ((int) str[2 * index] << 8 | (int) str[2 * index + 1] & (int) byte.MaxValue);
    this.str = new string(chArray);
  }

  public DerBmpString(string str)
  {
    this.str = str != null ? str : throw new ArgumentNullException(nameof (str));
  }

  public override string GetString() => this.str;

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerBmpString derBmpString && this.str.Equals(derBmpString.str);
  }

  internal override void Encode(DerOutputStream derOut)
  {
    char[] charArray = this.str.ToCharArray();
    byte[] bytes = new byte[charArray.Length * 2];
    for (int index = 0; index != charArray.Length; ++index)
    {
      bytes[2 * index] = (byte) ((uint) charArray[index] >> 8);
      bytes[2 * index + 1] = (byte) charArray[index];
    }
    derOut.WriteEncoded(30, bytes);
  }
}
