// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Asn1.OidTokenizer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Org.BouncyCastle.Asn1;

public class OidTokenizer
{
  private string oid;
  private int index;

  public OidTokenizer(string oid) => this.oid = oid;

  public bool HasMoreTokens => this.index != -1;

  public string NextToken()
  {
    if (this.index == -1)
      return (string) null;
    int num = this.oid.IndexOf('.', this.index);
    if (num == -1)
    {
      string str = this.oid.Substring(this.index);
      this.index = -1;
      return str;
    }
    string str1 = this.oid.Substring(this.index, num - this.index);
    this.index = num + 1;
    return str1;
  }
}
