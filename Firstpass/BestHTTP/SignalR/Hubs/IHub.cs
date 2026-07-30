// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Hubs.IHub
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.Messages;

#nullable disable
namespace BestHTTP.SignalR.Hubs;

public interface IHub
{
  Connection Connection { get; set; }

  bool Call(ClientMessage msg);

  bool HasSentMessageId(ulong id);

  void Close();

  void OnMethod(MethodCallMessage msg);

  void OnMessage(IServerMessage msg);
}
