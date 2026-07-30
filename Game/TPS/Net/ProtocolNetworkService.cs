// Decompiled with JetBrains decompiler
// Type: TPS.Net.ProtocolNetworkService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FrameWork;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using TPS.Lua;
using TPSData;
using UniRx;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class ProtocolNetworkService : INetworkInterface
{
  public override void Init(
    SocketBase socket,
    MessageCallBack msgCBFun,
    MsgCompressBase msgCompress)
  {
    base.Init(socket, msgCBFun, msgCompress);
    socket.m_protocolType = ProtocolType.Tcp;
  }

  public override void SendMessage(byte[] bytes, PacketType packType)
  {
    if (this.m_socketService == null)
      return;
    this.m_socketService.Send(bytes, packType);
  }

  public override void SendMessage(Contract contract, PacketType packType)
  {
    if (this.m_socketService == null)
      return;
    this.m_socketService.Send(contract, packType);
  }

  public override void AnalysisMessage(Message message)
  {
    switch (message.packetType)
    {
      case 0:
        break;
      case 1:
        string json = Encoding.UTF8.GetString(message.data);
        if (!string.IsNullOrEmpty(json))
        {
          NetworkManager.HeartBeatTime = Convert.ToInt32(((Json.Deserialize(json) as Dictionary<string, object>)["sys"] as Dictionary<string, object>)["heartbeat"]) * 1000;
          Contract contract = new Contract()
          {
            type = 0,
            route = "",
            data = (byte[]) null
          };
          this.m_socketService.Send((byte[]) null, PacketType.HandshakeAck);
          NetworkManager.HadHandshake = true;
          NetworkManager.ChangeNetState(NetworkState.HandShaked);
          break;
        }
        Debug.Log((object) "[network ] handshade is wrong");
        break;
      case 2:
        break;
      case 3:
        this.m_messageCallBack(new NetWorkMessage()
        {
          packType = 3
        });
        break;
      case 4:
        Contract? contract1 = this.m_socketService.clientSocket.BytesToContract(message.data);
        if (contract1.HasValue)
        {
          NetWorkMessage receStr = new NetWorkMessage();
          uint id = contract1.Value.id;
          if (contract1.Value.type != 3)
            id = NetworkManager.GetMsgIDByCache(contract1.Value.id, ref id) ? id : contract1.Value.id;
          receStr.m_MessageType = contract1.Value.type == 3 ? contract1.Value.route : id.ToString();
          receStr.contract = contract1.Value;
          receStr.packType = message.packetType;
          this.m_messageCallBack(receStr);
          break;
        }
        Debug.Log((object) "[network]=>contract analysis is wrong");
        break;
      case 5:
        Scheduler.MainThread.Schedule((Action) (() => GameEntry.Lua.ShowTips(TipType.Tips, 0, "服务器异常,请重新登陆账号", (Action) (() => LuaCSharpBridgeUtil.LuaExitGame()))));
        break;
      default:
        Debug.LogError((object) ("[network]=>message packetType is wrong packType=" + message.packetType.ToString()));
        break;
    }
  }
}
