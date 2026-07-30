// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.OnWebSocketIncompleteFrameDelegate
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.WebSocket.Frames;

#nullable disable
namespace BestHTTP.WebSocket;

public delegate void OnWebSocketIncompleteFrameDelegate(
  BestHTTP.WebSocket.WebSocket webSocket,
  WebSocketFrameReader frame);
