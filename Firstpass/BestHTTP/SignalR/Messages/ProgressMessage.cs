// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.ProgressMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public sealed class ProgressMessage : IServerMessage, IHubMessage
{
  MessageTypes IServerMessage.Type => MessageTypes.Progress;

  public ulong InvocationId { get; private set; }

  public double Progress { get; private set; }

  void IServerMessage.Parse(object data)
  {
    IDictionary<string, object> dictionary = (data as IDictionary<string, object>)["P"] as IDictionary<string, object>;
    this.InvocationId = ulong.Parse(dictionary["I"].ToString());
    this.Progress = double.Parse(dictionary["D"].ToString());
  }
}
