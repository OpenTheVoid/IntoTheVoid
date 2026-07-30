// Decompiled with JetBrains decompiler
// Type: BestHTTP.KeepAliveHeader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP;

internal sealed class KeepAliveHeader
{
  public TimeSpan TimeOut { get; private set; }

  public int MaxRequests { get; private set; }

  public void Parse(List<string> headerValues)
  {
    HeaderParser headerParser = new HeaderParser(headerValues[0]);
    HeaderValue headerValue;
    if (headerParser.TryGet("timeout", out headerValue) && headerValue.HasValue)
    {
      int result = 0;
      this.TimeOut = !int.TryParse(headerValue.Value, out result) ? TimeSpan.MaxValue : TimeSpan.FromSeconds((double) result);
    }
    if (!headerParser.TryGet("max", out headerValue) || !headerValue.HasValue)
      return;
    int result1 = 0;
    if (int.TryParse("max", out result1))
      this.MaxRequests = result1;
    else
      this.MaxRequests = int.MaxValue;
  }
}
