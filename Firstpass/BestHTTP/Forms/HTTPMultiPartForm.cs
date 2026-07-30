// Decompiled with JetBrains decompiler
// Type: BestHTTP.Forms.HTTPMultiPartForm
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

using BestHTTP.Extensions;

#nullable disable
namespace BestHTTP.Forms;

public sealed class HTTPMultiPartForm : HTTPFormBase
{
  private string Boundary;
  private byte[] CachedData;

  public HTTPMultiPartForm() => this.Boundary = this.GetHashCode().ToString("X");

  public override void PrepareRequest(HTTPRequest request)
  {
    request.SetHeader("Content-Type", $"multipart/form-data; boundary=\"{this.Boundary}\"");
  }

  public override byte[] GetData()
  {
    if (this.CachedData != null)
      return this.CachedData;
    using (MemoryStream ms = new MemoryStream())
    {
      for (int index = 0; index < this.Fields.Count; ++index)
      {
        HTTPFieldData field = this.Fields[index];
        ms.WriteLine("--" + this.Boundary);
        ms.WriteLine($"Content-Disposition: form-data; name=\"{field.Name}\"{(!string.IsNullOrEmpty(field.FileName) ? $"; filename=\"{field.FileName}\"" : string.Empty)}");
        if (!string.IsNullOrEmpty(field.MimeType))
          ms.WriteLine("Content-Type: " + field.MimeType);
        ms.WriteLine("Content-Length: " + field.Payload.Length.ToString());
        ms.WriteLine();
        ms.Write(field.Payload, 0, field.Payload.Length);
        ms.Write(HTTPRequest.EOL, 0, HTTPRequest.EOL.Length);
      }
      ms.WriteLine($"--{this.Boundary}--");
      this.IsChanged = false;
      return this.CachedData = ms.ToArray();
    }
  }
}
