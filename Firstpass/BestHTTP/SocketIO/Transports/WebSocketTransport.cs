// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Transports.WebSocketTransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Logger;
using BestHTTP.WebSocket;
using System;
using System.Collections.Generic;

using BestHTTP.Extensions;

#nullable disable
namespace BestHTTP.SocketIO.Transports;

internal sealed class WebSocketTransport : ITransport
{
  private Packet PacketWithAttachment;
  private byte[] Buffer;

  public TransportTypes Type => TransportTypes.WebSocket;

  public TransportStates State { get; private set; }

  public SocketManager Manager { get; private set; }

  public bool IsRequestInProgress => false;

  public bool IsPollingInProgress => false;

  public BestHTTP.WebSocket.WebSocket Implementation { get; private set; }

  public WebSocketTransport(SocketManager manager)
  {
    this.State = TransportStates.Closed;
    this.Manager = manager;
  }

  public void Open()
  {
    if (this.State != TransportStates.Closed)
      return;
    string str = new UriBuilder(HTTPProtocolFactory.IsSecureProtocol(this.Manager.Uri) ? "wss" : "ws", this.Manager.Uri.Host, this.Manager.Uri.Port, this.Manager.Uri.GetRequestPathAndQueryURL()).Uri.ToString();
    string format = "{0}?EIO={1}&transport=websocket{3}";
    if (this.Manager.Handshake != null)
      format += "&sid={2}";
    bool flag = !this.Manager.Options.QueryParamsOnlyForHandshake || this.Manager.Options.QueryParamsOnlyForHandshake && this.Manager.Handshake == null;
    this.Implementation = new BestHTTP.WebSocket.WebSocket(new Uri(string.Format(format, (object) str, (object) 4, this.Manager.Handshake != null ? (object) this.Manager.Handshake.Sid : (object) string.Empty, flag ? (object) this.Manager.Options.BuildQueryParams() : (object) string.Empty)));
    this.Implementation.OnOpen = new OnWebSocketOpenDelegate(this.OnOpen);
    this.Implementation.OnMessage = new OnWebSocketMessageDelegate(this.OnMessage);
    this.Implementation.OnBinary = new OnWebSocketBinaryDelegate(this.OnBinary);
    this.Implementation.OnError = new OnWebSocketErrorDelegate(this.OnError);
    this.Implementation.OnClosed = new OnWebSocketClosedDelegate(this.OnClosed);
    this.Implementation.Open();
    this.State = TransportStates.Connecting;
  }

  public void Close()
  {
    if (this.State == TransportStates.Closed)
      return;
    this.State = TransportStates.Closed;
    if (this.Implementation != null)
      this.Implementation.Close();
    else
      HTTPManager.Logger.Warning(nameof (WebSocketTransport), "Close - WebSocket Implementation already null!");
    this.Implementation = (BestHTTP.WebSocket.WebSocket) null;
  }

  public void Poll()
  {
  }

  private void OnOpen(BestHTTP.WebSocket.WebSocket ws)
  {
    if (ws != this.Implementation)
      return;
    HTTPManager.Logger.Information(nameof (WebSocketTransport), nameof (OnOpen));
    this.State = TransportStates.Opening;
    if (this.Manager.UpgradingTransport != this)
      return;
    this.Send(new Packet(TransportEventTypes.Ping, SocketIOEventTypes.Unknown, "/", "probe"));
  }

