// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineDebugWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineDebugWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Debug);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineDebugWrap.__CreateInstance), 17, 3, 1);
    Utils.RegisterFunc(L, -4, "DrawLine", new lua_CSFunction(UnityEngineDebugWrap._m_DrawLine_xlua_st_));
    Utils.RegisterFunc(L, -4, "DrawRay", new lua_CSFunction(UnityEngineDebugWrap._m_DrawRay_xlua_st_));
    Utils.RegisterFunc(L, -4, "Break", new lua_CSFunction(UnityEngineDebugWrap._m_Break_xlua_st_));
    Utils.RegisterFunc(L, -4, "DebugBreak", new lua_CSFunction(UnityEngineDebugWrap._m_DebugBreak_xlua_st_));
    Utils.RegisterFunc(L, -4, "Log", new lua_CSFunction(UnityEngineDebugWrap._m_Log_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogFormat", new lua_CSFunction(UnityEngineDebugWrap._m_LogFormat_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogError", new lua_CSFunction(UnityEngineDebugWrap._m_LogError_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogErrorFormat", new lua_CSFunction(UnityEngineDebugWrap._m_LogErrorFormat_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearDeveloperConsole", new lua_CSFunction(UnityEngineDebugWrap._m_ClearDeveloperConsole_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogException", new lua_CSFunction(UnityEngineDebugWrap._m_LogException_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogWarning", new lua_CSFunction(UnityEngineDebugWrap._m_LogWarning_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogWarningFormat", new lua_CSFunction(UnityEngineDebugWrap._m_LogWarningFormat_xlua_st_));
    Utils.RegisterFunc(L, -4, "Assert", new lua_CSFunction(UnityEngineDebugWrap._m_Assert_xlua_st_));
    Utils.RegisterFunc(L, -4, "AssertFormat", new lua_CSFunction(UnityEngineDebugWrap._m_AssertFormat_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogAssertion", new lua_CSFunction(UnityEngineDebugWrap._m_LogAssertion_xlua_st_));
    Utils.RegisterFunc(L, -4, "LogAssertionFormat", new lua_CSFunction(UnityEngineDebugWrap._m_LogAssertionFormat_xlua_st_));
    Utils.RegisterFunc(L, -2, "unityLogger", new lua_CSFunction(UnityEngineDebugWrap._g_get_unityLogger));
    Utils.RegisterFunc(L, -2, "developerConsoleVisible", new lua_CSFunction(UnityEngineDebugWrap._g_get_developerConsoleVisible));
    Utils.RegisterFunc(L, -2, "isDebugBuild", new lua_CSFunction(UnityEngineDebugWrap._g_get_isDebugBuild));
    Utils.RegisterFunc(L, -1, "developerConsoleVisible", new lua_CSFunction(UnityEngineDebugWrap._s_set_developerConsoleVisible));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        Debug o = new Debug();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DrawLine_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        Debug.DrawLine(val1, val2);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3))
      {
        Vector3 val3;
        objectTranslator.Get(L, 1, out val3);
        Vector3 val4;
        objectTranslator.Get(L, 2, out val4);
        Color val5;
        objectTranslator.Get(L, 3, out val5);
        Debug.DrawLine(val3, val4, val5);
        return 0;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val6;
        objectTranslator.Get(L, 1, out val6);
        Vector3 val7;
        objectTranslator.Get(L, 2, out val7);
        Color val8;
        objectTranslator.Get(L, 3, out val8);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Debug.DrawLine(val6, val7, val8, duration);
        return 0;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Color>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  Vector3 val9;
                  objectTranslator.Get(L, 1, out val9);
                  Vector3 val10;
                  objectTranslator.Get(L, 2, out val10);
                  Color val11;
                  objectTranslator.Get(L, 3, out val11);
                  float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                  bool depthTest = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                  Debug.DrawLine(val9, val10, val11, duration, depthTest);
                  return 0;
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.DrawLine!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DrawRay_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        Debug.DrawRay(val1, val2);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3))
      {
        Vector3 val3;
        objectTranslator.Get(L, 1, out val3);
        Vector3 val4;
        objectTranslator.Get(L, 2, out val4);
        Color val5;
        objectTranslator.Get(L, 3, out val5);
        Debug.DrawRay(val3, val4, val5);
        return 0;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val6;
        objectTranslator.Get(L, 1, out val6);
        Vector3 val7;
        objectTranslator.Get(L, 2, out val7);
        Color val8;
        objectTranslator.Get(L, 3, out val8);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Debug.DrawRay(val6, val7, val8, duration);
        return 0;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (objectTranslator.Assignable<Color>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  Vector3 val9;
                  objectTranslator.Get(L, 1, out val9);
                  Vector3 val10;
                  objectTranslator.Get(L, 2, out val10);
                  Color val11;
                  objectTranslator.Get(L, 3, out val11);
                  float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                  bool depthTest = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                  Debug.DrawRay(val9, val10, val11, duration, depthTest);
                  return 0;
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.DrawRay!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Break_xlua_st_(IntPtr L)
  {
    try
    {
      Debug.Break();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DebugBreak_xlua_st_(IntPtr L)
  {
    try
    {
      Debug.DebugBreak();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Log_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debug.Log(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            Debug.Log(objectTranslator.GetObject(L, 1, typeof (object)), (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.Log!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogFormat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debug.LogFormat(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num >= 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 3) || objectTranslator.Assignable<object>(L, 3)))
      {
        UnityEngine.Object context = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object[] objArray = objectTranslator.GetParams<object>(L, 3);
        string format = str;
        object[] args = objArray;
        Debug.LogFormat(context, format, args);
        return 0;
      }
      if (num >= 4)
      {
        if (objectTranslator.Assignable<LogType>(L, 1))
        {
          if (objectTranslator.Assignable<LogOption>(L, 2))
          {
            if (objectTranslator.Assignable<UnityEngine.Object>(L, 3))
            {
              if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
              {
                if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TSTRING)
                  goto label_14;
              }
              if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (!objectTranslator.Assignable<object>(L, 5))
                  goto label_14;
              }
              LogType v1;
              objectTranslator.Get<LogType>(L, 1, out v1);
              LogOption v2;
              objectTranslator.Get<LogOption>(L, 2, out v2);
              UnityEngine.Object context = (UnityEngine.Object) objectTranslator.GetObject(L, 3, typeof (UnityEngine.Object));
              string format = XLua.LuaDLL.Lua.lua_tostring(L, 4);
              object[] args = objectTranslator.GetParams<object>(L, 5);
              Debug.LogFormat(v1, v2, context, format, args);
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
label_14:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogFormat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogError_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debug.LogError(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            Debug.LogError(objectTranslator.GetObject(L, 1, typeof (object)), (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogError!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogErrorFormat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debug.LogErrorFormat(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num >= 2)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_10;
          }
          if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (!objectTranslator.Assignable<object>(L, 3))
              goto label_10;
          }
          UnityEngine.Object context = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
          string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          object[] objArray = objectTranslator.GetParams<object>(L, 3);
          string format = str;
          object[] args = objArray;
          Debug.LogErrorFormat(context, format, args);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogErrorFormat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearDeveloperConsole_xlua_st_(IntPtr L)
  {
    try
    {
      Debug.ClearDeveloperConsole();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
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
        Debug.LogException((Exception) objectTranslator.GetObject(L, 1, typeof (Exception)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Exception>(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            Debug.LogException((Exception) objectTranslator.GetObject(L, 1, typeof (Exception)), (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogException!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogWarning_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        Debug.LogWarning(objectTranslator.GetObject(L, 1, typeof (object)));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            Debug.LogWarning(objectTranslator.GetObject(L, 1, typeof (object)), (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogWarning!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogWarningFormat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        Debug.LogWarningFormat(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetParams<object>(L, 2));
        return 0;
      }
      if (num >= 2)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_10;
          }
          if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (!objectTranslator.Assignable<object>(L, 3))
              goto label_10;
          }
          UnityEngine.Object context = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
          string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          object[] objArray = objectTranslator.GetParams<object>(L, 3);
          string format = str;
          object[] args = objArray;
          Debug.LogWarningFormat(context, format, args);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogWarningFormat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Assert_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object));
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<object>(L, 2))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        objectTranslator.GetObject(L, 2, typeof (object));
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        XLua.LuaDLL.Lua.lua_tostring(L, 2);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<UnityEngine.Object>(L, 3))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        objectTranslator.GetObject(L, 2, typeof (object));
        UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 3, typeof (UnityEngine.Object));
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_17;
          }
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 3))
          {
            XLua.LuaDLL.Lua.lua_toboolean(L, 1);
            XLua.LuaDLL.Lua.lua_tostring(L, 2);
            UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 3, typeof (UnityEngine.Object));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_17:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.Assert!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AssertFormat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 3) || objectTranslator.Assignable<object>(L, 3)))
      {
        XLua.LuaDLL.Lua.lua_toboolean(L, 1);
        XLua.LuaDLL.Lua.lua_tostring(L, 2);
        objectTranslator.GetParams<object>(L, 3);
        return 0;
      }
      if (num >= 3)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
                goto label_11;
            }
            if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (!objectTranslator.Assignable<object>(L, 4))
                goto label_11;
            }
            XLua.LuaDLL.Lua.lua_toboolean(L, 1);
            UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object));
            XLua.LuaDLL.Lua.lua_tostring(L, 3);
            objectTranslator.GetParams<object>(L, 4);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.AssertFormat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogAssertion_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        objectTranslator.GetObject(L, 1, typeof (object));
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<UnityEngine.Object>(L, 2))
          {
            objectTranslator.GetObject(L, 1, typeof (object));
            UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 2, typeof (UnityEngine.Object));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogAssertion!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LogAssertionFormat_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num >= 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == XLua.LuaDLL.Lua.lua_type(L, 2) || objectTranslator.Assignable<object>(L, 2)))
      {
        XLua.LuaDLL.Lua.lua_tostring(L, 1);
        objectTranslator.GetParams<object>(L, 2);
        return 0;
      }
      if (num >= 2)
      {
        if (objectTranslator.Assignable<UnityEngine.Object>(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_10;
          }
          if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (!objectTranslator.Assignable<object>(L, 3))
              goto label_10;
          }
          UnityEngine.Object @object = (UnityEngine.Object) objectTranslator.GetObject(L, 1, typeof (UnityEngine.Object));
          XLua.LuaDLL.Lua.lua_tostring(L, 2);
          objectTranslator.GetParams<object>(L, 3);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogAssertionFormat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_unityLogger(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushAny(L, (object) Debug.unityLogger);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_developerConsoleVisible(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Debug.developerConsoleVisible);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isDebugBuild(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Debug.isDebugBuild);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_developerConsoleVisible(IntPtr L)
  {
    try
    {
      Debug.developerConsoleVisible = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
