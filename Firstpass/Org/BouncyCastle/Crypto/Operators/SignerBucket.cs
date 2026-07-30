// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Operators.SignerBucket
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Operators;

internal class SignerBucket : Stream
{
  protected readonly ISigner signer;

  public SignerBucket(ISigner signer) => this.signer = signer;

  public override int Read(byte[] buffer, int offset, int count)
  {
    throw new NotImplementedException();
  }

  public override int ReadByte() => throw new NotImplementedException();

  public override void Write(byte[] buffer, int offset, int count)
  {
    if (count <= 0)
      return;
    this.signer.BlockUpdate(buffer, offset, count);
  }

  public override void WriteByte(byte b) => this.signer.Update(b);

  public override bool CanRead => false;

  public override bool CanWrite => true;

  public override bool CanSeek => false;

  public override long Length => 0;

  public override long Position
  {
    get => throw new NotImplementedException();
    set => throw new NotImplementedException();
  }

  public override void Flush()
  {
  }

  public override long Seek(long offset, SeekOrigin origin) => throw new NotImplementedException();

  public override void SetLength(long length) => throw new NotImplementedException();
}
