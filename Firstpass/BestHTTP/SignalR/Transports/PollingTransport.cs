// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Transports.PollingTransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using BestHTTP.SignalR.Messages;
using System;

#nullable disable
namespace BestHTTP.SignalR.Transports;

public sealed class PollingTransport : PostSendTransportBase, IHeartbeat
{
  private DateTime LastPoll;
  private TimeSpan PollDelay;
  private TimeSpan PollTimeout;
  private HTTPRequest pollRequest;

  public override bool SupportsKeepAlive => false;

  public override TransportTypes Type => TransportTypes.LongPoll;

  public PollingTransport(BestHTTP.SignalR.Connection connection)
    : base("longPolling", connection)
  {
    this.LastPoll = DateTime.MinValue;
    this.PollTimeout = connection.NegotiationResult.ConnectionTimeout + TimeSpan.FromSeconds(10.0);
  }

  public override void Connect()
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, "Sending Open Request");
    if (this.State != TransportStates.Reconnecting)
      this.State = TransportStates.Connecting;
    RequestTypes type = this.State == TransportStates.Reconnecting ? RequestTypes.Reconnect : RequestTypes.Connect;
    HTTPRequest req = new HTTPRequest(this.Connection.BuildUri(type, (TransportBase) this), HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnConnectRequestFinished));
    this.Connection.PrepareRequest(req, type);
    req.Send();
  }

  public override void Stop()
  {
    HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    if (this.pollRequest == null)
      return;
    this.pollRequest.Abort();
    this.pollRequest = (HTTPRequest) null;
  }

  protected override void Started()
  {
    this.LastPoll = DateTime.UtcNow;
    HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
  }

  protected override void Aborted() => HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);

  private void OnConnectRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    string reason = string.Empty;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (resp.IsSuccess)
        {
          HTTPManager.Logger.Information("Transport - " + this.Name, "Connect - Request Finished Successfully! " + resp.DataAsText);
          this.OnConnected();
          IServerMessage msg = TransportBase.Parse(this.Connection.JsonEncoder, resp.DataAsText);
          if (msg != null)
          {
            this.Connection.OnMessage(msg);
            if (msg is MultiMessage multiMessage && multiMessage.PollDelay.HasValue)
            {
              this.PollDelay = multiMessage.PollDelay.Value;
              break;
            }
            break;
          }
          break;
        }
        reason = $"Connect - Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
        break;
      case HTTPRequestStates.Error:
        reason = "Connect - Request Finished with Error! " + (req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception");
        break;
      case HTTPRequestStates.Aborted:
        reason = "Connect - Request Aborted!";
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        reason = "Connect - Connection Timed Out!";
        break;
      case HTTPRequestStates.TimedOut:
        reason = "Connect - Processing the request Timed Out!";
        break;
    }
    if (string.IsNullOrEmpty(reason))
      return;
    this.Connection.Error(reason);
  }

  private void OnPollRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    if (req.State == HTTPRequestStates.Aborted)
    {
      HTTPManager.Logger.Warning("Transport - " + this.Name, "Poll - Request Aborted!");
    }
    else
    {
      this.pollRequest = (HTTPRequest) null;
      string reason = string.Empty;
      switch (req.State)
      {
        case HTTPRequestStates.Finished:
          if (resp.IsSuccess)
          {
            HTTPManager.Logger.Information("Transport - " + this.Name, "Poll - Request Finished Successfully! " + resp.DataAsText);
            IServerMessage msg = TransportBase.Parse(this.Connection.JsonEncoder, resp.DataAsText);
            if (msg != null)
            {
              this.Connection.OnMessage(msg);
              if (msg is MultiMessage multiMessage)
              {
                TimeSpan? pollDelay = multiMessage.PollDelay;
                if (pollDelay.HasValue)
                {
                  pollDelay = multiMessage.PollDelay;
                  this.PollDelay = pollDelay.Value;
                }
              }
              this.LastPoll = DateTime.UtcNow;
              break;
            }
            break;
          }
          reason = $"Poll - Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
          break;
        case HTTPRequestStates.Error:
          reason = "Poll - Request Finished with Error! " + (req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception");
          break;
        case HTTPRequestStates.ConnectionTimedOut:
          reason = "Poll - Connection Timed Out!";
          break;
        case HTTPRequestStates.TimedOut:
          reason = "Poll - Processing the request Timed Out!";
          break;
      }
      if (string.IsNullOrEmpty(reason))
        return;
      this.Connection.Error(reason);
    }
  }

  private void Poll()
  {
    this.pollRequest = new HTTPRequest(this.Connection.BuildUri(RequestTypes.Poll, (TransportBase) this), HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnPollRequestFinished));
    this.Connection.PrepareRequest(this.pollRequest, RequestTypes.Poll);
    this.pollRequest.Timeout = this.PollTimeout;
    this.pollRequest.Send();
  }

  void IHeartbeat.OnHeartbeatUpdate(TimeSpan dif)
  {
    if (this.State != TransportStates.Started || this.pollRequest != null || !(DateTime.UtcNow >= this.LastPoll + this.PollDelay + this.Connection.NegotiationResult.LongPollDelay))
      return;
    this.Poll();
  }
}
