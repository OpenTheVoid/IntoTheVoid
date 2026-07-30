// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.LimitedInputStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

internal abstract class LimitedInputStream : BaseInputStream
{
  protected readonly Stream _in;
  private int _limit;

  internal LimitedInputStream(Stream inStream, int limit)
  {
    this._in = inStream;
    this._limit = limit;
  }

  internal virtual int GetRemaining() => this._limit;

  protected virtual void SetParentEofDetect(bool on)
  {
    if (!(this._in is IndefiniteLengthInputStream))
      return;
    ((IndefiniteLengthInputStream) this._in).SetEofOn00(on);
  }
}
