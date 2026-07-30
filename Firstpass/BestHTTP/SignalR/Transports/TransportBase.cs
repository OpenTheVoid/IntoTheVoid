// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Transports.TransportBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.JsonEncoders;
using BestHTTP.SignalR.Messages;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Transports;

public abstract class TransportBase
{
  private const int MaxRetryCount = 5;
  public TransportStates _state;

  public string Name { get; protected set; }

  public abstract bool SupportsKeepAlive { get; }

  public abstract TransportTypes Type { get; }

  public IConnection Connection { get; protected set; }

  public TransportStates State
  {
    get => this._state;
    protected set
    {
      TransportStates state = this._state;
      this._state = value;
      if (this.OnStateChanged == null)
        return;
      this.OnStateChanged(this, state, this._state);
    }
  }

  public event OnTransportStateChangedDelegate OnStateChanged;

  public TransportBase(string name, BestHTTP.SignalR.Connection connection)
  {
    this.Name = name;
    this.Connection = (IConnection) connection;
    this.State = TransportStates.Initial;
  }

  public abstract void Connect();

  public abstract void Stop();

  protected abstract void SendImpl(string json);

  protected abstract void Started();

  protected abstract void Aborted();

  protected void OnConnected()
  {
    if (this.State != TransportStates.Reconnecting)
    {
      this.Start();
    }
    else
    {
      this.Connection.TransportReconnected();
      this.Started();
      this.State = TransportStates.Started;
    }
  }

  protected void Start()
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, "Sending Start Request");
    this.State = TransportStates.Starting;
    if (this.Connection.Protocol > ProtocolVersions.Protocol_2_0)
    {
      HTTPRequest req = new HTTPRequest(this.Connection.BuildUri(RequestTypes.Start, this), HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnStartRequestFinished));
      req.Tag = (object) 0;
      req.DisableRetry = true;
      req.Timeout = this.Connection.NegotiationResult.ConnectionTimeout + TimeSpan.FromSeconds(10.0);
      this.Connection.PrepareRequest(req, RequestTypes.Start);
      req.Send();
    }
    else
    {
      this.State = TransportStates.Started;
      this.Started();
      this.Connection.TransportStarted();
    }
  }

  private void OnStartRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    if (req.State == HTTPRequestStates.Finished)
    {
      if (resp.IsSuccess)
      {
        HTTPManager.Logger.Information("Transport - " + this.Name, "Start - Returned: " + resp.DataAsText);
        string response = this.Connection.ParseResponse(resp.DataAsText);
        if (response != "started")
        {
          this.Connection.Error($"Expected 'started' response, but '{response}' found!");
          return;
        }
        this.State = TransportStates.Started;
        this.Started();
        this.Connection.TransportStarted();
        return;
      }
      HTTPManager.Logger.Warning("Transport - " + this.Name, $"Start - request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText} Uri: {req.CurrentUri}");
    }
    HTTPManager.Logger.Information("Transport - " + this.Name, "Start request state: " + req.State.ToString());
    int tag = (int) req.Tag;
    int num = tag + 1;
    if (tag < 5)
    {
      req.Tag = (object) num;
      req.Send();
    }
    else
      this.Connection.Error("Failed to send Start request.");
  }

  public virtual void Abort()
  {
    if (this.State != TransportStates.Started)
      return;
    this.State = TransportStates.Closing;
    HTTPRequest req = new HTTPRequest(this.Connection.BuildUri(RequestTypes.Abort, this), HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnAbortRequestFinished));
    req.Tag = (object) 0;
    req.DisableRetry = true;
    this.Connection.PrepareRequest(req, RequestTypes.Abort);
    req.Send();
  }

  protected void AbortFinished()
  {
    this.State = TransportStates.Closed;
    this.Connection.TransportAborted();
    this.Aborted();
  }

  private void OnAbortRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    if (req.State == HTTPRequestStates.Finished)
    {
      if (resp.IsSuccess)
      {
        HTTPManager.Logger.Information("Transport - " + this.Name, "Abort - Returned: " + resp.DataAsText);
        if (this.State != TransportStates.Closing)
          return;
        this.AbortFinished();
        return;
      }
      HTTPManager.Logger.Warning("Transport - " + this.Name, $"Abort - Handshake request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText} Uri: {req.CurrentUri}");
    }
    HTTPManager.Logger.Information("Transport - " + this.Name, "Abort request state: " + req.State.ToString());
    int tag = (int) req.Tag;
    int num = tag + 1;
    if (tag < 5)
    {
      req.Tag = (object) num;
      req.Send();
    }
    else
      this.Connection.Error("Failed to send Abort request!");
  }

  public void Send(string jsonStr)
  {
    try
    {
      HTTPManager.Logger.Information("Transport - " + this.Name, "Sending: " + jsonStr);
      this.SendImpl(jsonStr);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("Transport - " + this.Name, nameof (Send), ex);
    }
  }

  public void Reconnect()
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, "Reconnecting");
    this.Stop();
    this.State = TransportStates.Reconnecting;
    this.Connect();
  }

  public static IServerMessage Parse(IJsonEncoder encoder, string json)
  {
    if (string.IsNullOrEmpty(json))
    {
      HTTPManager.Logger.Error("MessageFactory", "Parse - called with empty or null string!");
      return (IServerMessage) null;
    }
    if (json.Length == 2 && json == "{}")
      return (IServerMessage) new KeepAliveMessage();
    IDictionary<string, object> data;
    try
    {
      data = encoder.DecodeMessage(json);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("MessageFactory", "Parse - encoder.DecodeMessage", ex);
      return (IServerMessage) null;
    }
    if (data == null)
    {
      HTTPManager.Logger.Error("MessageFactory", $"Parse - Json Decode failed for json string: \"{json}\"");
      return (IServerMessage) null;
    }
    IServerMessage serverMessage = data.ContainsKey("C") ? (IServerMessage) new MultiMessage() : (data.ContainsKey("E") ? (IServerMessage) new FailureMessage() : (IServerMessage) new ResultMessage());
    serverMessage.Parse((object) data);
    return serverMessage;
  }
}
