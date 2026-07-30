// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerEnumerated
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;
using System;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerEnumerated : Asn1Object
{
  private readonly byte[] bytes;
  private static readonly DerEnumerated[] cache = new DerEnumerated[12];

  public static DerEnumerated GetInstance(object obj)
  {
    switch (obj)
    {
      case null:
      case DerEnumerated _:
        return (DerEnumerated) obj;
      default:
        throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
    }
  }

  public static DerEnumerated GetInstance(Asn1TaggedObject obj, bool isExplicit)
  {
    Asn1Object asn1Object = obj.GetObject();
    return isExplicit || asn1Object is DerEnumerated ? DerEnumerated.GetInstance((object) asn1Object) : DerEnumerated.FromOctetString(((Asn1OctetString) asn1Object).GetOctets());
  }

  public DerEnumerated(int val) => this.bytes = BigInteger.ValueOf((long) val).ToByteArray();

  public DerEnumerated(BigInteger val) => this.bytes = val.ToByteArray();

  public DerEnumerated(byte[] bytes) => this.bytes = bytes;

  public BigInteger Value => new BigInteger(this.bytes);

  internal override void Encode(DerOutputStream derOut) => derOut.WriteEncoded(10, this.bytes);

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerEnumerated derEnumerated && Arrays.AreEqual(this.bytes, derEnumerated.bytes);
  }

  protected override int Asn1GetHashCode() => Arrays.GetHashCode(this.bytes);

  internal static DerEnumerated FromOctetString(byte[] enc)
  {
    if (enc.Length == 0)
      throw new ArgumentException("ENUMERATED has zero length", nameof (enc));
    if (enc.Length == 1)
    {
      int index = (int) enc[0];
      if (index < DerEnumerated.cache.Length)
        return DerEnumerated.cache[index] ?? (DerEnumerated.cache[index] = new DerEnumerated(Arrays.Clone(enc)));
    }
    return new DerEnumerated(Arrays.Clone(enc));
  }
}
