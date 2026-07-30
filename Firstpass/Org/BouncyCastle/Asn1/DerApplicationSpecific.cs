// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerApplicationSpecific
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerApplicationSpecific : Asn1Object
{
  private readonly bool isConstructed;
  private readonly int tag;
  private readonly byte[] octets;

  internal DerApplicationSpecific(bool isConstructed, int tag, byte[] octets)
  {
    this.isConstructed = isConstructed;
    this.tag = tag;
    this.octets = octets;
  }

  public DerApplicationSpecific(int tag, byte[] octets)
    : this(false, tag, octets)
  {
  }

  public DerApplicationSpecific(int tag, Asn1Encodable obj)
    : this(true, tag, obj)
  {
  }

  public DerApplicationSpecific(bool isExplicit, int tag, Asn1Encodable obj)
  {
    Asn1Object asn1Object = obj.ToAsn1Object();
    byte[] derEncoded = asn1Object.GetDerEncoded();
    this.isConstructed = Asn1TaggedObject.IsConstructed(isExplicit, asn1Object);
    this.tag = tag;
    if (isExplicit)
    {
      this.octets = derEncoded;
    }
    else
    {
      int lengthOfHeader = this.GetLengthOfHeader(derEncoded);
      byte[] destinationArray = new byte[derEncoded.Length - lengthOfHeader];
      Array.Copy((Array) derEncoded, lengthOfHeader, (Array) destinationArray, 0, destinationArray.Length);
      this.octets = destinationArray;
    }
  }

  public DerApplicationSpecific(int tagNo, Asn1EncodableVector vec)
  {
    this.tag = tagNo;
    this.isConstructed = true;
    MemoryStream memoryStream = new MemoryStream();
    for (int index = 0; index != vec.Count; ++index)
    {
      try
      {
        byte[] derEncoded = vec[index].GetDerEncoded();
        memoryStream.Write(derEncoded, 0, derEncoded.Length);
      }
      catch (IOException ex)
      {
        throw new InvalidOperationException("malformed object", (Exception) ex);
      }
    }
    this.octets = memoryStream.ToArray();
  }

  private int GetLengthOfHeader(byte[] data)
  {
    int num1 = (int) data[1];
    if (num1 == 128 /*0x80*/ || num1 <= (int) sbyte.MaxValue)
      return 2;
    int num2 = num1 & (int) sbyte.MaxValue;
    if (num2 > 4)
      throw new InvalidOperationException("DER length more than 4 bytes: " + num2.ToString());
    return num2 + 2;
  }

  public bool IsConstructed() => this.isConstructed;

  public byte[] GetContents() => this.octets;

  public int ApplicationTag => this.tag;

  public Asn1Object GetObject() => Asn1Object.FromByteArray(this.GetContents());

  public Asn1Object GetObject(int derTagNo)
  {
    if (derTagNo >= 31 /*0x1F*/)
      throw new IOException("unsupported tag number");
    byte[] encoded = this.GetEncoded();
    byte[] data = this.ReplaceTagNumber(derTagNo, encoded);
    if (((int) encoded[0] & 32 /*0x20*/) != 0)
      data[0] |= (byte) 32 /*0x20*/;
    return Asn1Object.FromByteArray(data);
  }

  internal override void Encode(DerOutputStream derOut)
  {
    int flags = 64 /*0x40*/;
    if (this.isConstructed)
      flags |= 32 /*0x20*/;
    derOut.WriteEncoded(flags, this.tag, this.octets);
  }

  protected override bool Asn1Equals(Asn1Object asn1Object)
  {
    return asn1Object is DerApplicationSpecific applicationSpecific && this.isConstructed == applicationSpecific.isConstructed && this.tag == applicationSpecific.tag && Arrays.AreEqual(this.octets, applicationSpecific.octets);
  }

  protected override int Asn1GetHashCode()
  {
    return this.isConstructed.GetHashCode() ^ this.tag.GetHashCode() ^ Arrays.GetHashCode(this.octets);
  }

  private byte[] ReplaceTagNumber(int newTag, byte[] input)
  {
    int num1 = (int) input[0] & 31 /*0x1F*/;
    int sourceIndex = 1;
    if (num1 == 31 /*0x1F*/)
    {
      int num2 = 0;
      int num3 = (int) input[sourceIndex++] & (int) byte.MaxValue;
      if ((num3 & (int) sbyte.MaxValue) == 0)
        throw new InvalidOperationException("corrupted stream - invalid high tag number found");
      for (; num3 >= 0 && (num3 & 128 /*0x80*/) != 0; num3 = (int) input[sourceIndex++] & (int) byte.MaxValue)
        num2 = (num2 | num3 & (int) sbyte.MaxValue) << 7;
      int num4 = num2 | num3 & (int) sbyte.MaxValue;
    }
    byte[] destinationArray = new byte[input.Length - sourceIndex + 1];
    Array.Copy((Array) input, sourceIndex, (Array) destinationArray, 1, destinationArray.Length - 1);
    destinationArray[0] = (byte) newTag;
    return destinationArray;
  }
}
