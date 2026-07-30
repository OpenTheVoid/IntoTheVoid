// Decompiled with JetBrains decompiler
// Type: BestHTTP.Forms.HTTPFormBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.Forms;

public class HTTPFormBase
{
  private const int LongLength = 256 /*0x0100*/;

  public List<HTTPFieldData> Fields { get; set; }

  public bool IsEmpty => this.Fields == null || this.Fields.Count == 0;

  public bool IsChanged { get; protected set; }

  public bool HasBinary { get; protected set; }

  public bool HasLongValue { get; protected set; }

  public void AddBinaryData(string fieldName, byte[] content)
  {
    this.AddBinaryData(fieldName, content, (string) null, (string) null);
  }

  public void AddBinaryData(string fieldName, byte[] content, string fileName)
  {
    this.AddBinaryData(fieldName, content, fileName, (string) null);
  }

  public void AddBinaryData(string fieldName, byte[] content, string fileName, string mimeType)
  {
    if (this.Fields == null)
      this.Fields = new List<HTTPFieldData>();
    this.Fields.Add(new HTTPFieldData()
    {
      Name = fieldName,
      FileName = fileName != null ? fileName : fieldName + ".dat",
      MimeType = mimeType != null ? mimeType : "application/octet-stream",
      Binary = content
    });
    this.HasBinary = this.IsChanged = true;
  }

  public void AddField(string fieldName, string value)
  {
    this.AddField(fieldName, value, Encoding.UTF8);
  }

  public void AddField(string fieldName, string value, Encoding e)
  {
    if (this.Fields == null)
      this.Fields = new List<HTTPFieldData>();
    HTTPFieldData httpFieldData = new HTTPFieldData();
    httpFieldData.Name = fieldName;
    httpFieldData.FileName = (string) null;
    if (e != null)
      httpFieldData.MimeType = $"text/plain; charset=\"{e.WebName}\"";
    httpFieldData.Text = value;
    httpFieldData.Encoding = e;
    this.Fields.Add(httpFieldData);
    this.IsChanged = true;
    this.HasLongValue |= value.Length > 256 /*0x0100*/;
  }

  public virtual void CopyFrom(HTTPFormBase fields)
  {
    this.Fields = new List<HTTPFieldData>((IEnumerable<HTTPFieldData>) fields.Fields);
    this.IsChanged = true;
    this.HasBinary = fields.HasBinary;
    this.HasLongValue = fields.HasLongValue;
  }

  public virtual void PrepareRequest(HTTPRequest request) => throw new NotImplementedException();

  public virtual byte[] GetData() => throw new NotImplementedException();
}
