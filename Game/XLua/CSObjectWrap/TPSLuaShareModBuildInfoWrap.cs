// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaShareModBuildInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaShareModBuildInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShareModBuildInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 9, 9);
    Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_id));
    Utils.RegisterFunc(L, -2, "linkID", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_linkID));
    Utils.RegisterFunc(L, -2, "Rank", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_Rank));
    Utils.RegisterFunc(L, -2, "LinkRank", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_LinkRank));
    Utils.RegisterFunc(L, -2, "PolarizationCount", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_PolarizationCount));
    Utils.RegisterFunc(L, -2, "PolarityInfo", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_PolarityInfo));
    Utils.RegisterFunc(L, -2, "Mods", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_Mods));
    Utils.RegisterFunc(L, -2, "LinkMods", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_LinkMods));
    Utils.RegisterFunc(L, -2, "displayText", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._g_get_displayText));
    Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_id));
    Utils.RegisterFunc(L, -1, "linkID", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_linkID));
    Utils.RegisterFunc(L, -1, "Rank", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_Rank));
    Utils.RegisterFunc(L, -1, "LinkRank", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_LinkRank));
    Utils.RegisterFunc(L, -1, "PolarizationCount", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_PolarizationCount));
    Utils.RegisterFunc(L, -1, "PolarityInfo", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_PolarityInfo));
    Utils.RegisterFunc(L, -1, "Mods", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_Mods));
    Utils.RegisterFunc(L, -1, "LinkMods", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_LinkMods));
    Utils.RegisterFunc(L, -1, "displayText", new lua_CSFunction(TPSLuaShareModBuildInfoWrap._s_set_displayText));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaShareModBuildInfoWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new ShareModBuildInfo());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ShareModBuildInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_id(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_linkID(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.linkID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rank(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.Rank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkRank(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.LinkRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PolarizationCount(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.PolarizationCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PolarityInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.PolarityInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Mods(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.Mods);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkMods(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.LinkMods);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_displayText(IntPtr L)
  {
    try
    {
      ShareModBuildInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareModBuildInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushstring(L, v.displayText);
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
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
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
  private static int _s_set_linkID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.linkID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Rank(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.Rank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LinkRank(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.LinkRank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PolarizationCount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.PolarizationCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PolarityInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.PolarityInfo = (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Mods(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.Mods = (Dictionary<int, ShareModInfo>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ShareModInfo>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LinkMods(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.LinkMods = (Dictionary<int, ShareModInfo>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ShareModInfo>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_displayText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo v;
      objectTranslator.Get<ShareModBuildInfo>(L, 1, out v);
      v.displayText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
