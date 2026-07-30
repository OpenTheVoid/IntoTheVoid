// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.FailureMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public sealed class FailureMessage : IServerMessage, IHubMessage
{
  MessageTypes IServerMessage.Type => MessageTypes.Failure;

  public ulong InvocationId { get; private set; }

  public bool IsHubError { get; private set; }

  public string ErrorMessage { get; private set; }

  public IDictionary<string, object> AdditionalData { get; private set; }

  public string StackTrace { get; private set; }

  public IDictionary<string, object> State { get; private set; }

  void IServerMessage.Parse(object data)
  {
    IDictionary<string, object> dictionary = data as IDictionary<string, object>;
    this.InvocationId = ulong.Parse(dictionary["I"].ToString());
    object obj;
    if (dictionary.TryGetValue("E", out obj))
      this.ErrorMessage = obj.ToString();
    if (dictionary.TryGetValue("H", out obj))
      this.IsHubError = int.Parse(obj.ToString()) == 1;
    if (dictionary.TryGetValue("D", out obj))
      this.AdditionalData = obj as IDictionary<string, object>;
    if (dictionary.TryGetValue("T", out obj))
      this.StackTrace = obj.ToString();
    if (!dictionary.TryGetValue("S", out obj))
      return;
    this.State = obj as IDictionary<string, object>;
  }
}
