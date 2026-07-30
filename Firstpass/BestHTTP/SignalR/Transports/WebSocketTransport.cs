// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Transports.WebSocketTransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.Messages;
using BestHTTP.WebSocket;

#nullable disable
namespace BestHTTP.SignalR.Transports;

public sealed class WebSocketTransport(BestHTTP.SignalR.Connection connection) : TransportBase("webSockets", connection)
{
  private BestHTTP.WebSocket.WebSocket wSocket;

  public override bool SupportsKeepAlive => true;

  public override TransportTypes Type => TransportTypes.WebSocket;

  public override void Connect()
  {
    if (this.wSocket != null)
    {
      HTTPManager.Logger.Warning(nameof (WebSocketTransport), "Start - WebSocket already created!");
    }
    else
    {
      if (this.State != TransportStates.Reconnecting)
        this.State = TransportStates.Connecting;
      RequestTypes type = this.State == TransportStates.Reconnecting ? RequestTypes.Reconnect : RequestTypes.Connect;
      this.wSocket = new BestHTTP.WebSocket.WebSocket(this.Connection.BuildUri(type, (TransportBase) this));
      this.wSocket.OnOpen += new OnWebSocketOpenDelegate(this.WSocket_OnOpen);
      this.wSocket.OnMessage += new OnWebSocketMessageDelegate(this.WSocket_OnMessage);
      this.wSocket.OnClosed += new OnWebSocketClosedDelegate(this.WSocket_OnClosed);
      this.wSocket.OnErrorDesc += new OnWebSocketErrorDescriptionDelegate(this.WSocket_OnError);
      this.Connection.PrepareRequest(this.wSocket.InternalRequest, type);
      this.wSocket.Open();
    }
  }

  protected override void SendImpl(string json)
  {
    if (this.wSocket == null || !this.wSocket.IsOpen)
      return;
    this.wSocket.Send(json);
  }

  public override void Stop()
  {
    if (this.wSocket == null)
      return;
    this.wSocket.OnOpen = (OnWebSocketOpenDelegate) null;
    this.wSocket.OnMessage = (OnWebSocketMessageDelegate) null;
    this.wSocket.OnClosed = (OnWebSocketClosedDelegate) null;
    this.wSocket.OnErrorDesc = (OnWebSocketErrorDescriptionDelegate) null;
    this.wSocket.Close();
    this.wSocket = (BestHTTP.WebSocket.WebSocket) null;
  }

  protected override void Started()
  {
  }

  protected override void Aborted()
  {
    if (this.wSocket == null || !this.wSocket.IsOpen)
      return;
    this.wSocket.Close();
    this.wSocket = (BestHTTP.WebSocket.WebSocket) null;
  }

  private void WSocket_OnOpen(BestHTTP.WebSocket.WebSocket webSocket)
  {
    if (webSocket != this.wSocket)
      return;
    HTTPManager.Logger.Information(nameof (WebSocketTransport), nameof (WSocket_OnOpen));
    this.OnConnected();
  }

  private void WSocket_OnMessage(BestHTTP.WebSocket.WebSocket webSocket, string message)
  {
    if (webSocket != this.wSocket)
      return;
    IServerMessage msg = TransportBase.Parse(this.Connection.JsonEncoder, message);
    if (msg == null)
      return;
    this.Connection.OnMessage(msg);
  }

  private void WSocket_OnClosed(BestHTTP.WebSocket.WebSocket webSocket, ushort code, string message)
  {
    if (webSocket != this.wSocket)
      return;
    string reason = $"{code.ToString()} : {message}";
    HTTPManager.Logger.Information(nameof (WebSocketTransport), "WSocket_OnClosed " + reason);
    if (this.State == TransportStates.Closing)
      this.State = TransportStates.Closed;
    else
      this.Connection.Error(reason);
  }

  private void WSocket_OnError(BestHTTP.WebSocket.WebSocket webSocket, string reason)
  {
    if (webSocket != this.wSocket)
      return;
    if (this.State == TransportStates.Closing || this.State == TransportStates.Closed)
    {
      this.AbortFinished();
    }
    else
    {
      HTTPManager.Logger.Error(nameof (WebSocketTransport), "WSocket_OnError " + reason);
      this.Connection.Error(reason);
    }
  }
}
