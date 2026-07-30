// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.ByteQueue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class ByteQueue
{
  private const int DefaultCapacity = 1024 /*0x0400*/;
  private byte[] databuf;
  private int skipped;
  private int available;

  public static int NextTwoPow(int i)
  {
    i |= i >> 1;
    i |= i >> 2;
    i |= i >> 4;
    i |= i >> 8;
    i |= i >> 16 /*0x10*/;
    return i + 1;
  }

  public ByteQueue()
    : this(1024 /*0x0400*/)
  {
  }

  public ByteQueue(int capacity) => this.databuf = new byte[capacity];

  public void Read(byte[] buf, int offset, int len, int skip)
  {
    if (buf.Length - offset < len)
      throw new ArgumentException($"Buffer size of {buf.Length.ToString()} is too small for a read of {len.ToString()} bytes");
    if (this.available - skip < len)
      throw new InvalidOperationException("Not enough data to read");
    Array.Copy((Array) this.databuf, this.skipped + skip, (Array) buf, offset, len);
  }

  public void AddData(byte[] data, int offset, int len)
  {
    if (this.skipped + this.available + len > this.databuf.Length)
    {
      int length = ByteQueue.NextTwoPow(this.available + len);
      if (length > this.databuf.Length)
      {
        byte[] destinationArray = new byte[length];
        Array.Copy((Array) this.databuf, this.skipped, (Array) destinationArray, 0, this.available);
        this.databuf = destinationArray;
      }
      else
        Array.Copy((Array) this.databuf, this.skipped, (Array) this.databuf, 0, this.available);
      this.skipped = 0;
    }
    Array.Copy((Array) data, offset, (Array) this.databuf, this.skipped + this.available, len);
    this.available += len;
  }

  public void RemoveData(int i)
  {
    if (i > this.available)
      throw new InvalidOperationException($"Cannot remove {i.ToString()} bytes, only got {this.available.ToString()}");
    this.available -= i;
    this.skipped += i;
  }

  public void RemoveData(byte[] buf, int off, int len, int skip)
  {
    this.Read(buf, off, len, skip);
    this.RemoveData(skip + len);
  }

  public byte[] RemoveData(int len, int skip)
  {
    byte[] buf = new byte[len];
    this.RemoveData(buf, 0, len, skip);
    return buf;
  }

  public int Available => this.available;
}
