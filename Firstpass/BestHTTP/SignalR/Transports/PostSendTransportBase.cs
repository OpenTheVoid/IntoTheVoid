// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Transports.PostSendTransportBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Forms;
using BestHTTP.SignalR.Messages;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Transports;

public abstract class PostSendTransportBase : TransportBase
{
  protected List<HTTPRequest> sendRequestQueue = new List<HTTPRequest>();

  public PostSendTransportBase(string name, BestHTTP.SignalR.Connection con)
    : base(name, con)
  {
  }

  protected override void SendImpl(string json)
  {
    HTTPRequest req = new HTTPRequest(this.Connection.BuildUri(RequestTypes.Send, (TransportBase) this), HTTPMethods.Post, true, true, new OnRequestFinishedDelegate(this.OnSendRequestFinished));
    req.FormUsage = HTTPFormUsage.UrlEncoded;
    req.AddField("data", json);
    this.Connection.PrepareRequest(req, RequestTypes.Send);
    req.Priority = -1;
    req.Send();
    this.sendRequestQueue.Add(req);
  }

  private void OnSendRequestFinished(HTTPRequest req, HTTPResponse resp)
  {
    this.sendRequestQueue.Remove(req);
    string reason = string.Empty;
    switch (req.State)
    {
      case HTTPRequestStates.Finished:
        if (resp.IsSuccess)
        {
          HTTPManager.Logger.Information("Transport - " + this.Name, "Send - Request Finished Successfully! " + resp.DataAsText);
          if (!string.IsNullOrEmpty(resp.DataAsText))
          {
            IServerMessage msg = TransportBase.Parse(this.Connection.JsonEncoder, resp.DataAsText);
            if (msg != null)
            {
              this.Connection.OnMessage(msg);
              break;
            }
            break;
          }
          break;
        }
        reason = $"Send - Request Finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}";
        break;
      case HTTPRequestStates.Error:
        reason = "Send - Request Finished with Error! " + (req.Exception != null ? $"{req.Exception.Message}\n{req.Exception.StackTrace}" : "No Exception");
        break;
      case HTTPRequestStates.Aborted:
        reason = "Send - Request Aborted!";
        break;
      case HTTPRequestStates.ConnectionTimedOut:
        reason = "Send - Connection Timed Out!";
        break;
      case HTTPRequestStates.TimedOut:
        reason = "Send - Processing the request Timed Out!";
        break;
    }
    if (string.IsNullOrEmpty(reason))
      return;
    this.Connection.Error(reason);
  }
}
