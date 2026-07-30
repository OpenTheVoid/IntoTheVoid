// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.SignerInputBuffer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

internal class SignerInputBuffer : MemoryStream
{
  internal void UpdateSigner(ISigner s)
  {
    this.WriteTo((Stream) new SignerInputBuffer.SigStream(s));
  }

  private class SigStream : BaseOutputStream
  {
    private readonly ISigner s;

    internal SigStream(ISigner s) => this.s = s;

    public override void WriteByte(byte b) => this.s.Update(b);

    public override void Write(byte[] buf, int off, int len) => this.s.BlockUpdate(buf, off, len);
  }
}
