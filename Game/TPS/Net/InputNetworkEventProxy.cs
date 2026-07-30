// Decompiled with JetBrains decompiler
// Type: TPS.Net.InputNetworkEventProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.Net;

public class InputNetworkEventProxy : IInputProxyBase
{
  private const int c_msgPoolSize = 5;
  private const int c_connectMsgPool = 2;
  private static InputNetworkMessageEvent[] m_msgPool;
  private static InputNetworkConnectStatusEvent[] m_connectMsgPool;
  private static int m_connectIndex;
  private static int m_msgIndex;
  private static bool isInit;

  public static void DispatchStatusEvent(NetworkState status)
  {
    if (!IInputProxyBase.IsActive)
      return;
    InputNetworkEventProxy.InitPool();
    InputManager.Dispatch("InputNetworkConnectStatusEvent", (IInputEventBase) InputNetworkEventProxy.GetConnectMsgEvent(status));
  }

  public static void DispatchMessageEvent(string messageType, Contract contract)
  {
    InputNetworkEventProxy.InitPool();
    InputNetworkMessageEvent msgEvent = InputNetworkEventProxy.GetMsgEvent();
    msgEvent.m_MessgaeType = messageType;
    msgEvent.contracvt = contract;
    InputManager.Dispatch("InputNetworkMessageEvent", (IInputEventBase) msgEvent);
  }

  public static void DispatchMessageEvent(string massageType, Dictionary<string, object> data)
  {
    if (!IInputProxyBase.IsActive)
      return;
    InputNetworkEventProxy.InitPool();
    InputNetworkMessageEvent msgEvent = InputNetworkEventProxy.GetMsgEvent();
    msgEvent.m_MessgaeType = massageType;
    msgEvent.Data = data;
    InputManager.Dispatch("InputNetworkMessageEvent", (IInputEventBase) msgEvent);
  }

  private static void InitPool()
  {
    if (InputNetworkEventProxy.isInit)
      return;
    InputNetworkEventProxy.isInit = true;
    InputNetworkEventProxy.m_connectMsgPool = new InputNetworkConnectStatusEvent[2];
    for (int index = 0; index < 2; ++index)
      InputNetworkEventProxy.m_connectMsgPool[index] = new InputNetworkConnectStatusEvent();
    InputNetworkEventProxy.m_msgPool = new InputNetworkMessageEvent[5];
    for (int index = 0; index < 5; ++index)
      InputNetworkEventProxy.m_msgPool[index] = new InputNetworkMessageEvent();
  }

  private static InputNetworkMessageEvent GetMsgEvent()
  {
    InputNetworkMessageEvent msgEvent = InputNetworkEventProxy.m_msgPool[InputNetworkEventProxy.m_msgIndex];
    msgEvent.Reset();
    ++InputNetworkEventProxy.m_msgIndex;
    if (InputNetworkEventProxy.m_msgIndex < InputNetworkEventProxy.m_msgPool.Length)
      return msgEvent;
    InputNetworkEventProxy.m_msgIndex = 0;
    return msgEvent;
  }

  private static InputNetworkConnectStatusEvent GetConnectMsgEvent(NetworkState status)
  {
    InputNetworkConnectStatusEvent connectMsgEvent = InputNetworkEventProxy.m_connectMsgPool[InputNetworkEventProxy.m_connectIndex];
    connectMsgEvent.Reset();
    connectMsgEvent.m_status = status;
    ++InputNetworkEventProxy.m_connectIndex;
    if (InputNetworkEventProxy.m_connectIndex < InputNetworkEventProxy.m_connectMsgPool.Length)
      return connectMsgEvent;
    InputNetworkEventProxy.m_connectIndex = 0;
    return connectMsgEvent;
  }
}
