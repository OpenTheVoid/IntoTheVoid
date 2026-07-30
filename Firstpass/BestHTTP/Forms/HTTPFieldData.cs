// Decompiled with JetBrains decompiler
// Type: BestHTTP.Forms.HTTPFieldData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Text;

#nullable disable
namespace BestHTTP.Forms;

public class HTTPFieldData
{
  public string Name { get; set; }

  public string FileName { get; set; }

  public string MimeType { get; set; }

  public Encoding Encoding { get; set; }

  public string Text { get; set; }

  public byte[] Binary { get; set; }

  public byte[] Payload
  {
    get
    {
      if (this.Binary != null)
        return this.Binary;
      if (this.Encoding == null)
        this.Encoding = Encoding.UTF8;
      return this.Binary = this.Encoding.GetBytes(this.Text);
    }
  }
}
