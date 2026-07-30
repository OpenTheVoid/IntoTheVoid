// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.WWWAuthenticateHeaderParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Extensions;

public sealed class WWWAuthenticateHeaderParser : KeyValuePairList
{
  public WWWAuthenticateHeaderParser(string headerValue)
  {
    this.Values = this.ParseQuotedHeader(headerValue);
  }

  private List<HeaderValue> ParseQuotedHeader(string str)
  {
    List<HeaderValue> quotedHeader = new List<HeaderValue>();
    if (str != null)
    {
      int pos = 0;
      string key = str.Read(ref pos, (Func<char, bool>) (ch => !char.IsWhiteSpace(ch) && !char.IsControl(ch))).TrimAndLower();
      quotedHeader.Add(new HeaderValue(key));
      while (pos < str.Length)
      {
        HeaderValue headerValue = new HeaderValue(str.Read(ref pos, '=').TrimAndLower());
        str.SkipWhiteSpace(ref pos);
        headerValue.Value = str.ReadPossibleQuotedText(ref pos);
        quotedHeader.Add(headerValue);
      }
    }
    return quotedHeader;
  }
}
