// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.BerSetGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class BerSetGenerator : BerGenerator
{
  public BerSetGenerator(Stream outStream)
    : base(outStream)
  {
    this.WriteBerHeader(49);
  }

  public BerSetGenerator(Stream outStream, int tagNo, bool isExplicit)
    : base(outStream, tagNo, isExplicit)
  {
    this.WriteBerHeader(49);
  }
}
