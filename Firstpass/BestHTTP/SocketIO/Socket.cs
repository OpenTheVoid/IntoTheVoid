// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.Socket
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using BestHTTP.SocketIO.Events;
using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO;

public sealed class Socket : ISocket
{
  private Dictionary<int, SocketIOAckCallback> AckCallbacks;
  private EventTable EventCallbacks;
  private List<object> arguments = new List<object>();

  public SocketManager Manager { get; private set; }

  public string Namespace { get; private set; }

  public bool IsOpen { get; private set; }

  public bool AutoDecodePayload { get; set; }

  internal Socket(string nsp, SocketManager manager)
  {
    this.Namespace = nsp;
    this.Manager = manager;
    this.IsOpen = false;
    this.AutoDecodePayload = true;
    this.EventCallbacks = new EventTable(this);
  }

  void ISocket.Open()
  {
    if (this.Manager.State == SocketManager.States.Open)
    {
      this.OnTransportOpen(this.Manager.Socket, (Packet) null);
    }
    else
    {
      this.Manager.Socket.Off("connect", new SocketIOCallback(this.OnTransportOpen));
      this.Manager.Socket.On("connect", new SocketIOCallback(this.OnTransportOpen));
      if (!this.Manager.Options.AutoConnect || this.Manager.State != SocketManager.States.Initial)
        return;
      this.Manager.Open();
    }
  }

  public void Disconnect() => ((ISocket) this).Disconnect(true);

  void ISocket.Disconnect(bool remove)
  {
    if (this.IsOpen)
    {
      Packet packet = new Packet(TransportEventTypes.Message, SocketIOEventTypes.Disconnect, this.Namespace, string.Empty);
      ((IManager) this.Manager).SendPacket(packet);
      this.IsOpen = false;
      ((ISocket) this).OnPacket(packet);
    }
    if (this.AckCallbacks != null)
      this.AckCallbacks.Clear();
    if (!remove)
      return;
    this.EventCallbacks.Clear();
    ((IManager) this.Manager).Remove(this);
  }

  public Socket Emit(string eventName, params object[] args)
  {
    return this.Emit(eventName, (SocketIOAckCallback) null, args);
  }

  public Socket Emit(string eventName, SocketIOAckCallback callback, params object[] args)
  {
    if (EventNames.IsBlacklisted(eventName))
      throw new ArgumentException("Blacklisted event: " + eventName);
    this.arguments.Clear();
    this.arguments.Add((object) eventName);
    List<byte[]> numArrayList = (List<byte[]>) null;
    if (args != null && args.Length != 0)
    {
      int num = 0;
      for (int index = 0; index < args.Length; ++index)
      {
        if (args[index] is byte[] numArray)
        {
          if (numArrayList == null)
            numArrayList = new List<byte[]>();
          this.arguments.Add((object) new Dictionary<string, object>(2)
          {
            {
              "_placeholder",
              (object) true
            },
            {
              "num",
              (object) num++
            }
          });
          numArrayList.Add(numArray);
        }
        else
          this.arguments.Add(args[index]);
      }
    }
    string payload;
    try
    {
      payload = this.Manager.Encoder.Encode(this.arguments);
    }
    catch (Exception ex)
    {
      ((ISocket) this).EmitError(SocketIOErrors.Internal, $"Error while encoding payload: {ex.Message} {ex.StackTrace}");
      return this;
    }
    this.arguments.Clear();
    if (payload == null)
      throw new ArgumentException("Encoding the arguments to JSON failed!");
    int num1 = 0;
    if (callback != null)
    {
      num1 = this.Manager.NextAckId;
      if (this.AckCallbacks == null)
        this.AckCallbacks = new Dictionary<int, SocketIOAckCallback>();
      this.AckCallbacks[num1] = callback;
    }
    Packet packet = new Packet(TransportEventTypes.Message, numArrayList == null ? SocketIOEventTypes.Event : SocketIOEventTypes.BinaryEvent, this.Namespace, payload, id: num1);
    if (numArrayList != null)
      packet.Attachments = numArrayList;
    ((IManager) this.Manager).SendPacket(packet);
    return this;
  }

  public Socket EmitAck(Packet originalPacket, params object[] args)
  {
    if (originalPacket == null)
      throw new ArgumentNullException("originalPacket == null!");
    if (originalPacket.SocketIOEvent != SocketIOEventTypes.Event && originalPacket.SocketIOEvent != SocketIOEventTypes.BinaryEvent)
      throw new ArgumentException("Wrong packet - you can't send an Ack for a packet with id == 0 and SocketIOEvent != Event or SocketIOEvent != BinaryEvent!");
    this.arguments.Clear();
    if (args != null && args.Length != 0)
      this.arguments.AddRange((IEnumerable<object>) args);
    string payload;
    try
    {
      payload = this.Manager.Encoder.Encode(this.arguments);
    }
    catch (Exception ex)
    {
      ((ISocket) this).EmitError(SocketIOErrors.Internal, $"Error while encoding payload: {ex.Message} {ex.StackTrace}");
      return this;
    }
    if (payload == null)
      throw new ArgumentException("Encoding the arguments to JSON failed!");
    ((IManager) this.Manager).SendPacket(new Packet(TransportEventTypes.Message, originalPacket.SocketIOEvent == SocketIOEventTypes.Event ? SocketIOEventTypes.Ack : SocketIOEventTypes.BinaryAck, this.Namespace, payload, id: originalPacket.Id));
    return this;
  }

