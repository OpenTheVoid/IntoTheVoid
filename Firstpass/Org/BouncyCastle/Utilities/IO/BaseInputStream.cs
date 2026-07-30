// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.BaseInputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public abstract class BaseInputStream : Stream
{
  private bool closed;

  public sealed override bool CanRead => !this.closed;

  public sealed override bool CanSeek => false;

  public sealed override bool CanWrite => false;

  public override void Close()
  {
    this.closed = true;
    base.Close();
  }

  public sealed override void Flush()
  {
  }

  public sealed override long Length => throw new NotSupportedException();

  public sealed override long Position
  {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public override int Read(byte[] buffer, int offset, int count)
  {
    int num1 = offset;
    try
    {
      int num2;
      for (int index = offset + count; num1 < index; buffer[num1++] = (byte) num2)
      {
        num2 = this.ReadByte();
        if (num2 == -1)
          break;
      }
    }
    catch (IOException ex)
    {
      if (num1 == offset)
        throw;
    }
    return num1 - offset;
  }

  public sealed override long Seek(long offset, SeekOrigin origin)
  {
    throw new NotSupportedException();
  }

  public sealed override void SetLength(long value) => throw new NotSupportedException();

  public sealed override void Write(byte[] buffer, int offset, int count)
  {
    throw new NotSupportedException();
  }
}
