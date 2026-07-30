// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Transports.ITransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO.Transports;

public interface ITransport
{
  TransportTypes Type { get; }

  TransportStates State { get; }

  SocketManager Manager { get; }

  bool IsRequestInProgress { get; }

  bool IsPollingInProgress { get; }

  void Open();

  void Poll();

  void Send(Packet packet);

  void Send(List<Packet> packets);

  void Close();
}
