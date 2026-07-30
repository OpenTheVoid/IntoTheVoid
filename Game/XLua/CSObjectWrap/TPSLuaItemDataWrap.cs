// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaItemDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaItemDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ItemData);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 34, 34);
    Utils.RegisterFunc(L, -3, "CopyData", new lua_CSFunction(TPSLuaItemDataWrap._m_CopyData));
    Utils.RegisterFunc(L, -3, "GetNetWorkAccessory", new lua_CSFunction(TPSLuaItemDataWrap._m_GetNetWorkAccessory));
    Utils.RegisterFunc(L, -2, "SeqID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_SeqID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "PreinstallID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_PreinstallID));
    Utils.RegisterFunc(L, -2, "LevelLv", new lua_CSFunction(TPSLuaItemDataWrap._g_get_LevelLv));
    Utils.RegisterFunc(L, -2, "Exp", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Exp));
    Utils.RegisterFunc(L, -2, "Rank", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Rank));
    Utils.RegisterFunc(L, -2, "ModBuffID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_ModBuffID));
    Utils.RegisterFunc(L, -2, "ActiveGroupID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_ActiveGroupID));
    Utils.RegisterFunc(L, -2, "LoadModInfoGroup", new lua_CSFunction(TPSLuaItemDataWrap._g_get_LoadModInfoGroup));
    Utils.RegisterFunc(L, -2, "Accessory", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Accessory));
    Utils.RegisterFunc(L, -2, "CurrentAttributes", new lua_CSFunction(TPSLuaItemDataWrap._g_get_CurrentAttributes));
    Utils.RegisterFunc(L, -2, "SlotByAttachment", new lua_CSFunction(TPSLuaItemDataWrap._g_get_SlotByAttachment));
    Utils.RegisterFunc(L, -2, "Amount", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Amount));
    Utils.RegisterFunc(L, -2, "Lock", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Lock));
    Utils.RegisterFunc(L, -2, "Electricity", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Electricity));
    Utils.RegisterFunc(L, -2, "ModSlot", new lua_CSFunction(TPSLuaItemDataWrap._g_get_ModSlot));
    Utils.RegisterFunc(L, -2, "GainTimeStamp", new lua_CSFunction(TPSLuaItemDataWrap._g_get_GainTimeStamp));
    Utils.RegisterFunc(L, -2, "WeaponSeqID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_WeaponSeqID));
    Utils.RegisterFunc(L, -2, "RivenPolarity", new lua_CSFunction(TPSLuaItemDataWrap._g_get_RivenPolarity));
    Utils.RegisterFunc(L, -2, "CurrentSkin", new lua_CSFunction(TPSLuaItemDataWrap._g_get_CurrentSkin));
    Utils.RegisterFunc(L, -2, "WellIndex", new lua_CSFunction(TPSLuaItemDataWrap._g_get_WellIndex));
    Utils.RegisterFunc(L, -2, "IsNetworkedPlayer", new lua_CSFunction(TPSLuaItemDataWrap._g_get_IsNetworkedPlayer));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(TPSLuaItemDataWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "NetworkedPlayerWeaponId", new lua_CSFunction(TPSLuaItemDataWrap._g_get_NetworkedPlayerWeaponId));
    Utils.RegisterFunc(L, -2, "NetworkedColors", new lua_CSFunction(TPSLuaItemDataWrap._g_get_NetworkedColors));
    Utils.RegisterFunc(L, -2, "NetworkedServantColors", new lua_CSFunction(TPSLuaItemDataWrap._g_get_NetworkedServantColors));
    Utils.RegisterFunc(L, -2, "NetworkedAccessory", new lua_CSFunction(TPSLuaItemDataWrap._g_get_NetworkedAccessory));
    Utils.RegisterFunc(L, -2, "PlayerName", new lua_CSFunction(TPSLuaItemDataWrap._g_get_PlayerName));
    Utils.RegisterFunc(L, -2, "GuildName", new lua_CSFunction(TPSLuaItemDataWrap._g_get_GuildName));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSLuaItemDataWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "IconFrame", new lua_CSFunction(TPSLuaItemDataWrap._g_get_IconFrame));
    Utils.RegisterFunc(L, -2, "RRLevel", new lua_CSFunction(TPSLuaItemDataWrap._g_get_RRLevel));
    Utils.RegisterFunc(L, -2, "MRLevel", new lua_CSFunction(TPSLuaItemDataWrap._g_get_MRLevel));
    Utils.RegisterFunc(L, -2, "TitleID", new lua_CSFunction(TPSLuaItemDataWrap._g_get_TitleID));
    Utils.RegisterFunc(L, -1, "SeqID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_SeqID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "PreinstallID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_PreinstallID));
    Utils.RegisterFunc(L, -1, "LevelLv", new lua_CSFunction(TPSLuaItemDataWrap._s_set_LevelLv));
    Utils.RegisterFunc(L, -1, "Exp", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Exp));
    Utils.RegisterFunc(L, -1, "Rank", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Rank));
    Utils.RegisterFunc(L, -1, "ModBuffID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_ModBuffID));
    Utils.RegisterFunc(L, -1, "ActiveGroupID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_ActiveGroupID));
    Utils.RegisterFunc(L, -1, "LoadModInfoGroup", new lua_CSFunction(TPSLuaItemDataWrap._s_set_LoadModInfoGroup));
    Utils.RegisterFunc(L, -1, "Accessory", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Accessory));
    Utils.RegisterFunc(L, -1, "CurrentAttributes", new lua_CSFunction(TPSLuaItemDataWrap._s_set_CurrentAttributes));
    Utils.RegisterFunc(L, -1, "SlotByAttachment", new lua_CSFunction(TPSLuaItemDataWrap._s_set_SlotByAttachment));
    Utils.RegisterFunc(L, -1, "Amount", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Amount));
    Utils.RegisterFunc(L, -1, "Lock", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Lock));
    Utils.RegisterFunc(L, -1, "Electricity", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Electricity));
    Utils.RegisterFunc(L, -1, "ModSlot", new lua_CSFunction(TPSLuaItemDataWrap._s_set_ModSlot));
    Utils.RegisterFunc(L, -1, "GainTimeStamp", new lua_CSFunction(TPSLuaItemDataWrap._s_set_GainTimeStamp));
    Utils.RegisterFunc(L, -1, "WeaponSeqID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_WeaponSeqID));
    Utils.RegisterFunc(L, -1, "RivenPolarity", new lua_CSFunction(TPSLuaItemDataWrap._s_set_RivenPolarity));
    Utils.RegisterFunc(L, -1, "CurrentSkin", new lua_CSFunction(TPSLuaItemDataWrap._s_set_CurrentSkin));
    Utils.RegisterFunc(L, -1, "WellIndex", new lua_CSFunction(TPSLuaItemDataWrap._s_set_WellIndex));
    Utils.RegisterFunc(L, -1, "IsNetworkedPlayer", new lua_CSFunction(TPSLuaItemDataWrap._s_set_IsNetworkedPlayer));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(TPSLuaItemDataWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "NetworkedPlayerWeaponId", new lua_CSFunction(TPSLuaItemDataWrap._s_set_NetworkedPlayerWeaponId));
    Utils.RegisterFunc(L, -1, "NetworkedColors", new lua_CSFunction(TPSLuaItemDataWrap._s_set_NetworkedColors));
    Utils.RegisterFunc(L, -1, "NetworkedServantColors", new lua_CSFunction(TPSLuaItemDataWrap._s_set_NetworkedServantColors));
    Utils.RegisterFunc(L, -1, "NetworkedAccessory", new lua_CSFunction(TPSLuaItemDataWrap._s_set_NetworkedAccessory));
    Utils.RegisterFunc(L, -1, "PlayerName", new lua_CSFunction(TPSLuaItemDataWrap._s_set_PlayerName));
    Utils.RegisterFunc(L, -1, "GuildName", new lua_CSFunction(TPSLuaItemDataWrap._s_set_GuildName));
    Utils.RegisterFunc(L, -1, "Icon", new lua_CSFunction(TPSLuaItemDataWrap._s_set_Icon));
    Utils.RegisterFunc(L, -1, "IconFrame", new lua_CSFunction(TPSLuaItemDataWrap._s_set_IconFrame));
    Utils.RegisterFunc(L, -1, "RRLevel", new lua_CSFunction(TPSLuaItemDataWrap._s_set_RRLevel));
    Utils.RegisterFunc(L, -1, "MRLevel", new lua_CSFunction(TPSLuaItemDataWrap._s_set_MRLevel));
    Utils.RegisterFunc(L, -1, "TitleID", new lua_CSFunction(TPSLuaItemDataWrap._s_set_TitleID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaItemDataWrap.__CreateInstance), 1, 0, 0);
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
        ItemData o = new ItemData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ItemData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CopyData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).CopyData((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNetWorkAccessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      CommonAccessoryType val;
      objectTranslator.Get(L, 2, out val);
      NetworkAccessoryData netWorkAccessory = csObj.GetNetWorkAccessory(val);
      objectTranslator.Push(L, (object) netWorkAccessory);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SeqID(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeqID);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PreinstallID);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelLv);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Exp);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuffID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.ModBuffID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActiveGroupID(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ActiveGroupID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LoadModInfoGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LoadModInfoGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Accessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Accessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CurrentAttributes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SlotByAttachment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SlotByAttachment);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Amount);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Lock);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Electricity);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModSlot);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GainTimeStamp);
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
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponSeqID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenPolarity(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenPolarity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentSkin(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CurrentSkin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WellIndex(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WellIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsNetworkedPlayer(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsNetworkedPlayer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedId(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedPlayerWeaponId(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedPlayerWeaponId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedColors(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NetworkedColors);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedServantColors(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NetworkedServantColors);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedAccessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData csObj = (ItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NetworkedAccessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerName(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PlayerName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildName(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GuildName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IconFrame(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.IconFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RRLevel(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RRLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MRLevel(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MRLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TitleID(IntPtr L)
  {
    try
    {
      ItemData csObj = (ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TitleID);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PreinstallID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Exp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rank = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModBuffID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).ModBuffID = (IList<int>) objectTranslator.GetObject(L, 2, typeof (IList<int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ActiveGroupID(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActiveGroupID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LoadModInfoGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).LoadModInfoGroup = (Dictionary<int, ModGroupData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ModGroupData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Accessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).Accessory = (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).CurrentAttributes = (List<RivenAttribute>) objectTranslator.GetObject(L, 2, typeof (List<RivenAttribute>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SlotByAttachment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).SlotByAttachment = (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>));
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Amount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Lock = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Electricity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModSlot = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GainTimeStamp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WeaponSeqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RivenPolarity(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RivenPolarity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CurrentSkin(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CurrentSkin = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_WellIndex(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WellIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsNetworkedPlayer(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNetworkedPlayer = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedId(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedPlayerWeaponId(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedPlayerWeaponId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedColors(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).NetworkedColors = (Dictionary<int, string>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, string>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedServantColors(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).NetworkedServantColors = (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedAccessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).NetworkedAccessory = (Dictionary<CommonAccessoryType, NetworkAccessoryData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<CommonAccessoryType, NetworkAccessoryData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PlayerName(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_GuildName(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GuildName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Icon(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Icon = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IconFrame(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IconFrame = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RRLevel(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MRLevel(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MRLevel = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TitleID(IntPtr L)
  {
    try
    {
      ((ItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TitleID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
