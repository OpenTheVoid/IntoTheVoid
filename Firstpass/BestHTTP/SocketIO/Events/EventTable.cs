// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Events.EventTable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.Logger;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO.Events;

internal sealed class EventTable
{
  private Dictionary<string, List<EventDescriptor>> Table = new Dictionary<string, List<EventDescriptor>>();

  private Socket Socket { get; set; }

  public EventTable(Socket socket) => this.Socket = socket;

  public void Register(
    string eventName,
    SocketIOCallback callback,
    bool onlyOnce,
    bool autoDecodePayload)
  {
    List<EventDescriptor> eventDescriptorList;
    if (!this.Table.TryGetValue(eventName, out eventDescriptorList))
      this.Table.Add(eventName, eventDescriptorList = new List<EventDescriptor>(1));
    EventDescriptor eventDescriptor = eventDescriptorList.Find((Predicate<EventDescriptor>) (d => d.OnlyOnce == onlyOnce && d.AutoDecodePayload == autoDecodePayload));
    if (eventDescriptor == null)
      eventDescriptorList.Add(new EventDescriptor(onlyOnce, autoDecodePayload, callback));
    else
      eventDescriptor.Callbacks.Add(callback);
  }

  public void Unregister(string eventName) => this.Table.Remove(eventName);

  public void Unregister(string eventName, SocketIOCallback callback)
  {
    List<EventDescriptor> eventDescriptorList;
    if (!this.Table.TryGetValue(eventName, out eventDescriptorList))
      return;
    for (int index = 0; index < eventDescriptorList.Count; ++index)
      eventDescriptorList[index].Callbacks.Remove(callback);
  }

  public void Call(string eventName, Packet packet, params object[] args)
  {
    if (HTTPManager.Logger.Level <= Loglevels.All)
      HTTPManager.Logger.Verbose(nameof (EventTable), "Call - " + eventName);
    List<EventDescriptor> eventDescriptorList;
    if (!this.Table.TryGetValue(eventName, out eventDescriptorList))
      return;
    for (int index = 0; index < eventDescriptorList.Count; ++index)
      eventDescriptorList[index].Call(this.Socket, packet, args);
  }

  public void Call(Packet packet)
  {
    string eventName1 = packet.DecodeEventName();
    string eventName2 = packet.SocketIOEvent != SocketIOEventTypes.Unknown ? EventNames.GetNameFor(packet.SocketIOEvent) : EventNames.GetNameFor(packet.TransportEvent);
    object[] objArray = (object[]) null;
    if (!this.HasSubsciber(eventName1) && !this.HasSubsciber(eventName2))
      return;
    if (packet.TransportEvent == TransportEventTypes.Message && (packet.SocketIOEvent == SocketIOEventTypes.Event || packet.SocketIOEvent == SocketIOEventTypes.BinaryEvent) && this.ShouldDecodePayload(eventName1))
      objArray = packet.Decode(this.Socket.Manager.Encoder);
    if (!string.IsNullOrEmpty(eventName1))
      this.Call(eventName1, packet, objArray);
    if (!packet.IsDecoded && this.ShouldDecodePayload(eventName2))
      objArray = packet.Decode(this.Socket.Manager.Encoder);
    if (string.IsNullOrEmpty(eventName2))
      return;
    this.Call(eventName2, packet, objArray);
  }

  public void Clear() => this.Table.Clear();

  private bool ShouldDecodePayload(string eventName)
  {
    List<EventDescriptor> eventDescriptorList;
    if (this.Table.TryGetValue(eventName, out eventDescriptorList))
    {
      for (int index = 0; index < eventDescriptorList.Count; ++index)
      {
        if (eventDescriptorList[index].AutoDecodePayload && eventDescriptorList[index].Callbacks.Count > 0)
          return true;
      }
    }
    return false;
  }

  private bool HasSubsciber(string eventName) => this.Table.ContainsKey(eventName);
}
