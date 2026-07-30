// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputNetworkMessageEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Net;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputNetworkMessageEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputNetworkMessageEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 4, 4);
    Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(InputNetworkMessageEventWrap._m_Reset));
    Utils.RegisterFunc(L, -3, "Serialize", new lua_CSFunction(InputNetworkMessageEventWrap._m_Serialize));
    Utils.RegisterFunc(L, -2, "Data", new lua_CSFunction(InputNetworkMessageEventWrap._g_get_Data));
    Utils.RegisterFunc(L, -2, "m_MessgaeType", new lua_CSFunction(InputNetworkMessageEventWrap._g_get_m_MessgaeType));
    Utils.RegisterFunc(L, -2, "m_content", new lua_CSFunction(InputNetworkMessageEventWrap._g_get_m_content));
    Utils.RegisterFunc(L, -2, "contracvt", new lua_CSFunction(InputNetworkMessageEventWrap._g_get_contracvt));
    Utils.RegisterFunc(L, -1, "Data", new lua_CSFunction(InputNetworkMessageEventWrap._s_set_Data));
    Utils.RegisterFunc(L, -1, "m_MessgaeType", new lua_CSFunction(InputNetworkMessageEventWrap._s_set_m_MessgaeType));
    Utils.RegisterFunc(L, -1, "m_content", new lua_CSFunction(InputNetworkMessageEventWrap._s_set_m_content));
    Utils.RegisterFunc(L, -1, "contracvt", new lua_CSFunction(InputNetworkMessageEventWrap._s_set_contracvt));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputNetworkMessageEventWrap.__CreateInstance), 1, 0, 0);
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
        InputNetworkMessageEvent o = new InputNetworkMessageEvent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputNetworkMessageEvent constructor!");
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
  private static int _g_get_Data(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputNetworkMessageEvent csObj = (InputNetworkMessageEvent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Data);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MessgaeType(IntPtr L)
  {
    try
    {
      InputNetworkMessageEvent csObj = (InputNetworkMessageEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.m_MessgaeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_content(IntPtr L)
  {
    try
    {
      InputNetworkMessageEvent csObj = (InputNetworkMessageEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.m_content);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_contracvt(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputNetworkMessageEvent csObj = (InputNetworkMessageEvent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.contracvt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Data(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputNetworkMessageEvent) objectTranslator.FastGetCSObj(L, 1)).Data = (Dictionary<string, object>) objectTranslator.GetObject(L, 2, typeof (Dictionary<string, object>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MessgaeType(IntPtr L)
  {
    try
    {
      ((InputNetworkMessageEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_MessgaeType = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_content(IntPtr L)
  {
    try
    {
      ((InputNetworkMessageEvent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_content = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_contracvt(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputNetworkMessageEvent csObj = (InputNetworkMessageEvent) objectTranslator.FastGetCSObj(L, 1);
      Contract v;
      objectTranslator.Get<Contract>(L, 2, out v);
      csObj.contracvt = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
