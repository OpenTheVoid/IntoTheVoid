// Decompiled with JetBrains decompiler
// Type: BestHTTP.Forms.UnityForm
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace BestHTTP.Forms;

public sealed class UnityForm : HTTPFormBase
{
  public WWWForm Form { get; set; }

  public UnityForm()
  {
  }

  public UnityForm(WWWForm form) => this.Form = form;

  public override void CopyFrom(HTTPFormBase fields)
  {
    this.Fields = fields.Fields;
    this.IsChanged = true;
    if (this.Form != null)
      return;
    this.Form = new WWWForm();
    if (this.Fields == null)
      return;
    for (int index = 0; index < this.Fields.Count; ++index)
    {
      HTTPFieldData field = this.Fields[index];
      if (string.IsNullOrEmpty(field.Text) && field.Binary != null)
        this.Form.AddBinaryData(field.Name, field.Binary, field.FileName, field.MimeType);
      else
        this.Form.AddField(field.Name, field.Text, field.Encoding);
    }
  }

  public override void PrepareRequest(HTTPRequest request)
  {
    if (this.Form.headers.ContainsKey("Content-Type"))
      request.SetHeader("Content-Type", this.Form.headers["Content-Type"]);
    else
      request.SetHeader("Content-Type", "application/x-www-form-urlencoded");
  }

  public override byte[] GetData() => this.Form.data;
}
