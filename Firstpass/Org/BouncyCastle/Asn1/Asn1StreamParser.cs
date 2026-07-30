// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1StreamParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class Asn1StreamParser
{
  private readonly Stream _in;
  private readonly int _limit;
  private readonly byte[][] tmpBuffers;

  public Asn1StreamParser(Stream inStream)
    : this(inStream, Asn1InputStream.FindLimit(inStream))
  {
  }

  public Asn1StreamParser(Stream inStream, int limit)
  {
    this._in = inStream.CanRead ? inStream : throw new ArgumentException("Expected stream to be readable", nameof (inStream));
    this._limit = limit;
    this.tmpBuffers = new byte[16 /*0x10*/][];
  }

  public Asn1StreamParser(byte[] encoding)
    : this((Stream) new MemoryStream(encoding, false), encoding.Length)
  {
  }

  internal IAsn1Convertible ReadIndef(int tagValue)
  {
    switch (tagValue)
    {
      case 4:
        return (IAsn1Convertible) new BerOctetStringParser(this);
      case 8:
        return (IAsn1Convertible) new DerExternalParser(this);
      case 16 /*0x10*/:
        return (IAsn1Convertible) new BerSequenceParser(this);
      case 17:
        return (IAsn1Convertible) new BerSetParser(this);
      default:
        throw new Asn1Exception("unknown BER object encountered: 0x" + tagValue.ToString("X"));
    }
  }

  internal IAsn1Convertible ReadImplicit(bool constructed, int tag)
  {
    if (this._in is IndefiniteLengthInputStream)
    {
      if (!constructed)
        throw new IOException("indefinite length primitive encoding encountered");
      return this.ReadIndef(tag);
    }
    if (constructed)
    {
      if (tag == 4)
        return (IAsn1Convertible) new BerOctetStringParser(this);
      if (tag == 16 /*0x10*/)
        return (IAsn1Convertible) new DerSequenceParser(this);
      if (tag == 17)
        return (IAsn1Convertible) new DerSetParser(this);
    }
    else
    {
      if (tag == 4)
        return (IAsn1Convertible) new DerOctetStringParser((DefiniteLengthInputStream) this._in);
      if (tag == 16 /*0x10*/)
        throw new Asn1Exception("sets must use constructed encoding (see X.690 8.11.1/8.12.1)");
      if (tag == 17)
        throw new Asn1Exception("sequences must use constructed encoding (see X.690 8.9.1/8.10.1)");
    }
    throw new Asn1Exception("implicit tagging not implemented");
  }

  internal Asn1Object ReadTaggedObject(bool constructed, int tag)
  {
    if (!constructed)
    {
      DefiniteLengthInputStream lengthInputStream = (DefiniteLengthInputStream) this._in;
      return (Asn1Object) new DerTaggedObject(false, tag, (Asn1Encodable) new DerOctetString(lengthInputStream.ToArray()));
    }
    Asn1EncodableVector v = this.ReadVector();
    return this._in is IndefiniteLengthInputStream ? (v.Count != 1 ? (Asn1Object) new BerTaggedObject(false, tag, (Asn1Encodable) BerSequence.FromVector(v)) : (Asn1Object) new BerTaggedObject(true, tag, v[0])) : (v.Count != 1 ? (Asn1Object) new DerTaggedObject(false, tag, (Asn1Encodable) DerSequence.FromVector(v)) : (Asn1Object) new DerTaggedObject(true, tag, v[0]));
  }

  public virtual IAsn1Convertible ReadObject()
  {
    int tag = this._in.ReadByte();
    if (tag == -1)
      return (IAsn1Convertible) null;
    this.Set00Check(false);
    int num = Asn1InputStream.ReadTagNumber(this._in, tag);
    bool flag = (tag & 32 /*0x20*/) != 0;
    int length = Asn1InputStream.ReadLength(this._in, this._limit);
    if (length < 0)
    {
      if (!flag)
        throw new IOException("indefinite length primitive encoding encountered");
      Asn1StreamParser parser = new Asn1StreamParser((Stream) new IndefiniteLengthInputStream(this._in, this._limit), this._limit);
      if ((tag & 64 /*0x40*/) != 0)
        return (IAsn1Convertible) new BerApplicationSpecificParser(num, parser);
      return (tag & 128 /*0x80*/) != 0 ? (IAsn1Convertible) new BerTaggedObjectParser(true, num, parser) : parser.ReadIndef(num);
    }
    DefiniteLengthInputStream lengthInputStream = new DefiniteLengthInputStream(this._in, length);
    if ((tag & 64 /*0x40*/) != 0)
      return (IAsn1Convertible) new DerApplicationSpecific(flag, num, lengthInputStream.ToArray());
    if ((tag & 128 /*0x80*/) != 0)
      return (IAsn1Convertible) new BerTaggedObjectParser(flag, num, new Asn1StreamParser((Stream) lengthInputStream));
    if (flag)
    {
      switch (num)
      {
        case 4:
          return (IAsn1Convertible) new BerOctetStringParser(new Asn1StreamParser((Stream) lengthInputStream));
        case 8:
          return (IAsn1Convertible) new DerExternalParser(new Asn1StreamParser((Stream) lengthInputStream));
        case 16 /*0x10*/:
          return (IAsn1Convertible) new DerSequenceParser(new Asn1StreamParser((Stream) lengthInputStream));
        case 17:
          return (IAsn1Convertible) new DerSetParser(new Asn1StreamParser((Stream) lengthInputStream));
        default:
          throw new IOException($"unknown tag {num.ToString()} encountered");
      }
    }
    else
    {
      if (num == 4)
        return (IAsn1Convertible) new DerOctetStringParser(lengthInputStream);
      try
      {
        return (IAsn1Convertible) Asn1InputStream.CreatePrimitiveDerObject(num, lengthInputStream, this.tmpBuffers);
      }
      catch (ArgumentException ex)
      {
        throw new Asn1Exception("corrupted stream detected", (Exception) ex);
      }
    }
  }

  private void Set00Check(bool enabled)
  {
    if (!(this._in is IndefiniteLengthInputStream))
      return;
    ((IndefiniteLengthInputStream) this._in).SetEofOn00(enabled);
  }

  internal Asn1EncodableVector ReadVector()
  {
    Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
    IAsn1Convertible asn1Convertible;
    while ((asn1Convertible = this.ReadObject()) != null)
      asn1EncodableVector.Add((Asn1Encodable) asn1Convertible.ToAsn1Object());
    return asn1EncodableVector;
  }
}
