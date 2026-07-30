// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.MethodCallMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public sealed class MethodCallMessage : IServerMessage
{
  MessageTypes IServerMessage.Type => MessageTypes.MethodCall;

  public string Hub { get; private set; }

  public string Method { get; private set; }

  public object[] Arguments { get; private set; }

  public IDictionary<string, object> State { get; private set; }

  void IServerMessage.Parse(object data)
  {
    IDictionary<string, object> dictionary = data as IDictionary<string, object>;
    this.Hub = dictionary["H"].ToString();
    this.Method = dictionary["M"].ToString();
    List<object> objectList = new List<object>();
    foreach (object obj in dictionary["A"] as IEnumerable)
      objectList.Add(obj);
    this.Arguments = objectList.ToArray();
    object obj1;
    if (!dictionary.TryGetValue("S", out obj1))
      return;
    this.State = obj1 as IDictionary<string, object>;
  }
}
