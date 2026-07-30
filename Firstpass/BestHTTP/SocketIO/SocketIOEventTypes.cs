// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.SocketIOEventTypes
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SocketIO;

public enum SocketIOEventTypes
{
  Unknown = -1, // 0xFFFFFFFF
  Connect = 0,
  Disconnect = 1,
  Event = 2,
  Ack = 3,
  Error = 4,
  BinaryEvent = 5,
  BinaryAck = 6,
}
