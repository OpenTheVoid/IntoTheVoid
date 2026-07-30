// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.HeaderParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Extensions;

public sealed class HeaderParser : KeyValuePairList
{
  public HeaderParser(string headerStr) => this.Values = this.Parse(headerStr);

  private List<HeaderValue> Parse(string headerStr)
  {
    List<HeaderValue> headerValueList = new List<HeaderValue>();
    int pos = 0;
    try
    {
      while (pos < headerStr.Length)
      {
        HeaderValue headerValue = new HeaderValue();
        headerValue.Parse(headerStr, ref pos);
        headerValueList.Add(headerValue);
      }
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("HeaderParser - Parse", headerStr, ex);
    }
    return headerValueList;
  }
}
