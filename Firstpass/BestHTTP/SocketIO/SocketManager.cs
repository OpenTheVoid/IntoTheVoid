// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.SocketManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using BestHTTP.SocketIO.Events;
using BestHTTP.SocketIO.JsonEncoders;
using BestHTTP.SocketIO.Transports;
using System;
using System.Collections.Generic;
using System.Threading;

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class SocketManager : IHeartbeat, IManager
{
  public static IJsonEncoder DefaultEncoder = (IJsonEncoder) new DefaultJSonEncoder();
  public const int MinProtocolVersion = 4;
  private SocketManager.States state;
  private int nextAckId;
  private Dictionary<string, Socket> Namespaces = new Dictionary<string, Socket>();
  private List<Socket> Sockets = new List<Socket>();
  private List<Packet> OfflinePackets;
  private DateTime LastHeartbeat = DateTime.MinValue;
  private DateTime LastPongReceived = DateTime.MinValue;
  private DateTime ReconnectAt;
  private DateTime ConnectionStarted;
  private bool closing;

  public SocketManager.States State
  {
    get => this.state;
    private set
    {
      this.PreviousState = this.state;
      this.state = value;
    }
  }

  public SocketOptions Options { get; private set; }

  public Uri Uri { get; private set; }

  public HandshakeData Handshake { get; private set; }

  public ITransport Transport { get; private set; }

  public ulong RequestCounter { get; internal set; }

  public Socket Socket => this.GetSocket();

  public Socket this[string nsp] => this.GetSocket(nsp);

  public int ReconnectAttempts { get; private set; }

  public IJsonEncoder Encoder { get; set; }

  internal uint Timestamp
  {
    get => (uint) DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
  }

  internal int NextAckId => Interlocked.Increment(ref this.nextAckId);

  internal SocketManager.States PreviousState { get; private set; }

  internal ITransport UpgradingTransport { get; set; }

  public SocketManager(Uri uri)
    : this(uri, new SocketOptions())
  {
  }

  public SocketManager(Uri uri, SocketOptions options)
  {
    this.Uri = uri;
    this.Options = options;
    this.State = SocketManager.States.Initial;
    this.PreviousState = SocketManager.States.Initial;
    this.Encoder = SocketManager.DefaultEncoder;
  }

  public Socket GetSocket() => this.GetSocket("/");

  public Socket GetSocket(string nsp)
  {
    if (string.IsNullOrEmpty(nsp))
      throw new ArgumentNullException("Namespace parameter is null or empty!");
    Socket socket = (Socket) null;
    if (!this.Namespaces.TryGetValue(nsp, out socket))
    {
      socket = new Socket(nsp, this);
      this.Namespaces.Add(nsp, socket);
      this.Sockets.Add(socket);
      ((ISocket) socket).Open();
    }
    return socket;
  }

  void IManager.Remove(Socket socket)
  {
    this.Namespaces.Remove(socket.Namespace);
    this.Sockets.Remove(socket);
    if (this.Sockets.Count != 0)
      return;
    this.Close();
  }

  public void Open()
  {
    if (this.State != SocketManager.States.Initial && this.State != SocketManager.States.Closed && this.State != SocketManager.States.Reconnecting)
      return;
    HTTPManager.Logger.Information(nameof (SocketManager), "Opening");
    this.ReconnectAt = DateTime.MinValue;
    switch (this.Options.ConnectWith)
    {
      case TransportTypes.Polling:
        this.Transport = (ITransport) new PollingTransport(this);
        break;
      case TransportTypes.WebSocket:
        this.Transport = (ITransport) new WebSocketTransport(this);
        break;
    }
    this.Transport.Open();
    ((IManager) this).EmitEvent("connecting");
    this.State = SocketManager.States.Opening;
    this.ConnectionStarted = DateTime.UtcNow;
    HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
    this.GetSocket("/");
  }

  public void Close() => ((IManager) this).Close();

  void IManager.Close(bool removeSockets)
  {
    if (this.State == SocketManager.States.Closed || this.closing)
      return;
    this.closing = true;
    HTTPManager.Logger.Information(nameof (SocketManager), "Closing");
    HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    if (removeSockets)
    {
      while (this.Sockets.Count > 0)
        ((ISocket) this.Sockets[this.Sockets.Count - 1]).Disconnect(removeSockets);
    }
    else
    {
      for (int index = 0; index < this.Sockets.Count; ++index)
        ((ISocket) this.Sockets[index]).Disconnect(removeSockets);
    }
    this.State = SocketManager.States.Closed;
    this.LastHeartbeat = DateTime.MinValue;
    if (this.OfflinePackets != null)
      this.OfflinePackets.Clear();
    if (removeSockets)
      this.Namespaces.Clear();
    this.Handshake = (HandshakeData) null;
    if (this.Transport != null)
      this.Transport.Close();
    this.Transport = (ITransport) null;
    this.closing = false;
  }

  void IManager.TryToReconnect()
  {
    if (this.State == SocketManager.States.Reconnecting || this.State == SocketManager.States.Closed)
      return;
    if (!this.Options.Reconnection)
      this.Close();
    else if (++this.ReconnectAttempts >= this.Options.ReconnectionAttempts)
    {
      ((IManager) this).EmitEvent("reconnect_failed");
      this.Close();
    }
    else
    {
      Random random = new Random();
      int num = (int) this.Options.ReconnectionDelay.TotalMilliseconds * this.ReconnectAttempts;
      this.ReconnectAt = DateTime.UtcNow + TimeSpan.FromMilliseconds((double) Math.Min(random.Next((int) ((double) num - (double) num * (double) this.Options.RandomizationFactor), (int) ((double) num + (double) num * (double) this.Options.RandomizationFactor)), (int) this.Options.ReconnectionDelayMax.TotalMilliseconds));
      ((IManager) this).Close(false);
      this.State = SocketManager.States.Reconnecting;
      for (int index = 0; index < this.Sockets.Count; ++index)
        ((ISocket) this.Sockets[index]).Open();
      HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
      HTTPManager.Logger.Information(nameof (SocketManager), "Reconnecting");
    }
  }

  bool IManager.OnTransportConnected(ITransport trans)
  {
    if (this.State != SocketManager.States.Opening)
      return false;
    if (this.PreviousState == SocketManager.States.Reconnecting)
      ((IManager) this).EmitEvent("reconnect");
    this.State = SocketManager.States.Open;
    this.LastPongReceived = DateTime.UtcNow;
    this.ReconnectAttempts = 0;
    this.SendOfflinePackets();
    HTTPManager.Logger.Information(nameof (SocketManager), "Open");
    if (this.Transport.Type != TransportTypes.WebSocket && this.Handshake.Upgrades.Contains("websocket"))
    {
      this.UpgradingTransport = (ITransport) new WebSocketTransport(this);
      this.UpgradingTransport.Open();
    }
    return true;
  }

  void IManager.OnTransportError(ITransport trans, string err)
  {
    ((IManager) this).EmitError(SocketIOErrors.Internal, err);
    trans.Close();
    ((IManager) this).TryToReconnect();
  }

  void IManager.OnTransportProbed(ITransport trans)
  {
    HTTPManager.Logger.Information(nameof (SocketManager), "\"probe\" packet received");
    this.Options.ConnectWith = trans.Type;
    this.State = SocketManager.States.Paused;
  }

  private ITransport SelectTransport()
  {
    if (this.State != SocketManager.States.Open)
      return (ITransport) null;
    return !this.Transport.IsRequestInProgress ? this.Transport : (ITransport) null;
  }

  private void SendOfflinePackets()
  {
    ITransport transport = this.SelectTransport();
    if (this.OfflinePackets == null || this.OfflinePackets.Count <= 0 || transport == null)
      return;
    transport.Send(this.OfflinePackets);
    this.OfflinePackets.Clear();
  }

  void IManager.SendPacket(Packet packet)
  {
    ITransport transport = this.SelectTransport();
    if (transport != null)
    {
      try
      {
        transport.Send(packet);
      }
      catch (Exception ex)
      {
        ((IManager) this).EmitError(SocketIOErrors.Internal, $"{ex.Message} {ex.StackTrace}");
      }
    }
    else
    {
      if (this.OfflinePackets == null)
        this.OfflinePackets = new List<Packet>();
      this.OfflinePackets.Add(packet.Clone());
    }
  }

  void IManager.OnPacket(Packet packet)
  {
    if (this.State == SocketManager.States.Closed)
      return;
    switch (packet.TransportEvent)
    {
      case TransportEventTypes.Open:
        if (this.Handshake == null)
        {
          this.Handshake = new HandshakeData();
          if (!this.Handshake.Parse(packet.Payload))
            HTTPManager.Logger.Warning(nameof (SocketManager), "Expected handshake data, but wasn't able to pars. Payload: " + packet.Payload);
          ((IManager) this).OnTransportConnected(this.Transport);
          return;
        }
        break;
      case TransportEventTypes.Ping:
        ((IManager) this).SendPacket(new Packet(TransportEventTypes.Pong, SocketIOEventTypes.Unknown, "/", string.Empty));
        break;
      case TransportEventTypes.Pong:
        this.LastPongReceived = DateTime.UtcNow;
        break;
    }
    Socket socket = (Socket) null;
    if (this.Namespaces.TryGetValue(packet.Namespace, out socket))
      ((ISocket) socket).OnPacket(packet);
    else
      HTTPManager.Logger.Warning(nameof (SocketManager), $"Namespace \"{packet.Namespace}\" not found!");
  }

  public void EmitAll(string eventName, params object[] args)
  {
    for (int index = 0; index < this.Sockets.Count; ++index)
      this.Sockets[index].Emit(eventName, args);
  }

  void IManager.EmitEvent(string eventName, params object[] args)
  {
    Socket socket = (Socket) null;
    if (!this.Namespaces.TryGetValue("/", out socket))
      return;
    ((ISocket) socket).EmitEvent(eventName, args);
  }

  void IManager.EmitEvent(SocketIOEventTypes type, params object[] args)
  {
    ((IManager) this).EmitEvent(EventNames.GetNameFor(type), args);
  }

  void IManager.EmitError(SocketIOErrors errCode, string msg)
  {
    ((IManager) this).EmitEvent(SocketIOEventTypes.Error, (object) new Error(errCode, msg));
  }

  void IManager.EmitAll(string eventName, params object[] args)
  {
    for (int index = 0; index < this.Sockets.Count; ++index)
      ((ISocket) this.Sockets[index]).EmitEvent(eventName, args);
  }

  void IHeartbeat.OnHeartbeatUpdate(TimeSpan dif)
  {
    switch (this.State)
    {
      case SocketManager.States.Opening:
        if (!(DateTime.UtcNow - this.ConnectionStarted >= this.Options.Timeout))
          break;
        ((IManager) this).EmitError(SocketIOErrors.Internal, "Connection timed out!");
        ((IManager) this).EmitEvent("connect_error");
        ((IManager) this).EmitEvent("connect_timeout");
        ((IManager) this).TryToReconnect();
        break;
      case SocketManager.States.Open:
        ITransport transport = (ITransport) null;
        if (this.Transport != null && this.Transport.State == TransportStates.Open)
          transport = this.Transport;
        if (transport == null || transport.State != TransportStates.Open)
          break;
        transport.Poll();
        this.SendOfflinePackets();
        if (this.LastHeartbeat == DateTime.MinValue)
        {
          this.LastHeartbeat = DateTime.UtcNow;
          break;
        }
        if (DateTime.UtcNow - this.LastHeartbeat > this.Handshake.PingInterval)
        {
          ((IManager) this).SendPacket(new Packet(TransportEventTypes.Ping, SocketIOEventTypes.Unknown, "/", string.Empty));
          this.LastHeartbeat = DateTime.UtcNow;
        }
        if (!(DateTime.UtcNow - this.LastPongReceived > this.Handshake.PingTimeout))
          break;
        ((IManager) this).TryToReconnect();
        break;
      case SocketManager.States.Paused:
        if (this.Transport.IsRequestInProgress || this.Transport.IsPollingInProgress)
          break;
        this.State = SocketManager.States.Open;
        this.Transport.Close();
        this.Transport = this.UpgradingTransport;
        this.UpgradingTransport = (ITransport) null;
        this.Transport.Send(new Packet(TransportEventTypes.Upgrade, SocketIOEventTypes.Unknown, "/", string.Empty));
        goto case SocketManager.States.Open;
      case SocketManager.States.Reconnecting:
        if (!(this.ReconnectAt != DateTime.MinValue) || !(DateTime.UtcNow >= this.ReconnectAt))
          break;
        ((IManager) this).EmitEvent("reconnect_attempt");
        ((IManager) this).EmitEvent("reconnecting");
        this.Open();
        break;
    }
  }

  public enum States
  {
    Initial,
    Closed,
    Opening,
    Open,
    Paused,
    Reconnecting,
  }
}
