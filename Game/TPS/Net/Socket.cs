// Decompiled with JetBrains decompiler
// Type: TPS.Net.Socket
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public abstract class Socket
{
  protected TcpClient client;
  protected SafeQueue<Unpacked> sendQueue;
  protected ConcurrentQueue<Message> receiveQueue;
  protected ManualResetEvent sendPending = new ManualResetEvent(false);
  protected bool _connecting;
  public bool NoDelay = true;
  public int MaxMessageSize = 16777215 /*0xFFFFFF*/;
  public int SendTimeout = 4000;
  private const int messageQueueSizeWarning = 100000;
  private const int msgRouteCompressMask = 1;
  private const int msgTypeMask = 7;
  private const int errorMask = 32 /*0x20*/;
  private const int gzipMask = 16 /*0x10*/;
  [ThreadStatic]
  private static byte[] header;
  [ThreadStatic]
  private static byte[] payload;

  public int ReceiveQueueCount => this.receiveQueue != null ? this.receiveQueue.Count : 0;

  public bool connecting => this._connecting;

  public bool Connected => this.client?.Client?.Connected ?? default;

  public bool GetNextMessage(out Message message) => this.receiveQueue.TryDequeue(out message);

  protected static byte[] ContractEncode(Contract contract)
  {
    if (contract.type < 0 || contract.type > 3)
      return (byte[]) null;
    List<byte> list = IPool<byte>.Get();
    byte num1 = (byte) (contract.type << 1);
    if (contract.compressed)
      num1 |= (byte) 1;
    if (contract.error)
      num1 |= (byte) 32 /*0x20*/;
    list.Add(num1);
    if (contract.type == 0 || contract.type == 2)
    {
      uint id = contract.id;
      uint num2;
      while (true)
      {
        num2 = id % 128U /*0x80*/;
        id >>= 7;
        if (id != 0U)
          list.Add((byte) (num2 + 128U /*0x80*/));
        else
          break;
      }
      list.Add((byte) num2);
    }
    if (contract.type == 0 || contract.type == 1 || contract.type == 3)
    {
      if (contract.compressed)
      {
        list.Add((byte) (contract.compressRoute >> 8));
        list.Add((byte) contract.compressRoute);
      }
      else
      {
        byte[] bytes = Encoding.ASCII.GetBytes(contract.route);
        list.Add((byte) bytes.Length);
        list.AddRange((IEnumerable<byte>) bytes);
      }
    }
    if (contract.data != null)
      list.AddRange((IEnumerable<byte>) contract.data);
    byte[] array = list.ToArray();
    IPool<byte>.Release(list);
    return array;
  }

  protected static Contract? ContractDecode(byte[] data)
  {
    if (data.Length < 2)
      return new Contract?();
    Contract contract = new Contract();
    byte num1 = data[0];
    uint count1 = 1;
    contract.type = (int) num1 >> 1 & 7;
    if (contract.type < 0 || contract.type > 3)
      return new Contract?();
    if (contract.type == 0 || contract.type == 2)
    {
      uint num2 = 0;
      for (uint index = count1; (long) index < (long) data.Length; ++index)
      {
        byte num3 = data[(int) index];
        num2 += (uint) (((int) num3 & (int) sbyte.MaxValue) << 7 * ((int) index - (int) count1));
        if (num3 < (byte) 128 /*0x80*/)
        {
          count1 = index + 1U;
          break;
        }
      }
      contract.id = num2;
    }
    contract.error = ((int) num1 & 32 /*0x20*/) == 32 /*0x20*/;
    if (contract.type == 0 || contract.type == 1 || contract.type == 3)
    {
      if (((int) num1 & 1) == 1)
      {
        contract.compressed = true;
        contract.compressRoute = (int) data[(int) count1] << 8 | (int) data[(int) count1 + 1];
        count1 += 2U;
      }
      else
      {
        contract.compressed = false;
        int count2 = (int) data[(int) count1];
        uint count3 = count1 + 1U;
        contract.route = Encoding.ASCII.GetString(((IEnumerable<byte>) data).Skip<byte>((int) count3).Take<byte>(count2).ToArray<byte>());
        count1 = count3 + (uint) count2;
      }
    }
    int count4 = data.Length - (int) count1;
    contract.data = ((IEnumerable<byte>) data).Skip<byte>((int) count1).Take<byte>(count4).ToArray<byte>();
    return new Contract?(contract);
  }

  protected static bool SendMessagesBlocking(NetworkStream stream, Unpacked[] messages)
  {
    try
    {
      if (stream == null || !stream.CanWrite)
        return false;
      int count = 0;
      for (int index = 0; index < messages.Length; ++index)
      {
        int length = messages[index].data == null ? 0 : messages[index].data.Length;
        count += 4 + length;
      }
      if (Socket.payload == null || Socket.payload.Length < count)
        Socket.payload = new byte[count];
      int destinationIndex = 0;
      for (int index = 0; index < messages.Length; ++index)
      {
        if (Socket.header == null)
          Socket.header = new byte[4];
        Socket.header[0] = (byte) messages[index].type;
        byte[] bytes = Socket.IntToBytes(messages[index].data == null ? 0 : messages[index].data.Length);
        Array.Copy((Array) bytes, 0, (Array) Socket.header, 1, bytes.Length);
        Array.Copy((Array) Socket.header, 0, (Array) Socket.payload, destinationIndex, Socket.header.Length);
        destinationIndex += Socket.header.Length;
        if (messages[index].data != null)
        {
          Array.Copy((Array) messages[index].data, 0, (Array) Socket.payload, destinationIndex, messages[index].data.Length);
          destinationIndex += messages[index].data.Length;
        }
      }
      stream.Write(Socket.payload, 0, count);
      return true;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Send: stream.Write exception: {ex}");
      return false;
    }
  }

  protected static bool ReadMessageBlocking(
    NetworkStream stream,
    int MaxMessageSize,
    out Unpacked content)
  {
    content = new Unpacked();
    if (Socket.header == null)
      Socket.header = new byte[4];
    if (!stream.ReadExactly(Socket.header, 4))
      return false;
    int amount = Socket.BytesToInt(((IEnumerable<byte>) Socket.header).Skip<byte>(1).Take<byte>(3).ToArray<byte>());
    if (amount > MaxMessageSize)
      Debug.LogError((object) $"@服务器 ReadMessageBlocking:包体尺寸过大 size={amount}byte,需要分包处理");
    content.type = (int) Socket.header[0];
    content.data = new byte[amount];
    return stream.ReadExactly(content.data, amount);
  }

  protected static void ReceiveLoop(
    int connectionId,
    TcpClient client,
    int MaxMessageSize,
    NetMessageCallBack cbFun)
  {
    NetworkStream stream = client.GetStream();
    try
    {
      Unpacked content;
      while (client.Connected && Socket.ReadMessageBlocking(stream, MaxMessageSize, out content) && cbFun != null)
        cbFun(new Message(connectionId, EventType.Data, content.type, content.data));
    }
    catch (ThreadAbortException ex)
    {
      Debug.Log((object) "[测试日志]->ReceiveLoop client.Close");
      stream?.Close();
    }
    catch (Exception ex)
    {
      Debug.Log((object) "[测试日志]->ReceiveLoop Exception client.Close");
      stream?.Close();
      client?.Close();
    }
  }

  protected static void SendLoop(
    int connectionId,
    TcpClient client,
    SafeQueue<Unpacked> sendQueue,
    ManualResetEvent sendPending)
  {
    NetworkStream stream = client.GetStream();
    try
    {
      while (client.Connected)
      {
        sendPending.Reset();
        Unpacked[] result;
        if (sendQueue.TryDequeueAll(out result) && !Socket.SendMessagesBlocking(stream, result))
        {
          Debug.LogError((object) "发送消息异常");
          break;
        }
        sendPending.WaitOne();
      }
      NetworkManager.DisConnect();
    }
    catch (ThreadAbortException ex)
    {
      Debug.Log((object) "SendLoop client.Close");
      stream.Close();
    }
    catch (Exception ex)
    {
      Debug.Log((object) "SendLoop Exception client.Close");
      stream.Close();
      client.Close();
    }
  }

  public abstract void Connect(string ip, int port);

  public abstract void Disconnect();

  public virtual void SendContract(Contract contract, PacketType packType)
  {
    byte[] Data = Socket.ContractEncode(contract);
    this.Send((int) packType, Data);
  }

  public virtual bool Send(int Type, byte[] Data)
  {
    if (Data == null)
    {
      this.sendQueue.Enqueue(new Unpacked() { type = Type });
      this.sendPending.Set();
      return true;
    }
    if (Data.Length <= this.MaxMessageSize)
    {
      this.sendQueue.Enqueue(new Unpacked()
      {
        type = Type,
        data = Data
      });
      this.sendPending.Set();
      return true;
    }
    Debug.LogError((object) $"Client.Send: message too big: {Data.Length.ToString()}. Limit: {this.MaxMessageSize.ToString()}");
    return false;
  }

  public virtual Contract? BytesToContract(byte[] bytes)
  {
    return bytes != null ? Socket.ContractDecode(bytes) : new Contract?();
  }

  private static byte[] IntToBytes(int value)
  {
    return new byte[3]
    {
      (byte) (value >> 16 /*0x10*/),
      (byte) (value >> 8),
      (byte) value
    };
  }

  private static void IntToBytes(int value, byte[] bytes)
  {
    bytes[0] = (byte) (value >> 16 /*0x10*/);
    bytes[1] = (byte) (value >> 8);
    bytes[2] = (byte) value;
  }

  private static int BytesToInt(byte[] bytes)
  {
    return (int) bytes[0] << 16 /*0x10*/ | (int) bytes[1] << 8 | (int) bytes[2];
  }
}
