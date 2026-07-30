// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.DigestInputBuffer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

internal class DigestInputBuffer : MemoryStream
{
  internal void UpdateDigest(IDigest d)
  {
    this.WriteTo((Stream) new DigestInputBuffer.DigStream(d));
  }

  private class DigStream : BaseOutputStream
  {
    private readonly IDigest d;

    internal DigStream(IDigest d) => this.d = d;

    public override void WriteByte(byte b) => this.d.Update(b);

    public override void Write(byte[] buf, int off, int len) => this.d.BlockUpdate(buf, off, len);
  }
}
