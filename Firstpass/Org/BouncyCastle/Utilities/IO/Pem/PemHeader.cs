// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.IO.Pem.PemHeader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemHeader
{
  private string name;
  private string val;

  public PemHeader(string name, string val)
  {
    this.name = name;
    this.val = val;
  }

  public virtual string Name => this.name;

  public virtual string Value => this.val;

  public override int GetHashCode()
  {
    return this.GetHashCode(this.name) + 31 /*0x1F*/ * this.GetHashCode(this.val);
  }

  public override bool Equals(object obj)
  {
    if (obj == this)
      return true;
    if (!(obj is PemHeader))
      return false;
    PemHeader pemHeader = (PemHeader) obj;
    return object.Equals((object) this.name, (object) pemHeader.name) && object.Equals((object) this.val, (object) pemHeader.val);
  }

  private int GetHashCode(string s) => s == null ? 1 : s.GetHashCode();
}
