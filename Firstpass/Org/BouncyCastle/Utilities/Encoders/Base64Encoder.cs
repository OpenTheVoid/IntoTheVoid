// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Encoders.Base64Encoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.Encoders;

public class Base64Encoder : IEncoder
{
  protected readonly byte[] encodingTable = new byte[64 /*0x40*/]
  {
    (byte) 65,
    (byte) 66,
    (byte) 67,
    (byte) 68,
    (byte) 69,
    (byte) 70,
    (byte) 71,
    (byte) 72,
    (byte) 73,
    (byte) 74,
    (byte) 75,
    (byte) 76,
    (byte) 77,
    (byte) 78,
    (byte) 79,
    (byte) 80 /*0x50*/,
    (byte) 81,
    (byte) 82,
    (byte) 83,
    (byte) 84,
    (byte) 85,
    (byte) 86,
    (byte) 87,
    (byte) 88,
    (byte) 89,
    (byte) 90,
    (byte) 97,
    (byte) 98,
    (byte) 99,
    (byte) 100,
    (byte) 101,
    (byte) 102,
    (byte) 103,
    (byte) 104,
    (byte) 105,
    (byte) 106,
    (byte) 107,
    (byte) 108,
    (byte) 109,
    (byte) 110,
    (byte) 111,
    (byte) 112 /*0x70*/,
    (byte) 113,
    (byte) 114,
    (byte) 115,
    (byte) 116,
    (byte) 117,
    (byte) 118,
    (byte) 119,
    (byte) 120,
    (byte) 121,
    (byte) 122,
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
    (byte) 43,
    (byte) 47
  };
  protected byte padding = 61;
  protected readonly byte[] decodingTable = new byte[128 /*0x80*/];

  protected void InitialiseDecodingTable()
  {
    Arrays.Fill(this.decodingTable, byte.MaxValue);
    for (int index = 0; index < this.encodingTable.Length; ++index)
      this.decodingTable[(int) this.encodingTable[index]] = (byte) index;
  }

  public Base64Encoder() => this.InitialiseDecodingTable();

  public int Encode(byte[] data, int off, int length, Stream outStream)
  {
    int num1 = length % 3;
    int num2 = length - num1;
    for (int index = off; index < off + num2; index += 3)
    {
      int num3 = (int) data[index] & (int) byte.MaxValue;
      int num4 = (int) data[index + 1] & (int) byte.MaxValue;
      int num5 = (int) data[index + 2] & (int) byte.MaxValue;
      outStream.WriteByte(this.encodingTable[num3 >>> 2 & 63 /*0x3F*/]);
      outStream.WriteByte(this.encodingTable[(num3 << 4 | num4 >>> 4) & 63 /*0x3F*/]);
      outStream.WriteByte(this.encodingTable[(num4 << 2 | num5 >>> 6) & 63 /*0x3F*/]);
      outStream.WriteByte(this.encodingTable[num5 & 63 /*0x3F*/]);
    }
    switch (num1)
    {
      case 1:
        int num6 = (int) data[off + num2] & (int) byte.MaxValue;
        int index1 = num6 >> 2 & 63 /*0x3F*/;
        int index2 = num6 << 4 & 63 /*0x3F*/;
        outStream.WriteByte(this.encodingTable[index1]);
        outStream.WriteByte(this.encodingTable[index2]);
        outStream.WriteByte(this.padding);
        outStream.WriteByte(this.padding);
        break;
      case 2:
        int num7 = (int) data[off + num2] & (int) byte.MaxValue;
        int num8 = (int) data[off + num2 + 1] & (int) byte.MaxValue;
        int index3 = num7 >> 2 & 63 /*0x3F*/;
        int index4 = (num7 << 4 | num8 >> 4) & 63 /*0x3F*/;
        int index5 = num8 << 2 & 63 /*0x3F*/;
        outStream.WriteByte(this.encodingTable[index3]);
        outStream.WriteByte(this.encodingTable[index4]);
        outStream.WriteByte(this.encodingTable[index5]);
        outStream.WriteByte(this.padding);
        break;
    }
    return num2 / 3 * 4 + (num1 == 0 ? 0 : 4);
  }

  private bool ignore(char c) => c == '\n' || c == '\r' || c == '\t' || c == ' ';

