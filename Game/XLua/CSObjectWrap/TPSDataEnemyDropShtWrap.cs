// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnemyDropShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnemyDropShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (EnemyDropSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 37, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataEnemyDropShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "ItemDropPool3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropPool3));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropPool3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropPool3));
    Utils.RegisterFunc(L, -2, "ItemDropRate3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropRate3));
    Utils.RegisterFunc(L, -2, "ItemDropAmount3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropAmount3));
    Utils.RegisterFunc(L, -2, "WorldPoolRate3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_WorldPoolRate3));
    Utils.RegisterFunc(L, -2, "ItemDropWorldPool3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropWorldPool3));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropWorldPool3", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropWorldPool3));
    Utils.RegisterFunc(L, -2, "ItemDropPool2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropPool2));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropPool2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropPool2));
    Utils.RegisterFunc(L, -2, "ItemDropRate2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropRate2));
    Utils.RegisterFunc(L, -2, "ItemDropAmount2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropAmount2));
    Utils.RegisterFunc(L, -2, "WorldPoolRate2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_WorldPoolRate2));
    Utils.RegisterFunc(L, -2, "ItemDropWorldPool2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropWorldPool2));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropWorldPool2", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropWorldPool2));
    Utils.RegisterFunc(L, -2, "ItemDropPool1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropPool1));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropPool1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropPool1));
    Utils.RegisterFunc(L, -2, "ItemDropRate1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropRate1));
    Utils.RegisterFunc(L, -2, "ItemDropAmount1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropAmount1));
    Utils.RegisterFunc(L, -2, "WorldPoolRate1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_WorldPoolRate1));
    Utils.RegisterFunc(L, -2, "ItemDropWorldPool1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropWorldPool1));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropWorldPool1", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropWorldPool1));
    Utils.RegisterFunc(L, -2, "ItemDropPool4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropPool4));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropPool4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropPool4));
    Utils.RegisterFunc(L, -2, "ItemDropRate4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropRate4));
    Utils.RegisterFunc(L, -2, "ItemDropAmount4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropAmount4));
    Utils.RegisterFunc(L, -2, "WorldPoolRate4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_WorldPoolRate4));
    Utils.RegisterFunc(L, -2, "ItemDropWorldPool4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ItemDropWorldPool4));
    Utils.RegisterFunc(L, -2, "ModBuffItemDropWorldPool4", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffItemDropWorldPool4));
    Utils.RegisterFunc(L, -2, "RewardChestDropPool", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_RewardChestDropPool));
    Utils.RegisterFunc(L, -2, "ModBuffRewardChestDropPool", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffRewardChestDropPool));
    Utils.RegisterFunc(L, -2, "RewardChestDropRate", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_RewardChestDropRate));
    Utils.RegisterFunc(L, -2, "RewardChestDropAmount", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_RewardChestDropAmount));
    Utils.RegisterFunc(L, -2, "RewardChestWorldPoolRate", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_RewardChestWorldPoolRate));
    Utils.RegisterFunc(L, -2, "RewardChestDropWorldPool", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_RewardChestDropWorldPool));
    Utils.RegisterFunc(L, -2, "ModBuffRewardChestDropWorldPool", new lua_CSFunction(TPSDataEnemyDropShtWrap._g_get_ModBuffRewardChestDropWorldPool));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataEnemyDropShtWrap.__CreateInstance), 1, 0, 0);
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
        EnemyDropSht o = new EnemyDropSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.EnemyDropSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NAME(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropPool3(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropPool3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropPool3(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropPool3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropRate3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropRate3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropAmount3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropAmount3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WorldPoolRate3(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WorldPoolRate3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropWorldPool3(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropWorldPool3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropWorldPool3(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropWorldPool3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropPool2(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropPool2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropPool2(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropPool2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropRate2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropRate2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropAmount2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropAmount2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WorldPoolRate2(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WorldPoolRate2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropWorldPool2(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropWorldPool2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropWorldPool2(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropWorldPool2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropPool1(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropPool1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropPool1(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropPool1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropRate1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropRate1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropAmount1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropAmount1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WorldPoolRate1(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WorldPoolRate1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropWorldPool1(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropWorldPool1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropWorldPool1(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropWorldPool1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropPool4(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropPool4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropPool4(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropPool4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropRate4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropRate4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropAmount4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemDropAmount4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WorldPoolRate4(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.WorldPoolRate4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemDropWorldPool4(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemDropWorldPool4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffItemDropWorldPool4(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffItemDropWorldPool4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardChestDropPool(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RewardChestDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffRewardChestDropPool(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffRewardChestDropPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardChestDropRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RewardChestDropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardChestDropAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemyDropSht csObj = (EnemyDropSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RewardChestDropAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardChestWorldPoolRate(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RewardChestWorldPoolRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardChestDropWorldPool(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RewardChestDropWorldPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffRewardChestDropWorldPool(IntPtr L)
  {
    try
    {
      EnemyDropSht csObj = (EnemyDropSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuffRewardChestDropWorldPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
