// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.ResultMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public sealed class ResultMessage : IServerMessage, IHubMessage
{
  MessageTypes IServerMessage.Type => MessageTypes.Result;

  public ulong InvocationId { get; private set; }

  public object ReturnValue { get; private set; }

  public IDictionary<string, object> State { get; private set; }

  void IServerMessage.Parse(object data)
  {
    IDictionary<string, object> dictionary = data as IDictionary<string, object>;
    this.InvocationId = ulong.Parse(dictionary["I"].ToString());
    object obj;
    if (dictionary.TryGetValue("R", out obj))
      this.ReturnValue = obj;
    if (!dictionary.TryGetValue("S", out obj))
      return;
    this.State = obj as IDictionary<string, object>;
  }
}
