// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.Extensions.IExtension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.WebSocket.Frames;

#nullable disable
namespace BestHTTP.WebSocket.Extensions;

public interface IExtension
{
  void AddNegotiation(HTTPRequest request);

  bool ParseNegotiation(WebSocketResponse resp);

  byte GetFrameHeader(WebSocketFrame writer, byte inFlag);

  byte[] Encode(WebSocketFrame writer);

  byte[] Decode(byte header, byte[] data);
}
