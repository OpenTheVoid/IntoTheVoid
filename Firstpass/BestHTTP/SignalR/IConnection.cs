// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.IConnection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.JsonEncoders;
using BestHTTP.SignalR.Messages;
using BestHTTP.SignalR.Transports;
using System;

#nullable disable
namespace BestHTTP.SignalR;

public interface IConnection
{
  ProtocolVersions Protocol { get; }

  NegotiationData NegotiationResult { get; }

  IJsonEncoder JsonEncoder { get; set; }

  void OnMessage(IServerMessage msg);

  void TransportStarted();

  void TransportReconnected();

  void TransportAborted();

  void Error(string reason);

  Uri BuildUri(RequestTypes type);

  Uri BuildUri(RequestTypes type, TransportBase transport);

  HTTPRequest PrepareRequest(HTTPRequest req, RequestTypes type);

  string ParseResponse(string responseStr);
}
