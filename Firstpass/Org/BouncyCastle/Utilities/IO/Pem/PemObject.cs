// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.Pem.PemObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemObject : PemObjectGenerator
{
  private string type;
  private IList headers;
  private byte[] content;

  public PemObject(string type, byte[] content)
    : this(type, Platform.CreateArrayList(), content)
  {
  }

  public PemObject(string type, IList headers, byte[] content)
  {
    this.type = type;
    this.headers = Platform.CreateArrayList((ICollection) headers);
    this.content = content;
  }

  public string Type => this.type;

  public IList Headers => this.headers;

  public byte[] Content => this.content;

  public PemObject Generate() => this;
}
