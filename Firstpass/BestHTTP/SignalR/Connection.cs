// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Connection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using BestHTTP.JSON;
using BestHTTP.SignalR.Authentication;
using BestHTTP.SignalR.Hubs;
using BestHTTP.SignalR.JsonEncoders;
using BestHTTP.SignalR.Messages;
using BestHTTP.SignalR.Transports;
using PlatformSupport.Collections.ObjectModel;
using PlatformSupport.Collections.Specialized;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.SignalR;

public sealed class Connection : IHeartbeat, IConnection
{
  public static IJsonEncoder DefaultEncoder = (IJsonEncoder) new DefaultJsonEncoder();
  private ConnectionStates _state;
  private ObservableDictionary<string, string> additionalQueryParams;
  internal object SyncRoot = new object();
  private readonly string[] ClientProtocols = new string[3]
  {
    "1.3",
    "1.4",
    "1.5"
  };
  private ulong RequestCounter;
  private MultiMessage LastReceivedMessage;
  private string GroupsToken;
  private List<IServerMessage> BufferedMessages;
  private DateTime LastMessageReceivedAt;
  private DateTime ReconnectStartedAt;
  private bool ReconnectStarted;
  private DateTime LastPingSentAt;
  private HTTPRequest PingRequest;
  private DateTime? TransportConnectionStartedAt;
  private StringBuilder queryBuilder = new StringBuilder();
  private string BuiltConnectionData;
  private string BuiltQueryParams;
  private SupportedProtocols NextProtocolToTry;

  public Uri Uri { get; private set; }

  public ConnectionStates State
  {
    get => this._state;
    private set
    {
      ConnectionStates state = this._state;
      this._state = value;
      if (this.OnStateChanged == null)
        return;
      this.OnStateChanged(this, state, this._state);
    }
  }

  public NegotiationData NegotiationResult { get; private set; }

  public Hub[] Hubs { get; private set; }

  public TransportBase Transport { get; private set; }

  public ProtocolVersions Protocol { get; private set; }

  public ObservableDictionary<string, string> AdditionalQueryParams
  {
    get => this.additionalQueryParams;
    set
    {
      if (this.additionalQueryParams != null)
        this.additionalQueryParams.CollectionChanged -= new NotifyCollectionChangedEventHandler(this.AdditionalQueryParams_CollectionChanged);
      this.additionalQueryParams = value;
      this.BuiltQueryParams = (string) null;
      if (value == null)
        return;
      value.CollectionChanged += new NotifyCollectionChangedEventHandler(this.AdditionalQueryParams_CollectionChanged);
    }
  }

  public bool QueryParamsOnlyForHandshake { get; set; }

  public IJsonEncoder JsonEncoder { get; set; }

  public IAuthenticationProvider AuthenticationProvider { get; set; }

  public TimeSpan PingInterval { get; set; }

  public event OnConnectedDelegate OnConnected;

  public event OnClosedDelegate OnClosed;

  public event OnErrorDelegate OnError;

  public event OnConnectedDelegate OnReconnecting;

  public event OnConnectedDelegate OnReconnected;

  public event BestHTTP.SignalR.OnStateChanged OnStateChanged;

  public event OnNonHubMessageDelegate OnNonHubMessage;

  public OnPrepareRequestDelegate RequestPreparator { get; set; }

  public Hub this[int idx] => this.Hubs[idx];

  public Hub this[string hubName]
  {
    get
    {
      for (int index = 0; index < this.Hubs.Length; ++index)
      {
        Hub hub = this.Hubs[index];
        if (hub.Name.Equals(hubName, StringComparison.OrdinalIgnoreCase))
          return hub;
      }
      return (Hub) null;
    }
  }

  internal ulong ClientMessageCounter { get; set; }

