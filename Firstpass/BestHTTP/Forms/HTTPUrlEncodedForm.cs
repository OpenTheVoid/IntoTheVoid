// Decompiled with JetBrains decompiler
// Type: BestHTTP.Forms.HTTPUrlEncodedForm
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Text;

#nullable disable
namespace BestHTTP.Forms;

public sealed class HTTPUrlEncodedForm : HTTPFormBase
{
  private const int EscapeTreshold = 256 /*0x0100*/;
  private byte[] CachedData;

  public override void PrepareRequest(HTTPRequest request)
  {
    request.SetHeader("Content-Type", "application/x-www-form-urlencoded");
  }

  public override byte[] GetData()
  {
    if (this.CachedData != null && !this.IsChanged)
      return this.CachedData;
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < this.Fields.Count; ++index)
    {
      HTTPFieldData field = this.Fields[index];
      if (index > 0)
        stringBuilder.Append("&");
      stringBuilder.Append(HTTPUrlEncodedForm.EscapeString(field.Name));
      stringBuilder.Append("=");
      if (!string.IsNullOrEmpty(field.Text) || field.Binary == null)
        stringBuilder.Append(HTTPUrlEncodedForm.EscapeString(field.Text));
      else
        stringBuilder.Append(HTTPUrlEncodedForm.EscapeString(Encoding.UTF8.GetString(field.Binary, 0, field.Binary.Length)));
    }
    this.IsChanged = false;
    return this.CachedData = Encoding.UTF8.GetBytes(stringBuilder.ToString());
  }

  public static string EscapeString(string originalString)
  {
    if (originalString.Length < 256 /*0x0100*/)
      return Uri.EscapeDataString(originalString);
    int capacity = originalString.Length / 256 /*0x0100*/;
    StringBuilder stringBuilder = new StringBuilder(capacity);
    for (int index = 0; index <= capacity; ++index)
      stringBuilder.Append(index < capacity ? Uri.EscapeDataString(originalString.Substring(256 /*0x0100*/ * index, 256 /*0x0100*/)) : Uri.EscapeDataString(originalString.Substring(256 /*0x0100*/ * index)));
    return stringBuilder.ToString();
  }
}
