// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.LuaInterfaceDebuggerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using LuaInterface;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class LuaInterfaceDebuggerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (Debugger);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(LuaInterfaceDebuggerWrap.__CreateInstance), 5, 3, 3);
    Utils.RegisterFunc(L, -4, "Log", new lua_CSFunction(LuaInterfaceDebuggerWrap._m_Log_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogWarning", new lua_CSFunction(LuaInterfaceDebuggerWrap._m_LogWarning_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogError", new lua_CSFunction(LuaInterfaceDebuggerWrap._m_LogError_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogException", new lua_CSFunction(LuaInterfaceDebuggerWrap._m_LogException_xlua_st_));
    Utils.RegisterFunc(L, -2, "useLog", new lua_CSFunction(LuaInterfaceDebuggerWrap._g_get_useLog));
    Utils.RegisterFunc(L, -2, "threadStack", new lua_CSFunction(LuaInterfaceDebuggerWrap._g_get_threadStack));
    Utils.RegisterFunc(L, -2, "logger", new lua_CSFunction(LuaInterfaceDebuggerWrap._g_get_logger));
    Utils.RegisterFunc(L, -1, "useLog", new lua_CSFunction(LuaInterfaceDebuggerWrap._s_set_useLog));
    Utils.RegisterFunc(L, -1, "threadStack", new lua_CSFunction(LuaInterfaceDebuggerWrap._s_set_threadStack));
    Utils.RegisterFunc(L, -1, "logger", new lua_CSFunction(LuaInterfaceDebuggerWrap._s_set_logger));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "LuaInterface.Debugger does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Log_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Debugger.Log(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debugger.Log(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2))
      {
        Debugger.Log(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
        return 0;
      }
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debugger.Log(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        object obj1 = objectTranslator.GetObject(L, 2, typeof (object));
        object obj2 = objectTranslator.GetObject(L, 3, typeof (object));
        object obj3 = obj1;
        object obj4 = obj2;
        Debugger.Log(str, obj3, obj4);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_18;
        }
        if (objectTranslator.Assignable<object>(L, 2))
        {
          if (objectTranslator.Assignable<object>(L, 3))
          {
            if (objectTranslator.Assignable<object>(L, 4))
            {
              string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
              object obj5 = objectTranslator.GetObject(L, 2, typeof (object));
              object obj6 = objectTranslator.GetObject(L, 3, typeof (object));
              object obj7 = objectTranslator.GetObject(L, 4, typeof (object));
              object obj8 = obj5;
              object obj9 = obj6;
              object obj10 = obj7;
              Debugger.Log(str, obj8, obj9, obj10);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_18:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LuaInterface.Debugger.Log!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogWarning_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Debugger.LogWarning(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debugger.LogWarning(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2))
      {
        Debugger.LogWarning(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
        return 0;
      }
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debugger.LogWarning(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        object obj1 = objectTranslator.GetObject(L, 2, typeof (object));
        object obj2 = objectTranslator.GetObject(L, 3, typeof (object));
        object obj3 = obj1;
        object obj4 = obj2;
        Debugger.LogWarning(str, obj3, obj4);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_18;
        }
        if (objectTranslator.Assignable<object>(L, 2))
        {
          if (objectTranslator.Assignable<object>(L, 3))
          {
            if (objectTranslator.Assignable<object>(L, 4))
            {
              string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
              object obj5 = objectTranslator.GetObject(L, 2, typeof (object));
              object obj6 = objectTranslator.GetObject(L, 3, typeof (object));
              object obj7 = objectTranslator.GetObject(L, 4, typeof (object));
              object obj8 = obj5;
              object obj9 = obj6;
              object obj10 = obj7;
              Debugger.LogWarning(str, obj8, obj9, obj10);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_18:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LuaInterface.Debugger.LogWarning!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogError_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Debugger.LogError(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debugger.LogError(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2))
      {
        Debugger.LogError(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
        return 0;
      }
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debugger.LogError(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<object>(L, 3))
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        object obj1 = objectTranslator.GetObject(L, 2, typeof (object));
        object obj2 = objectTranslator.GetObject(L, 3, typeof (object));
        object obj3 = obj1;
        object obj4 = obj2;
        Debugger.LogError(str, obj3, obj4);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_18;
        }
        if (objectTranslator.Assignable<object>(L, 2))
        {
          if (objectTranslator.Assignable<object>(L, 3))
          {
            if (objectTranslator.Assignable<object>(L, 4))
            {
              string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
              object obj5 = objectTranslator.GetObject(L, 2, typeof (object));
              object obj6 = objectTranslator.GetObject(L, 3, typeof (object));
              object obj7 = objectTranslator.GetObject(L, 4, typeof (object));
              object obj8 = obj5;
              object obj9 = obj6;
              object obj10 = obj7;
              Debugger.LogError(str, obj8, obj9, obj10);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_18:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LuaInterface.Debugger.LogError!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogException_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<Exception>(L, 1))
      {
        Debugger.LogException((Exception) objectTranslator.GetObject(L, 1, typeof (Exception)));
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Exception>(L, 2))
        {
          Debugger.LogException(XLua.LuaDLL.Lua.lua_tostring(L, 1), (Exception) objectTranslator.GetObject(L, 2, typeof (Exception)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LuaInterface.Debugger.LogException!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useLog(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Debugger.useLog);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_threadStack(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, Debugger.threadStack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_logger(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushAny(L, (object) Debugger.logger);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useLog(IntPtr L)
  {
    try
    {
      Debugger.useLog = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_threadStack(IntPtr L)
  {
    try
    {
      Debugger.threadStack = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_logger(IntPtr L)
  {
    try
    {
      Debugger.logger = (ILogger) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (ILogger));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
