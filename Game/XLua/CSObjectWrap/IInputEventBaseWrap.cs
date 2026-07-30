// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.IInputEventBaseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class IInputEventBaseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IInputEventBase);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 2, 2);
    Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(IInputEventBaseWrap._m_Reset));
    Utils.RegisterFunc(L, -3, "Serialize", new lua_CSFunction(IInputEventBaseWrap._m_Serialize));
    Utils.RegisterFunc(L, -3, "Analysis", new lua_CSFunction(IInputEventBaseWrap._m_Analysis));
    Utils.RegisterFunc(L, -2, "EventKey", new lua_CSFunction(IInputEventBaseWrap._g_get_EventKey));
    Utils.RegisterFunc(L, -2, "m_t", new lua_CSFunction(IInputEventBaseWrap._g_get_m_t));
    Utils.RegisterFunc(L, -1, "EventKey", new lua_CSFunction(IInputEventBaseWrap._s_set_EventKey));
    Utils.RegisterFunc(L, -1, "m_t", new lua_CSFunction(IInputEventBaseWrap._s_set_m_t));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(IInputEventBaseWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "IInputEventBase does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reset(IntPtr L)
  {
    try
    {
      ((IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Serialize(IntPtr L)
  {
    try
    {
      string str = ((IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Serialize();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Analysis(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IInputEventBase o = ((IInputEventBase) objectTranslator.FastGetCSObj(L, 1)).Analysis(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EventKey(IntPtr L)
  {
    try
    {
      IInputEventBase csObj = (IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.EventKey);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_t(IntPtr L)
  {
    try
    {
      IInputEventBase csObj = (IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.m_t);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EventKey(IntPtr L)
  {
    try
    {
      ((IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EventKey = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_t(IntPtr L)
  {
    try
    {
      ((IInputEventBase) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_t = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
