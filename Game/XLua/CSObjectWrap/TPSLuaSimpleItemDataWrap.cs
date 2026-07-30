// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaSimpleItemDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaSimpleItemDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SimpleItemData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 12, 12);
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "PreinstallID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_PreinstallID));
    Utils.RegisterFunc(L, -2, "LevelLv", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_LevelLv));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "Rank", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_Rank));
    Utils.RegisterFunc(L, -2, "Amount", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_Amount));
    Utils.RegisterFunc(L, -2, "Lock", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_Lock));
    Utils.RegisterFunc(L, -2, "Electricity", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_Electricity));
    Utils.RegisterFunc(L, -2, "ModSlot", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_ModSlot));
    Utils.RegisterFunc(L, -2, "GainTimeStamp", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_GainTimeStamp));
    Utils.RegisterFunc(L, -2, "WeaponSeqID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._g_get_WeaponSeqID));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "PreinstallID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_PreinstallID));
    Utils.RegisterFunc(L, -1, "LevelLv", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_LevelLv));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "Rank", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_Rank));
    Utils.RegisterFunc(L, -1, "Amount", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_Amount));
    Utils.RegisterFunc(L, -1, "Lock", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_Lock));
    Utils.RegisterFunc(L, -1, "Electricity", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_Electricity));
    Utils.RegisterFunc(L, -1, "ModSlot", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_ModSlot));
    Utils.RegisterFunc(L, -1, "GainTimeStamp", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_GainTimeStamp));
    Utils.RegisterFunc(L, -1, "WeaponSeqID", new lua_CSFunction(TPSLuaSimpleItemDataWrap._s_set_WeaponSeqID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaSimpleItemDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.PushTPSLuaSimpleItemData(L, new SimpleItemData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.SimpleItemData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SeqID(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.SeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemID(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PreinstallID(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.PreinstallID);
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
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.LevelLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Exp(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.Exp);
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
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.Rank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Amount(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Lock(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.Lock);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Electricity(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.Electricity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModSlot(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.ModSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GainTimeStamp(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.GainTimeStamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponSeqID(IntPtr L)
  {
    try
    {
      SimpleItemData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.WeaponSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SeqID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PreinstallID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.PreinstallID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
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
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.LevelLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Exp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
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
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.Rank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Amount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.Amount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Lock(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.Lock = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Electricity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.Electricity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModSlot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.ModSlot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GainTimeStamp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.GainTimeStamp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WeaponSeqID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SimpleItemData val;
      objectTranslator.Get(L, 1, out val);
      val.WeaponSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.UpdateTPSLuaSimpleItemData(L, 1, val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
