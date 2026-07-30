// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1InputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System;
using System.Collections;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class Asn1InputStream : FilterStream
{
  private readonly int limit;
  private readonly byte[][] tmpBuffers;

  internal static int FindLimit(Stream input)
  {
    switch (input)
    {
      case LimitedInputStream _:
        return ((LimitedInputStream) input).GetRemaining();
      case MemoryStream _:
        MemoryStream memoryStream = (MemoryStream) input;
        return (int) (memoryStream.Length - memoryStream.Position);
      default:
        return int.MaxValue;
    }
  }

  public Asn1InputStream(Stream inputStream)
    : this(inputStream, Asn1InputStream.FindLimit(inputStream))
  {
  }

  public Asn1InputStream(Stream inputStream, int limit)
    : base(inputStream)
  {
    this.limit = limit;
    this.tmpBuffers = new byte[16 /*0x10*/][];
  }

  public Asn1InputStream(byte[] input)
    : this((Stream) new MemoryStream(input, false), input.Length)
  {
  }

  private Asn1Object BuildObject(int tag, int tagNo, int length)
  {
    bool flag = (tag & 32 /*0x20*/) != 0;
    DefiniteLengthInputStream lengthInputStream = new DefiniteLengthInputStream(this.s, length);
    if ((tag & 64 /*0x40*/) != 0)
      return (Asn1Object) new DerApplicationSpecific(flag, tagNo, lengthInputStream.ToArray());
    if ((tag & 128 /*0x80*/) != 0)
      return new Asn1StreamParser((Stream) lengthInputStream).ReadTaggedObject(flag, tagNo);
    if (!flag)
      return Asn1InputStream.CreatePrimitiveDerObject(tagNo, lengthInputStream, this.tmpBuffers);
    switch (tagNo)
    {
      case 4:
        return (Asn1Object) new BerOctetString((IEnumerable) this.BuildDerEncodableVector(lengthInputStream));
      case 8:
        return (Asn1Object) new DerExternal(this.BuildDerEncodableVector(lengthInputStream));
      case 16 /*0x10*/:
        return (Asn1Object) this.CreateDerSequence(lengthInputStream);
      case 17:
        return (Asn1Object) this.CreateDerSet(lengthInputStream);
      default:
        throw new IOException($"unknown tag {tagNo.ToString()} encountered");
    }
  }

  internal Asn1EncodableVector BuildEncodableVector()
  {
    Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(Array.Empty<Asn1Encodable>());
    Asn1Object asn1Object;
    while ((asn1Object = this.ReadObject()) != null)
      asn1EncodableVector.Add((Asn1Encodable) asn1Object);
    return asn1EncodableVector;
  }

  internal virtual Asn1EncodableVector BuildDerEncodableVector(DefiniteLengthInputStream dIn)
  {
    return new Asn1InputStream((Stream) dIn).BuildEncodableVector();
  }

  internal virtual DerSequence CreateDerSequence(DefiniteLengthInputStream dIn)
  {
    return DerSequence.FromVector(this.BuildDerEncodableVector(dIn));
  }

  internal virtual DerSet CreateDerSet(DefiniteLengthInputStream dIn)
  {
    return DerSet.FromVector(this.BuildDerEncodableVector(dIn), false);
  }

  public Asn1Object ReadObject()
  {
    int tag = this.ReadByte();
    if (tag <= 0)
    {
      if (tag == 0)
        throw new IOException("unexpected end-of-contents marker");
      return (Asn1Object) null;
    }
    int num = Asn1InputStream.ReadTagNumber(this.s, tag);
    bool flag = (tag & 32 /*0x20*/) != 0;
    int length = Asn1InputStream.ReadLength(this.s, this.limit);
    if (length < 0)
    {
      if (!flag)
        throw new IOException("indefinite length primitive encoding encountered");
      Asn1StreamParser parser = new Asn1StreamParser((Stream) new IndefiniteLengthInputStream(this.s, this.limit), this.limit);
      if ((tag & 64 /*0x40*/) != 0)
        return new BerApplicationSpecificParser(num, parser).ToAsn1Object();
      if ((tag & 128 /*0x80*/) != 0)
        return new BerTaggedObjectParser(true, num, parser).ToAsn1Object();
      switch (num)
      {
        case 4:
          return new BerOctetStringParser(parser).ToAsn1Object();
        case 8:
          return new DerExternalParser(parser).ToAsn1Object();
        case 16 /*0x10*/:
          return new BerSequenceParser(parser).ToAsn1Object();
        case 17:
          return new BerSetParser(parser).ToAsn1Object();
        default:
          throw new IOException("unknown BER object encountered");
      }
    }
    else
    {
      try
      {
        return this.BuildObject(tag, num, length);
      }
      catch (ArgumentException ex)
      {
        throw new Asn1Exception("corrupted stream detected", (Exception) ex);
      }
    }
  }

  internal static int ReadTagNumber(Stream s, int tag)
  {
    int num1 = tag & 31 /*0x1F*/;
    if (num1 == 31 /*0x1F*/)
    {
      int num2 = 0;
      int num3 = s.ReadByte();
      if ((num3 & (int) sbyte.MaxValue) == 0)
        throw new IOException("Corrupted stream - invalid high tag number found");
      for (; num3 >= 0 && (num3 & 128 /*0x80*/) != 0; num3 = s.ReadByte())
        num2 = (num2 | num3 & (int) sbyte.MaxValue) << 7;
      if (num3 < 0)
        throw new EndOfStreamException("EOF found inside tag value.");
      num1 = num2 | num3 & (int) sbyte.MaxValue;
    }
    return num1;
  }

  internal static int ReadLength(Stream s, int limit)
  {
    int num1 = s.ReadByte();
    if (num1 < 0)
      throw new EndOfStreamException("EOF found when length expected");
    if (num1 == 128 /*0x80*/)
      return -1;
    if (num1 > (int) sbyte.MaxValue)
    {
      int num2 = num1 & (int) sbyte.MaxValue;
      if (num2 > 4)
        throw new IOException("DER length more than 4 bytes: " + num2.ToString());
      num1 = 0;
      for (int index = 0; index < num2; ++index)
      {
        int num3 = s.ReadByte();
        if (num3 < 0)
          throw new EndOfStreamException("EOF found reading length");
        num1 = (num1 << 8) + num3;
      }
      if (num1 < 0)
        throw new IOException("Corrupted stream - negative length found");
      if (num1 >= limit)
        throw new IOException("Corrupted stream - out of bounds length found");
    }
    return num1;
  }

  internal static byte[] GetBuffer(DefiniteLengthInputStream defIn, byte[][] tmpBuffers)
  {
    int remaining = defIn.GetRemaining();
    if (remaining >= tmpBuffers.Length)
      return defIn.ToArray();
    byte[] buf = tmpBuffers[remaining] ?? (tmpBuffers[remaining] = new byte[remaining]);
    defIn.ReadAllIntoByteArray(buf);
    return buf;
  }

  internal static Asn1Object CreatePrimitiveDerObject(
    int tagNo,
    DefiniteLengthInputStream defIn,
    byte[][] tmpBuffers)
  {
    switch (tagNo)
    {
      case 1:
        return (Asn1Object) DerBoolean.FromOctetString(Asn1InputStream.GetBuffer(defIn, tmpBuffers));
      case 6:
        return (Asn1Object) DerObjectIdentifier.FromOctetString(Asn1InputStream.GetBuffer(defIn, tmpBuffers));
      case 10:
        return (Asn1Object) DerEnumerated.FromOctetString(Asn1InputStream.GetBuffer(defIn, tmpBuffers));
      default:
        byte[] array = defIn.ToArray();
        switch (tagNo - 2)
        {
          case 0:
            return (Asn1Object) new DerInteger(array);
          case 1:
            return (Asn1Object) DerBitString.FromAsn1Octets(array);
          case 2:
            return (Asn1Object) new DerOctetString(array);
          case 3:
            return (Asn1Object) DerNull.Instance;
          case 10:
            return (Asn1Object) new DerUtf8String(array);
          case 16 /*0x10*/:
            return (Asn1Object) new DerNumericString(array);
          case 17:
            return (Asn1Object) new DerPrintableString(array);
          case 18:
            return (Asn1Object) new DerT61String(array);
          case 19:
            return (Asn1Object) new DerVideotexString(array);
          case 20:
            return (Asn1Object) new DerIA5String(array);
          case 21:
            return (Asn1Object) new DerUtcTime(array);
          case 22:
            return (Asn1Object) new DerGeneralizedTime(array);
          case 23:
            return (Asn1Object) new DerGraphicString(array);
          case 24:
            return (Asn1Object) new DerVisibleString(array);
          case 25:
            return (Asn1Object) new DerGeneralString(array);
          case 26:
            return (Asn1Object) new DerUniversalString(array);
          case 28:
            return (Asn1Object) new DerBmpString(array);
          default:
            throw new IOException($"unknown tag {tagNo.ToString()} encountered");
        }
    }
  }
}