  private uint Timestamp => (uint) DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).Ticks;

  private string ConnectionData
  {
    get
    {
      if (!string.IsNullOrEmpty(this.BuiltConnectionData))
        return this.BuiltConnectionData;
      StringBuilder stringBuilder = new StringBuilder("[", this.Hubs.Length * 4);
      if (this.Hubs != null)
      {
        for (int index = 0; index < this.Hubs.Length; ++index)
        {
          stringBuilder.Append("{\"Name\":\"");
          stringBuilder.Append(this.Hubs[index].Name);
          stringBuilder.Append("\"}");
          if (index < this.Hubs.Length - 1)
            stringBuilder.Append(",");
        }
      }
      stringBuilder.Append("]");
      return this.BuiltConnectionData = Uri.EscapeUriString(stringBuilder.ToString());
    }
  }

  private string QueryParams
  {
    get
    {
      if (this.AdditionalQueryParams == null || this.AdditionalQueryParams.Count == 0)
        return string.Empty;
      if (!string.IsNullOrEmpty(this.BuiltQueryParams))
        return this.BuiltQueryParams;
      StringBuilder stringBuilder = new StringBuilder(this.AdditionalQueryParams.Count * 4);
      foreach (KeyValuePair<string, string> additionalQueryParam in this.AdditionalQueryParams)
      {
        stringBuilder.Append("&");
        stringBuilder.Append(additionalQueryParam.Key);
        if (!string.IsNullOrEmpty(additionalQueryParam.Value))
        {
          stringBuilder.Append("=");
          stringBuilder.Append(Uri.EscapeDataString(additionalQueryParam.Value));
        }
      }
      return this.BuiltQueryParams = stringBuilder.ToString();
    }
  }

  public Connection(Uri uri, params string[] hubNames)
    : this(uri)
  {
    if (hubNames == null || hubNames.Length == 0)
      return;
    this.Hubs = new Hub[hubNames.Length];
    for (int index = 0; index < hubNames.Length; ++index)
      this.Hubs[index] = new Hub(hubNames[index], this);
  }

  public Connection(Uri uri, params Hub[] hubs)
    : this(uri)
  {
    this.Hubs = hubs;
    if (hubs == null)
      return;
    for (int index = 0; index < hubs.Length; ++index)
      ((IHub) hubs[index]).Connection = this;
  }

  public Connection(Uri uri)
  {
    this.State = ConnectionStates.Initial;
    this.Uri = uri;
    this.JsonEncoder = Connection.DefaultEncoder;
    this.PingInterval = TimeSpan.FromMinutes(5.0);
    this.Protocol = ProtocolVersions.Protocol_2_2;
  }

  public void Open()
  {
    if (this.State != ConnectionStates.Initial && this.State != ConnectionStates.Closed)
      return;
    if (this.AuthenticationProvider != null && this.AuthenticationProvider.IsPreAuthRequired)
    {
      this.State = ConnectionStates.Authenticating;
      this.AuthenticationProvider.OnAuthenticationSucceded += new OnAuthenticationSuccededDelegate(this.OnAuthenticationSucceded);
      this.AuthenticationProvider.OnAuthenticationFailed += new OnAuthenticationFailedDelegate(this.OnAuthenticationFailed);
      this.AuthenticationProvider.StartAuthentication();
    }
    else
      this.StartImpl();
  }

  private void OnAuthenticationSucceded(IAuthenticationProvider provider)
  {
    provider.OnAuthenticationSucceded -= new OnAuthenticationSuccededDelegate(this.OnAuthenticationSucceded);
    this.StartImpl();
  }

  private void OnAuthenticationFailed(IAuthenticationProvider provider, string reason)
  {
    provider.OnAuthenticationFailed -= new OnAuthenticationFailedDelegate(this.OnAuthenticationFailed);
    ((IConnection) this).Error(reason);
  }

  private void StartImpl()
  {
    this.State = ConnectionStates.Negotiating;
    this.NegotiationResult = new NegotiationData(this);
    this.NegotiationResult.OnReceived = new Action<NegotiationData>(this.OnNegotiationDataReceived);
    this.NegotiationResult.OnError = new Action<NegotiationData, string>(this.OnNegotiationError);
    this.NegotiationResult.Start();
  }

  private void OnNegotiationDataReceived(NegotiationData data)
  {
    int num = -1;
    for (int index = 0; index < this.ClientProtocols.Length && num == -1; ++index)
    {
      if (data.ProtocolVersion == this.ClientProtocols[index])
        num = index;
    }
    if (num == -1)
    {
      num = 2;
      HTTPManager.Logger.Warning("SignalR Connection", "Unknown protocol version: " + data.ProtocolVersion);
    }
    this.Protocol = (ProtocolVersions) num;
    if (data.TryWebSockets)
    {
      this.Transport = (TransportBase) new WebSocketTransport(this);
      this.NextProtocolToTry = SupportedProtocols.ServerSentEvents;
    }
    else
    {
      this.Transport = (TransportBase) new ServerSentEventsTransport(this);
      this.NextProtocolToTry = SupportedProtocols.HTTP;
    }
    this.State = ConnectionStates.Connecting;
    this.TransportConnectionStartedAt = new DateTime?(DateTime.UtcNow);
    this.Transport.Connect();
  }

  private void OnNegotiationError(NegotiationData data, string error)
  {
    ((IConnection) this).Error(error);
  }

  public void Close()
  {
    if (this.State == ConnectionStates.Closed)
      return;
    this.State = ConnectionStates.Closed;
    this.ReconnectStarted = false;
    this.TransportConnectionStartedAt = new DateTime?();
    if (this.Transport != null)
    {
      this.Transport.Abort();
      this.Transport = (TransportBase) null;
    }
    this.NegotiationResult = (NegotiationData) null;
    HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    this.LastReceivedMessage = (MultiMessage) null;
    if (this.Hubs != null)
    {
      for (int index = 0; index < this.Hubs.Length; ++index)
        ((IHub) this.Hubs[index]).Close();
    }
    if (this.BufferedMessages != null)
    {
      this.BufferedMessages.Clear();
      this.BufferedMessages = (List<IServerMessage>) null;
    }
    if (this.OnClosed == null)
      return;
    try
    {
      this.OnClosed(this);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("SignalR Connection", "OnClosed", ex);
    }
  }

  public void Reconnect()
  {
    if (this.ReconnectStarted)
      return;
    this.ReconnectStarted = true;
    if (this.State != ConnectionStates.Reconnecting)
      this.ReconnectStartedAt = DateTime.UtcNow;
    this.State = ConnectionStates.Reconnecting;
    HTTPManager.Logger.Warning("SignalR Connection", "Reconnecting");
    this.Transport.Reconnect();
    if (this.PingRequest != null)
      this.PingRequest.Abort();
    if (this.OnReconnecting == null)
      return;
    try
    {
      this.OnReconnecting(this);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("SignalR Connection", "OnReconnecting", ex);
    }
  }

  public bool Send(object arg)
  {
    if (arg == null)
      throw new ArgumentNullException(nameof (arg));
    lock (this.SyncRoot)
    {
      if (this.State != ConnectionStates.Connected)
        return false;
      string jsonStr = this.JsonEncoder.Encode(arg);
      if (string.IsNullOrEmpty(jsonStr))
        HTTPManager.Logger.Error("SignalR Connection", "Failed to JSon encode the given argument. Please try to use an advanced JSon encoder(check the documentation how you can do it).");
      else
        this.Transport.Send(jsonStr);
    }
    return true;
  }

  public bool SendJson(string json)
  {
    if (json == null)
      throw new ArgumentNullException(nameof (json));
    lock (this.SyncRoot)
    {
      if (this.State != ConnectionStates.Connected)
        return false;
      this.Transport.Send(json);
    }
    return true;
  }

  void IConnection.OnMessage(IServerMessage msg)
  {
    if (this.State == ConnectionStates.Closed)
      return;
    if (this.State == ConnectionStates.Connecting)
    {
      if (this.BufferedMessages == null)
        this.BufferedMessages = new List<IServerMessage>();
      this.BufferedMessages.Add(msg);
    }
    else
    {
      this.LastMessageReceivedAt = DateTime.UtcNow;
      switch (msg.Type)
      {
        case MessageTypes.KeepAlive:
          break;
        case MessageTypes.Data:
          if (this.OnNonHubMessage == null)
            break;
          this.OnNonHubMessage(this, (msg as DataMessage).Data);
          break;
        case MessageTypes.Multiple:
          this.LastReceivedMessage = msg as MultiMessage;
          if (this.LastReceivedMessage.IsInitialization)
            HTTPManager.Logger.Information("SignalR Connection", "OnMessage - Init");
          if (this.LastReceivedMessage.GroupsToken != null)
            this.GroupsToken = this.LastReceivedMessage.GroupsToken;
          if (this.LastReceivedMessage.ShouldReconnect)
          {
            HTTPManager.Logger.Information("SignalR Connection", "OnMessage - Should Reconnect");
            this.Reconnect();
          }
          if (this.LastReceivedMessage.Data == null)
            break;
          for (int index = 0; index < this.LastReceivedMessage.Data.Count; ++index)
            ((IConnection) this).OnMessage(this.LastReceivedMessage.Data[index]);
          break;
        case MessageTypes.Result:
        case MessageTypes.Failure:
        case MessageTypes.Progress:
          ulong invocationId = (msg as IHubMessage).InvocationId;
          Hub hub1 = this.FindHub(invocationId);
          if (hub1 != null)
          {
            ((IHub) hub1).OnMessage(msg);
            break;
          }
          HTTPManager.Logger.Warning("SignalR Connection", $"No Hub found for Progress message! Id: {invocationId.ToString()}");
          break;
        case MessageTypes.MethodCall:
          MethodCallMessage msg1 = msg as MethodCallMessage;
          Hub hub2 = this[msg1.Hub];
          if (hub2 != null)
          {
            ((IHub) hub2).OnMethod(msg1);
            break;
          }
          HTTPManager.Logger.Warning("SignalR Connection", $"Hub \"{msg1.Hub}\" not found!");
          break;
        default:
          HTTPManager.Logger.Warning("SignalR Connection", "Unknown message type received: " + msg.Type.ToString());
          break;
      }
    }
  }

  void IConnection.TransportStarted()
  {
    if (this.State != ConnectionStates.Connecting)
      return;
    this.InitOnStart();
    if (this.OnConnected != null)
    {
      try
      {
        this.OnConnected(this);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception("SignalR Connection", "OnOpened", ex);
      }
    }
    if (this.BufferedMessages == null)
      return;
    for (int index = 0; index < this.BufferedMessages.Count; ++index)
      ((IConnection) this).OnMessage(this.BufferedMessages[index]);
    this.BufferedMessages.Clear();
    this.BufferedMessages = (List<IServerMessage>) null;
  }

  void IConnection.TransportReconnected()
  {
    if (this.State != ConnectionStates.Reconnecting)
      return;
    HTTPManager.Logger.Information("SignalR Connection", "Transport Reconnected");
    this.InitOnStart();
    if (this.OnReconnected == null)
      return;
    try
    {
      this.OnReconnected(this);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("SignalR Connection", "OnReconnected", ex);
    }
  }

  void IConnection.TransportAborted() => this.Close();

  void IConnection.Error(string reason)
  {
    if (this.State == ConnectionStates.Closed)
      return;
    HTTPManager.Logger.Error("SignalR Connection", reason);
    this.ReconnectStarted = false;
    if (this.OnError != null)
      this.OnError(this, reason);
    if (this.State == ConnectionStates.Connected || this.State == ConnectionStates.Reconnecting)
    {
      this.Reconnect();
    }
    else
    {
      if (this.State == ConnectionStates.Connecting && this.TryFallbackTransport())
        return;
      this.Close();
    }
  }

  Uri IConnection.BuildUri(RequestTypes type)
  {
    return ((IConnection) this).BuildUri(type, (TransportBase) null);
  }

  Uri IConnection.BuildUri(RequestTypes type, TransportBase transport)
  {
    lock (this.SyncRoot)
    {
      this.queryBuilder.Length = 0;
      UriBuilder uriBuilder = new UriBuilder(this.Uri);
      if (!uriBuilder.Path.EndsWith("/"))
        uriBuilder.Path += "/";
      this.RequestCounter %= ulong.MaxValue;
      switch (type)
      {
        case RequestTypes.Negotiate:
          uriBuilder.Path += "negotiate";
          goto default;
        case RequestTypes.Connect:
          if (transport != null && transport.Type == TransportTypes.WebSocket)
            uriBuilder.Scheme = HTTPProtocolFactory.IsSecureProtocol(this.Uri) ? "wss" : "ws";
          uriBuilder.Path += "connect";
          goto default;
        case RequestTypes.Start:
          uriBuilder.Path += "start";
          goto default;
        case RequestTypes.Poll:
          uriBuilder.Path += "poll";
          if (this.LastReceivedMessage != null)
          {
            this.queryBuilder.Append("messageId=");
            this.queryBuilder.Append(this.LastReceivedMessage.MessageId);
            goto default;
          }
          goto default;
        case RequestTypes.Send:
          uriBuilder.Path += "send";
          goto default;
        case RequestTypes.Reconnect:
          if (transport != null && transport.Type == TransportTypes.WebSocket)
            uriBuilder.Scheme = HTTPProtocolFactory.IsSecureProtocol(this.Uri) ? "wss" : "ws";
          uriBuilder.Path += "reconnect";
          if (this.LastReceivedMessage != null)
          {
            this.queryBuilder.Append("messageId=");
            this.queryBuilder.Append(this.LastReceivedMessage.MessageId);
          }
          if (!string.IsNullOrEmpty(this.GroupsToken))
          {
            if (this.queryBuilder.Length > 0)
              this.queryBuilder.Append("&");
            this.queryBuilder.Append("groupsToken=");
            this.queryBuilder.Append(this.GroupsToken);
            goto default;
          }
          goto default;
        case RequestTypes.Abort:
          uriBuilder.Path += "abort";
          goto default;
        case RequestTypes.Ping:
          uriBuilder.Path += "ping";
          this.queryBuilder.Append("&tid=");
          this.queryBuilder.Append(this.RequestCounter++.ToString());
          this.queryBuilder.Append("&_=");
          this.queryBuilder.Append(this.Timestamp.ToString());
          break;
        default:
          if (this.queryBuilder.Length > 0)
            this.queryBuilder.Append("&");
          this.queryBuilder.Append("tid=");
          this.queryBuilder.Append(this.RequestCounter++.ToString());
          this.queryBuilder.Append("&_=");
          this.queryBuilder.Append(this.Timestamp.ToString());
          if (transport != null)
          {
            this.queryBuilder.Append("&transport=");
            this.queryBuilder.Append(transport.Name);
          }
          this.queryBuilder.Append("&clientProtocol=");
          this.queryBuilder.Append(this.ClientProtocols[(int) this.Protocol]);
          if (this.NegotiationResult != null && !string.IsNullOrEmpty(this.NegotiationResult.ConnectionToken))
          {
            this.queryBuilder.Append("&connectionToken=");
            this.queryBuilder.Append(this.NegotiationResult.ConnectionToken);
          }
          if (this.Hubs != null && this.Hubs.Length != 0)
          {
            this.queryBuilder.Append("&connectionData=");
            this.queryBuilder.Append(this.ConnectionData);
            break;
          }
          break;
      }
      if (this.AdditionalQueryParams != null && this.AdditionalQueryParams.Count > 0)
        this.queryBuilder.Append(this.QueryParams);
      uriBuilder.Query = this.queryBuilder.ToString();
      this.queryBuilder.Length = 0;
      return uriBuilder.Uri;
    }
  }

  HTTPRequest IConnection.PrepareRequest(HTTPRequest req, RequestTypes type)
  {
    if (req != null && this.AuthenticationProvider != null)
      this.AuthenticationProvider.PrepareRequest(req, type);
    if (this.RequestPreparator != null)
      this.RequestPreparator(this, req, type);
    return req;
  }

  string IConnection.ParseResponse(string responseStr)
  {
    if (!(Json.Decode(responseStr) is Dictionary<string, object> dictionary))
    {
      ((IConnection) this).Error("Failed to parse Start response: " + responseStr);
      return string.Empty;
    }
    object obj;
    if (dictionary.TryGetValue("Response", out obj) && obj != null)
      return obj.ToString();
    ((IConnection) this).Error("No 'Response' key found in response: " + responseStr);
    return string.Empty;
  }

  void IHeartbeat.OnHeartbeatUpdate(TimeSpan dif)
  {
    if (this.State == ConnectionStates.Connected)
    {
      if (this.Transport.SupportsKeepAlive)
      {
        TimeSpan? keepAliveTimeout = this.NegotiationResult.KeepAliveTimeout;
        if (keepAliveTimeout.HasValue)
        {
          TimeSpan timeSpan = DateTime.UtcNow - this.LastMessageReceivedAt;
          keepAliveTimeout = this.NegotiationResult.KeepAliveTimeout;
          if ((keepAliveTimeout.HasValue ? (timeSpan >= (keepAliveTimeout ?? default) ? 1 : 0) : 0) != 0)
            this.Reconnect();
        }
      }
      if (this.PingRequest != null || !(DateTime.UtcNow - this.LastPingSentAt >= this.PingInterval))
        return;
      this.Ping();
    }
    else
    {
      if (this.TransportConnectionStartedAt.HasValue)
      {
        DateTime utcNow = DateTime.UtcNow;
        DateTime? connectionStartedAt = this.TransportConnectionStartedAt;
        TimeSpan? nullable = connectionStartedAt.HasValue ? new TimeSpan?(utcNow - connectionStartedAt ?? default) : new TimeSpan?();
        TimeSpan transportConnectTimeout = this.NegotiationResult.TransportConnectTimeout;
        if ((nullable.HasValue ? ((nullable ?? default) >= transportConnectTimeout ? 1 : 0) : 0) != 0)
        {
          HTTPManager.Logger.Warning("SignalR Connection", "OnHeartbeatUpdate - Transport failed to connect in the given time!");
          ((IConnection) this).Error("Transport failed to connect in the given time!");
        }
      }
      if (!this.ReconnectStarted || !(DateTime.UtcNow - this.ReconnectStartedAt >= this.NegotiationResult.DisconnectTimeout))
        return;
      HTTPManager.Logger.Warning("SignalR Connection", "OnHeartbeatUpdate - Failed to reconnect in the given time!");
      this.Close();
    }
  }

  private void InitOnStart()
  {
    this.State = ConnectionStates.Connected;
    this.ReconnectStarted = false;
    this.TransportConnectionStartedAt = new DateTime?();
    this.LastPingSentAt = DateTime.UtcNow;
    this.LastMessageReceivedAt = DateTime.UtcNow;
    HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
  }

  private Hub FindHub(ulong msgId)
  {
    if (this.Hubs != null)
    {
      for (int index = 0; index < this.Hubs.Length; ++index)
      {
        if (((IHub) this.Hubs[index]).HasSentMessageId(msgId))
          return this.Hubs[index];
      }
    }
    return (Hub) null;
  }

  private bool TryFallbackTransport()
  {
    if (this.State != ConnectionStates.Connecting)
      return false;
    if (this.BufferedMessages != null)
      this.BufferedMessages.Clear();
    this.Transport.Stop();
    this.Transport = (TransportBase) null;
    switch (this.NextProtocolToTry)
    {
      case SupportedProtocols.Unknown:
        return false;
      case SupportedProtocols.HTTP:
        this.Transport = (TransportBase) new PollingTransport(this);
        this.NextProtocolToTry = SupportedProtocols.Unknown;
        break;
      case SupportedProtocols.WebSocket:
        this.Transport = (TransportBase) new WebSocketTransport(this);
        break;
      case SupportedProtocols.ServerSentEvents:
        this.Transport = (TransportBase) new ServerSentEventsTransport(this);
        this.NextProtocolToTry = SupportedProtocols.HTTP;
        break;
    }
    this.TransportConnectionStartedAt = new DateTime?(DateTime.UtcNow);
    this.Transport.Connect();
    if (this.PingRequest != null)
      this.PingRequest.Abort();
    return true;
  }

  private void AdditionalQueryParams_CollectionChanged(
    object sender,
    NotifyCollectionChangedEventArgs e)
  {
    this.BuiltQueryParams = (string) null;
  }

  private void Ping()
  {
    HTTPManager.Logger.Information("SignalR Connection", "Sending Ping request.");
    this.PingRequest = new HTTPRequest(((IConnection) this).BuildUri(RequestTypes.Ping), new OnRequestFinishedDelegate(this.OnPingRequestFinished));
    this.PingRequest.ConnectTimeout = this.PingInterval;
    ((IConnection) this).PrepareRequest(this.PingRequest, RequestTypes.Ping);
    this.PingRequest.Send();
    this.LastPingSentAt = DateTime.UtcNow;
  }

  private void OnPingRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    this.PingRequest = (HTTPRequest) null;
    string reason = string.Empty;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (resp.IsSuccess)
        {
          string response = ((IConnection) this).ParseResponse(resp.DataAsText);
          if (response != "pong")
          {
            reason = "Wrong answer for ping request: " + response;
            break;
          }
          HTTPManager.Logger.Information("SignalR Connection", "Pong received.");
          break;
        }
        reason = $"Ping - Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
        break;
      case HTTPRequestStates.Error:
        reason = "Ping - Request Finished with Error! " + (req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception");
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        reason = "Ping - Connection Timed Out!";
        break;
      case HTTPRequestStates.TimedOut:
        reason = "Ping - Processing the request Timed Out!";
        break;
    }
    if (string.IsNullOrEmpty(reason))
      return;
    ((IConnection) this).Error(reason);
  }
}
