// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.Frames.WebSocketFrameTypes
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.WebSocket.Frames;

public enum WebSocketFrameTypes : byte
{
  Continuation = 0,
  Text = 1,
  Binary = 2,
  ConnectionClose = 8,
  Ping = 9,
  Pong = 10, // 0x0A
}
