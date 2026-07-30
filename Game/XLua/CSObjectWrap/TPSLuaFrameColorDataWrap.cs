// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameColorDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameColorDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (FrameColorData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 3, 3);
    Utils.RegisterFunc(L, -2, "partIndex", new lua_CSFunction(TPSLuaFrameColorDataWrap._g_get_partIndex));
    Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(TPSLuaFrameColorDataWrap._g_get_color));
    Utils.RegisterFunc(L, -2, "greatColor", new lua_CSFunction(TPSLuaFrameColorDataWrap._g_get_greatColor));
    Utils.RegisterFunc(L, -1, "partIndex", new lua_CSFunction(TPSLuaFrameColorDataWrap._s_set_partIndex));
    Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(TPSLuaFrameColorDataWrap._s_set_color));
    Utils.RegisterFunc(L, -1, "greatColor", new lua_CSFunction(TPSLuaFrameColorDataWrap._s_set_greatColor));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameColorDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new FrameColorData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.FrameColorData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_partIndex(IntPtr L)
  {
    try
    {
      FrameColorData v;
      ObjectTranslatorPool.Instance.Find(L).Get<FrameColorData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.partIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameColorData v;
      objectTranslator.Get<FrameColorData>(L, 1, out v);
      objectTranslator.PushUnityEngineColor(L, v.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_greatColor(IntPtr L)
  {
    try
    {
      FrameColorData v;
      ObjectTranslatorPool.Instance.Find(L).Get<FrameColorData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.greatColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_partIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameColorData v;
      objectTranslator.Get<FrameColorData>(L, 1, out v);
      v.partIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameColorData v;
      objectTranslator.Get<FrameColorData>(L, 1, out v);
      Color val;
      objectTranslator.Get(L, 2, out val);
      v.color = val;
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_greatColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameColorData v;
      objectTranslator.Get<FrameColorData>(L, 1, out v);
      v.greatColor = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
