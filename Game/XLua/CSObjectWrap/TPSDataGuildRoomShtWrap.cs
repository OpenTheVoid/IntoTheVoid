// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGuildRoomShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGuildRoomShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GuildRoomSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 36, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataGuildRoomShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Memo", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Memo));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "GuildRoomType", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_GuildRoomType));
    Utils.RegisterFunc(L, -2, "RepairTime", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_RepairTime));
    Utils.RegisterFunc(L, -2, "RepairCostItemID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_RepairCostItemID));
    Utils.RegisterFunc(L, -2, "RepairCostItemNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_RepairCostItemNum));
    Utils.RegisterFunc(L, -2, "RSpeedUpDiamondNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_RSpeedUpDiamondNum));
    Utils.RegisterFunc(L, -2, "RepairLimit", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_RepairLimit));
    Utils.RegisterFunc(L, -2, "Upgrade2CostItemID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade2CostItemID));
    Utils.RegisterFunc(L, -2, "Upgrade2CostItemNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade2CostItemNum));
    Utils.RegisterFunc(L, -2, "U2SpeedUpDiamondNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_U2SpeedUpDiamondNum));
    Utils.RegisterFunc(L, -2, "UpgradeLimit2", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeLimit2));
    Utils.RegisterFunc(L, -2, "UpgradeTime2", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeTime2));
    Utils.RegisterFunc(L, -2, "Upgrade3CostItemID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade3CostItemID));
    Utils.RegisterFunc(L, -2, "Upgrade3CostItemNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade3CostItemNum));
    Utils.RegisterFunc(L, -2, "U3SpeedUpDiamondNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_U3SpeedUpDiamondNum));
    Utils.RegisterFunc(L, -2, "UpgradeLimit3", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeLimit3));
    Utils.RegisterFunc(L, -2, "UpgradeTime3", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeTime3));
    Utils.RegisterFunc(L, -2, "Upgrade4CostItemID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade4CostItemID));
    Utils.RegisterFunc(L, -2, "Upgrade4CostItemNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade4CostItemNum));
    Utils.RegisterFunc(L, -2, "U4SpeedUpDiamondNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_U4SpeedUpDiamondNum));
    Utils.RegisterFunc(L, -2, "UpgradeLimit4", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeLimit4));
    Utils.RegisterFunc(L, -2, "UpgradeTime4", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeTime4));
    Utils.RegisterFunc(L, -2, "Upgrade5CostItemID", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade5CostItemID));
    Utils.RegisterFunc(L, -2, "Upgrade5CostItemNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_Upgrade5CostItemNum));
    Utils.RegisterFunc(L, -2, "U5SpeedUpDiamondNum", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_U5SpeedUpDiamondNum));
    Utils.RegisterFunc(L, -2, "UpgradeLimit5", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeLimit5));
    Utils.RegisterFunc(L, -2, "UpgradeTime5", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_UpgradeTime5));
    Utils.RegisterFunc(L, -2, "EnergyState", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_EnergyState));
    Utils.RegisterFunc(L, -2, "CostEnergy", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_CostEnergy));
    Utils.RegisterFunc(L, -2, "GenerateEnergy", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_GenerateEnergy));
    Utils.RegisterFunc(L, -2, "MaxLevel", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_MaxLevel));
    Utils.RegisterFunc(L, -2, "MaxLevelDeleteState", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_MaxLevelDeleteState));
    Utils.RegisterFunc(L, -2, "ContentGroup", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_ContentGroup));
    Utils.RegisterFunc(L, -2, "IntereactorState", new lua_CSFunction(TPSDataGuildRoomShtWrap._g_get_IntereactorState));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataGuildRoomShtWrap.__CreateInstance), 1, 0, 0);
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
        GuildRoomSht o = new GuildRoomSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.GuildRoomSht constructor!");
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
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Memo(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Memo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildRoomType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataGuildRoomType(L, csObj.GuildRoomType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RepairTime(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RepairTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RepairCostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RepairCostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RepairCostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RepairCostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RSpeedUpDiamondNum(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RSpeedUpDiamondNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RepairLimit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RepairLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade2CostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade2CostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade2CostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade2CostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_U2SpeedUpDiamondNum(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.U2SpeedUpDiamondNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeLimit2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeLimit2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeTime2(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpgradeTime2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade3CostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade3CostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade3CostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade3CostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_U3SpeedUpDiamondNum(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.U3SpeedUpDiamondNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeLimit3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeLimit3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeTime3(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpgradeTime3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade4CostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade4CostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade4CostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade4CostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_U4SpeedUpDiamondNum(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.U4SpeedUpDiamondNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeLimit4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeLimit4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeTime4(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpgradeTime4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade5CostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade5CostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Upgrade5CostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Upgrade5CostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_U5SpeedUpDiamondNum(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.U5SpeedUpDiamondNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeLimit5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpgradeLimit5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpgradeTime5(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpgradeTime5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyState(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnergyState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CostEnergy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CostEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GenerateEnergy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GenerateEnergy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxLevel(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxLevelDeleteState(IntPtr L)
  {
    try
    {
      GuildRoomSht csObj = (GuildRoomSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.MaxLevelDeleteState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ContentGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ContentGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntereactorState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildRoomSht csObj = (GuildRoomSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.IntereactorState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
