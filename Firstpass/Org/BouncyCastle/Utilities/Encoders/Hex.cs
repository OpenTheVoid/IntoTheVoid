// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Encoders.Hex
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.Encoders;

public sealed class Hex
{
  private static readonly IEncoder encoder = (IEncoder) new HexEncoder();

  private Hex()
  {
  }

  public static string ToHexString(byte[] data) => Hex.ToHexString(data, 0, data.Length);

  public static string ToHexString(byte[] data, int off, int length)
  {
    return Strings.FromAsciiByteArray(Hex.Encode(data, off, length));
  }

  public static byte[] Encode(byte[] data) => Hex.Encode(data, 0, data.Length);

  public static byte[] Encode(byte[] data, int off, int length)
  {
    MemoryStream outStream = new MemoryStream(length * 2);
    Hex.encoder.Encode(data, off, length, (Stream) outStream);
    return outStream.ToArray();
  }

  public static int Encode(byte[] data, Stream outStream)
  {
    return Hex.encoder.Encode(data, 0, data.Length, outStream);
  }

  public static int Encode(byte[] data, int off, int length, Stream outStream)
  {
    return Hex.encoder.Encode(data, off, length, outStream);
  }

  public static byte[] Decode(byte[] data)
  {
    MemoryStream outStream = new MemoryStream((data.Length + 1) / 2);
    Hex.encoder.Decode(data, 0, data.Length, (Stream) outStream);
    return outStream.ToArray();
  }

  public static byte[] Decode(string data)
  {
    MemoryStream outStream = new MemoryStream((data.Length + 1) / 2);
    Hex.encoder.DecodeString(data, (Stream) outStream);
    return outStream.ToArray();
  }

  public static int Decode(string data, Stream outStream)
  {
    return Hex.encoder.DecodeString(data, outStream);
  }
}
