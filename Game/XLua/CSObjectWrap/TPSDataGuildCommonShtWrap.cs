// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGuildCommonShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGuildCommonShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (GuildCommonSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 30, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataGuildCommonShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Type", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_Type));
    Utils.RegisterFunc(L, -2, "CreateItemID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_CreateItemID));
    Utils.RegisterFunc(L, -2, "CreateItemNum", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_CreateItemNum));
    Utils.RegisterFunc(L, -2, "ChangeItemID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_ChangeItemID));
    Utils.RegisterFunc(L, -2, "ChangeItemNum", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_ChangeItemNum));
    Utils.RegisterFunc(L, -2, "DonateCurrency", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_DonateCurrency));
    Utils.RegisterFunc(L, -2, "DonateTelLocation", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_DonateTelLocation));
    Utils.RegisterFunc(L, -2, "DonateTelRotation", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_DonateTelRotation));
    Utils.RegisterFunc(L, -2, "StorageTelLocation", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_StorageTelLocation));
    Utils.RegisterFunc(L, -2, "StorageTelRotation", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_StorageTelRotation));
    Utils.RegisterFunc(L, -2, "GuildResourceID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildResourceID));
    Utils.RegisterFunc(L, -2, "SpeedUpCost", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_SpeedUpCost));
    Utils.RegisterFunc(L, -2, "ReJoinCD", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_ReJoinCD));
    Utils.RegisterFunc(L, -2, "LeaderQuestLockID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_LeaderQuestLockID));
    Utils.RegisterFunc(L, -2, "MumberQuestLockID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_MumberQuestLockID));
    Utils.RegisterFunc(L, -2, "QuestLockTips", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_QuestLockTips));
    Utils.RegisterFunc(L, -2, "MaxSubLeaderNum", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_MaxSubLeaderNum));
    Utils.RegisterFunc(L, -2, "MaxGMNum", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_MaxGMNum));
    Utils.RegisterFunc(L, -2, "GuildMissionValue", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildMissionValue));
    Utils.RegisterFunc(L, -2, "GuildMissionBox", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildMissionBox));
    Utils.RegisterFunc(L, -2, "GuildMissionLvName", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildMissionLvName));
    Utils.RegisterFunc(L, -2, "GuildMissionLvValue", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildMissionLvValue));
    Utils.RegisterFunc(L, -2, "GuildMissionIntroID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildMissionIntroID));
    Utils.RegisterFunc(L, -2, "GuildSueDays", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildSueDays));
    Utils.RegisterFunc(L, -2, "GuildSueLast", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildSueLast));
    Utils.RegisterFunc(L, -2, "GuildActiveTime", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildActiveTime));
    Utils.RegisterFunc(L, -2, "GuildCurrencyLimit", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildCurrencyLimit));
    Utils.RegisterFunc(L, -2, "GuildResearchLockID", new lua_CSFunction(TPSDataGuildCommonShtWrap._g_get_GuildResearchLockID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataGuildCommonShtWrap.__CreateInstance), 1, 0, 0);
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
        GuildCommonSht o = new GuildCommonSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.GuildCommonSht constructor!");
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
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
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
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataGObjectType(L, csObj.Type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CreateItemID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CreateItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CreateItemNum(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CreateItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChangeItemID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChangeItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChangeItemNum(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChangeItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DonateCurrency(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DonateCurrency);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DonateTelLocation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DonateTelLocation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DonateTelRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DonateTelRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StorageTelLocation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StorageTelLocation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StorageTelRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StorageTelRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildResourceID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GuildResourceID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpeedUpCost(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpeedUpCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReJoinCD(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReJoinCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LeaderQuestLockID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LeaderQuestLockID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MumberQuestLockID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MumberQuestLockID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestLockTips(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.QuestLockTips);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxSubLeaderNum(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxSubLeaderNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxGMNum(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxGMNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildMissionValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GuildMissionValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildMissionBox(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GuildMissionBox);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildMissionLvName(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GuildMissionLvName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildMissionLvValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GuildCommonSht csObj = (GuildCommonSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GuildMissionLvValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildMissionIntroID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildMissionIntroID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildSueDays(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildSueDays);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildSueLast(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildSueLast);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildActiveTime(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildActiveTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildCurrencyLimit(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildCurrencyLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildResearchLockID(IntPtr L)
  {
    try
    {
      GuildCommonSht csObj = (GuildCommonSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildResearchLockID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
