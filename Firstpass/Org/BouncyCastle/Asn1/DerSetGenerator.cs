// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.DerSetGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class DerSetGenerator : DerGenerator
{
  private readonly MemoryStream _bOut = new MemoryStream();

  public DerSetGenerator(Stream outStream)
    : base(outStream)
  {
  }

  public DerSetGenerator(Stream outStream, int tagNo, bool isExplicit)
    : base(outStream, tagNo, isExplicit)
  {
  }

  public override void AddObject(Asn1Encodable obj)
  {
    new DerOutputStream((Stream) this._bOut).WriteObject(obj);
  }

  public override Stream GetRawOutputStream() => (Stream) this._bOut;

  public override void Close() => this.WriteDerEncoded(49, this._bOut.ToArray());
}
