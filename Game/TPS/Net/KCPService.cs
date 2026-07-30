// Decompiled with JetBrains decompiler
// Type: TPS.Net.KCPService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityFramework;

#nullable disable
namespace TPS.Net;

public class KCPService : SocketBase
{
  private static readonly DateTime utc_time = new DateTime(1970, 1, 1);
  private const uint CONNECT_TIMEOUT = 5000;
  private const uint RESEND_CONNECT = 500;
  private UdpClient mUdpClient;
  private IPEndPoint mIPEndPoint;
  private IPEndPoint mSvrEndPoint;
  private KCP mKcp;
  private bool mNeedUpdateFlag;
  private uint mNextUpdateTime;
  private uint mConnectStartTime;
  private uint mLastSendConnectTime;
  private SwitchQueue<byte[]> mRecvQueue = new SwitchQueue<byte[]>(128 /*0x80*/);
  private const uint SEND_HEART_PACK_TIME = 2000;
  private uint tempTime;

  public static uint iclock()
  {
    return (uint) ((ulong) Convert.ToInt64(DateTime.UtcNow.Subtract(KCPService.utc_time).TotalMilliseconds) & (ulong) uint.MaxValue);
  }

  public override void Connect()
  {
    this.mSvrEndPoint = new IPEndPoint(IPAddress.Parse(this.m_IPaddress), this.m_port);
    this.mUdpClient = new UdpClient(this.m_IPaddress, this.m_port);
    NetworkManager.ChangeNetState(NetworkState.Connecting);
    try
    {
      this.mUdpClient.Connect(this.mSvrEndPoint);
      NetworkManager.ChangeNetState(NetworkState.Connected);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
    this.reset_state();
    this.init_kcp(1U);
    this.mConnectStartTime = KCPService.iclock();
    this.mUdpClient.BeginReceive(new AsyncCallback(this.ReceiveCallback), (object) this);
  }

  private void ReceiveCallback(IAsyncResult ar)
  {
    byte[] buf = this.mIPEndPoint == null ? this.mUdpClient.Receive(ref this.mIPEndPoint) : this.mUdpClient.EndReceive(ar, ref this.mIPEndPoint);
    if (buf != null)
      this.OnData(buf);
    if (this.mUdpClient == null)
      return;
    this.mUdpClient.BeginReceive(new AsyncCallback(this.ReceiveCallback), (object) this);
  }

  private void OnData(byte[] buf) => this.mRecvQueue.Push(buf);

  private void reset_state()
  {
    this.mNeedUpdateFlag = false;
    this.mNextUpdateTime = 0U;
    this.mConnectStartTime = 0U;
    this.mLastSendConnectTime = 0U;
    this.mRecvQueue.Clear();
    this.mKcp = (KCP) null;
  }

  private string dump_bytes(byte[] buf, int size)
  {
    StringBuilder stringBuilder = new StringBuilder(size * 2);
    for (int index = 0; index < size; ++index)
    {
      stringBuilder.Append(buf[index]);
      stringBuilder.Append(" ");
    }
    return stringBuilder.ToString();
  }

  private void init_kcp(uint conv)
  {
    this.mKcp = new KCP(conv, (Action<byte[], int>) ((buf, size) =>
    {
      try
      {
        this.mUdpClient.Send(buf, size);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }));
    this.mKcp.NoDelay(1, 10, 2, 1);
    this.mKcp.WndSize(128 /*0x80*/, 128 /*0x80*/);
  }

  public override void Send(byte[] buf)
  {
    this.mKcp.Send(buf);
    this.mNeedUpdateFlag = true;
  }

  public override void Update() => this.update(KCPService.iclock());

  public override void Close()
  {
    this.mUdpClient.Close();
    NetworkManager.ChangeNetState(NetworkState.ConnectBreak);
  }

  private void process_recv_queue(uint current)
  {
    this.mRecvQueue.Switch();
    while (!this.mRecvQueue.Empty())
    {
      this.mKcp.Input(this.mRecvQueue.Pop());
      this.mNeedUpdateFlag = true;
      for (int length = this.mKcp.PeekSize(); length > 0; length = this.mKcp.PeekSize())
        this.mKcp.Recv(new byte[length]);
    }
  }

  private bool connect_timeout(uint current) => current - this.mConnectStartTime > 5000U;

  private bool need_send_connect_packet(uint current) => current - this.mLastSendConnectTime > 500U;

  private void update(uint current)
  {
    if (!this.isConnect)
      return;
    this.process_recv_queue(current);
    if (!this.mNeedUpdateFlag && current < this.mNextUpdateTime)
      return;
    this.mKcp.Update(current);
    this.mNextUpdateTime = this.mKcp.Check(current);
    this.mNeedUpdateFlag = false;
  }
}
