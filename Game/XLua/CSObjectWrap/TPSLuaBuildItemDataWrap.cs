// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaBuildItemDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaBuildItemDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BuildItemData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "itemID", new lua_CSFunction(TPSLuaBuildItemDataWrap._g_get_itemID));
    Utils.RegisterFunc(L, -2, "fromPoolID", new lua_CSFunction(TPSLuaBuildItemDataWrap._g_get_fromPoolID));
    Utils.RegisterFunc(L, -1, "itemID", new lua_CSFunction(TPSLuaBuildItemDataWrap._s_set_itemID));
    Utils.RegisterFunc(L, -1, "fromPoolID", new lua_CSFunction(TPSLuaBuildItemDataWrap._s_set_fromPoolID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaBuildItemDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.PushTPSLuaBuildItemData(L, new BuildItemData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.BuildItemData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_itemID(IntPtr L)
  {
    try
    {
      BuildItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.itemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fromPoolID(IntPtr L)
  {
    try
    {
      BuildItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.fromPoolID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_itemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuildItemData val;
      objectTranslator.Get(L, 1, out val);
      val.itemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaBuildItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fromPoolID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuildItemData val;
      objectTranslator.Get(L, 1, out val);
      val.fromPoolID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaBuildItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
