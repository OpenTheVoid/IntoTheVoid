// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaAdvanceFrameColorDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaAdvanceFrameColorDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AdvanceFrameColorData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "partIndex", new lua_CSFunction(TPSLuaAdvanceFrameColorDataWrap._g_get_partIndex));
    Utils.RegisterFunc(L, -2, "itemID", new lua_CSFunction(TPSLuaAdvanceFrameColorDataWrap._g_get_itemID));
    Utils.RegisterFunc(L, -1, "partIndex", new lua_CSFunction(TPSLuaAdvanceFrameColorDataWrap._s_set_partIndex));
    Utils.RegisterFunc(L, -1, "itemID", new lua_CSFunction(TPSLuaAdvanceFrameColorDataWrap._s_set_itemID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaAdvanceFrameColorDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new AdvanceFrameColorData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.AdvanceFrameColorData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_partIndex(IntPtr L)
  {
    try
    {
      AdvanceFrameColorData v;
      ObjectTranslatorPool.Instance.Find(L).Get<AdvanceFrameColorData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.partIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_itemID(IntPtr L)
  {
    try
    {
      AdvanceFrameColorData v;
      ObjectTranslatorPool.Instance.Find(L).Get<AdvanceFrameColorData>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.itemID);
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
      AdvanceFrameColorData v;
      objectTranslator.Get<AdvanceFrameColorData>(L, 1, out v);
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
  private static int _s_set_itemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AdvanceFrameColorData v;
      objectTranslator.Get<AdvanceFrameColorData>(L, 1, out v);
      v.itemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
