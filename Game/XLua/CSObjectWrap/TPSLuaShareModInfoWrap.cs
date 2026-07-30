// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaShareModInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaShareModInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShareModInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 5, 5);
    Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(TPSLuaShareModInfoWrap._g_get_id));
    Utils.RegisterFunc(L, -2, "LevelLv", new lua_CSFunction(TPSLuaShareModInfoWrap._g_get_LevelLv));
    Utils.RegisterFunc(L, -2, "CurrentAttributes", new lua_CSFunction(TPSLuaShareModInfoWrap._g_get_CurrentAttributes));
    Utils.RegisterFunc(L, -2, "Polarity", new lua_CSFunction(TPSLuaShareModInfoWrap._g_get_Polarity));
    Utils.RegisterFunc(L, -2, "RivenType", new lua_CSFunction(TPSLuaShareModInfoWrap._g_get_RivenType));
    Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(TPSLuaShareModInfoWrap._s_set_id));
    Utils.RegisterFunc(L, -1, "LevelLv", new lua_CSFunction(TPSLuaShareModInfoWrap._s_set_LevelLv));
    Utils.RegisterFunc(L, -1, "CurrentAttributes", new lua_CSFunction(TPSLuaShareModInfoWrap._s_set_CurrentAttributes));
    Utils.RegisterFunc(L, -1, "Polarity", new lua_CSFunction(TPSLuaShareModInfoWrap._s_set_Polarity));
    Utils.RegisterFunc(L, -1, "RivenType", new lua_CSFunction(TPSLuaShareModInfoWrap._s_set_RivenType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaShareModInfoWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new ShareModInfo());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ShareModInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_id(IntPtr L)
  {
    try
    {
      ShareModInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelLv(IntPtr L)
  {
    try
    {
      ShareModInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.LevelLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.CurrentAttributes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Polarity(IntPtr L)
  {
    try
    {
      ShareModInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Polarity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenType(IntPtr L)
  {
    try
    {
      ShareModInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.RivenType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_id(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      v.id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LevelLv(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      v.LevelLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      v.CurrentAttributes = (Dictionary<int, float>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, float>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Polarity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      v.Polarity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RivenType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModInfo v;
      objectTranslator.Get<ShareModInfo>(L, 1, out v);
      v.RivenType = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
