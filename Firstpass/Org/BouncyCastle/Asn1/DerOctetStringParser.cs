// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerOctetStringParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
{
  private readonly DefiniteLengthInputStream stream;

  internal DerOctetStringParser(DefiniteLengthInputStream stream) => this.stream = stream;

  public Stream GetOctetStream() => (Stream) this.stream;

  public Asn1Object ToAsn1Object()
  {
    try
    {
      return (Asn1Object) new DerOctetString(this.stream.ToArray());
    }
    catch (IOException ex)
    {
      throw new InvalidOperationException("IOException converting stream to byte array: " + ex.Message, (Exception) ex);
    }
  }
}
