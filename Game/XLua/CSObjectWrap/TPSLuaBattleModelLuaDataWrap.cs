// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaBattleModelLuaDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaBattleModelLuaDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BattleModelLuaData);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 4, 4);
    Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._m_Reset));
    Utils.RegisterFunc(L, -2, "levelType", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._g_get_levelType));
    Utils.RegisterFunc(L, -2, "timer", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._g_get_timer));
    Utils.RegisterFunc(L, -2, "emyCount", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._g_get_emyCount));
    Utils.RegisterFunc(L, -2, "isShow", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._g_get_isShow));
    Utils.RegisterFunc(L, -1, "levelType", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._s_set_levelType));
    Utils.RegisterFunc(L, -1, "timer", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._s_set_timer));
    Utils.RegisterFunc(L, -1, "emyCount", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._s_set_emyCount));
    Utils.RegisterFunc(L, -1, "isShow", new lua_CSFunction(TPSLuaBattleModelLuaDataWrap._s_set_isShow));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaBattleModelLuaDataWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new BattleModelLuaData());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.BattleModelLuaData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val;
      objectTranslator.Get(L, 1, out val);
      val.Reset();
      objectTranslator.Update(L, 1, (object) val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_levelType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val;
      objectTranslator.Get(L, 1, out val);
      objectTranslator.PushTPSDataLevelType(L, val.levelType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timer(IntPtr L)
  {
    try
    {
      BattleModelLuaData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.timer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_emyCount(IntPtr L)
  {
    try
    {
      BattleModelLuaData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, val.emyCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isShow(IntPtr L)
  {
    try
    {
      BattleModelLuaData val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, val.isShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_levelType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val1;
      objectTranslator.Get(L, 1, out val1);
      LevelType val2;
      objectTranslator.Get(L, 2, out val2);
      val1.levelType = val2;
      objectTranslator.Update(L, 1, (object) val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val;
      objectTranslator.Get(L, 1, out val);
      val.timer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_emyCount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val;
      objectTranslator.Get(L, 1, out val);
      val.emyCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isShow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData val;
      objectTranslator.Get(L, 1, out val);
      val.isShow = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      objectTranslator.Update(L, 1, (object) val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
