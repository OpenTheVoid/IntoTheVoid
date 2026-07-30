// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Events.EventDescriptor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO.Events;

internal sealed class EventDescriptor
{
  private SocketIOCallback[] CallbackArray;

  public List<SocketIOCallback> Callbacks { get; private set; }

  public bool OnlyOnce { get; private set; }

  public bool AutoDecodePayload { get; private set; }

  public EventDescriptor(bool onlyOnce, bool autoDecodePayload, SocketIOCallback callback)
  {
    this.OnlyOnce = onlyOnce;
    this.AutoDecodePayload = autoDecodePayload;
    this.Callbacks = new List<SocketIOCallback>(1);
    if (callback == null)
      return;
    this.Callbacks.Add(callback);
  }

  public void Call(Socket socket, Packet packet, params object[] args)
  {
    if (this.CallbackArray == null || this.CallbackArray.Length < this.Callbacks.Count)
      Array.Resize<SocketIOCallback>(ref this.CallbackArray, this.Callbacks.Count);
    this.Callbacks.CopyTo(this.CallbackArray);
    for (int index = 0; index < this.CallbackArray.Length; ++index)
    {
      try
      {
        SocketIOCallback callback = this.CallbackArray[index];
        if (callback != null)
          callback(socket, packet, args);
      }
      catch (Exception ex)
      {
        ((ISocket) socket).EmitError(SocketIOErrors.User, $"{ex.Message} {ex.StackTrace}");
        HTTPManager.Logger.Exception(nameof (EventDescriptor), nameof (Call), ex);
      }
      if (this.OnlyOnce)
        this.Callbacks.Remove(this.CallbackArray[index]);
      this.CallbackArray[index] = (SocketIOCallback) null;
    }
  }
}
