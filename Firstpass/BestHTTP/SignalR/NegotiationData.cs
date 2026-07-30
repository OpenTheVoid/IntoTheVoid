// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.NegotiationData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR;

public sealed class NegotiationData
{
  public Action<NegotiationData> OnReceived;
  public Action<NegotiationData, string> OnError;
  private HTTPRequest NegotiationRequest;
  private IConnection Connection;

  public string Url { get; private set; }

  public string WebSocketServerUrl { get; private set; }

  public string ConnectionToken { get; private set; }

  public string ConnectionId { get; private set; }

  public TimeSpan? KeepAliveTimeout { get; private set; }

  public TimeSpan DisconnectTimeout { get; private set; }

  public TimeSpan ConnectionTimeout { get; private set; }

  public bool TryWebSockets { get; private set; }

  public string ProtocolVersion { get; private set; }

  public TimeSpan TransportConnectTimeout { get; private set; }

  public TimeSpan LongPollDelay { get; private set; }

  public NegotiationData(BestHTTP.SignalR.Connection connection)
  {
    this.Connection = (IConnection) connection;
  }

  public void Start()
  {
    this.NegotiationRequest = new HTTPRequest(this.Connection.BuildUri(RequestTypes.Negotiate), HTTPMethods.Get, true, true, new OnRequestFinishedDelegate(this.OnNegotiationRequestFinished));
    this.Connection.PrepareRequest(this.NegotiationRequest, RequestTypes.Negotiate);
    this.NegotiationRequest.Send();
    HTTPManager.Logger.Information(nameof (NegotiationData), "Negotiation request sent");
  }

  public void Abort()
  {
    if (this.NegotiationRequest == null)
      return;
    this.OnReceived = (Action<NegotiationData>) null;
    this.OnError = (Action<NegotiationData, string>) null;
    this.NegotiationRequest.Abort();
  }

  private void OnNegotiationRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    this.NegotiationRequest = (HTTPRequest) null;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (resp.IsSuccess)
        {
          HTTPManager.Logger.Information(nameof (NegotiationData), "Negotiation data arrived: " + resp.DataAsText);
          int startIndex = resp.DataAsText.IndexOf("{");
          if (startIndex < 0)
          {
            this.RaiseOnError("Invalid negotiation text: " + resp.DataAsText);
            break;
          }
          if (this.Parse(resp.DataAsText.Substring(startIndex)) == null)
          {
            this.RaiseOnError("Parsing Negotiation data failed: " + resp.DataAsText);
            break;
          }
          if (this.OnReceived == null)
            break;
          this.OnReceived(this);
          this.OnReceived = (Action<NegotiationData>) null;
          break;
        }
        this.RaiseOnError($"Negotiation request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText} Uri: {req.CurrentUri}");
        break;
      case HTTPRequestStates.Error:
        this.RaiseOnError(req.Exception != null ? $"{req.Exception.Message} {req.Exception.StackTrace}" : string.Empty);
        break;
      default:
        this.RaiseOnError(req.State.ToString());
        break;
    }
  }

  private void RaiseOnError(string err)
  {
    HTTPManager.Logger.Error(nameof (NegotiationData), "Negotiation request failed with error: " + err);
    if (this.OnError == null)
      return;
    this.OnError(this, err);
    this.OnError = (Action<NegotiationData, string>) null;
  }

  private NegotiationData Parse(string str)
  {
    bool success = false;
    Dictionary<string, object> from = Json.Decode(str, ref success) as Dictionary<string, object>;
    if (!success)
      return (NegotiationData) null;
    try
    {
      this.Url = NegotiationData.GetString(from, "Url");
      if (from.ContainsKey("webSocketServerUrl"))
        this.WebSocketServerUrl = NegotiationData.GetString(from, "webSocketServerUrl");
      this.ConnectionToken = Uri.EscapeDataString(NegotiationData.GetString(from, "ConnectionToken"));
      this.ConnectionId = NegotiationData.GetString(from, "ConnectionId");
      if (from.ContainsKey("KeepAliveTimeout"))
        this.KeepAliveTimeout = new TimeSpan?(TimeSpan.FromSeconds(NegotiationData.GetDouble(from, "KeepAliveTimeout")));
      this.DisconnectTimeout = TimeSpan.FromSeconds(NegotiationData.GetDouble(from, "DisconnectTimeout"));
      this.ConnectionTimeout = !from.ContainsKey("ConnectionTimeout") ? TimeSpan.FromSeconds(120.0) : TimeSpan.FromSeconds(NegotiationData.GetDouble(from, "ConnectionTimeout"));
      this.TryWebSockets = (bool) NegotiationData.Get(from, "TryWebSockets");
      this.ProtocolVersion = NegotiationData.GetString(from, "ProtocolVersion");
      this.TransportConnectTimeout = TimeSpan.FromSeconds(NegotiationData.GetDouble(from, "TransportConnectTimeout"));
      if (from.ContainsKey("LongPollDelay"))
        this.LongPollDelay = TimeSpan.FromSeconds(NegotiationData.GetDouble(from, "LongPollDelay"));
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception(nameof (NegotiationData), nameof (Parse), ex);
      return (NegotiationData) null;
    }
    return this;
  }

  private static object Get(Dictionary<string, object> from, string key)
  {
    object obj;
    if (!from.TryGetValue(key, out obj))
      throw new Exception($"Can't get {key} from Negotiation data!");
    return obj;
  }

  private static string GetString(Dictionary<string, object> from, string key)
  {
    return NegotiationData.Get(from, key) as string;
  }

  private static List<string> GetStringList(Dictionary<string, object> from, string key)
  {
    List<object> objectList = NegotiationData.Get(from, key) as List<object>;
    List<string> stringList = new List<string>(objectList.Count);
    for (int index = 0; index < objectList.Count; ++index)
    {
      if (objectList[index] is string str)
        stringList.Add(str);
    }
    return stringList;
  }

  private static int GetInt(Dictionary<string, object> from, string key)
  {
    return (int) (double) NegotiationData.Get(from, key);
  }

  private static double GetDouble(Dictionary<string, object> from, string key)
  {
    return (double) NegotiationData.Get(from, key);
  }
}
