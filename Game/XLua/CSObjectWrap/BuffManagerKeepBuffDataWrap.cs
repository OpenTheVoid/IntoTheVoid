// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.BuffManagerKeepBuffDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class BuffManagerKeepBuffDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BuffManager.KeepBuffData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "buffID", new lua_CSFunction(BuffManagerKeepBuffDataWrap._g_get_buffID));
    Utils.RegisterFunc(L, -2, "buffLayer", new lua_CSFunction(BuffManagerKeepBuffDataWrap._g_get_buffLayer));
    Utils.RegisterFunc(L, -1, "buffID", new lua_CSFunction(BuffManagerKeepBuffDataWrap._s_set_buffID));
    Utils.RegisterFunc(L, -1, "buffLayer", new lua_CSFunction(BuffManagerKeepBuffDataWrap._s_set_buffLayer));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(BuffManagerKeepBuffDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new BuffManager.KeepBuffData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BuffManager.KeepBuffData constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffID(IntPtr L)
  {
    try
    {
      BuffManager.KeepBuffData v;
      ObjectTranslatorPool.Instance.Find(L).Get<BuffManager.KeepBuffData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.buffID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffLayer(IntPtr L)
  {
    try
    {
      BuffManager.KeepBuffData v;
      ObjectTranslatorPool.Instance.Find(L).Get<BuffManager.KeepBuffData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.buffLayer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffManager.KeepBuffData v;
      objectTranslator.Get<BuffManager.KeepBuffData>(L, 1, out v);
      v.buffID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffLayer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffManager.KeepBuffData v;
      objectTranslator.Get<BuffManager.KeepBuffData>(L, 1, out v);
      v.buffLayer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
