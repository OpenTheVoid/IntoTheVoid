// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputUIEventBaseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputUIEventBaseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputUIEventBase);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 5, 5);
    Utils.RegisterFunc(L, -2, "m_name", new lua_CSFunction(InputUIEventBaseWrap._g_get_m_name));
    Utils.RegisterFunc(L, -2, "m_compName", new lua_CSFunction(InputUIEventBaseWrap._g_get_m_compName));
    Utils.RegisterFunc(L, -2, "m_type", new lua_CSFunction(InputUIEventBaseWrap._g_get_m_type));
    Utils.RegisterFunc(L, -2, "m_pram", new lua_CSFunction(InputUIEventBaseWrap._g_get_m_pram));
    Utils.RegisterFunc(L, -2, "m_eventID", new lua_CSFunction(InputUIEventBaseWrap._g_get_m_eventID));
    Utils.RegisterFunc(L, -1, "m_name", new lua_CSFunction(InputUIEventBaseWrap._s_set_m_name));
    Utils.RegisterFunc(L, -1, "m_compName", new lua_CSFunction(InputUIEventBaseWrap._s_set_m_compName));
    Utils.RegisterFunc(L, -1, "m_type", new lua_CSFunction(InputUIEventBaseWrap._s_set_m_type));
    Utils.RegisterFunc(L, -1, "m_pram", new lua_CSFunction(InputUIEventBaseWrap._s_set_m_pram));
    Utils.RegisterFunc(L, -1, "m_eventID", new lua_CSFunction(InputUIEventBaseWrap._s_set_m_eventID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputUIEventBaseWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "GetEventKey", new lua_CSFunction(InputUIEventBaseWrap._m_GetEventKey_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "InputUIEventBase does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEventKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long eventID = XLua.LuaDLL.Lua.lua_toint64(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      int type = (int) val;
      string eventKey = InputUIEventBase.GetEventKey(eventID, (InputUIEventType) type);
      XLua.LuaDLL.Lua.lua_pushstring(L, eventKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_name(IntPtr L)
  {
    try
    {
      InputUIEventBase csObj = (InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.m_name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_compName(IntPtr L)
  {
    try
    {
      InputUIEventBase csObj = (InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.m_compName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventBase csObj = (InputUIEventBase) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushInputUIEventType(L, csObj.m_type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_pram(IntPtr L)
  {
    try
    {
      InputUIEventBase csObj = (InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.m_pram);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_eventID(IntPtr L)
  {
    try
    {
      InputUIEventBase csObj = (InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.m_eventID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_name(IntPtr L)
  {
    try
    {
      ((InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_compName(IntPtr L)
  {
    try
    {
      ((InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_compName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputUIEventBase csObj = (InputUIEventBase) objectTranslator.FastGetCSObj(L, 1);
      InputUIEventType val;
      objectTranslator.Get(L, 2, out val);
      csObj.m_type = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_pram(IntPtr L)
  {
    try
    {
      ((InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_pram = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_eventID(IntPtr L)
  {
    try
    {
      ((InputUIEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_eventID = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
