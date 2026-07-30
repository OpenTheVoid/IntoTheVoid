// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Hubs.Hub
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.Messages;
using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BestHTTP.SignalR.Hubs;

public class Hub : IHub
{
  private Dictionary<string, object> state;
  private Dictionary<ulong, ClientMessage> SentMessages = new Dictionary<ulong, ClientMessage>();
  private Dictionary<string, OnMethodCallCallbackDelegate> MethodTable = new Dictionary<string, OnMethodCallCallbackDelegate>();
  private StringBuilder builder = new StringBuilder();

  public string Name { get; private set; }

  public Dictionary<string, object> State
  {
    get
    {
      if (this.state == null)
        this.state = new Dictionary<string, object>();
      return this.state;
    }
  }

  public event OnMethodCallDelegate OnMethodCall;

  Connection IHub.Connection { get; set; }

  public Hub(string name)
    : this(name, (Connection) null)
  {
  }

  public Hub(string name, Connection manager)
  {
    this.Name = name;
    ((IHub) this).Connection = manager;
  }

  public void On(string method, OnMethodCallCallbackDelegate callback)
  {
    this.MethodTable[method] = callback;
  }

  public void Off(string method) => this.MethodTable[method] = (OnMethodCallCallbackDelegate) null;

  public bool Call(string method, params object[] args)
  {
    return this.Call(method, (OnMethodResultDelegate) null, (OnMethodFailedDelegate) null, (OnMethodProgressDelegate) null, args);
  }

  public bool Call(string method, OnMethodResultDelegate onResult, params object[] args)
  {
    return this.Call(method, onResult, (OnMethodFailedDelegate) null, (OnMethodProgressDelegate) null, args);
  }

  public bool Call(
    string method,
    OnMethodResultDelegate onResult,
    OnMethodFailedDelegate onResultError,
    params object[] args)
  {
    return this.Call(method, onResult, onResultError, (OnMethodProgressDelegate) null, args);
  }

  public bool Call(
    string method,
    OnMethodResultDelegate onResult,
    OnMethodProgressDelegate onProgress,
    params object[] args)
  {
    return this.Call(method, onResult, (OnMethodFailedDelegate) null, onProgress, args);
  }

  public bool Call(
    string method,
    OnMethodResultDelegate onResult,
    OnMethodFailedDelegate onResultError,
    OnMethodProgressDelegate onProgress,
    params object[] args)
  {
    IHub hub = (IHub) this;
    lock (hub.Connection.SyncRoot)
    {
      hub.Connection.ClientMessageCounter %= ulong.MaxValue;
      return hub.Call(new ClientMessage(this, method, args, hub.Connection.ClientMessageCounter++, onResult, onResultError, onProgress));
    }
  }

  bool IHub.Call(ClientMessage msg)
  {
    IHub hub = (IHub) this;
    lock (hub.Connection.SyncRoot)
    {
      if (!hub.Connection.SendJson(this.BuildMessage(msg)))
        return false;
      this.SentMessages.Add(msg.CallIdx, msg);
    }
    return true;
  }

  bool IHub.HasSentMessageId(ulong id) => this.SentMessages.ContainsKey(id);

  void IHub.Close() => this.SentMessages.Clear();

  void IHub.OnMethod(MethodCallMessage msg)
  {
    this.MergeState(msg.State);
    if (this.OnMethodCall != null)
    {
      try
      {
        this.OnMethodCall(this, msg.Method, msg.Arguments);
      }
      catch (Exception ex)
      {
        HTTPManager.Logger.Exception("Hub - " + this.Name, "IHub.OnMethod - OnMethodCall", ex);
      }
    }
    OnMethodCallCallbackDelegate callbackDelegate;
    if (this.MethodTable.TryGetValue(msg.Method, out callbackDelegate))
    {
      if (callbackDelegate != null)
      {
        try
        {
          callbackDelegate(this, msg);
          return;
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception("Hub - " + this.Name, "IHub.OnMethod - callback", ex);
          return;
        }
      }
    }
    HTTPManager.Logger.Warning("Hub - " + this.Name, $"[Client] {this.Name}.{msg.Method} (args: {msg.Arguments.Length})");
  }

  void IHub.OnMessage(IServerMessage msg)
  {
    ulong invocationId = (msg as IHubMessage).InvocationId;
    ClientMessage clientMessage;
    if (!this.SentMessages.TryGetValue(invocationId, out clientMessage))
    {
      HTTPManager.Logger.Warning("Hub - " + this.Name, "OnMessage - Sent message not found with id: " + invocationId.ToString());
    }
    else
    {
      switch (msg.Type)
      {
        case MessageTypes.Result:
          ResultMessage result = msg as ResultMessage;
          this.MergeState(result.State);
          if (clientMessage.ResultCallback != null)
          {
            try
            {
              clientMessage.ResultCallback(this, clientMessage, result);
            }
            catch (Exception ex)
            {
              HTTPManager.Logger.Exception("Hub " + this.Name, "IHub.OnMessage - ResultCallback", ex);
            }
          }
          this.SentMessages.Remove(invocationId);
          break;
        case MessageTypes.Failure:
          FailureMessage error = msg as FailureMessage;
          this.MergeState(error.State);
          if (clientMessage.ResultErrorCallback != null)
          {
            try
            {
              clientMessage.ResultErrorCallback(this, clientMessage, error);
            }
            catch (Exception ex)
            {
              HTTPManager.Logger.Exception("Hub " + this.Name, "IHub.OnMessage - ResultErrorCallback", ex);
            }
          }
          this.SentMessages.Remove(invocationId);
          break;
        case MessageTypes.Progress:
          if (clientMessage.ProgressCallback == null)
            break;
          try
          {
            clientMessage.ProgressCallback(this, clientMessage, msg as ProgressMessage);
            break;
          }
          catch (Exception ex)
          {
            HTTPManager.Logger.Exception("Hub " + this.Name, "IHub.OnMessage - ProgressCallback", ex);
            break;
          }
      }
    }
  }

  private void MergeState(IDictionary<string, object> state)
  {
    if (state == null || state.Count <= 0)
      return;
    foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) state)
      this.State[keyValuePair.Key] = keyValuePair.Value;
  }

  private string BuildMessage(ClientMessage msg)
  {
    try
    {
      this.builder.Append("{\"H\":\"");
      this.builder.Append(this.Name);
      this.builder.Append("\",\"M\":\"");
      this.builder.Append(msg.Method);
      this.builder.Append("\",\"A\":");
      string empty = string.Empty;
      this.builder.Append(msg.Args == null || msg.Args.Length == 0 ? "[]" : ((IHub) this).Connection.JsonEncoder.Encode((object) msg.Args));
      this.builder.Append(",\"I\":\"");
      this.builder.Append(msg.CallIdx.ToString());
      this.builder.Append("\"");
      if (msg.Hub.state != null && msg.Hub.state.Count > 0)
      {
        this.builder.Append(",\"S\":");
        this.builder.Append(((IHub) this).Connection.JsonEncoder.Encode((object) msg.Hub.state));
      }
      this.builder.Append("}");
      return this.builder.ToString();
    }
    catch (Exception ex)
    {
      HTTPManager.Logger.Exception("Hub - " + this.Name, "Send", ex);
      return (string) null;
    }
    finally
    {
      this.builder.Length = 0;
    }
  }
}
