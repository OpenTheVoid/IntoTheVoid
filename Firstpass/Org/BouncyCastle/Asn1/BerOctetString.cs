// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerOctetString
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerOctetString : DerOctetString, IEnumerable
{
  private const int MaxLength = 1000;
  private readonly IEnumerable octs;

  public static BerOctetString FromSequence(Asn1Sequence seq)
  {
    IList arrayList = Platform.CreateArrayList();
    foreach (Asn1Encodable asn1Encodable in seq)
      arrayList.Add((object) asn1Encodable);
    return new BerOctetString((IEnumerable) arrayList);
  }

  private static byte[] ToBytes(IEnumerable octs)
  {
    MemoryStream memoryStream = new MemoryStream();
    foreach (Asn1OctetString oct in octs)
    {
      byte[] octets = oct.GetOctets();
      memoryStream.Write(octets, 0, octets.Length);
    }
    return memoryStream.ToArray();
  }

  public BerOctetString(byte[] str)
    : base(str)
  {
  }

  public BerOctetString(IEnumerable octets)
    : base(BerOctetString.ToBytes(octets))
  {
    this.octs = octets;
  }

  public BerOctetString(Asn1Object obj)
    : base((Asn1Encodable) obj)
  {
  }

  public BerOctetString(Asn1Encodable obj)
    : base((Asn1Encodable) obj.ToAsn1Object())
  {
  }

  public override byte[] GetOctets() => this.str;

  public IEnumerator GetEnumerator()
  {
    return this.octs == null ? this.GenerateOcts().GetEnumerator() : this.octs.GetEnumerator();
  }

  [Obsolete("Use GetEnumerator() instead")]
  public IEnumerator GetObjects() => this.GetEnumerator();

  private IList GenerateOcts()
  {
    IList arrayList = Platform.CreateArrayList();
    for (int sourceIndex = 0; sourceIndex < this.str.Length; sourceIndex += 1000)
    {
      byte[] numArray = new byte[System.Math.Min(this.str.Length, sourceIndex + 1000) - sourceIndex];
      Array.Copy((Array) this.str, sourceIndex, (Array) numArray, 0, numArray.Length);
      arrayList.Add((object) new DerOctetString(numArray));
    }
    return arrayList;
  }

  internal override void Encode(DerOutputStream derOut)
  {
    switch (derOut)
    {
      case Asn1OutputStream _:
      case BerOutputStream _:
        derOut.WriteByte((byte) 36);
        derOut.WriteByte((byte) 128 /*0x80*/);
        foreach (DerOctetString derOctetString in this)
          derOut.WriteObject((Asn1Object) derOctetString);
        derOut.WriteByte((byte) 0);
        derOut.WriteByte((byte) 0);
        break;
      default:
        base.Encode(derOut);
        break;
    }
  }
}
