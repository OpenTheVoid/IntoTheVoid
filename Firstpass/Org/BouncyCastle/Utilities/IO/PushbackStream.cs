// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.PushbackStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO;

public class PushbackStream(Stream s) : FilterStream(s)
{
  private int buf = -1;

  public override int ReadByte()
  {
    if (this.buf == -1)
      return base.ReadByte();
    int buf = this.buf;
    this.buf = -1;
    return buf;
  }

  public override int Read(byte[] buffer, int offset, int count)
  {
    if (this.buf == -1 || count <= 0)
      return base.Read(buffer, offset, count);
    buffer[offset] = (byte) this.buf;
    this.buf = -1;
    return 1;
  }

  public virtual void Unread(int b)
  {
    if (this.buf != -1)
      throw new InvalidOperationException("Can only push back one byte");
    this.buf = b & (int) byte.MaxValue;
  }
}
