// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSNetNetworkManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using System;
using System.Collections.Generic;
using TPS.Net;
using UniRx.Async;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSNetNetworkManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (NetworkManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSNetNetworkManagerWrap.__CreateInstance), 20, 17, 13);
    Utils.RegisterFunc(L, -4, "SetConnectLocation", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SetConnectLocation_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetClusterIPs", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SetClusterIPs_xlua_st_));
    Utils.RegisterFunc(L, -4, "InitialTcpNet", new lua_CSFunction(TPSNetNetworkManagerWrap._m_InitialTcpNet_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddNetworkStateEvent", new lua_CSFunction(TPSNetNetworkManagerWrap._m_AddNetworkStateEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "RmvNetworkStateEvent", new lua_CSFunction(TPSNetNetworkManagerWrap._m_RmvNetworkStateEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendProtoMessage", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SendProtoMessage_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendEmptyProtoMessage", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SendEmptyProtoMessage_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendMessage", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SendMessage_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMsgIDByCache", new lua_CSFunction(TPSNetNetworkManagerWrap._m_GetMsgIDByCache_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendCacheMsg", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SendCacheMsg_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeNetState", new lua_CSFunction(TPSNetNetworkManagerWrap._m_ChangeNetState_xlua_st_));
    Utils.RegisterFunc(L, -4, "Dispose", new lua_CSFunction(TPSNetNetworkManagerWrap._m_Dispose_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetServer", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SetServer_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetDomain", new lua_CSFunction(TPSNetNetworkManagerWrap._m_SetDomain_xlua_st_));
    Utils.RegisterFunc(L, -4, "Connect", new lua_CSFunction(TPSNetNetworkManagerWrap._m_Connect_xlua_st_));
    Utils.RegisterFunc(L, -4, "BeginHandshake", new lua_CSFunction(TPSNetNetworkManagerWrap._m_BeginHandshake_xlua_st_));
    Utils.RegisterFunc(L, -4, "EntryDataToServer", new lua_CSFunction(TPSNetNetworkManagerWrap._m_EntryDataToServer_xlua_st_));
    Utils.RegisterFunc(L, -4, "DisConnect", new lua_CSFunction(TPSNetNetworkManagerWrap._m_DisConnect_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHeartBeatMessage", new lua_CSFunction(TPSNetNetworkManagerWrap._m_GetHeartBeatMessage_xlua_st_));
    Utils.RegisterFunc(L, -2, "SocketIsConnect", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_SocketIsConnect));
    Utils.RegisterFunc(L, -2, "NetStateIsConnect", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_NetStateIsConnect));
    Utils.RegisterFunc(L, -2, "NetStateIsBreak", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_NetStateIsBreak));
    Utils.RegisterFunc(L, -2, "NetIsBreak", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_NetIsBreak));
    Utils.RegisterFunc(L, -2, "HeartBeatTime", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_HeartBeatTime));
    Utils.RegisterFunc(L, -2, "HadHandshake", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_HadHandshake));
    Utils.RegisterFunc(L, -2, "Port", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_Port));
    Utils.RegisterFunc(L, -2, "LoginIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_LoginIP));
    Utils.RegisterFunc(L, -2, "SystemWebAddress", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_SystemWebAddress));
    Utils.RegisterFunc(L, -2, "HttpIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_HttpIP));
    Utils.RegisterFunc(L, -2, "ClusterServerIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_ClusterServerIP));
    Utils.RegisterFunc(L, -2, "OpenBateGetAddress", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_OpenBateGetAddress));
    Utils.RegisterFunc(L, -2, "DefaultOfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_DefaultOfficialIP));
    Utils.RegisterFunc(L, -2, "ClusterOfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_ClusterOfficialIP));
    Utils.RegisterFunc(L, -2, "OfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_OfficialIP));
    Utils.RegisterFunc(L, -2, "curNetworkState", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_curNetworkState));
    Utils.RegisterFunc(L, -2, "HttpUrlDic", new lua_CSFunction(TPSNetNetworkManagerWrap._g_get_HttpUrlDic));
    Utils.RegisterFunc(L, -1, "HeartBeatTime", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_HeartBeatTime));
    Utils.RegisterFunc(L, -1, "HadHandshake", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_HadHandshake));
    Utils.RegisterFunc(L, -1, "Port", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_Port));
    Utils.RegisterFunc(L, -1, "LoginIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_LoginIP));
    Utils.RegisterFunc(L, -1, "SystemWebAddress", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_SystemWebAddress));
    Utils.RegisterFunc(L, -1, "HttpIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_HttpIP));
    Utils.RegisterFunc(L, -1, "ClusterServerIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_ClusterServerIP));
    Utils.RegisterFunc(L, -1, "OpenBateGetAddress", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_OpenBateGetAddress));
    Utils.RegisterFunc(L, -1, "DefaultOfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_DefaultOfficialIP));
    Utils.RegisterFunc(L, -1, "ClusterOfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_ClusterOfficialIP));
    Utils.RegisterFunc(L, -1, "OfficialIP", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_OfficialIP));
    Utils.RegisterFunc(L, -1, "curNetworkState", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_curNetworkState));
    Utils.RegisterFunc(L, -1, "HttpUrlDic", new lua_CSFunction(TPSNetNetworkManagerWrap._s_set_HttpUrlDic));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        NetworkManager o = new NetworkManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Net.NetworkManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetConnectLocation_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SetConnectLocation(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClusterIPs_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SetClusterIPs((List<string>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<string>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitialTcpNet_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.InitialTcpNet();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddNetworkStateEvent_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.AddNetworkStateEvent(ObjectTranslatorPool.Instance.Find(L).GetDelegate<InputEventHandle<InputNetworkConnectStatusEvent>>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RmvNetworkStateEvent_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.RmvNetworkStateEvent(ObjectTranslatorPool.Instance.Find(L).GetDelegate<InputEventHandle<InputNetworkConnectStatusEvent>>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendProtoMessage_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SendProtoMessage((IMessage) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (IMessage)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendEmptyProtoMessage_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SendEmptyProtoMessage(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendMessage_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Contract>(L, 1) && objectTranslator.Assignable<PacketType>(L, 2))
      {
        Contract v1;
        objectTranslator.Get<Contract>(L, 1, out v1);
        PacketType v2;
        objectTranslator.Get<PacketType>(L, 2, out v2);
        NetworkManager.SendMessage(v1, v2);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<PacketType>(L, 2))
        {
          byte[] bytes = XLua.LuaDLL.Lua.lua_tobytes(L, 1);
          PacketType v;
          objectTranslator.Get<PacketType>(L, 2, out v);
          int packType = (int) v;
          NetworkManager.SendMessage(bytes, (PacketType) packType);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Net.NetworkManager.SendMessage!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMsgIDByCache_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int uniqueID = (int) XLua.LuaDLL.Lua.xlua_touint(L, 1);
        uint num2 = XLua.LuaDLL.Lua.xlua_touint(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        ref uint local = ref num2;
        int num3 = flag ? 1 : 0;
        bool msgIdByCache = NetworkManager.GetMsgIDByCache((uint) uniqueID, ref local, num3 != 0);
        XLua.LuaDLL.Lua.lua_pushboolean(L, msgIdByCache);
        XLua.LuaDLL.Lua.xlua_pushuint(L, num2);
        return 2;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int uniqueID = (int) XLua.LuaDLL.Lua.xlua_touint(L, 1);
            uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 2);
            ref uint local = ref num4;
            bool msgIdByCache = NetworkManager.GetMsgIDByCache((uint) uniqueID, ref local);
            XLua.LuaDLL.Lua.lua_pushboolean(L, msgIdByCache);
            XLua.LuaDLL.Lua.xlua_pushuint(L, num4);
            return 2;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Net.NetworkManager.GetMsgIDByCache!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendCacheMsg_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UniTask uniTask = NetworkManager.SendCacheMsg();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) uniTask;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeNetState_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkState val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      NetworkManager.ChangeNetState(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetServer_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SetServer(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDomain_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.SetDomain(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Connect_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.Connect();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BeginHandshake_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.BeginHandshake();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EntryDataToServer_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.EntryDataToServer();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisConnect_xlua_st_(IntPtr L)
  {
    try
    {
      NetworkManager.DisConnect();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHeartBeatMessage_xlua_st_(IntPtr L)
  {
    try
    {
      bool heartBeatMessage = NetworkManager.GetHeartBeatMessage();
      XLua.LuaDLL.Lua.lua_pushboolean(L, heartBeatMessage);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SocketIsConnect(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, NetworkManager.SocketIsConnect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetStateIsConnect(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, NetworkManager.NetStateIsConnect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetStateIsBreak(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, NetworkManager.NetStateIsBreak);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetIsBreak(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, NetworkManager.NetIsBreak);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HeartBeatTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, NetworkManager.HeartBeatTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HadHandshake(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, NetworkManager.HadHandshake);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Port(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, NetworkManager.Port);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LoginIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.LoginIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SystemWebAddress(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.SystemWebAddress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HttpIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.HttpIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClusterServerIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.ClusterServerIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OpenBateGetAddress(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.OpenBateGetAddress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultOfficialIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.DefaultOfficialIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClusterOfficialIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.ClusterOfficialIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OfficialIP(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, NetworkManager.OfficialIP);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_curNetworkState(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushTPSNetNetworkState(L, NetworkManager.curNetworkState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HttpUrlDic(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) NetworkManager.HttpUrlDic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HeartBeatTime(IntPtr L)
  {
    try
    {
      NetworkManager.HeartBeatTime = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HadHandshake(IntPtr L)
  {
    try
    {
      NetworkManager.HadHandshake = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Port(IntPtr L)
  {
    try
    {
      NetworkManager.Port = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LoginIP(IntPtr L)
  {
    try
    {
      NetworkManager.LoginIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SystemWebAddress(IntPtr L)
  {
    try
    {
      NetworkManager.SystemWebAddress = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HttpIP(IntPtr L)
  {
    try
    {
      NetworkManager.HttpIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClusterServerIP(IntPtr L)
  {
    try
    {
      NetworkManager.ClusterServerIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OpenBateGetAddress(IntPtr L)
  {
    try
    {
      NetworkManager.OpenBateGetAddress = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DefaultOfficialIP(IntPtr L)
  {
    try
    {
      NetworkManager.DefaultOfficialIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClusterOfficialIP(IntPtr L)
  {
    try
    {
      NetworkManager.ClusterOfficialIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OfficialIP(IntPtr L)
  {
    try
    {
      NetworkManager.OfficialIP = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_curNetworkState(IntPtr L)
  {
    try
    {
      NetworkState val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      NetworkManager.curNetworkState = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_HttpUrlDic(IntPtr L)
  {
    try
    {
      NetworkManager.HttpUrlDic = (Dictionary<int, string>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<int, string>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
