// Decompiled with JetBrains decompiler
// Type: BestHTTP.ServerSentEvents.EventSource
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Extensions;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.ServerSentEvents;

public class EventSource : IHeartbeat
{
  private States _state;
  private Dictionary<string, OnEventDelegate> EventTable;
  private byte RetryCount;
  private DateTime RetryCalled;

  public Uri Uri { get; private set; }

  public States State
  {
    get => this._state;
    private set
    {
      States state = this._state;
      this._state = value;
      if (this.OnStateChanged == null)
        return;
      try
      {
        this.OnStateChanged(this, state, this._state);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (EventSource), "OnStateChanged", ex);
      }
    }
  }

  public TimeSpan ReconnectionTime { get; set; }

  public string LastEventId { get; private set; }

  public HTTPRequest InternalRequest { get; private set; }

  public event OnGeneralEventDelegate OnOpen;

  public event OnMessageDelegate OnMessage;

  public event OnErrorDelegate OnError;

  public event OnRetryDelegate OnRetry;

  public event OnGeneralEventDelegate OnClosed;

  public event OnStateChangedDelegate OnStateChanged;

  public EventSource(Uri uri)
  {
    this.Uri = uri;
    this.ReconnectionTime = TimeSpan.FromMilliseconds(2000.0);
    this.InternalRequest = new HTTPRequest(this.Uri, HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnRequestFinished));
    this.InternalRequest.SetHeader("Accept", "text/event-stream");
    this.InternalRequest.SetHeader("Cache-Control", "no-cache");
    this.InternalRequest.SetHeader("Accept-Encoding", "identity");
    this.InternalRequest.ProtocolHandler = SupportedProtocols.ServerSentEvents;
    this.InternalRequest.OnUpgraded = new OnRequestFinishedDelegate(this.OnUpgraded);
    this.InternalRequest.DisableRetry = true;
  }

  public void Open()
  {
    if (this.State != States.Initial && this.State != States.Retrying && this.State != States.Closed)
      return;
    this.State = States.Connecting;
    if (!string.IsNullOrEmpty(this.LastEventId))
      this.InternalRequest.SetHeader("Last-Event-ID", this.LastEventId);
    this.InternalRequest.Send();
  }

  public void Close()
  {
    if (this.State == States.Closing || this.State == States.Closed)
      return;
    this.State = States.Closing;
    if (this.InternalRequest != null)
      this.InternalRequest.Abort();
    else
      this.State = States.Closed;
  }

  public void On(string eventName, OnEventDelegate action)
  {
    if (this.EventTable == null)
      this.EventTable = new Dictionary<string, OnEventDelegate>();
    this.EventTable[eventName] = action;
  }

  public void Off(string eventName)
  {
    if (eventName == null || this.EventTable == null)
      return;
    this.EventTable.Remove(eventName);
  }

  private void CallOnError(string error, string msg)
  {
    if (this.OnError == null)
      return;
    try
    {
      this.OnError(this, error);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (EventSource), msg + " - OnError", ex);
    }
  }

  private bool CallOnRetry()
  {
    if (this.OnRetry != null)
    {
      try
      {
        return this.OnRetry(this);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (EventSource), nameof (CallOnRetry), ex);
      }
    }
    return true;
  }

  private void SetClosed(string msg)
  {
    this.State = States.Closed;
    if (this.OnClosed == null)
      return;
    try
    {
      this.OnClosed(this);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (EventSource), msg + " - OnClosed", ex);
    }
  }

  private void Retry()
  {
    if (this.RetryCount > (byte) 0 || !this.CallOnRetry())
    {
      this.SetClosed(nameof (Retry));
    }
    else
    {
      ++this.RetryCount;
      this.RetryCalled = DateTime.UtcNow;
      HTTPManager.Heartbeats.Subscribe((IHeartbeat) this);
      this.State = States.Retrying;
    }
  }

  private void OnUpgraded(HTTPRequest originalRequest, HTTPResponse response)
  {
    if (!(response is EventSourceResponse eventSourceResponse))
    {
      this.CallOnError("Not an EventSourceResponse!", nameof (OnUpgraded));
    }
    else
    {
      if (this.OnOpen != null)
      {
        try
        {
          this.OnOpen(this);
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (EventSource), "OnOpen", ex);
        }
      }
      eventSourceResponse.OnMessage += new Action<EventSourceResponse, Message>(this.OnMessageReceived);
      eventSourceResponse.StartReceive();
      this.RetryCount = (byte) 0;
      this.State = States.Open;
    }
  }

  private void OnRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    if (this.State == States.Closed)
      return;
    if (this.State == States.Closing || req.State == HTTPRequestStates.Aborted)
    {
      this.SetClosed(nameof (OnRequestFinished));
    }
    else
    {
      string error = string.Empty;
      bool flag = true;
      switch (req.State)
      {
        case HTTPRequestStates.Processing:
          flag = !resp.HasHeader("content-length");
          break;
        case HTTPRequestStates.Finished:
          if (resp.StatusCode == 200 && !resp.HasHeaderWithValue("content-type", "text/event-stream"))
          {
            error = "No Content-Type header with value 'text/event-stream' present.";
            flag = false;
          }
          if (flag && resp.StatusCode != 500 && resp.StatusCode != 502 && resp.StatusCode != 503 && resp.StatusCode != 504)
          {
            flag = false;
            error = $"Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
            break;
          }
          break;
        case HTTPRequestStates.Error:
          error = "Request Finished with Error! " + (req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception");
          break;
        case HTTPRequestStates.Aborted:
          error = "OnRequestFinished - Aborted without request. EventSource's State: " + this.State.ToString();
          break;
        case HTTPRequestStates.ConnectionTimedOut:
          error = "Connection Timed Out!";
          break;
        case HTTPRequestStates.TimedOut:
          error = "Processing the request Timed Out!";
          break;
      }
      if (this.State < States.Closing)
      {
        if (!string.IsNullOrEmpty(error))
          this.CallOnError(error, nameof (OnRequestFinished));
        if (flag)
          this.Retry();
        else
          this.SetClosed(nameof (OnRequestFinished));
      }
      else
        this.SetClosed(nameof (OnRequestFinished));
    }
  }

  private void OnMessageReceived(EventSourceResponse resp, Message message)
  {
    if (this.State >= States.Closing)
      return;
    if (message.Id != null)
      this.LastEventId = message.Id;
    if (message.Retry.TotalMilliseconds > 0.0)
      this.ReconnectionTime = message.Retry;
    if (string.IsNullOrEmpty(message.Data))
      return;
    if (this.OnMessage != null)
    {
      try
      {
        this.OnMessage(this, message);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception(nameof (EventSource), "OnMessageReceived - OnMessage", ex);
      }
    }
    OnEventDelegate onEventDelegate;
    if (this.EventTable == null || string.IsNullOrEmpty(message.Event) || !this.EventTable.TryGetValue(message.Event, out onEventDelegate))
      return;
    if (onEventDelegate == null)
      return;
    try
    {
      onEventDelegate(this, message);
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (EventSource), "OnMessageReceived - action", ex);
    }
  }

  void IHeartbeat.OnHeartbeatUpdate(TimeSpan dif)
  {
    if (this.State != States.Retrying)
    {
      HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    }
    else
    {
      if (!(DateTime.UtcNow - this.RetryCalled >= this.ReconnectionTime))
        return;
      this.Open();
      if (this.State != States.Connecting)
        this.SetClosed("OnHeartbeatUpdate");
      HTTPManager.Heartbeats.Unsubscribe((IHeartbeat) this);
    }
  }
}
