// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.BaseOutputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public abstract class BaseOutputStream : Stream
{
  private bool closed;

  public sealed override bool CanRead => false;

  public sealed override bool CanSeek => false;

  public sealed override bool CanWrite => !this.closed;

  public override void Close()
  {
    this.closed = true;
    base.Close();
  }

  public override void Flush()
  {
  }

  public sealed override long Length => throw new NotSupportedException();

  public sealed override long Position
  {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public sealed override int Read(byte[] buffer, int offset, int count)
  {
    throw new NotSupportedException();
  }

  public sealed override long Seek(long offset, SeekOrigin origin)
  {
    throw new NotSupportedException();
  }

  public sealed override void SetLength(long value) => throw new NotSupportedException();

  public override void Write(byte[] buffer, int offset, int count)
  {
    int num = offset + count;
    for (int index = offset; index < num; ++index)
      this.WriteByte(buffer[index]);
  }

  public virtual void Write(params byte[] buffer) => this.Write(buffer, 0, buffer.Length);
}