  public int Decode(byte[] data, int off, int length, Stream outStream)
  {
    int num1 = 0;
    int num2 = off + length;
    while (num2 > off && this.ignore((char) data[num2 - 1]))
      --num2;
    int i1 = off;
    int finish = num2 - 4;
    int i2;
    for (int index1 = this.nextI(data, i1, finish); index1 < finish; index1 = this.nextI(data, i2, finish))
    {
      byte[] decodingTable1 = this.decodingTable;
      byte[] numArray1 = data;
      int index2 = index1;
      int i3 = index2 + 1;
      int index3 = (int) numArray1[index2];
      byte num3 = decodingTable1[index3];
      int num4 = this.nextI(data, i3, finish);
      byte[] decodingTable2 = this.decodingTable;
      byte[] numArray2 = data;
      int index4 = num4;
      int i4 = index4 + 1;
      int index5 = (int) numArray2[index4];
      byte num5 = decodingTable2[index5];
      int num6 = this.nextI(data, i4, finish);
      byte[] decodingTable3 = this.decodingTable;
      byte[] numArray3 = data;
      int index6 = num6;
      int i5 = index6 + 1;
      int index7 = (int) numArray3[index6];
      byte num7 = decodingTable3[index7];
      int num8 = this.nextI(data, i5, finish);
      byte[] decodingTable4 = this.decodingTable;
      byte[] numArray4 = data;
      int index8 = num8;
      i2 = index8 + 1;
      int index9 = (int) numArray4[index8];
      byte num9 = decodingTable4[index9];
      if (((int) num3 | (int) num5 | (int) num7 | (int) num9) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered in base64 data");
      outStream.WriteByte((byte) ((int) num3 << 2 | (int) num5 >> 4));
      outStream.WriteByte((byte) ((int) num5 << 4 | (int) num7 >> 2));
      outStream.WriteByte((byte) ((uint) num7 << 6 | (uint) num9));
      num1 += 3;
    }
    return num1 + this.decodeLastBlock(outStream, (char) data[num2 - 4], (char) data[num2 - 3], (char) data[num2 - 2], (char) data[num2 - 1]);
  }

  private int nextI(byte[] data, int i, int finish)
  {
    while (i < finish && this.ignore((char) data[i]))
      ++i;
    return i;
  }

  public int DecodeString(string data, Stream outStream)
  {
    int num1 = 0;
    int length = data.Length;
    while (length > 0 && this.ignore(data[length - 1]))
      --length;
    int i1 = 0;
    int finish = length - 4;
    int i2;
    for (int index1 = this.nextI(data, i1, finish); index1 < finish; index1 = this.nextI(data, i2, finish))
    {
      byte[] decodingTable1 = this.decodingTable;
      string str1 = data;
      int index2 = index1;
      int i3 = index2 + 1;
      int index3 = (int) str1[index2];
      byte num2 = decodingTable1[index3];
      int num3 = this.nextI(data, i3, finish);
      byte[] decodingTable2 = this.decodingTable;
      string str2 = data;
      int index4 = num3;
      int i4 = index4 + 1;
      int index5 = (int) str2[index4];
      byte num4 = decodingTable2[index5];
      int num5 = this.nextI(data, i4, finish);
      byte[] decodingTable3 = this.decodingTable;
      string str3 = data;
      int index6 = num5;
      int i5 = index6 + 1;
      int index7 = (int) str3[index6];
      byte num6 = decodingTable3[index7];
      int num7 = this.nextI(data, i5, finish);
      byte[] decodingTable4 = this.decodingTable;
      string str4 = data;
      int index8 = num7;
      i2 = index8 + 1;
      int index9 = (int) str4[index8];
      byte num8 = decodingTable4[index9];
      if (((int) num2 | (int) num4 | (int) num6 | (int) num8) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered in base64 data");
      outStream.WriteByte((byte) ((int) num2 << 2 | (int) num4 >> 4));
      outStream.WriteByte((byte) ((int) num4 << 4 | (int) num6 >> 2));
      outStream.WriteByte((byte) ((uint) num6 << 6 | (uint) num8));
      num1 += 3;
    }
    return num1 + this.decodeLastBlock(outStream, data[length - 4], data[length - 3], data[length - 2], data[length - 1]);
  }

  private int decodeLastBlock(Stream outStream, char c1, char c2, char c3, char c4)
  {
    if ((int) c3 == (int) this.padding)
    {
      byte num1 = this.decodingTable[(int) c1];
      byte num2 = this.decodingTable[(int) c2];
      if (((int) num1 | (int) num2) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered at end of base64 data");
      outStream.WriteByte((byte) ((int) num1 << 2 | (int) num2 >> 4));
      return 1;
    }
    if ((int) c4 == (int) this.padding)
    {
      byte num3 = this.decodingTable[(int) c1];
      byte num4 = this.decodingTable[(int) c2];
      byte num5 = this.decodingTable[(int) c3];
      if (((int) num3 | (int) num4 | (int) num5) >= 128 /*0x80*/)
        throw new IOException("invalid characters encountered at end of base64 data");
      outStream.WriteByte((byte) ((int) num3 << 2 | (int) num4 >> 4));
      outStream.WriteByte((byte) ((int) num4 << 4 | (int) num5 >> 2));
      return 2;
    }
    byte num6 = this.decodingTable[(int) c1];
    byte num7 = this.decodingTable[(int) c2];
    byte num8 = this.decodingTable[(int) c3];
    byte num9 = this.decodingTable[(int) c4];
    if (((int) num6 | (int) num7 | (int) num8 | (int) num9) >= 128 /*0x80*/)
      throw new IOException("invalid characters encountered at end of base64 data");
    outStream.WriteByte((byte) ((int) num6 << 2 | (int) num7 >> 4));
    outStream.WriteByte((byte) ((int) num7 << 4 | (int) num8 >> 2));
    outStream.WriteByte((byte) ((uint) num8 << 6 | (uint) num9));
    return 3;
  }

  private int nextI(string data, int i, int finish)
  {
    while (i < finish && this.ignore(data[i]))
      ++i;
    return i;
  }
}
