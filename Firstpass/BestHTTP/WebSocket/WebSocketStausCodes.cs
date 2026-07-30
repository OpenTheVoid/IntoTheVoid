// Decompiled with JetBrains decompiler
// Type: BestHTTP.WebSocket.WebSocketStausCodes
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.WebSocket;

public enum WebSocketStausCodes : uint
{
  NormalClosure = 1000, // 0x000003E8
  GoingAway = 1001, // 0x000003E9
  ProtocolError = 1002, // 0x000003EA
  WrongDataType = 1003, // 0x000003EB
  Reserved = 1004, // 0x000003EC
  NoStatusCode = 1005, // 0x000003ED
  ClosedAbnormally = 1006, // 0x000003EE
  DataError = 1007, // 0x000003EF
  PolicyError = 1008, // 0x000003F0
  TooBigMessage = 1009, // 0x000003F1
  ExtensionExpected = 1010, // 0x000003F2
  WrongRequest = 1011, // 0x000003F3
  TLSHandshakeError = 1015, // 0x000003F7
}
