// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerApplicationSpecificParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerApplicationSpecificParser : IAsn1ApplicationSpecificParser, IAsn1Convertible
{
  private readonly int tag;
  private readonly Asn1StreamParser parser;

  internal BerApplicationSpecificParser(int tag, Asn1StreamParser parser)
  {
    this.tag = tag;
    this.parser = parser;
  }

  public IAsn1Convertible ReadObject() => this.parser.ReadObject();

  public Asn1Object ToAsn1Object()
  {
    return (Asn1Object) new BerApplicationSpecific(this.tag, this.parser.ReadVector());
  }
}
