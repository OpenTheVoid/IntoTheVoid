// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineRay2DWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineRay2DWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Ray2D);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 2, 2);
    Utils.RegisterFunc(L, -3, "GetPoint", new lua_CSFunction(UnityEngineRay2DWrap._m_GetPoint));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineRay2DWrap._m_ToString));
    Utils.RegisterFunc(L, -2, "origin", new lua_CSFunction(UnityEngineRay2DWrap._g_get_origin));
    Utils.RegisterFunc(L, -2, "direction", new lua_CSFunction(UnityEngineRay2DWrap._g_get_direction));
    Utils.RegisterFunc(L, -1, "origin", new lua_CSFunction(UnityEngineRay2DWrap._s_set_origin));
    Utils.RegisterFunc(L, -1, "direction", new lua_CSFunction(UnityEngineRay2DWrap._s_set_direction));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineRay2DWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        Vector2 val1;
        objectTranslator.Get(L, 2, out val1);
        Vector2 val2;
        objectTranslator.Get(L, 3, out val2);
        Ray2D val3 = new Ray2D(val1, val2);
        objectTranslator.PushUnityEngineRay2D(L, val3);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        objectTranslator.PushUnityEngineRay2D(L, new Ray2D());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Ray2D constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val;
      objectTranslator.Get(L, 1, out val);
      float distance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      Vector2 point = val.GetPoint(distance);
      objectTranslator.PushUnityEngineVector2(L, point);
      objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val;
      objectTranslator.Get(L, 1, out val);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        string str = val.ToString();
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = val.ToString(format);
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<IFormatProvider>(L, 3))
        {
          string format = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          IFormatProvider formatProvider = (IFormatProvider) objectTranslator.GetObject(L, 3, typeof (IFormatProvider));
          string str = val.ToString(format, formatProvider);
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Ray2D.ToString!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_origin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector2(L, val.origin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_direction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushUnityEngineVector2(L, val.direction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_origin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.origin = val2;
      objectTranslator.UpdateUnityEngineRay2D(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_direction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Ray2D val1;
      objectTranslator.Get(L, 1, out val1);
      Vector2 val2;
      objectTranslator.Get(L, 2, out val2);
      val1.direction = val2;
      objectTranslator.UpdateUnityEngineRay2D(L, 1, val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
