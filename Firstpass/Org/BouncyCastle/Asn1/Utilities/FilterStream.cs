// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Utilities.FilterStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1.Utilities;

public class FilterStream : Stream
{
  protected readonly Stream s;

  public FilterStream(Stream s) => this.s = s;

  public override bool CanRead => this.s.CanRead;

  public override bool CanSeek => this.s.CanSeek;

  public override bool CanWrite => this.s.CanWrite;

  public override long Length => this.s.Length;

  public override long Position
  {
    get => this.s.Position;
    set => this.s.Position = value;
  }

  public override void Close()
  {
    Platform.Dispose(this.s);
    base.Close();
  }

  public override void Flush() => this.s.Flush();

  public override long Seek(long offset, SeekOrigin origin) => this.s.Seek(offset, origin);

  public override void SetLength(long value) => this.s.SetLength(value);

  public override int Read(byte[] buffer, int offset, int count)
  {
    return this.s.Read(buffer, offset, count);
  }

  public override int ReadByte() => this.s.ReadByte();

  public override void Write(byte[] buffer, int offset, int count)
  {
    this.s.Write(buffer, offset, count);
  }

  public override void WriteByte(byte value) => this.s.WriteByte(value);
}
