// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Transports.ServerSentEventsTransport
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.ServerSentEvents;
using BestHTTP.SignalR.Messages;

#nullable disable
namespace BestHTTP.SignalR.Transports;

public sealed class ServerSentEventsTransport(BestHTTP.SignalR.Connection con) : 
  PostSendTransportBase("serverSentEvents", con)
{
  private EventSource EventSource;

  public override bool SupportsKeepAlive => true;

  public override TransportTypes Type => TransportTypes.ServerSentEvents;

  public override void Connect()
  {
    if (this.EventSource != null)
    {
      HTTPManager.Logger.Warning(nameof (ServerSentEventsTransport), "Start - EventSource already created!");
    }
    else
    {
      if (this.State != TransportStates.Reconnecting)
        this.State = TransportStates.Connecting;
      this.EventSource = new EventSource(this.Connection.BuildUri(this.State == TransportStates.Reconnecting ? RequestTypes.Reconnect : RequestTypes.Connect, (TransportBase) this));
      this.EventSource.OnOpen += new OnGeneralEventDelegate(this.OnEventSourceOpen);
      this.EventSource.OnMessage += new OnMessageDelegate(this.OnEventSourceMessage);
      this.EventSource.OnError += new BestHTTP.ServerSentEvents.OnErrorDelegate(this.OnEventSourceError);
      this.EventSource.OnClosed += new OnGeneralEventDelegate(this.OnEventSourceClosed);
      this.EventSource.OnRetry += (OnRetryDelegate) (es => false);
      this.EventSource.Open();
    }
  }

  public override void Stop()
  {
    this.EventSource.OnOpen -= new OnGeneralEventDelegate(this.OnEventSourceOpen);
    this.EventSource.OnMessage -= new OnMessageDelegate(this.OnEventSourceMessage);
    this.EventSource.OnError -= new BestHTTP.ServerSentEvents.OnErrorDelegate(this.OnEventSourceError);
    this.EventSource.OnClosed -= new OnGeneralEventDelegate(this.OnEventSourceClosed);
    this.EventSource.Close();
    this.EventSource = (EventSource) null;
  }

  protected override void Started()
  {
  }

  public override void Abort()
  {
    base.Abort();
    this.EventSource.Close();
  }

  protected override void Aborted()
  {
    if (this.State != TransportStates.Closing)
      return;
    this.State = TransportStates.Closed;
  }

  private void OnEventSourceOpen(EventSource eventSource)
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, nameof (OnEventSourceOpen));
  }

  private void OnEventSourceMessage(EventSource eventSource, Message message)
  {
    if (message.Data.Equals("initialized"))
    {
      this.OnConnected();
    }
    else
    {
      IServerMessage msg = TransportBase.Parse(this.Connection.JsonEncoder, message.Data);
      if (msg == null)
        return;
      this.Connection.OnMessage(msg);
    }
  }

  private void OnEventSourceError(EventSource eventSource, string error)
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, nameof (OnEventSourceError));
    if (this.State == TransportStates.Reconnecting)
    {
      this.Connect();
    }
    else
    {
      if (this.State == TransportStates.Closed)
        return;
      if (this.State == TransportStates.Closing)
        this.State = TransportStates.Closed;
      else
        this.Connection.Error(error);
    }
  }

  private void OnEventSourceClosed(EventSource eventSource)
  {
    HTTPManager.Logger.Information("Transport - " + this.Name, nameof (OnEventSourceClosed));
    this.OnEventSourceError(eventSource, "EventSource Closed!");
  }
}
