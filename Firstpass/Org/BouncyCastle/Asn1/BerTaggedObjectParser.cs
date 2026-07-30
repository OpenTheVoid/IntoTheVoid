// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerTaggedObjectParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerTaggedObjectParser : Asn1TaggedObjectParser, IAsn1Convertible
{
  private bool _constructed;
  private int _tagNumber;
  private Asn1StreamParser _parser;

  [Obsolete]
  internal BerTaggedObjectParser(int baseTag, int tagNumber, Stream contentStream)
    : this((baseTag & 32 /*0x20*/) != 0, tagNumber, new Asn1StreamParser(contentStream))
  {
  }

  internal BerTaggedObjectParser(bool constructed, int tagNumber, Asn1StreamParser parser)
  {
    this._constructed = constructed;
    this._tagNumber = tagNumber;
    this._parser = parser;
  }

  public bool IsConstructed => this._constructed;

  public int TagNo => this._tagNumber;

  public IAsn1Convertible GetObjectParser(int tag, bool isExplicit)
  {
    if (!isExplicit)
      return this._parser.ReadImplicit(this._constructed, tag);
    if (!this._constructed)
      throw new IOException("Explicit tags must be constructed (see X.690 8.14.2)");
    return this._parser.ReadObject();
  }

  public Asn1Object ToAsn1Object()
  {
    try
    {
      return this._parser.ReadTaggedObject(this._constructed, this._tagNumber);
    }
    catch (IOException ex)
    {
      throw new Asn1ParsingException(ex.Message);
    }
  }
}
