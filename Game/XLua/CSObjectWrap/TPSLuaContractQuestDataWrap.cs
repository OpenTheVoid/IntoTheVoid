// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaContractQuestDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaContractQuestDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ContractQuestData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 3, 3);
    Utils.RegisterFunc(L, -2, "questData", new lua_CSFunction(TPSLuaContractQuestDataWrap._g_get_questData));
    Utils.RegisterFunc(L, -2, "timestamp", new lua_CSFunction(TPSLuaContractQuestDataWrap._g_get_timestamp));
    Utils.RegisterFunc(L, -2, "refreshTimes", new lua_CSFunction(TPSLuaContractQuestDataWrap._g_get_refreshTimes));
    Utils.RegisterFunc(L, -1, "questData", new lua_CSFunction(TPSLuaContractQuestDataWrap._s_set_questData));
    Utils.RegisterFunc(L, -1, "timestamp", new lua_CSFunction(TPSLuaContractQuestDataWrap._s_set_timestamp));
    Utils.RegisterFunc(L, -1, "refreshTimes", new lua_CSFunction(TPSLuaContractQuestDataWrap._s_set_refreshTimes));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaContractQuestDataWrap.__CreateInstance), 1, 0, 0);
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
        ContractQuestData o = new ContractQuestData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ContractQuestData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_questData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContractQuestData csObj = (ContractQuestData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.questData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timestamp(IntPtr L)
  {
    try
    {
      ContractQuestData csObj = (ContractQuestData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.timestamp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_refreshTimes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContractQuestData csObj = (ContractQuestData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.refreshTimes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_questData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ContractQuestData) objectTranslator.FastGetCSObj(L, 1)).questData = (List<QuestData>) objectTranslator.GetObject(L, 2, typeof (List<QuestData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timestamp(IntPtr L)
  {
    try
    {
      ((ContractQuestData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timestamp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_refreshTimes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ContractQuestData) objectTranslator.FastGetCSObj(L, 1)).refreshTimes = (List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
