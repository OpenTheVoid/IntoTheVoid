// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerNumericString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerNumericString : DerStringBase
{
  private readonly string str;

  public static DerNumericString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerNumericString _:
        return (DerNumericString) obj;
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerNumericString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerNumericString ? DerNumericString.GetInstance((object) asn1Object) : new DerNumericString(Asn1OctetString.GetInstance((object) asn1Object).GetOctets());
  }

  public DerNumericString(byte[] str)
    : this(Strings.FromAsciiByteArray(str), false)
  {
  }

  public DerNumericString(string str)
    : this(str, false)
  {
  }

  public DerNumericString(string str, bool validate)
  {
    if (str == null)
      throw new ArgumentNullException(nameof (str));
    this.str = !validate || DerNumericString.IsNumericString(str) ? str : throw new ArgumentException("string contains illegal characters", nameof (str));
  }

  public override string GetString() => this.str;

  public byte[] GetOctets() => Strings.ToAsciiByteArray(this.str);

  internal override void Encode(DerOutputStream derOut)
  {
    derOut.WriteEncoded(18, this.GetOctets());
  }

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerNumericString derNumericString && this.str.Equals(derNumericString.str);
  }

  public static bool IsNumericString(string str)
  {
    foreach (char c in str)
    {
      if (c > '\u007F' || c != ' ' && !char.IsDigit(c))
        return false;
    }
    return true;
  }
}
