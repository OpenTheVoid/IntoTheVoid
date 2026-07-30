// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Encoders.HexEncoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.Encoders;

public class HexEncoder : IEncoder
{
  protected readonly byte[] encodingTable = new byte[16 /*0x10*/]
  {
    (byte) 48 /*0x30*/,
    (byte) 49,
    (byte) 50,
    (byte) 51,
    (byte) 52,
    (byte) 53,
    (byte) 54,
    (byte) 55,
    (byte) 56,
    (byte) 57,
    (byte) 97,
    (byte) 98,
    (byte) 99,
    (byte) 100,
    (byte) 101,
    (byte) 102
  };
  protected readonly byte[] decodingTable = new byte[128 /*0x80*/];

  protected void InitialiseDecodingTable()
  {
    Arrays.Fill(this.decodingTable, byte.MaxValue);
    for (int index = 0; index < this.encodingTable.Length; ++index)
      this.decodingTable[(int) this.encodingTable[index]] = (byte) index;
    this.decodingTable[65] = this.decodingTable[97];
    this.decodingTable[66] = this.decodingTable[98];
    this.decodingTable[67] = this.decodingTable[99];
    this.decodingTable[68] = this.decodingTable[100];
    this.decodingTable[69] = this.decodingTable[101];
    this.decodingTable[70] = this.decodingTable[102];
  }

  public HexEncoder() => this.InitialiseDecodingTable();

  public int Encode(byte[] data, int off, int length, Stream outStream)
  {
    for (int index = off; index < off + length; ++index)
    {
      int num = (int) data[index];
      outStream.WriteByte(this.encodingTable[num >> 4]);
      outStream.WriteByte(this.encodingTable[num & 15]);
    }
    return length * 2;
  }

  private static bool Ignore(char c) => c == '\n' || c == '\r' || c == '\t' || c == ' ';

  public int Decode(byte[] data, int off, int length, Stream outStream)
  {
    int num1 = 0;
    int num2 = off + length;
    while (num2 > off && HexEncoder.Ignore((char) data[num2 - 1]))
      --num2;
    int index1 = off;
    while (index1 < num2)
    {
      while (index1 < num2 && HexEncoder.Ignore((char) data[index1]))
        ++index1;
      byte[] decodingTable1 = this.decodingTable;
      byte[] numArray1 = data;
      int index2 = index1;
      int index3 = index2 + 1;
      int index4 = (int) numArray1[index2];
      byte num3 = decodingTable1[index4];
      while (index3 < num2 && HexEncoder.Ignore((char) data[index3]))
        ++index3;
      byte[] decodingTable2 = this.decodingTable;
      byte[] numArray2 = data;
      int index5 = index3;
      index1 = index5 + 1;
      int index6 = (int) numArray2[index5];
      byte num4 = decodingTable2[index6];
      if (((int) num3 | (int) num4) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered in Hex data");
      outStream.WriteByte((byte) ((uint) num3 << 4 | (uint) num4));
      ++num1;
    }
    return num1;
  }

  public int DecodeString(string data, Stream outStream)
  {
    int num1 = 0;
    int length = data.Length;
    while (length > 0 && HexEncoder.Ignore(data[length - 1]))
      --length;
    int index1 = 0;
    while (index1 < length)
    {
      while (index1 < length && HexEncoder.Ignore(data[index1]))
        ++index1;
      byte[] decodingTable1 = this.decodingTable;
      string str1 = data;
      int index2 = index1;
      int index3 = index2 + 1;
      int index4 = (int) str1[index2];
      byte num2 = decodingTable1[index4];
      while (index3 < length && HexEncoder.Ignore(data[index3]))
        ++index3;
      byte[] decodingTable2 = this.decodingTable;
      string str2 = data;
      int index5 = index3;
      index1 = index5 + 1;
      int index6 = (int) str2[index5];
      byte num3 = decodingTable2[index6];
      if (((int) num2 | (int) num3) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered in Hex data");
      outStream.WriteByte((byte) ((uint) num2 << 4 | (uint) num3));
      ++num1;
    }
    return num1;
  }
}
