// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerSequenceParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerSequenceParser : Asn1SequenceParser, IAsn1Convertible
{
  private readonly Asn1StreamParser _parser;

  internal BerSequenceParser(Asn1StreamParser parser) => this._parser = parser;

  public IAsn1Convertible ReadObject() => this._parser.ReadObject();

  public Asn1Object ToAsn1Object() => (Asn1Object) new BerSequence(this._parser.ReadVector());
}
