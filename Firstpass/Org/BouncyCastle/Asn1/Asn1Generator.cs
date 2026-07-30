// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.Asn1Generator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Generator
{
  private Stream _out;

  protected Asn1Generator(Stream outStream) => this._out = outStream;

  protected Stream Out => this._out;

  public abstract void AddObject(Asn1Encodable obj);

  public abstract Stream GetRawOutputStream();

  public abstract void Close();
}
