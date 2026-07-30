// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.TransportEventTypes
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SocketIO;

public enum TransportEventTypes
{
  Unknown = -1, // 0xFFFFFFFF
  Open = 0,
  Close = 1,
  Ping = 2,
  Pong = 3,
  Message = 4,
  Upgrade = 5,
  Noop = 6,
}
