// Decompiled with JetBrains decompiler
// Type: ByteArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
public class ByteArray
{
  private List<byte> bytes;
  private static byte[] int32Cache = new byte[4];
  private static byte[] int16Catch = new byte[2];
  private static byte[] b = new byte[8];

  public List<byte> Bytes
  {
    get
    {
      if (this.bytes == null)
        this.bytes = new List<byte>();
      return this.bytes;
    }
    set => this.bytes = value;
  }

  public void Add(byte[] buffer)
  {
    for (int index = 0; index < buffer.Length; ++index)
      this.Bytes.Add(buffer[index]);
  }

  public int Length => this.Bytes.Count;

  public void clear()
  {
    this.Postion = 0;
    this.Bytes.Clear();
  }

  public int Postion { get; set; }

  public byte[] Buffer => this.Bytes.ToArray();

  public bool ReadBoolean()
  {
    int num = (int) this.Bytes[this.Postion];
    ++this.Postion;
    return num != 0;
  }

  public byte ReadByte()
  {
    int num = (int) this.Bytes[this.Postion];
    ++this.Postion;
    return (byte) num;
  }

  public byte[] ReadBytes(int len)
  {
    byte[] numArray = new byte[len];
    for (int index = 0; index < len; ++index)
      numArray[index] = this.Bytes[index + this.Postion];
    this.Postion += len;
    return numArray;
  }

  public void WriteInt(int value)
  {
    this.Bytes.Add((byte) (value >> 24));
    this.Bytes.Add((byte) (value >> 16 /*0x10*/));
    this.Bytes.Add((byte) (value >> 8));
    this.Bytes.Add((byte) value);
  }

  public void WriteShort(int value)
  {
    short num = (short) value;
    this.Bytes.Add((byte) ((uint) num >> 8));
    this.Bytes.Add((byte) num);
  }

  public void WriteInt8(int value) => this.Bytes.Add((byte) value);

  public int ReadUInt()
  {
    int num = (int) this.Bytes[3 + this.Postion] | (int) this.Bytes[2 + this.Postion] << 8 | (int) this.Bytes[1 + this.Postion] << 16 /*0x10*/ | (int) this.Bytes[this.Postion] << 24;
    this.Postion += 4;
    return num;
  }

  public int ReadUShort()
  {
    int num = (int) this.Bytes[1 + this.Postion] | (int) this.Bytes[this.Postion] << 8;
    this.Postion += 2;
    return num;
  }

  public int ReadInt32()
  {
    ByteArray.int32Cache[3] = this.Bytes[this.Postion];
    ByteArray.int32Cache[2] = this.Bytes[this.Postion + 1];
    ByteArray.int32Cache[1] = this.Bytes[this.Postion + 2];
    ByteArray.int32Cache[0] = this.Bytes[this.Postion + 3];
    int int32 = BitConverter.ToInt32(ByteArray.int32Cache, 0);
    this.Postion += 4;
    return int32;
  }

  public int ReadInt16()
  {
    ByteArray.int16Catch[1] = this.Bytes[this.Postion];
    ByteArray.int16Catch[0] = this.Bytes[this.Postion + 1];
    int int16 = (int) BitConverter.ToInt16(ByteArray.int16Catch, 0);
    this.Postion += 2;
    return int16;
  }

  public int ReadInt8()
  {
    int num = (int) this.Bytes[this.Postion];
    ++this.Postion;
    return num;
  }

  public double ReadDouble()
  {
    for (int index = 0; index < 8; ++index)
      ByteArray.b[7 - index] = this.Bytes[index + this.Postion];
    this.Postion += 8;
    return BitConverter.ToDouble(ByteArray.b, 0);
  }

  public string ReadUTFBytes(uint length)
  {
    if (length == 0U)
      return string.Empty;
    byte[] bytes = new byte[(int) length];
    for (int index = 0; (long) index < (long) length; ++index)
      bytes[index] = this.Bytes[index + this.Postion];
    this.Postion += (int) length;
    return Encoding.UTF8.GetString(bytes);
  }

  public void WriteALLBytes(byte[] bs) => this.Bytes.AddRange((IEnumerable<byte>) bs);

  public void WriteBoolean(bool value) => this.Bytes.Add(value ? (byte) 1 : (byte) 0);

  public void WriteByte(byte value) => this.Bytes.Add(value);

  public void WriteDouble(double v)
  {
    byte[] bytes = BitConverter.GetBytes(v);
    for (int index = 0; index < 8; ++index)
      ByteArray.b[7 - index] = bytes[index];
    this.Bytes.AddRange((IEnumerable<byte>) ByteArray.b);
  }

  public void WriteString(string content)
  {
    if (content == null)
      content = "";
    byte[] bytes = Encoding.UTF8.GetBytes(content);
    this.WriteShort(bytes.Length);
    this.WriteALLBytes(bytes);
  }
}
