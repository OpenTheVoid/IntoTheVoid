// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerOctetStringParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Org.BouncyCastle.Utilities.IO;
using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
{
  private readonly Asn1StreamParser _parser;

  internal BerOctetStringParser(Asn1StreamParser parser) => this._parser = parser;

  public Stream GetOctetStream() => (Stream) new ConstructedOctetStream(this._parser);

  public Asn1Object ToAsn1Object()
  {
    try
    {
      return (Asn1Object) new BerOctetString(Streams.ReadAll(this.GetOctetStream()));
    }
    catch (IOException ex)
    {
      throw new Asn1ParsingException("IOException converting stream to byte array: " + ex.Message, (Exception) ex);
    }
  }
}
