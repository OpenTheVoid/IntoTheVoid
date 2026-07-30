// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.ISocket
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace BestHTTP.SocketIO;

public interface ISocket
{
  void Open();

  void Disconnect(bool remove);

  void OnPacket(Packet packet);

  void EmitEvent(SocketIOEventTypes type, params object[] args);

  void EmitEvent(string eventName, params object[] args);

  void EmitError(SocketIOErrors errCode, string msg);
}
