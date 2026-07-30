// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.GlobalEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class GlobalEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GlobalEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(GlobalEventWrap.__CreateInstance), 6, 0, 0);
    Utils.RegisterFunc(L, -4, "AddEvent", new lua_CSFunction(GlobalEventWrap._m_AddEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveEvent", new lua_CSFunction(GlobalEventWrap._m_RemoveEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveOnceEvent", new lua_CSFunction(GlobalEventWrap._m_RemoveOnceEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchEvent", new lua_CSFunction(GlobalEventWrap._m_DispatchEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveAllEvent", new lua_CSFunction(GlobalEventWrap._m_RemoveAllEvent_xlua_st_));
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
        GlobalEvent o = new GlobalEvent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GlobalEvent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<Enum>(L, 1) && objectTranslator.Assignable<EventHandle>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Enum type = (Enum) objectTranslator.GetObject(L, 1, typeof (Enum));
        EventHandle eventHandle = objectTranslator.GetDelegate<EventHandle>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        EventHandle handle = eventHandle;
        int num2 = flag ? 1 : 0;
        GlobalEvent.AddEvent(type, handle, num2 != 0);
        return 0;
      }
      if (num1 == 2 && objectTranslator.Assignable<Enum>(L, 1) && objectTranslator.Assignable<EventHandle>(L, 2))
      {
        GlobalEvent.AddEvent((Enum) objectTranslator.GetObject(L, 1, typeof (Enum)), objectTranslator.GetDelegate<EventHandle>(L, 2));
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EventHandle>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string eventKey = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        EventHandle eventHandle = objectTranslator.GetDelegate<EventHandle>(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        EventHandle handle = eventHandle;
        int num3 = flag ? 1 : 0;
        GlobalEvent.AddEvent(eventKey, handle, num3 != 0);
        return 0;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<EventHandle>(L, 2))
        {
          GlobalEvent.AddEvent(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<EventHandle>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GlobalEvent.AddEvent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<Enum>(L, 1))
      {
        GlobalEvent.RemoveEvent((Enum) objectTranslator.GetObject(L, 1, typeof (Enum)));
        return 0;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        GlobalEvent.RemoveEvent(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Enum>(L, 1) && objectTranslator.Assignable<EventHandle>(L, 2))
      {
        GlobalEvent.RemoveEvent((Enum) objectTranslator.GetObject(L, 1, typeof (Enum)), objectTranslator.GetDelegate<EventHandle>(L, 2));
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<EventHandle>(L, 2))
        {
          GlobalEvent.RemoveEvent(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<EventHandle>(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GlobalEvent.RemoveEvent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveOnceEvent_xlua_st_(IntPtr L)
  {
    try
    {
      GlobalEvent.RemoveOnceEvent((Enum) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Enum)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 1 && objectTranslator.Assignable<Enum>(L, 1) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        GlobalEvent.DispatchEvent((Enum) objectTranslator.GetObject(L, 1, typeof (Enum)), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num >= 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (!objectTranslator.Assignable<object>(L, 2))
            goto label_9;
        }
        GlobalEvent.DispatchEvent(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to GlobalEvent.DispatchEvent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAllEvent_xlua_st_(IntPtr L)
  {
    try
    {
      GlobalEvent.RemoveAllEvent();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
