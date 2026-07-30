// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.YieldersWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class YieldersWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Yielders);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(YieldersWrap.__CreateInstance), 4, 4, 2);
    Utils.RegisterFunc(L, -4, "GetWaitForSeconds", new lua_CSFunction(YieldersWrap._m_GetWaitForSeconds_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWaitForSecondsRealtime", new lua_CSFunction(YieldersWrap._m_GetWaitForSecondsRealtime_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearWaitForSeconds", new lua_CSFunction(YieldersWrap._m_ClearWaitForSeconds_xlua_st_));
    Utils.RegisterFunc(L, -2, "EndOfFrame", new lua_CSFunction(YieldersWrap._g_get_EndOfFrame));
    Utils.RegisterFunc(L, -2, "FixedUpdate", new lua_CSFunction(YieldersWrap._g_get_FixedUpdate));
    Utils.RegisterFunc(L, -2, "Enabled", new lua_CSFunction(YieldersWrap._g_get_Enabled));
    Utils.RegisterFunc(L, -2, "_internalCounter", new lua_CSFunction(YieldersWrap._g_get__internalCounter));
    Utils.RegisterFunc(L, -1, "Enabled", new lua_CSFunction(YieldersWrap._s_set_Enabled));
    Utils.RegisterFunc(L, -1, "_internalCounter", new lua_CSFunction(YieldersWrap._s_set__internalCounter));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "Yielders does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWaitForSeconds_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WaitForSeconds waitForSeconds = Yielders.GetWaitForSeconds((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      IntPtr L1 = L;
      WaitForSeconds o = waitForSeconds;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWaitForSecondsRealtime_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WaitForSecondsRealtime forSecondsRealtime = Yielders.GetWaitForSecondsRealtime((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      IntPtr L1 = L;
      WaitForSecondsRealtime o = forSecondsRealtime;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearWaitForSeconds_xlua_st_(IntPtr L)
  {
    try
    {
      Yielders.ClearWaitForSeconds();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndOfFrame(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Yielders.EndOfFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FixedUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Yielders.FixedUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Enabled(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Yielders.Enabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get__internalCounter(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Yielders._internalCounter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Enabled(IntPtr L)
  {
    try
    {
      Yielders.Enabled = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set__internalCounter(IntPtr L)
  {
    try
    {
      Yielders._internalCounter = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
