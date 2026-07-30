// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.MultiMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public sealed class MultiMessage : IServerMessage
{
  MessageTypes IServerMessage.Type => MessageTypes.Multiple;

  public string MessageId { get; private set; }

  public bool IsInitialization { get; private set; }

  public string GroupsToken { get; private set; }

  public bool ShouldReconnect { get; private set; }

  public TimeSpan? PollDelay { get; private set; }

  public List<IServerMessage> Data { get; private set; }

  void IServerMessage.Parse(object data)
  {
    IDictionary<string, object> dictionary1 = data as IDictionary<string, object>;
    this.MessageId = dictionary1["C"].ToString();
    object obj;
    this.IsInitialization = dictionary1.TryGetValue("S", out obj) && int.Parse(obj.ToString()) == 1;
    if (dictionary1.TryGetValue("G", out obj))
      this.GroupsToken = obj.ToString();
    this.ShouldReconnect = dictionary1.TryGetValue("T", out obj) && int.Parse(obj.ToString()) == 1;
    if (dictionary1.TryGetValue("L", out obj))
      this.PollDelay = new TimeSpan?(TimeSpan.FromMilliseconds(double.Parse(obj.ToString())));
    if (!(dictionary1["M"] is IEnumerable enumerable))
      return;
    this.Data = new List<IServerMessage>();
    foreach (object data1 in enumerable)
    {
      IDictionary<string, object> dictionary2 = data1 as IDictionary<string, object>;
      IServerMessage serverMessage = dictionary2 == null ? (IServerMessage) new DataMessage() : (!dictionary2.ContainsKey("H") ? (!dictionary2.ContainsKey("I") ? (IServerMessage) new DataMessage() : (IServerMessage) new ProgressMessage()) : (IServerMessage) new MethodCallMessage());
      serverMessage.Parse(data1);
      this.Data.Add(serverMessage);
    }
  }
}
