// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerUniversalString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Text;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerUniversalString : DerStringBase
{
  private static readonly char[] table = new char[16 /*0x10*/]
  {
    '0',
    '1',
    '2',
    '3',
    '4',
    '5',
    '6',
    '7',
    '8',
    '9',
    'A',
    'B',
    'C',
    'D',
    'E',
    'F'
  };
  private readonly byte[] str;

  public static DerUniversalString GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerUniversalString _:
        return (DerUniversalString) obj;
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerUniversalString GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerUniversalString ? DerUniversalString.GetInstance((object) asn1Object) : new DerUniversalString(Asn1OctetString.GetInstance((object) asn1Object).GetOctets());
  }

  public DerUniversalString(byte[] str)
  {
    this.str = str != null ? str : throw new ArgumentNullException(nameof (str));
  }

  public override string GetString()
  {
    StringBuilder stringBuilder = new StringBuilder("#");
    byte[] derEncoded = this.GetDerEncoded();
    for (int index = 0; index != derEncoded.Length; ++index)
    {
      uint num = (uint) derEncoded[index];
      stringBuilder.Append(DerUniversalString.table[(int) (num >> 4) & 15]);
      stringBuilder.Append(DerUniversalString.table[(int) derEncoded[index] & 15]);
    }
    return stringBuilder.ToString();
  }

  public byte[] GetOctets() => (byte[]) this.str.Clone();

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(28, this.str);

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerUniversalString derUniversalString && Arrays.AreEqual(this.str, derUniversalString.str);
  }
}
