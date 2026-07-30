// Decompiled with JetBrains decompiler
// Type: TPS.Net.NetworkManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using FrameWork;
using Google.Protobuf;
using Protos;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TPS.Lua;
using TPS.RunTime;
using TPS.Utility;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class NetworkManager
{
  private static INetworkInterface networkServer;
  private static HeartBeatBase heartBeat;
  private static bool readlyCloseNet;
  private static bool isInitialNet;
  public static int HeartBeatTime = 1000;
  public static bool HadHandshake = false;
  public static int Port = 5313;
  public static string LoginIP = AddressConfig.OutIP;
  public static string SystemWebAddress = string.Empty;
  public static string HttpIP = "http://121.5.42.238";
  public static string ClusterServerIP = "http://119.45.11.195:30885/server";
  public static string OpenBateGetAddress = "https://cweb.jinzhangshu.com/server";
  public static string DefaultOfficialIP = "https://official.jinzhangshu.com";
  public static string ClusterOfficialIP = "http://119.45.11.195:30884";
  public static string OfficialIP = "";
  public static NetworkState curNetworkState;
  public static Dictionary<int, string> HttpUrlDic = new Dictionary<int, string>()
  {
    {
      6,
      "http://146.56.243.46:8084"
    },
    {
      18,
      "https://official.jinzhangshu.com"
    },
    {
      20,
      "https://official.jinzhangshu.com"
    },
    {
      5,
      "http://119.45.43.137:8085"
    },
    {
      21,
      "http://119.45.173.225:8085"
    }
  };
  private static List<Contract> sendCacheList;
  private static Dictionary<uint, uint> sendCacheDict;
  private static uint uniqueMsgID = 0;
  private static int sendCacheMaxNum = 6;
  private static readonly List<NetworkState> s_statusList = new List<NetworkState>();
  private static readonly List<NetWorkMessage> s_messageList = new List<NetWorkMessage>();
  private static readonly List<NetWorkMessage> s_messageListHeartBeat = new List<NetWorkMessage>();

  public static void SetConnectLocation(int type)
  {
    Debug.Log((object) ("SetConnect:" + type.ToString()));
    AddressConfig.IpType = type;
    AddressConfig.GetNetAddress(out NetworkManager.LoginIP, out NetworkManager.HttpIP, out NetworkManager.Port, out NetworkManager.SystemWebAddress);
    if (NetworkManager.HttpUrlDic.ContainsKey(type))
      NetworkManager.OfficialIP = NetworkManager.HttpUrlDic[type];
    else
      NetworkManager.OfficialIP = NetworkManager.DefaultOfficialIP;
  }

  public static void SetClusterIPs(List<string> ips)
  {
    AddressConfig.SetClusterIPList(ips);
    AddressConfig.GetNetAddress(out NetworkManager.LoginIP, out NetworkManager.HttpIP, out NetworkManager.Port, out NetworkManager.SystemWebAddress);
  }

  public static bool SocketIsConnect
  {
    get
    {
      return NetworkManager.networkServer != null && NetworkManager.networkServer.m_socketService.isConnect;
    }
  }

  public static bool NetStateIsConnect
  {
    get
    {
      return NetworkManager.networkServer != null && NetworkManager.curNetworkState == NetworkState.EntryConnected;
    }
  }

  public static bool NetStateIsBreak
  {
    get
    {
      return NetworkManager.networkServer != null && (NetworkManager.curNetworkState & NetworkState.NetBreaked) != 0;
    }
  }

  public static bool NetIsBreak
  {
    get
    {
      return NetworkManager.networkServer == null || !NetworkManager.SocketIsConnect || NetworkManager.NetStateIsBreak;
    }
  }

  public static void InitialTcpNet()
  {
    if (!NetworkManager.isInitialNet)
    {
      NetworkManager.Init<ProtocolNetworkService, SocketService>();
      NetworkManager.isInitialNet = true;
    }
    lock (NetworkManager.s_messageList)
      NetworkManager.s_messageList.Clear();
    NetworkManager.s_messageListHeartBeat.Clear();
    lock (NetworkManager.s_statusList)
      NetworkManager.s_statusList.Clear();
  }

  public static void Init<TProtocol, TSocket>(ProtocolType protocolType = ProtocolType.Tcp)
    where TProtocol : INetworkInterface, new()
    where TSocket : SocketBase, new()
  {
    NetworkManager.Init<TProtocol, TSocket>((MsgCompressBase) null, protocolType);
  }

  public static void Init<TProtocol, TSocket>(
    MsgCompressBase msgCompress,
    ProtocolType protocolType = ProtocolType.Tcp)
    where TProtocol : INetworkInterface, new()
    where TSocket : SocketBase, new()
  {
    NetworkManager.networkServer = (INetworkInterface) new TProtocol();
    NetworkManager.networkServer.Init((SocketBase) new TSocket(), new MessageCallBack(NetworkManager.ReceiveMsg), msgCompress);
    NetworkManager.NetInit();
  }

  private static void NetInit()
  {
    NetworkManager.uniqueMsgID = 0U;
    NetworkManager.isInitialNet = true;
    NetworkManager.readlyCloseNet = false;
    NetworkManager.curNetworkState = NetworkState.ReadlyConnect;
    Singleton<MsgDispatcherManager>.CreateInstance();
    InputManager.LoadDispatcher<InputNetworkConnectStatusEvent>();
    InputManager.LoadDispatcher<InputNetworkMessageEvent>();
    AutoReconnectController.Initialize();
    AutoReconnectController.IsOpen = false;
    MonoEventManager.s_OnApplicationUpdate += new ApplicationVoidCallback(NetworkManager.Update);
    MonoEventManager.s_OnApplicationQuit += new ApplicationVoidCallback(NetworkManager.Dispose);
    NetworkManager.sendCacheList = new List<Contract>(NetworkManager.sendCacheMaxNum);
    NetworkManager.sendCacheDict = new Dictionary<uint, uint>(NetworkManager.sendCacheMaxNum);
  }

  public static void InitHeartBeat<T>(int spaceTime = 1000) where T : HeartBeatBase, new()
  {
    if (NetworkManager.heartBeat != null)
    {
      NetworkManager.heartBeat.Dispose();
      NetworkManager.heartBeat = (HeartBeatBase) null;
    }
    NetworkManager.heartBeat = (HeartBeatBase) new T();
    NetworkManager.heartBeat.Init(spaceTime);
  }

  public static void AddNetworkStateEvent(
    InputEventHandle<InputNetworkConnectStatusEvent> callBack)
  {
    InputManager.AddListener<InputNetworkConnectStatusEvent>(callBack);
  }

  public static void RmvNetworkStateEvent(
    InputEventHandle<InputNetworkConnectStatusEvent> callBack)
  {
    InputManager.RemoveListener<InputNetworkConnectStatusEvent>(callBack);
  }

  public static void SendProtoMessage(IMessage imessage)
  {
    ProtocolAnalysisService.SendCommand(imessage);
  }

  public static void SendEmptyProtoMessage(int msgId)
  {
    ProtocolAnalysisService.SendEmptyCommand(msgId);
  }

  public static void SendMessage(Contract contract, PacketType packType)
  {
    if (AutoReconnectController.IsReconnecting)
    {
      if (NetworkManager.curNetworkState != NetworkState.HandShaked)
        return;
      NetworkManager.networkServer?.SendMessage(contract, packType);
    }
    else
    {
      lock (NetworkManager.sendCacheList)
      {
        NetworkManager.CacheSendMsg(ref contract);
        NetworkManager.networkServer?.SendMessage(contract, packType);
      }
    }
  }

  private static void CacheSendMsg(ref Contract contract)
  {
    lock (NetworkManager.sendCacheList)
    {
      if (NetworkManager.sendCacheList.Count >= NetworkManager.sendCacheMaxNum)
        return;
      if (NetworkManager.uniqueMsgID >= uint.MaxValue)
        NetworkManager.uniqueMsgID = 0U;
      ++NetworkManager.uniqueMsgID;
      contract.oriId = contract.id;
      contract.id = NetworkManager.uniqueMsgID;
      NetworkManager.sendCacheList.Add(contract);
      NetworkManager.sendCacheDict[NetworkManager.uniqueMsgID] = contract.oriId;
    }
  }

  public static bool GetMsgIDByCache(uint uniqueID, ref uint id, bool rmvFromCache = true)
  {
    lock (NetworkManager.sendCacheList)
    {
      if (!NetworkManager.sendCacheDict.TryGetValue(uniqueID, out id))
        return false;
      NetworkManager.sendCacheDict.Remove(uniqueID);
      for (int index = 0; index < NetworkManager.sendCacheList.Count; ++index)
      {
        if ((int) NetworkManager.sendCacheList[index].id == (int) uniqueID)
        {
          NetworkManager.sendCacheList.RemoveAt(index);
          return true;
        }
      }
      LogManager.NetLogError($"dont find cache data id={id}");
      return true;
    }
  }

  public static async UniTask SendCacheMsg()
  {
    NetworkManager.SendProtoMessage((IMessage) new ItemDropWorldPoolRequest());
    UniTask<int> uniTask = UniTask.DelayFrame(0);
    int num1 = await uniTask;
    Contract[] cacheArray = NetworkManager.sendCacheList.ToArray();
    for (int i = 0; i < cacheArray.Length; ++i)
    {
      NetworkManager.networkServer?.SendMessage(cacheArray[i], PacketType.Data);
      uniTask = UniTask.DelayFrame(0);
      int num2 = await uniTask;
    }
    cacheArray = (Contract[]) null;
  }

  public static void SendMessage(byte[] bytes, PacketType packType)
  {
    NetworkManager.networkServer?.SendMessage(bytes, packType);
  }

  public static void ChangeNetState(NetworkState netState)
  {
    if (NetworkManager.networkServer?.m_socketService == null)
      return;
    if (netState == NetworkState.EntryConnected)
    {
      NetworkManager.readlyCloseNet = false;
      NetworkManager.InitHeartBeat<HeartBeatBase>(NetworkManager.HeartBeatTime);
    }
    if (netState == NetworkState.FaildToConnect && GameEntry.Procedure.CurrentProcedure is ProcedureLaunch)
    {
      string nextIp;
      if (AddressConfig.ChangeClusterIpToNext(out nextIp))
      {
        NetworkManager.LoginIP = nextIp;
        NetworkManager.Connect();
      }
      else
        Debug.LogError((object) "服务器连接失败!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
    }
    NetworkManager.curNetworkState = netState;
    NetworkManager.ConnectStatusChange(netState);
  }

  public static void Dispose()
  {
    MonoEventManager.s_OnApplicationUpdate -= new ApplicationVoidCallback(NetworkManager.Update);
    MonoEventManager.s_OnApplicationQuit -= new ApplicationVoidCallback(NetworkManager.Dispose);
    InputManager.UnLoadDispatcher<InputNetworkConnectStatusEvent>();
    InputManager.UnLoadDispatcher<InputNetworkMessageEvent>();
    AutoReconnectController.Dispose();
    NetworkManager.heartBeat?.Dispose();
    NetworkManager.heartBeat = (HeartBeatBase) null;
    NetworkManager.networkServer?.Dispose();
    NetworkManager.networkServer = (INetworkInterface) null;
    NetworkManager.isInitialNet = false;
    NetworkManager.curNetworkState = NetworkState.ConnectBreak;
  }

  public static void SetServer(string ip, int port)
  {
    if (IPAddress.TryParse(ip, out IPAddress _))
      NetworkManager.networkServer.SetIPAddress(ip, port);
    else
      NetworkManager.SetDomain(ip, port);
  }

  public static void SetDomain(string url, int port)
  {
    IPAddress[] addressList = Dns.GetHostEntry(url).AddressList;
    NetworkManager.networkServer.SetIPAddress(addressList[0].ToString(), port);
  }

  public static void Connect() => NetworkManager.networkServer.Connect();

  public static void BeginHandshake()
  {
    if (NetworkManager.HadHandshake || !NetworkManager.SocketIsConnect)
      return;
    NetworkManager.SendMessage(Encoding.ASCII.GetBytes(Json.Serialize((object) new Dictionary<string, object>()
    {
      ["sys"] = (object) NetworkManager.BuildSysInfo(),
      ["user"] = (object) NetworkManager.BuildUserInfo()
    })), PacketType.Handshake);
    NetworkManager.ChangeNetState(NetworkState.HandShakeing);
  }

  private static Dictionary<string, object> BuildSysInfo()
  {
    return new Dictionary<string, object>()
    {
      ["platform"] = (object) string.Empty,
      ["libVersion"] = (object) string.Empty,
      ["clientBuildNumber"] = (object) string.Empty,
      ["clientVersion"] = (object) string.Empty
    };
  }

  private static Dictionary<string, object> BuildUserInfo()
  {
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    dictionary["channel"] = (object) LuaCSharpBridgeUtil.GetChannelStr();
    dictionary["app_channel"] = (object) LuaCSharpBridgeUtil.LuaGetChannelType().ToString();
    string ageRange = LuaCSharpBridgeUtil.GetAgeRange();
    if (!string.IsNullOrEmpty(ageRange))
      dictionary["age_range"] = (object) ageRange;
    CharacterManager.AccountData accountData = Singleton<CharacterManager>.instance.accountData;
    string secret;
    string mac_key;
    Singleton<ChannelManager>.instance.SetLoginSecret(accountData, out secret, out mac_key);
    dictionary["secret"] = (object) secret;
    if (!string.IsNullOrEmpty(mac_key))
      dictionary["mac_key"] = (object) mac_key;
    dictionary["uid"] = (object) accountData.uid;
    dictionary["table_version"] = (object) LuaCSharpBridgeUtil.TableVersion;
    int clientPlatformInfo = LuaCSharpBridgeUtil.GetClientPlatformInfo();
    if (clientPlatformInfo > 0)
    {
      dictionary["device"] = (object) clientPlatformInfo;
      if (clientPlatformInfo == 1)
        dictionary["model"] = (object) LuaCSharpBridgeUtil.GetClientDeviceInfo();
    }
    dictionary["client_version"] = (object) TableVersionData.code_version.ToString();
    return dictionary;
  }

  public static void EntryDataToServer() => NetworkManager.SendEmptyProtoMessage(2);

  public static void DisConnect()
  {
    Singleton<RoomManagerDemo>.instance.SocketDisConnect();
    if (NetworkManager.NetStateIsBreak)
      return;
    if (NetworkManager.heartBeat != null)
    {
      NetworkManager.heartBeat.Dispose();
      NetworkManager.heartBeat = (HeartBeatBase) null;
    }
    NetworkManager.readlyCloseNet = true;
    Debug.Log((object) "[Net]=>ReadlyDisConnect");
  }

  private static void ReceiveMsg(NetWorkMessage message)
  {
    if (message.packType != 0)
    {
      if (message.packType == 3)
      {
        lock (NetworkManager.s_messageListHeartBeat)
          NetworkManager.s_messageListHeartBeat.Add(message);
      }
      else
      {
        lock (NetworkManager.s_messageList)
          NetworkManager.s_messageList.Add(message);
      }
    }
    else
      Debug.LogError((object) "ReceviceMeaasge m_MessageType is null !");
  }

  private static void Dispatch(NetWorkMessage msg)
  {
    try
    {
      if (msg.contract.error)
        NetworkManager.ShowErrorCodeTip(msg.contract.data);
      else
        Singleton<MsgDispatcherManager>.instance.RecResponse(msg);
    }
    catch (Exception ex)
    {
      string str = "";
      if (msg.m_data != null)
        str = Json.Serialize((object) msg.m_data);
      Debug.LogError((object) $"Message Error: MessageType is ->{msg.m_MessageType}<- MessageContent is ->{str}<-\n{ex?.ToString()}");
    }
  }

  private static void ShowErrorCodeTip(byte[] data)
  {
    PError from = (PError) ((IMessage) new PError()).Descriptor.Parser.ParseFrom(data);
    if (from == null)
    {
      LogManager.LogError($"@服务端 pError 解析失败 data={data}");
    }
    else
    {
      int result;
      if (int.TryParse(from.Code, out result))
      {
        switch (result)
        {
          case 105000110:
            Singleton<RoomManagerDemo>.instance.SceneLoginStop(result);
            break;
          case 105003004:
            string str1;
            GameEntry.Lua.ShowErrorCodeTips(from.Metadata.TryGetValue("banned_timestamp", out str1) ? str1 : string.Empty, result, awakePos: true);
            break;
          case 105003045:
            string str2;
            string str3 = from.Metadata.TryGetValue("chat_cd_end_time", out str2) ? str2 : string.Empty;
            if (!string.IsNullOrEmpty(str3))
            {
              long num = Convert.ToInt64(str3) - DateUtility.GetServerTime();
              if (num <= 0L)
                break;
              GameEntry.Lua.ShowErrorCodeTips(num > 60L ? $"{num / 60L}分钟" : $"{num}秒", result, awakePos: true);
              break;
            }
            GameEntry.Lua.ShowErrorCodeTips(string.Empty, result, awakePos: true);
            break;
          default:
            GameEntry.Lua.ShowErrorCodeTips(string.Empty, result, awakePos: true);
            break;
        }
      }
      else if (from.Msg == "no servers available of this type" || from.Msg == "nats: no responders available for request")
        Singleton<RoomManagerDemo>.instance.SceneLoginStop(105000110);
      else
        LogManager.LogError($"@服务端发生未知错误,pError.Msg:{from.Msg},无法解析为pError.Code={from.Code}");
    }
  }

  private static void ConnectStatusChange(NetworkState status)
  {
    lock (NetworkManager.s_statusList)
      NetworkManager.s_statusList.Add(status);
  }

  private static void Dispatch(NetworkState status)
  {
    InputNetworkEventProxy.DispatchStatusEvent(status);
    if (status != NetworkState.HandShaked)
      return;
    NetworkManager.EntryDataToServer();
  }

  public static bool GetHeartBeatMessage()
  {
    lock (NetworkManager.s_messageListHeartBeat)
    {
      if (NetworkManager.s_messageListHeartBeat.Count > 0)
      {
        NetworkManager.s_messageListHeartBeat.RemoveAt(0);
        return true;
      }
    }
    return false;
  }

  private static void Update()
  {
    if (NetworkManager.readlyCloseNet)
    {
      NetworkManager.readlyCloseNet = false;
      NetworkManager.networkServer?.Close();
      NetworkManager.ChangeNetState(NetworkState.ConnectBreak);
    }
    else
    {
      lock (NetworkManager.s_messageList)
      {
        if (NetworkManager.s_messageList.Count > 0)
        {
          lock (NetworkManager.s_messageList)
          {
            for (int index = 0; index < NetworkManager.s_messageList.Count; index = index - 1 + 1)
            {
              int type = NetworkManager.s_messageList[index].contract.type;
              NetworkManager.Dispatch(NetworkManager.s_messageList[index]);
              NetworkManager.s_messageList.RemoveAt(index);
            }
          }
        }
      }
      lock (NetworkManager.s_statusList)
      {
        if (NetworkManager.s_statusList.Count > 0)
        {
          for (int index = 0; index < NetworkManager.s_statusList.Count; ++index)
            NetworkManager.Dispatch(NetworkManager.s_statusList[index]);
          NetworkManager.s_statusList.Clear();
        }
      }
      if (NetworkManager.networkServer == null)
        return;
      NetworkManager.networkServer.Update();
    }
  }
}
