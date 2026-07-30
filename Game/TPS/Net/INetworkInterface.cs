// Decompiled with JetBrains decompiler
// Type: TPS.Net.INetworkInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Net;

#nullable disable
namespace TPS.Net;

public abstract class INetworkInterface
{
  public MessageCallBack m_messageCallBack;
  public MsgCompressBase msgCompress;

  public SocketBase m_socketService { get; private set; }

  public virtual void Init(
    SocketBase socket,
    MessageCallBack msgCBFun,
    MsgCompressBase msgCompress)
  {
    this.m_socketService = socket;
    socket.m_netMessageCallBack = new NetMessageCallBack(this.AnalysisMessage);
    this.m_messageCallBack = msgCBFun;
    this.msgCompress = msgCompress;
    socket.Init();
  }

  public virtual void Dispose()
  {
    this.m_messageCallBack = (MessageCallBack) null;
    this.m_socketService.Dispose();
    this.m_socketService = (SocketBase) null;
  }

  public virtual IPEndPoint GetIPAddress() => this.m_socketService.endPoint;

  public virtual void SetIPAddress(string IP, int port)
  {
    this.m_socketService.SetIPAddress(IP, port);
  }

  public virtual void Connect() => this.m_socketService.Connect();

  public virtual void Close() => this.m_socketService.Close();

  public virtual void Update() => this.m_socketService.Update();

  public virtual void AnalysisMessage(Message message)
  {
  }

  public virtual void SendMessage(byte[] bytes, PacketType packType)
  {
  }

  public virtual void SendMessage(Contract contract, PacketType packType)
  {
  }

  public virtual void SendMessage(string MessageType, Dictionary<string, object> data)
  {
  }

  public virtual void SendMessage(string MessageType, string content)
  {
  }
}
