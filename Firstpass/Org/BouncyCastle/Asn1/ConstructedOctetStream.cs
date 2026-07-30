// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.ConstructedOctetStream
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

internal class ConstructedOctetStream : BaseInputStream
{
  private readonly Asn1StreamParser _parser;
  private bool _first = true;
  private Stream _currentStream;

  internal ConstructedOctetStream(Asn1StreamParser parser) => this._parser = parser;

  public override int Read(byte[] buffer, int offset, int count)
  {
    if (this._currentStream == null)
    {
      if (!this._first)
        return 0;
      Asn1OctetStringParser octetStringParser = (Asn1OctetStringParser) this._parser.ReadObject();
      if (octetStringParser == null)
        return 0;
      this._first = false;
      this._currentStream = octetStringParser.GetOctetStream();
    }
    int num1 = 0;
    while (true)
    {
      do
      {
        int num2 = this._currentStream.Read(buffer, offset + num1, count - num1);
        if (num2 > 0)
          num1 += num2;
        else
          goto label_10;
      }
      while (num1 != count);
      break;
label_10:
      Asn1OctetStringParser octetStringParser = (Asn1OctetStringParser) this._parser.ReadObject();
      if (octetStringParser != null)
        this._currentStream = octetStringParser.GetOctetStream();
      else
        goto label_11;
    }
    return num1;
label_11:
    this._currentStream = (Stream) null;
    return num1;
  }

  public override int ReadByte()
  {
    if (this._currentStream == null)
    {
      if (!this._first)
        return 0;
      Asn1OctetStringParser octetStringParser = (Asn1OctetStringParser) this._parser.ReadObject();
      if (octetStringParser == null)
        return 0;
      this._first = false;
      this._currentStream = octetStringParser.GetOctetStream();
    }
    int num;
    while (true)
    {
      num = this._currentStream.ReadByte();
      if (num < 0)
      {
        Asn1OctetStringParser octetStringParser = (Asn1OctetStringParser) this._parser.ReadObject();
        if (octetStringParser != null)
          this._currentStream = octetStringParser.GetOctetStream();
        else
          goto label_9;
      }
      else
        break;
    }
    return num;
label_9:
    this._currentStream = (Stream) null;
    return -1;
  }
}
