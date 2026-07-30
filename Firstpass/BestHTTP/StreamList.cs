// Decompiled with JetBrains decompiler
// Type: BestHTTP.StreamList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

using BestHTTP.Extensions;

#nullable disable
namespace BestHTTP;

internal sealed class StreamList : Stream
{
  private Stream[] Streams;
  private int CurrentIdx;

  public StreamList(params Stream[] streams)
  {
    this.Streams = streams;
    this.CurrentIdx = 0;
  }

  public override bool CanRead
  {
    get => this.CurrentIdx < this.Streams.Length && this.Streams[this.CurrentIdx].CanRead;
  }

  public override bool CanSeek => false;

  public override bool CanWrite
  {
    get => this.CurrentIdx < this.Streams.Length && this.Streams[this.CurrentIdx].CanWrite;
  }

  public override void Flush()
  {
    if (this.CurrentIdx >= this.Streams.Length)
      return;
    for (int index = 0; index <= this.CurrentIdx; ++index)
      this.Streams[index].Flush();
  }

  public override long Length
  {
    get
    {
      if (this.CurrentIdx >= this.Streams.Length)
        return 0;
      long length = 0;
      for (int index = 0; index < this.Streams.Length; ++index)
        length += this.Streams[index].Length;
      return length;
    }
  }

  public override int Read(byte[] buffer, int offset, int count)
  {
    if (this.CurrentIdx >= this.Streams.Length)
      return -1;
    int num = this.Streams[this.CurrentIdx].Read(buffer, offset, count);
    while (num < count && this.CurrentIdx++ < this.Streams.Length)
      num += this.Streams[this.CurrentIdx].Read(buffer, offset + num, count - num);
    return num;
  }

  public override void Write(byte[] buffer, int offset, int count)
  {
    if (this.CurrentIdx >= this.Streams.Length)
      return;
    this.Streams[this.CurrentIdx].Write(buffer, offset, count);
  }

  public void Write(string str)
  {
    byte[] asciiBytes = str.GetASCIIBytes();
    this.Write(asciiBytes, 0, asciiBytes.Length);
  }

  protected override void Dispose(bool disposing)
  {
    for (int index = 0; index < this.Streams.Length; ++index)
    {
      try
      {
        this.Streams[index].Dispose();
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (StreamList), nameof (Dispose), ex);
      }
    }
  }

  public override long Position
  {
    get => throw new NotImplementedException("Position get");
    set => throw new NotImplementedException("Position set");
  }

  public override long Seek(long offset, SeekOrigin origin)
  {
    return this.CurrentIdx >= this.Streams.Length ? 0L : this.Streams[this.CurrentIdx].Seek(offset, origin);
  }

  public override void SetLength(long value)
  {
    throw new NotImplementedException(nameof (SetLength));
  }
}
