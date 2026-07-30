// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaShareAccessoryItemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaShareAccessoryItemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShareAccessoryItem);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 3, 3);
    Utils.RegisterFunc(L, -2, "slot", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._g_get_slot));
    Utils.RegisterFunc(L, -2, "GreatColor", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._g_get_GreatColor));
    Utils.RegisterFunc(L, -2, "CurrentColor", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._g_get_CurrentColor));
    Utils.RegisterFunc(L, -1, "slot", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._s_set_slot));
    Utils.RegisterFunc(L, -1, "GreatColor", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._s_set_GreatColor));
    Utils.RegisterFunc(L, -1, "CurrentColor", new lua_CSFunction(TPSLuaShareAccessoryItemWrap._s_set_CurrentColor));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaShareAccessoryItemWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new ShareAccessoryItem());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ShareAccessoryItem constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_slot(IntPtr L)
  {
    try
    {
      ShareAccessoryItem v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareAccessoryItem>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.slot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GreatColor(IntPtr L)
  {
    try
    {
      ShareAccessoryItem v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareAccessoryItem>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.GreatColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentColor(IntPtr L)
  {
    try
    {
      ShareAccessoryItem v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareAccessoryItem>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushstring(L, v.CurrentColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_slot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareAccessoryItem v;
      objectTranslator.Get<ShareAccessoryItem>(L, 1, out v);
      v.slot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GreatColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareAccessoryItem v;
      objectTranslator.Get<ShareAccessoryItem>(L, 1, out v);
      v.GreatColor = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareAccessoryItem v;
      objectTranslator.Get<ShareAccessoryItem>(L, 1, out v);
      v.CurrentColor = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
