// Decompiled with JetBrains decompiler
// Type: TPS.Net.AutoReconnectController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System;
using System.Threading;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class AutoReconnectController
{
  private const int MAX_CONNECT_COUNT = 6;
  private const float DEFAULT_DELAY_TIME = 2f;
  private static readonly object lockObject = new object();
  private static volatile bool isOpen;
  private static volatile bool isReconnecting;
  private static volatile bool isInitialized;
  private static volatile float delayTime = 2f;
  private static float reconnectTimer;
  private static int curConnectCount;
  public static CallBack OnStartReconnect;
  public static CallBack<bool> OnEndReconnect;

  public static bool IsOpen
  {
    get => AutoReconnectController.isOpen;
    set
    {
      lock (AutoReconnectController.lockObject)
      {
        if (AutoReconnectController.isOpen == value)
          return;
        AutoReconnectController.isOpen = value;
        if (!AutoReconnectController.isOpen)
        {
          AutoReconnectController.CloseWaitingWindow();
        }
        else
        {
          if (!NetworkManager.NetStateIsBreak)
            return;
          AutoReconnectController.StartReconnect();
        }
      }
    }
  }

  public static bool IsReconnecting
  {
    get
    {
      return AutoReconnectController.isInitialized && AutoReconnectController.isOpen && AutoReconnectController.isReconnecting;
    }
  }

  public static void Initialize()
  {
    if (AutoReconnectController.isInitialized)
      return;
    AutoReconnectController.isInitialized = true;
    AutoReconnectController.isOpen = false;
    AutoReconnectController.curConnectCount = 0;
    AutoReconnectController.reconnectTimer = 0.0f;
    AutoReconnectController.isReconnecting = false;
    NetworkManager.AddNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(AutoReconnectController.OnNetworkConnectStatus));
    MonoEventManager.s_OnApplicationUpdate += new ApplicationVoidCallback(AutoReconnectController.Update);
  }

  private static void Update()
  {
    if (!AutoReconnectController.isOpen || !AutoReconnectController.isReconnecting)
      return;
    lock (AutoReconnectController.lockObject)
    {
      if ((double) AutoReconnectController.reconnectTimer <= 0.0)
      {
        if (AutoReconnectController.ShouldAttemptReconnect())
          AutoReconnectController.AttemptReconnect();
      }
      else
        AutoReconnectController.reconnectTimer -= Time.deltaTime;
      if (AutoReconnectController.curConnectCount <= 6)
        return;
      AutoReconnectController.EndReconnectNetAsync(false);
    }
  }

  private static bool ShouldAttemptReconnect()
  {
    return !NetworkManager.SocketIsConnect || !NetworkManager.NetStateIsConnect;
  }

  private static void AttemptReconnect()
  {
    try
    {
      lock (AutoReconnectController.lockObject)
        AutoReconnectController.reconnectTimer = AutoReconnectController.delayTime;
      NetworkManager.Connect();
      AutoReconnectController.curConnectCount = Interlocked.Increment(ref AutoReconnectController.curConnectCount);
    }
    catch (Exception ex)
    {
      LogManager.LogError("重连尝试失败: " + ex.Message);
    }
  }

  private static void OnNetworkConnectStatus(InputNetworkConnectStatusEvent msg)
  {
    if (!AutoReconnectController.isOpen)
      return;
    if ((NetworkManager.curNetworkState & NetworkState.NetBreaked) != (NetworkState) 0)
    {
      if (AutoReconnectController.isReconnecting)
        return;
      AutoReconnectController.StartReconnect();
    }
    else
    {
      if (NetworkManager.curNetworkState != NetworkState.EntryConnected)
        return;
      AutoReconnectController.EndReconnectNetAsync(true);
    }
  }

  private static async void EndReconnectNetAsync(bool isConnect)
  {
    lock (AutoReconnectController.lockObject)
    {
      if (!AutoReconnectController.isReconnecting)
        return;
    }
    Interlocked.Exchange(ref AutoReconnectController.curConnectCount, 0);
    try
    {
      if (isConnect)
        await NetworkManager.SendCacheMsg();
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.WaitingWindow);
      if (!isConnect)
        AutoReconnectController.HandleReconnectFailure();
      else
        AutoReconnectController.HandleReconnectSuccess();
    }
    catch (Exception ex)
    {
      LogManager.LogError("结束重连处理时发生异常: " + ex.Message);
    }
  }

  private static void HandleReconnectFailure()
  {
    lock (AutoReconnectController.lockObject)
      AutoReconnectController.isOpen = false;
    try
    {
      CallBack<bool> onEndReconnect = AutoReconnectController.OnEndReconnect;
      if (onEndReconnect != null)
        onEndReconnect(false);
      AutoReconnectController.isReconnecting = false;
      Singleton<CharacterManager>.instance.ReLoginToLaunch();
    }
    catch (Exception ex)
    {
      LogManager.LogError("处理重连失败时发生异常: " + ex.Message);
    }
  }

  private static void HandleReconnectSuccess()
  {
    try
    {
      AutoReconnectController.isReconnecting = false;
      if (Singleton<RoomManagerDemo>.instance.IsInTown)
      {
        LuaCSharpBridgeUtil.ShowTips("您已掉线", true, TipType.Tips, (Action) (() => LuaCSharpBridgeUtil.LeaveCityToMainCity()), (Action) null);
      }
      else
      {
        CallBack<bool> onEndReconnect = AutoReconnectController.OnEndReconnect;
        if (onEndReconnect != null)
          onEndReconnect(true);
        GlobalEvent.DispatchEvent("AutoReconnectSuccess");
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("处理重连成功时发生异常: " + ex.Message);
    }
  }

  public static void StartReconnect()
  {
    lock (AutoReconnectController.lockObject)
    {
      if (AutoReconnectController.isReconnecting)
        return;
      AutoReconnectController.isReconnecting = true;
      AutoReconnectController.reconnectTimer = 0.0f;
    }
    Interlocked.Exchange(ref AutoReconnectController.curConnectCount, 0);
    try
    {
      AutoReconnectController.ShowWaitingWindow();
      CallBack onStartReconnect = AutoReconnectController.OnStartReconnect;
      if (onStartReconnect == null)
        return;
      onStartReconnect();
    }
    catch (Exception ex)
    {
      LogManager.LogError("启动重连时发生异常: " + ex.Message);
    }
  }

  private static void CloseWaitingWindow()
  {
    try
    {
      if (!GameEntry.Lua.WindowIsOpen(LuaWindowConfig.WaitingWindow))
        return;
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.WaitingWindow);
    }
    catch (Exception ex)
    {
      LogManager.LogError("关闭等待窗口失败: " + ex.Message);
    }
  }

  private static void ShowWaitingWindow()
  {
    try
    {
      GameEntry.Lua.OpenUIWindow(LuaWindowConfig.WaitingWindow);
    }
    catch (Exception ex)
    {
      LogManager.LogError("显示等待窗口失败: " + ex.Message);
    }
  }

  public static void Dispose()
  {
    lock (AutoReconnectController.lockObject)
    {
      if (!AutoReconnectController.isInitialized)
        return;
      AutoReconnectController.isInitialized = false;
      AutoReconnectController.isOpen = false;
      AutoReconnectController.isReconnecting = false;
      AutoReconnectController.curConnectCount = 0;
      AutoReconnectController.reconnectTimer = 0.0f;
      try
      {
        NetworkManager.RmvNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(AutoReconnectController.OnNetworkConnectStatus));
      }
      catch (Exception ex)
      {
        LogManager.LogError("移除网络状态事件失败: " + ex.Message);
      }
      try
      {
        MonoEventManager.s_OnApplicationUpdate -= new ApplicationVoidCallback(AutoReconnectController.Update);
      }
      catch (Exception ex)
      {
        LogManager.LogError("移除更新事件失败: " + ex.Message);
      }
      AutoReconnectController.OnStartReconnect = (CallBack) null;
      AutoReconnectController.OnEndReconnect = (CallBack<bool>) null;
      AutoReconnectController.CloseWaitingWindow();
    }
  }
}
