// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerGenerator : Asn1Generator
{
  private bool _tagged;
  private bool _isExplicit;
  private int _tagNo;

  protected BerGenerator(Stream outStream)
    : base(outStream)
  {
  }

  public BerGenerator(Stream outStream, int tagNo, bool isExplicit)
    : base(outStream)
  {
    this._tagged = true;
    this._isExplicit = isExplicit;
    this._tagNo = tagNo;
  }

  public override void AddObject(Asn1Encodable obj)
  {
    new BerOutputStream(this.Out).WriteObject(obj);
  }

  public override Stream GetRawOutputStream() => this.Out;

  public override void Close() => this.WriteBerEnd();

  private void WriteHdr(int tag)
  {
    this.Out.WriteByte((byte) tag);
    this.Out.WriteByte((byte) 128 /*0x80*/);
  }

  protected void WriteBerHeader(int tag)
  {
    if (this._tagged)
    {
      int tag1 = this._tagNo | 128 /*0x80*/;
      if (this._isExplicit)
      {
        this.WriteHdr(tag1 | 32 /*0x20*/);
        this.WriteHdr(tag);
      }
      else if ((tag & 32 /*0x20*/) != 0)
        this.WriteHdr(tag1 | 32 /*0x20*/);
      else
        this.WriteHdr(tag1);
    }
    else
      this.WriteHdr(tag);
  }

  protected void WriteBerBody(Stream contentStream) => Streams.PipeAll(contentStream, this.Out);

  protected void WriteBerEnd()
  {
    this.Out.WriteByte((byte) 0);
    this.Out.WriteByte((byte) 0);
    if (!this._tagged || !this._isExplicit)
      return;
    this.Out.WriteByte((byte) 0);
    this.Out.WriteByte((byte) 0);
  }
}
