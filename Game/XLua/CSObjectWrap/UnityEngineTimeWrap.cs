// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineTimeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineTimeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Time);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineTimeWrap.__CreateInstance), 1, 25, 6);
    Utils.RegisterFunc(L, -2, "time", new lua_CSFunction(UnityEngineTimeWrap._g_get_time));
    Utils.RegisterFunc(L, -2, "timeAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_timeAsDouble));
    Utils.RegisterFunc(L, -2, "timeSinceLevelLoad", new lua_CSFunction(UnityEngineTimeWrap._g_get_timeSinceLevelLoad));
    Utils.RegisterFunc(L, -2, "timeSinceLevelLoadAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_timeSinceLevelLoadAsDouble));
    Utils.RegisterFunc(L, -2, "deltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_deltaTime));
    Utils.RegisterFunc(L, -2, "fixedTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedTime));
    Utils.RegisterFunc(L, -2, "fixedTimeAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedTimeAsDouble));
    Utils.RegisterFunc(L, -2, "unscaledTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_unscaledTime));
    Utils.RegisterFunc(L, -2, "unscaledTimeAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_unscaledTimeAsDouble));
    Utils.RegisterFunc(L, -2, "fixedUnscaledTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedUnscaledTime));
    Utils.RegisterFunc(L, -2, "fixedUnscaledTimeAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedUnscaledTimeAsDouble));
    Utils.RegisterFunc(L, -2, "unscaledDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_unscaledDeltaTime));
    Utils.RegisterFunc(L, -2, "fixedUnscaledDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedUnscaledDeltaTime));
    Utils.RegisterFunc(L, -2, "fixedDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_fixedDeltaTime));
    Utils.RegisterFunc(L, -2, "maximumDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_maximumDeltaTime));
    Utils.RegisterFunc(L, -2, "smoothDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_smoothDeltaTime));
    Utils.RegisterFunc(L, -2, "maximumParticleDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_maximumParticleDeltaTime));
    Utils.RegisterFunc(L, -2, "timeScale", new lua_CSFunction(UnityEngineTimeWrap._g_get_timeScale));
    Utils.RegisterFunc(L, -2, "frameCount", new lua_CSFunction(UnityEngineTimeWrap._g_get_frameCount));
    Utils.RegisterFunc(L, -2, "renderedFrameCount", new lua_CSFunction(UnityEngineTimeWrap._g_get_renderedFrameCount));
    Utils.RegisterFunc(L, -2, "realtimeSinceStartup", new lua_CSFunction(UnityEngineTimeWrap._g_get_realtimeSinceStartup));
    Utils.RegisterFunc(L, -2, "realtimeSinceStartupAsDouble", new lua_CSFunction(UnityEngineTimeWrap._g_get_realtimeSinceStartupAsDouble));
    Utils.RegisterFunc(L, -2, "captureDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._g_get_captureDeltaTime));
    Utils.RegisterFunc(L, -2, "captureFramerate", new lua_CSFunction(UnityEngineTimeWrap._g_get_captureFramerate));
    Utils.RegisterFunc(L, -2, "inFixedTimeStep", new lua_CSFunction(UnityEngineTimeWrap._g_get_inFixedTimeStep));
    Utils.RegisterFunc(L, -1, "fixedDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._s_set_fixedDeltaTime));
    Utils.RegisterFunc(L, -1, "maximumDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._s_set_maximumDeltaTime));
    Utils.RegisterFunc(L, -1, "maximumParticleDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._s_set_maximumParticleDeltaTime));
    Utils.RegisterFunc(L, -1, "timeScale", new lua_CSFunction(UnityEngineTimeWrap._s_set_timeScale));
    Utils.RegisterFunc(L, -1, "captureDeltaTime", new lua_CSFunction(UnityEngineTimeWrap._s_set_captureDeltaTime));
    Utils.RegisterFunc(L, -1, "captureFramerate", new lua_CSFunction(UnityEngineTimeWrap._s_set_captureFramerate));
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
        Time o = new Time();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Time constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_time(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.time);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.timeAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeSinceLevelLoad(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.timeSinceLevelLoad);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeSinceLevelLoadAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.timeSinceLevelLoadAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.deltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.fixedTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedTimeAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.fixedTimeAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_unscaledTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.unscaledTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_unscaledTimeAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.unscaledTimeAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedUnscaledTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.fixedUnscaledTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedUnscaledTimeAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.fixedUnscaledTimeAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_unscaledDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.unscaledDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedUnscaledDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.fixedUnscaledDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fixedDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.fixedDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maximumDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.maximumDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_smoothDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.smoothDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maximumParticleDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.maximumParticleDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeScale(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.timeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameCount(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Time.frameCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderedFrameCount(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Time.renderedFrameCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_realtimeSinceStartup(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.realtimeSinceStartup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_realtimeSinceStartupAsDouble(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, Time.realtimeSinceStartupAsDouble);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_captureDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) Time.captureDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_captureFramerate(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Time.captureFramerate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inFixedTimeStep(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Time.inFixedTimeStep);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fixedDeltaTime(IntPtr L)
  {
    try
    {
      Time.fixedDeltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maximumDeltaTime(IntPtr L)
  {
    try
    {
      Time.maximumDeltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maximumParticleDeltaTime(IntPtr L)
  {
    try
    {
      Time.maximumParticleDeltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timeScale(IntPtr L)
  {
    try
    {
      Time.timeScale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_captureDeltaTime(IntPtr L)
  {
    try
    {
      Time.captureDeltaTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_captureFramerate(IntPtr L)
  {
    try
    {
      Time.captureFramerate = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
