// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.IManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SocketIO.Transports;

#nullable disable
namespace BestHTTP.SocketIO;

public interface IManager
{
  void Remove(Socket socket);

  void Close(bool removeSockets = true);

  void TryToReconnect();

  bool OnTransportConnected(ITransport transport);

  void OnTransportError(ITransport trans, string err);

  void OnTransportProbed(ITransport trans);

  void SendPacket(Packet packet);

  void OnPacket(Packet packet);

  void EmitEvent(string eventName, params object[] args);

  void EmitEvent(SocketIOEventTypes type, params object[] args);

  void EmitError(SocketIOErrors errCode, string msg);

  void EmitAll(string eventName, params object[] args);
}
