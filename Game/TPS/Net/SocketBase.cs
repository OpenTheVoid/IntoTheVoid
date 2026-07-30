// Decompiled with JetBrains decompiler
// Type: TPS.Net.SocketBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Net;
using System.Net.Sockets;

#nullable disable
namespace TPS.Net;

public abstract class SocketBase
{
  public string m_IPaddress = "";
  public int m_port;
  public IPEndPoint endPoint;
  public NetMessageCallBack m_netMessageCallBack;
  public ProtocolType m_protocolType;
  public Socket clientSocket;

  public bool isConnect => this.clientSocket.Connected;

  public virtual void Init()
  {
  }

  public virtual void Dispose()
  {
  }

  public virtual void SetIPAddress(string IP, int port)
  {
    this.m_IPaddress = IP;
    this.m_port = port;
    this.endPoint = new IPEndPoint(IPAddress.Parse(this.m_IPaddress), port);
  }

  public virtual void Send(Contract contract, PacketType packType)
  {
  }

  public virtual void Send(byte[] sendbytes, PacketType packType)
  {
  }

  public virtual void Send(byte[] sendbytes)
  {
  }

  public abstract void Connect();

  public abstract void Close();

  public abstract void Update();
}
