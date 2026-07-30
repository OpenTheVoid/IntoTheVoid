// Decompiled with JetBrains decompiler
// Type: BinaryExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.IO;

#nullable disable
public static class BinaryExtension
{
  private static readonly byte[] s_CachedBytes = new byte[256 /*0x0100*/];

  public static int Read7BitEncodedInt32(this BinaryReader binaryReader)
  {
    int num1 = 0;
    int num2 = 0;
    while (num2 < 35)
    {
      byte num3 = binaryReader.ReadByte();
      num1 |= ((int) num3 & (int) sbyte.MaxValue) << num2;
      num2 += 7;
      if (((int) num3 & 128 /*0x80*/) == 0)
        return num1;
    }
    throw new GameFrameworkException("7 bit encoded int is invalid.");
  }

  public static void Write7BitEncodedInt32(this BinaryWriter binaryWriter, int value)
  {
    uint num;
    for (num = (uint) value; num >= 128U /*0x80*/; num >>= 7)
      binaryWriter.Write((byte) (num | 128U /*0x80*/));
    binaryWriter.Write((byte) num);
  }

  public static uint Read7BitEncodedUInt32(this BinaryReader binaryReader)
  {
    return (uint) binaryReader.Read7BitEncodedInt32();
  }

  public static void Write7BitEncodedUInt32(this BinaryWriter binaryWriter, uint value)
  {
    binaryWriter.Write7BitEncodedInt32((int) value);
  }

  public static long Read7BitEncodedInt64(this BinaryReader binaryReader)
  {
    long num1 = 0;
    int num2 = 0;
    while (num2 < 70)
    {
      byte num3 = binaryReader.ReadByte();
      num1 |= ((long) num3 & (long) sbyte.MaxValue) << num2;
      num2 += 7;
      if (((int) num3 & 128 /*0x80*/) == 0)
        return num1;
    }
    throw new GameFrameworkException("7 bit encoded int is invalid.");
  }

  public static void Write7BitEncodedInt64(this BinaryWriter binaryWriter, long value)
  {
    ulong num;
    for (num = (ulong) value; num >= 128UL /*0x80*/; num >>= 7)
      binaryWriter.Write((byte) (num | 128UL /*0x80*/));
    binaryWriter.Write((byte) num);
  }

  public static ulong Read7BitEncodedUInt64(this BinaryReader binaryReader)
  {
    return (ulong) binaryReader.Read7BitEncodedInt64();
  }

  public static void Write7BitEncodedUInt64(this BinaryWriter binaryWriter, ulong value)
  {
    binaryWriter.Write7BitEncodedInt64((long) value);
  }

  public static string ReadEncryptedString(this BinaryReader binaryReader, byte[] encryptBytes)
  {
    byte length = binaryReader.ReadByte();
    if (length <= (byte) 0)
      return (string) null;
    if (length > byte.MaxValue)
      throw new GameFrameworkException("String is too long.");
    for (byte index = 0; (int) index < (int) length; ++index)
      BinaryExtension.s_CachedBytes[(int) index] = binaryReader.ReadByte();
    Utility.Encryption.GetSelfXorBytes(BinaryExtension.s_CachedBytes, 0, (int) length, encryptBytes);
    string str = Utility.Converter.GetString(BinaryExtension.s_CachedBytes, 0, (int) length);
    Array.Clear((Array) BinaryExtension.s_CachedBytes, 0, (int) length);
    return str;
  }

  public static void WriteEncryptedString(
    this BinaryWriter binaryWriter,
    string value,
    byte[] encryptBytes)
  {
    if (string.IsNullOrEmpty(value))
    {
      binaryWriter.Write((byte) 0);
    }
    else
    {
      int bytes = Utility.Converter.GetBytes(value, BinaryExtension.s_CachedBytes);
      if (bytes > (int) byte.MaxValue)
        throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("String '{0}' is too long.", value));
      Utility.Encryption.GetSelfXorBytes(BinaryExtension.s_CachedBytes, encryptBytes);
      binaryWriter.Write((byte) bytes);
      binaryWriter.Write(BinaryExtension.s_CachedBytes, 0, bytes);
    }
  }
}
