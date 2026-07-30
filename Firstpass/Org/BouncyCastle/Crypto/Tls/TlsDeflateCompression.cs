// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.TlsDeflateCompression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.Zlib;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDeflateCompression : TlsCompression
{
  public const int LEVEL_NONE = 0;
  public const int LEVEL_FASTEST = 1;
  public const int LEVEL_SMALLEST = 9;
  public const int LEVEL_DEFAULT = -1;
  protected readonly ZStream zIn;
  protected readonly ZStream zOut;

  public TlsDeflateCompression()
    : this(-1)
  {
  }

  public TlsDeflateCompression(int level)
  {
    this.zIn = new ZStream();
    this.zIn.inflateInit();
    this.zOut = new ZStream();
    this.zOut.deflateInit(level);
  }

  public virtual Stream Compress(Stream output)
  {
    return (Stream) new TlsDeflateCompression.DeflateOutputStream(output, this.zOut, true);
  }

  public virtual Stream Decompress(Stream output)
  {
    return (Stream) new TlsDeflateCompression.DeflateOutputStream(output, this.zIn, false);
  }

  protected class DeflateOutputStream : ZOutputStream
  {
    public DeflateOutputStream(Stream output, ZStream z, bool compress)
      : base(output, z)
    {
      this.compress = compress;
      this.FlushMode = 2;
    }

    public override void Flush()
    {
    }
  }
}
