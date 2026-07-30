// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerGraphicString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerGraphicString : DerStringBase
{
  private readonly byte[] mString;

  public static DerGraphicString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerGraphicString _:
        return (DerGraphicString) obj;
      case byte[] _:
        try
        {
          return (DerGraphicString) Asn1Object.FromByteArray((byte[]) obj);
        }
        catch (Exception ex)
        {
          throw new ArgumentException("encoding error in GetInstance: " + ex.ToString(), nameof (obj));
        }
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  public static DerGraphicString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerGraphicString ? DerGraphicString.GetInstance((object) asn1Object) : new DerGraphicString(((Asn1OctetString) asn1Object).GetOctets());
  }

  public DerGraphicString(byte[] encoding) => this.mString = Arrays.Clone(encoding);

  public override string GetString() => Strings.FromByteArray(this.mString);

  public byte[] GetOctets() => Arrays.Clone(this.mString);

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(25, this.mString);

  protected override int Asn1GetHashCode() => Arrays.GetHashCode(this.mString);

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerGraphicString derGraphicString && Arrays.AreEqual(this.mString, derGraphicString.mString);
  }
}
