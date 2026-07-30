// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPRange
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP;

public sealed class HTTPRange
{
  public int FirstBytePos { get; private set; }

  public int LastBytePos { get; private set; }

  public int ContentLength { get; private set; }

  public bool IsValid { get; private set; }

  internal HTTPRange()
  {
    this.ContentLength = -1;
    this.IsValid = false;
  }

  internal HTTPRange(int contentLength)
  {
    this.ContentLength = contentLength;
    this.IsValid = false;
  }

  internal HTTPRange(int firstBytePosition, int lastBytePosition, int contentLength)
  {
    this.FirstBytePos = firstBytePosition;
    this.LastBytePos = lastBytePosition;
    this.ContentLength = contentLength;
    this.IsValid = this.FirstBytePos <= this.LastBytePos && this.ContentLength > this.LastBytePos;
  }

  public override string ToString()
  {
    return $"{this.FirstBytePos}-{this.LastBytePos}/{this.ContentLength} (valid: {this.IsValid})";
  }
}
