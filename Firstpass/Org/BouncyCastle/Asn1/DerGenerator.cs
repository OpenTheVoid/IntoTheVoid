// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class DerGenerator : Asn1Generator
{
  private bool _tagged;
  private bool _isExplicit;
  private int _tagNo;

  protected DerGenerator(Stream outStream)
    : base(outStream)
  {
  }

  protected DerGenerator(Stream outStream, int tagNo, bool isExplicit)
    : base(outStream)
  {
    this._tagged = true;
    this._isExplicit = isExplicit;
    this._tagNo = tagNo;
  }

  private static void WriteLength(Stream outStr, int length)
  {
    if (length > (int) sbyte.MaxValue)
    {
      int num1 = 1;
      int num2 = length;
      while ((num2 >>= 8) != 0)
        ++num1;
      outStr.WriteByte((byte) (num1 | 128 /*0x80*/));
      for (int index = (num1 - 1) * 8; index >= 0; index -= 8)
        outStr.WriteByte((byte) (length >> index));
    }
    else
      outStr.WriteByte((byte) length);
  }

  internal static void WriteDerEncoded(Stream outStream, int tag, byte[] bytes)
  {
    outStream.WriteByte((byte) tag);
    DerGenerator.WriteLength(outStream, bytes.Length);
    outStream.Write(bytes, 0, bytes.Length);
  }

  internal void WriteDerEncoded(int tag, byte[] bytes)
  {
    if (this._tagged)
    {
      int tag1 = this._tagNo | 128 /*0x80*/;
      if (this._isExplicit)
      {
        int tag2 = this._tagNo | 32 /*0x20*/ | 128 /*0x80*/;
        MemoryStream outStream = new MemoryStream();
        DerGenerator.WriteDerEncoded((Stream) outStream, tag, bytes);
        DerGenerator.WriteDerEncoded(this.Out, tag2, outStream.ToArray());
      }
      else
      {
        if ((tag & 32 /*0x20*/) != 0)
          tag1 |= 32 /*0x20*/;
        DerGenerator.WriteDerEncoded(this.Out, tag1, bytes);
      }
    }
    else
      DerGenerator.WriteDerEncoded(this.Out, tag, bytes);
  }

  internal static void WriteDerEncoded(Stream outStr, int tag, Stream inStr)
  {
    DerGenerator.WriteDerEncoded(outStr, tag, Streams.ReadAll(inStr));
  }
}
