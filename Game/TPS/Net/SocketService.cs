// Decompiled with JetBrains decompiler
// Type: TPS.Net.SocketService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.Net;

public class SocketService : SocketBase
{
  public override void Init()
  {
    this.clientSocket = (Socket) new ClientSocket(this.m_netMessageCallBack);
  }

  public override void Close() => this.clientSocket.Disconnect();

  public override void Dispose()
  {
    base.Dispose();
    this.clientSocket.Disconnect();
    this.m_netMessageCallBack = (NetMessageCallBack) null;
    this.clientSocket = (Socket) null;
  }

  public override void Connect()
  {
    try
    {
      this.clientSocket.Disconnect();
      this.clientSocket.Connect(this.m_IPaddress, this.m_port);
    }
    catch (Exception ex)
    {
      NetworkManager.ChangeNetState(NetworkState.FaildToConnect);
      LogManager.LogError(ex.Message);
    }
  }

  public override void Send(byte[] sendbytes, PacketType packType)
  {
    try
    {
      this.clientSocket.Send((int) packType, sendbytes);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Send Error: " + ex?.ToString());
    }
  }

  public override void Send(Contract contract, PacketType packType)
  {
    this.clientSocket.SendContract(contract, packType);
  }

  public override void Update()
  {
  }
}
