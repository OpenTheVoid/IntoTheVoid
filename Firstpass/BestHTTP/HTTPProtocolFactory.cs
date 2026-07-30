// Decompiled with JetBrains decompiler
// Type: BestHTTP.HTTPProtocolFactory
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.ServerSentEvents;
using BestHTTP.WebSocket;
using System;
using System.IO;

#nullable disable
namespace BestHTTP;

internal static class HTTPProtocolFactory
{
  public static HTTPResponse Get(
    SupportedProtocols protocol,
    HTTPRequest request,
    Stream stream,
    bool isStreamed,
    bool isFromCache)
  {
    if (protocol == SupportedProtocols.WebSocket)
      return (HTTPResponse) new WebSocketResponse(request, stream, isStreamed, isFromCache);
    return protocol == SupportedProtocols.ServerSentEvents ? (HTTPResponse) new EventSourceResponse(request, stream, isStreamed, isFromCache) : new HTTPResponse(request, stream, isStreamed, isFromCache);
  }

  public static SupportedProtocols GetProtocolFromUri(Uri uri)
  {
    string str = !(uri == (Uri) null) && uri.Scheme != null ? uri.Scheme.ToLowerInvariant() : throw new Exception("Malformed URI in GetProtocolFromUri");
    return str == "ws" || str == "wss" ? SupportedProtocols.WebSocket : SupportedProtocols.HTTP;
  }

  public static bool IsSecureProtocol(Uri uri)
  {
    string str = !(uri == (Uri) null) && uri.Scheme != null ? uri.Scheme.ToLowerInvariant() : throw new Exception("Malformed URI in IsSecureProtocol");
    return str == "https" || str == "wss";
  }
}