  public void On(string eventName, SocketIOCallback callback)
  {
    this.EventCallbacks.Register(eventName, callback, false, this.AutoDecodePayload);
  }

  public void On(SocketIOEventTypes type, SocketIOCallback callback)
  {
    this.EventCallbacks.Register(EventNames.GetNameFor(type), callback, false, this.AutoDecodePayload);
  }

  public void On(string eventName, SocketIOCallback callback, bool autoDecodePayload)
  {
    this.EventCallbacks.Register(eventName, callback, false, autoDecodePayload);
  }

  public void On(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload)
  {
    this.EventCallbacks.Register(EventNames.GetNameFor(type), callback, false, autoDecodePayload);
  }

  public void Once(string eventName, SocketIOCallback callback)
  {
    this.EventCallbacks.Register(eventName, callback, true, this.AutoDecodePayload);
  }

  public void Once(SocketIOEventTypes type, SocketIOCallback callback)
  {
    this.EventCallbacks.Register(EventNames.GetNameFor(type), callback, true, this.AutoDecodePayload);
  }

  public void Once(string eventName, SocketIOCallback callback, bool autoDecodePayload)
  {
    this.EventCallbacks.Register(eventName, callback, true, autoDecodePayload);
  }

  public void Once(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload)
  {
    this.EventCallbacks.Register(EventNames.GetNameFor(type), callback, true, autoDecodePayload);
  }

  public void Off() => this.EventCallbacks.Clear();

  public void Off(string eventName) => this.EventCallbacks.Unregister(eventName);

  public void Off(SocketIOEventTypes type) => this.Off(EventNames.GetNameFor(type));

  public void Off(string eventName, SocketIOCallback callback)
  {
    this.EventCallbacks.Unregister(eventName, callback);
  }

  public void Off(SocketIOEventTypes type, SocketIOCallback callback)
  {
    this.EventCallbacks.Unregister(EventNames.GetNameFor(type), callback);
  }

  void ISocket.OnPacket(Packet packet)
  {
    switch (packet.SocketIOEvent)
    {
      case SocketIOEventTypes.Disconnect:
        if (this.IsOpen)
        {
          this.IsOpen = false;
          this.EventCallbacks.Call(EventNames.GetNameFor(SocketIOEventTypes.Disconnect), packet);
          this.Disconnect();
          break;
        }
        break;
      case SocketIOEventTypes.Error:
        bool success = false;
        object obj = Json.Decode(packet.Payload, ref success);
        if (success)
        {
          Error error = !(obj is Dictionary<string, object> dictionary) || !dictionary.ContainsKey("code") ? new Error(SocketIOErrors.Custom, packet.Payload) : new Error((SocketIOErrors) Convert.ToInt32(dictionary["code"]), dictionary["message"] as string);
          this.EventCallbacks.Call(EventNames.GetNameFor(SocketIOEventTypes.Error), packet, (object) error);
          return;
        }
        break;
    }
    this.EventCallbacks.Call(packet);
    if (packet.SocketIOEvent != SocketIOEventTypes.Ack && packet.SocketIOEvent != SocketIOEventTypes.BinaryAck || this.AckCallbacks == null)
      return;
    SocketIOAckCallback socketIoAckCallback = (SocketIOAckCallback) null;
    if (this.AckCallbacks.TryGetValue(packet.Id, out socketIoAckCallback))
    {
      if (socketIoAckCallback != null)
      {
        try
        {
          socketIoAckCallback(this, packet, this.AutoDecodePayload ? packet.Decode(this.Manager.Encoder) : (object[]) null);
        }
        catch (Exception ex)
        {
          HTTPManager.Logger.Exception(nameof (Socket), "ackCallback", ex);
        }
      }
    }
    this.AckCallbacks.Remove(packet.Id);
  }

  void ISocket.EmitEvent(SocketIOEventTypes type, params object[] args)
  {
    ((ISocket) this).EmitEvent(EventNames.GetNameFor(type), args);
  }

  void ISocket.EmitEvent(string eventName, params object[] args)
  {
    if (string.IsNullOrEmpty(eventName))
      return;
    this.EventCallbacks.Call(eventName, (Packet) null, args);
  }

  void ISocket.EmitError(SocketIOErrors errCode, string msg)
  {
    ((ISocket) this).EmitEvent(SocketIOEventTypes.Error, (object) new Error(errCode, msg));
  }

  private void OnTransportOpen(Socket socket, Packet packet, params object[] args)
  {
    if (this.Namespace != "/")
      ((IManager) this.Manager).SendPacket(new Packet(TransportEventTypes.Message, SocketIOEventTypes.Connect, this.Namespace, string.Empty));
    this.IsOpen = true;
  }
}