  private void OnMessage(BestHTTP.WebSocket.WebSocket ws, string message)
  {
    if (ws != this.Implementation)
      return;
    if (HTTPManager.Logger.Level <= Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (WebSocketTransport), "OnMessage: " + message);
    try
    {
      Packet packet = new Packet(message);
      if (packet.AttachmentCount == 0)
        this.OnPacket(packet);
      else
        this.PacketWithAttachment = packet;
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (WebSocketTransport), nameof (OnMessage), ex);
    }
  }

  private void OnBinary(BestHTTP.WebSocket.WebSocket ws, byte[] data)
  {
    if (ws != this.Implementation)
      return;
    if (HTTPManager.Logger.Level <= Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (WebSocketTransport), nameof (OnBinary));
    if (this.PacketWithAttachment == null)
      return;
    this.PacketWithAttachment.AddAttachmentFromServer(data, false);
    if (!this.PacketWithAttachment.HasAllAttachment)
      return;
    try
    {
      this.OnPacket(this.PacketWithAttachment);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (WebSocketTransport), nameof (OnBinary), ex);
    }
    finally
    {
      this.PacketWithAttachment = (Packet) null;
    }
  }

  private void OnError(BestHTTP.WebSocket.WebSocket ws, Exception ex)
  {
    if (ws != this.Implementation)
      return;
    string err = string.Empty;
    if (ex != null)
    {
      err = $"{ex.Message} {ex.StackTrace}";
    }
    else
    {
      switch (ws.InternalRequest.State)
      {
        case HTTPRequestStates.Finished:
          err = ws.InternalRequest.Response.IsSuccess || ws.InternalRequest.Response.StatusCode == 101 ? $"Request finished. Status Code: {ws.InternalRequest.Response.StatusCode.ToString()} Message: {ws.InternalRequest.Response.Message}" : $"Request Finished Successfully, but the server sent an error. Status Code: {ws.InternalRequest.Response.StatusCode}-{ws.InternalRequest.Response.Message} Message: {ws.InternalRequest.Response.DataAsText}";
          break;
        case HTTPRequestStates.Error:
          err = "Request Finished with Error! : " + ws.InternalRequest.Exception?.ToString() != null ? $"{ws.InternalRequest.Exception.Message} {ws.InternalRequest.Exception.StackTrace}" : string.Empty;
          break;
        case HTTPRequestStates.Aborted:
          err = "Request Aborted!";
          break;
        case HTTPRequestStates.ConnectionTimedOut:
          err = "Connection Timed Out!";
          break;
        case HTTPRequestStates.TimedOut:
          err = "Processing the request Timed Out!";
          break;
      }
    }
    if (this.Manager.UpgradingTransport != this)
      ((IManager) this.Manager).OnTransportError((ITransport) this, err);
    else
      this.Manager.UpgradingTransport = (ITransport) null;
  }

  private void OnClosed(BestHTTP.WebSocket.WebSocket ws, ushort code, string message)
  {
    if (ws != this.Implementation)
      return;
    HTTPManager.Logger.Information(nameof (WebSocketTransport), nameof (OnClosed));
    this.Close();
    if (this.Manager.UpgradingTransport != this)
      ((IManager) this.Manager).TryToReconnect();
    else
      this.Manager.UpgradingTransport = (ITransport) null;
  }

  public void Send(Packet packet)
  {
    if (this.State == TransportStates.Closed || this.State == TransportStates.Paused)
      return;
    string message = packet.Encode();
    if (HTTPManager.Logger.Level <= Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (WebSocketTransport), "Send: " + message);
    if (packet.AttachmentCount != 0 || packet.Attachments != null && packet.Attachments.Count != 0)
    {
      if (packet.Attachments == null)
        throw new ArgumentException("packet.Attachments are null!");
      if (packet.AttachmentCount != packet.Attachments.Count)
        throw new ArgumentException("packet.AttachmentCount != packet.Attachments.Count. Use the packet.AddAttachment function to add data to a packet!");
    }
    this.Implementation.Send(message);
    if (packet.AttachmentCount == 0)
      return;
    int newSize = packet.Attachments[0].Length + 1;
    for (int index = 1; index < packet.Attachments.Count; ++index)
    {
      if (packet.Attachments[index].Length + 1 > newSize)
        newSize = packet.Attachments[index].Length + 1;
    }
    if (this.Buffer == null || this.Buffer.Length < newSize)
      Array.Resize<byte>(ref this.Buffer, newSize);
    for (int index = 0; index < packet.AttachmentCount; ++index)
    {
      this.Buffer[0] = (byte) 4;
      Array.Copy((Array) packet.Attachments[index], 0, (Array) this.Buffer, 1, packet.Attachments[index].Length);
      this.Implementation.Send(this.Buffer, 0UL, (ulong) packet.Attachments[index].Length + 1UL);
    }
  }

  public void Send(List<Packet> packets)
  {
    for (int index = 0; index < packets.Count; ++index)
      this.Send(packets[index]);
    packets.Clear();
  }

  private void OnPacket(Packet packet)
  {
    switch (packet.TransportEvent)
    {
      case TransportEventTypes.Open:
        if (this.State != TransportStates.Opening)
        {
          HTTPManager.Logger.Warning("PollingTransport", $"Received 'Open' packet while state is '{this.State.ToString()}'");
          break;
        }
        this.State = TransportStates.Open;
        break;
      case TransportEventTypes.Pong:
        if (packet.Payload == "probe")
        {
          this.State = TransportStates.Open;
          ((IManager) this.Manager).OnTransportProbed((ITransport) this);
          break;
        }
        break;
    }
    if (this.Manager.UpgradingTransport == this)
      return;
    ((IManager) this.Manager).OnPacket(packet);
  }
}
