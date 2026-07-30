// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.Messages.ClientMessage
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.SignalR.Hubs;

#nullable disable
namespace BestHTTP.SignalR.Messages;

public struct ClientMessage(
  Hub hub,
  string method,
  object[] args,
  ulong callIdx,
  OnMethodResultDelegate resultCallback,
  OnMethodFailedDelegate resultErrorCallback,
  OnMethodProgressDelegate progressCallback)
{
  public readonly Hub Hub = hub;
  public readonly string Method = method;
  public readonly object[] Args = args;
  public readonly ulong CallIdx = callIdx;
  public readonly OnMethodResultDelegate ResultCallback = resultCallback;
  public readonly OnMethodFailedDelegate ResultErrorCallback = resultErrorCallback;
  public readonly OnMethodProgressDelegate ProgressCallback = progressCallback;
}
