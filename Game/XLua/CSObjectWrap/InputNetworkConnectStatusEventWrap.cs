// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputNetworkConnectStatusEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Net;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputNetworkConnectStatusEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputNetworkConnectStatusEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 1, 1);
    Utils.RegisterFunc(L, -2, "m_status", new lua_CSFunction(InputNetworkConnectStatusEventWrap._g_get_m_status));
    Utils.RegisterFunc(L, -1, "m_status", new lua_CSFunction(InputNetworkConnectStatusEventWrap._s_set_m_status));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputNetworkConnectStatusEventWrap.__CreateInstance), 1, 0, 0);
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
        InputNetworkConnectStatusEvent o = new InputNetworkConnectStatusEvent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<NetworkState>(L, 2))
        {
          NetworkState val;
          objectTranslator.Get(L, 2, out val);
          InputNetworkConnectStatusEvent o = new InputNetworkConnectStatusEvent(val);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputNetworkConnectStatusEvent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_status(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputNetworkConnectStatusEvent csObj = (InputNetworkConnectStatusEvent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSNetNetworkState(L, csObj.m_status);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_status(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputNetworkConnectStatusEvent csObj = (InputNetworkConnectStatusEvent) objectTranslator.FastGetCSObj(L, 1);
      NetworkState val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_status = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
