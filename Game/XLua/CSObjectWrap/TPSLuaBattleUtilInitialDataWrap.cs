// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaBattleUtilInitialDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaBattleUtilInitialDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BattleUtilInitialData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 2, 2);
    Utils.RegisterFunc(L, -2, "m_buffs", new lua_CSFunction(TPSLuaBattleUtilInitialDataWrap._g_get_m_buffs));
    Utils.RegisterFunc(L, -2, "m_beUnit", new lua_CSFunction(TPSLuaBattleUtilInitialDataWrap._g_get_m_beUnit));
    Utils.RegisterFunc(L, -1, "m_buffs", new lua_CSFunction(TPSLuaBattleUtilInitialDataWrap._s_set_m_buffs));
    Utils.RegisterFunc(L, -1, "m_beUnit", new lua_CSFunction(TPSLuaBattleUtilInitialDataWrap._s_set_m_beUnit));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaBattleUtilInitialDataWrap.__CreateInstance), 1, 0, 0);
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
        BattleUtilInitialData o = new BattleUtilInitialData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<BeUnit>(L, 2) && objectTranslator.Assignable<List<BuffDataUtil>>(L, 3))
      {
        BattleUtilInitialData o = new BattleUtilInitialData((BeUnit) objectTranslator.GetObject(L, 2, typeof (BeUnit)), (List<BuffDataUtil>) objectTranslator.GetObject(L, 3, typeof (List<BuffDataUtil>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<BeUnit>(L, 2))
        {
          BattleUtilInitialData o = new BattleUtilInitialData((BeUnit) objectTranslator.GetObject(L, 2, typeof (BeUnit)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.BattleUtilInitialData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_buffs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleUtilInitialData csObj = (BattleUtilInitialData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_buffs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_beUnit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleUtilInitialData csObj = (BattleUtilInitialData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_beUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_buffs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BattleUtilInitialData) objectTranslator.FastGetCSObj(L, 1)).m_buffs = (List<BuffDataUtil>) objectTranslator.GetObject(L, 2, typeof (List<BuffDataUtil>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_beUnit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BattleUtilInitialData) objectTranslator.FastGetCSObj(L, 1)).m_beUnit = (BeUnit) objectTranslator.GetObject(L, 2, typeof (BeUnit));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
