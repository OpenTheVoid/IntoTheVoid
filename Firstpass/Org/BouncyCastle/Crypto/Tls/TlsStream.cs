// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsStream : Stream
{
  private readonly TlsProtocol handler;

  internal TlsStream(TlsProtocol handler) => this.handler = handler;

  public override bool CanRead => !this.handler.IsClosed;

  public override bool CanSeek => false;

  public override bool CanWrite => !this.handler.IsClosed;

  public override void Close()
  {
    this.handler.Close();
    base.Close();
  }

  public override void Flush() => this.handler.Flush();

  public override long Length => throw new NotSupportedException();

  public override long Position
  {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public override int Read(byte[] buf, int off, int len)
  {
    return this.handler.ReadApplicationData(buf, off, len);
  }

  public override int ReadByte()
  {
    byte[] buffer = new byte[1];
    return this.Read(buffer, 0, 1) <= 0 ? -1 : (int) buffer[0];
  }

  public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

  public override void SetLength(long value) => throw new NotSupportedException();

  public override void Write(byte[] buf, int off, int len) => this.handler.WriteData(buf, off, len);

  public override void WriteByte(byte b)
  {
    this.handler.WriteData(new byte[1]{ b }, 0, 1);
  }
}
