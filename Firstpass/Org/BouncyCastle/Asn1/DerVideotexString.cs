// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerVideotexString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerVideotexString : DerStringBase
{
  private readonly byte[] mString;

  public static DerVideotexString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerVideotexString _:
        return (DerVideotexString) obj;
      case byte[] _:
        try
        {
          return (DerVideotexString) Asn1Object.FromByteArray((byte[]) obj);
        }
        catch (Exception ex)
        {
          throw new ArgumentException("encoding error in GetInstance: " + ex.ToString(), nameof (obj));
        }
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), nameof (obj));
    }
  }

  public static DerVideotexString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerVideotexString ? DerVideotexString.GetInstance((object) asn1Object) : new DerVideotexString(((Asn1OctetString) asn1Object).GetOctets());
  }

  public DerVideotexString(byte[] encoding) => this.mString = Arrays.Clone(encoding);

  public override string GetString() => Strings.FromByteArray(this.mString);

  public byte[] GetOctets() => Arrays.Clone(this.mString);

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(21, this.mString);

  protected override int Asn1GetHashCode() => Arrays.GetHashCode(this.mString);

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerVideotexString derVideotexString && Arrays.AreEqual(this.mString, derVideotexString.mString);
  }
}
