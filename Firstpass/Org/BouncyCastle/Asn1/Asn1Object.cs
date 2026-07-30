// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1Object
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Object : Asn1Encodable
{
  public static Asn1Object FromByteArray(byte[] data)
  {
    try
    {
      MemoryStream inputStream = new MemoryStream(data, false);
      Asn1Object asn1Object = new Asn1InputStream((Stream) inputStream, data.Length).ReadObject();
      if (inputStream.Position != inputStream.Length)
        throw new IOException("extra data found after object");
      return asn1Object;
    }
    catch (InvalidCastException ex)
    {
      throw new IOException("cannot recognise object in byte array");
    }
  }

  public static Asn1Object FromStream(Stream inStr)
  {
    try
    {
      return new Asn1InputStream(inStr).ReadObject();
    }
    catch (InvalidCastException ex)
    {
      throw new IOException("cannot recognise object in stream");
    }
  }

  public sealed override Asn1Object ToAsn1Object() => this;

  internal abstract void Encode(DerOutputStream derOut);

  protected abstract bool Asn1Equals(Asn1Object asn1Object);

  protected abstract int Asn1GetHashCode();

  internal bool CallAsn1Equals(Asn1Object obj) => this.Asn1Equals(obj);

  internal int CallAsn1GetHashCode() => this.Asn1GetHashCode();
}
