// Decompiled with JetBrains decompiler
// Type: BestHTTP.ServerSentEvents.Message
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace BestHTTP.ServerSentEvents;

public sealed class Message
{
  public string Id { get; internal set; }

  public string Event { get; internal set; }

  public string Data { get; internal set; }

  public TimeSpan Retry { get; internal set; }

  public override string ToString() => $"\"{this.Event}\": \"{this.Data}\"";
}
