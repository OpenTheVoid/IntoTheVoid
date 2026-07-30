// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerT61String
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerT61String : DerStringBase
{
  private readonly string str;

  public static DerT61String GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerT61String _:
        return (DerT61String) obj;
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerT61String GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerT61String ? DerT61String.GetInstance((object) asn1Object) : new DerT61String(Asn1OctetString.GetInstance((object) asn1Object).GetOctets());
  }

  public DerT61String(byte[] str)
    : this(Strings.FromByteArray(str))
  {
  }

  public DerT61String(string str)
  {
    this.str = str != null ? str : throw new ArgumentNullException(nameof (str));
  }

  public override string GetString() => this.str;

  internal override void Encode(DerOutputStream derOut)
  {
    derOut.WriteEncoded(20, this.GetOctets());
  }

  public byte[] GetOctets() => Strings.ToByteArray(this.str);

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerT61String derT61String && this.str.Equals(derT61String.str);
  }
}
