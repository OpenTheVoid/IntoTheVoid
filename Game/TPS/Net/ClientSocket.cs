// Decompiled with JetBrains decompiler
// Type: TPS.Net.ClientSocket
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class ClientSocket : Socket
{
  private Thread receiveThread;
  private Thread sendThread;
  private readonly NetMessageCallBack netMessageCallBack;
  private static readonly ManualResetEvent TimeoutObject = new ManualResetEvent(false);
  private static bool IsConnectionSuccessful;
  private static Exception Socketexception;

  public ClientSocket(NetMessageCallBack msgCBFun)
  {
    if (msgCBFun == null)
      Debug.LogError((object) "[ClientScoket]=>网络初始化错误！！！");
    else
      this.netMessageCallBack = msgCBFun;
  }

  public override void Connect(string ip, int port)
  {
    if (this._connecting || this.Connected)
    {
      Debug.LogError((object) "client can not create connection because an existing connection is connecting or connected");
    }
    else
    {
      ClientSocket.TimeoutObject.Reset();
      ClientSocket.Socketexception = (Exception) null;
      NetworkManager.HadHandshake = false;
      this._connecting = true;
      NetworkManager.ChangeNetState(NetworkState.Connecting);
      this.client = new TcpClient(AddressFamily.InterNetwork);
      this.client.BeginConnect(IPAddress.Parse(ip), port, new AsyncCallback(this.ConnectdCBFun), (object) this.client);
      if (ClientSocket.TimeoutObject.WaitOne(this.SendTimeout, false))
      {
        if (ClientSocket.IsConnectionSuccessful)
          return;
        this.ConnectError(ClientSocket.Socketexception?.Message);
      }
      else
        this.ConnectError("[ClientSocket]=>连接网络超时");
    }
  }

  private void ConnectdCBFun(IAsyncResult iar)
  {
    try
    {
      ClientSocket.IsConnectionSuccessful = false;
      this._connecting = false;
      TcpClient asyncState = (TcpClient) iar.AsyncState;
      if (asyncState.Client == null)
        return;
      asyncState.EndConnect(iar);
      ClientSocket.IsConnectionSuccessful = true;
      NetworkManager.ChangeNetState(NetworkState.Connected);
      this.sendQueue = new SafeQueue<Unpacked>();
      this.receiveQueue = new ConcurrentQueue<Message>();
      this.receiveThread = new Thread((ThreadStart) (() => Socket.ReceiveLoop(0, this.client, this.MaxMessageSize, this.netMessageCallBack)));
      this.receiveThread.IsBackground = true;
      this.receiveThread.Start();
      this.sendThread = new Thread((ThreadStart) (() => Socket.SendLoop(0, this.client, this.sendQueue, this.sendPending)));
      this.sendThread.IsBackground = true;
      this.sendThread.Start();
      NetworkManager.BeginHandshake();
    }
    catch (Exception ex)
    {
      ClientSocket.IsConnectionSuccessful = false;
      ClientSocket.Socketexception = ex;
      this.ConnectError(ex.ToString());
    }
    finally
    {
      ClientSocket.TimeoutObject.Set();
    }
  }

  private void ConnectError(string des)
  {
    this.Disconnect();
    NetworkManager.ChangeNetState(NetworkState.FaildToConnect);
  }

  public override void Disconnect()
  {
    if (this.client != null)
    {
      this.client.Close();
      this.client.Dispose();
    }
    this.ThreadQueueClear();
    this.client = (TcpClient) null;
    this._connecting = false;
  }

  private void ThreadQueueClear()
  {
    this.receiveQueue?.Clear();
    this.sendQueue?.Clear();
    if (this.receiveThread != null)
    {
      this.receiveThread.Interrupt();
      this.receiveThread.Abort();
      this.receiveThread = (Thread) null;
    }
    if (this.sendThread == null)
      return;
    this.sendThread.Interrupt();
    this.sendThread.Abort();
    this.sendThread = (Thread) null;
  }
}
