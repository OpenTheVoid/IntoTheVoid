// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IUnitAttrStrategyInterface);
    Utils.BeginObjectRegister(type, L, translator, 0, 16 /*0x10*/, 0, 0);
    Utils.RegisterFunc(L, -3, "GetUnitFinalOutAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitFinalOutAttr));
    Utils.RegisterFunc(L, -3, "GetUnitSkinPrefab", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitSkinPrefab));
    Utils.RegisterFunc(L, -3, "GetUnitFrameData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitFrameData));
    Utils.RegisterFunc(L, -3, "GetUnitModInfos", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitModInfos));
    Utils.RegisterFunc(L, -3, "GetUnitWeaponData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitWeaponData));
    Utils.RegisterFunc(L, -3, "GetUnitElementFlagAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitElementFlagAttr));
    Utils.RegisterFunc(L, -3, "GetUnitSingleElementFlagAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitSingleElementFlagAttr));
    Utils.RegisterFunc(L, -3, "GetUnitBaseAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitBaseAttr));
    Utils.RegisterFunc(L, -3, "GetFrameWithWeaponData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetFrameWithWeaponData));
    Utils.RegisterFunc(L, -3, "GetWeaponMod", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetWeaponMod));
    Utils.RegisterFunc(L, -3, "GetFrameMod", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetFrameMod));
    Utils.RegisterFunc(L, -3, "GetBattleModBuffs", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetBattleModBuffs));
    Utils.RegisterFunc(L, -3, "GetWeaponRivenAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetWeaponRivenAttr));
    Utils.RegisterFunc(L, -3, "GetFrameRivenAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetFrameRivenAttr));
    Utils.RegisterFunc(L, -3, "GetUnitAccessoryData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetUnitAccessoryData));
    Utils.RegisterFunc(L, -3, "GetCommonAccSht", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap._m_GetCommonAccSht));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeAttributesIUnitAttrStrategyInterfaceWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.RunTime.Attributes.IUnitAttrStrategyInterface does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFinalOutAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      AttributeType val;
      objectTranslator.Get(L, 3, out val);
      float unitFinalOutAttr = csObj.GetUnitFinalOutAttr(frameData, val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitFinalOutAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitSkinPrefab(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht unitSkinPrefab = ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetUnitSkinPrefab((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)));
      objectTranslator.Push(L, (object) unitSkinPrefab);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFrameData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int frameShtID;
      int frameItemID;
      int frameRank;
      int frameExp;
      bool unitFrameData = ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetUnitFrameData((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), out frameShtID, out frameItemID, out frameRank, out frameExp);
      XLua.LuaDLL.Lua.lua_pushboolean(L, unitFrameData);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameShtID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameItemID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameRank);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameExp);
      return 5;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitModInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, Dictionary<Type, float>> modValDic;
      bool unitModInfos = ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetUnitModInfos((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData)), out modValDic);
      XLua.LuaDLL.Lua.lua_pushboolean(L, unitModInfos);
      objectTranslator.Push(L, (object) modValDic);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitWeaponData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int weaponID;
      int weaponSeqID;
      int weaponItemID;
      int weaponExp;
      int weaponRank;
      ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetUnitWeaponData((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), out weaponID, out weaponSeqID, out weaponItemID, out weaponExp, out weaponRank);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponSeqID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponItemID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponExp);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponRank);
      return 5;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitElementFlagAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
      Dictionary<int, float> elementAttrDict = (Dictionary<int, float>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, float>));
      bool unitElementFlagAttr = csObj.GetUnitElementFlagAttr(frameData, weaponData, ref elementAttrDict);
      XLua.LuaDLL.Lua.lua_pushboolean(L, unitElementFlagAttr);
      objectTranslator.Push(L, (object) elementAttrDict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitSingleElementFlagAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      float finalNum;
      bool singleElementFlagAttr = ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetUnitSingleElementFlagAttr((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData)), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), out finalNum);
      XLua.LuaDLL.Lua.lua_pushboolean(L, singleElementFlagAttr);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalNum);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitBaseAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      AttributeType val;
      objectTranslator.Get(L, 3, out val);
      float unitBaseAttr = csObj.GetUnitBaseAttr(frameData, val);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitBaseAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFrameWithWeaponData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int frameID;
      int weaponID;
      ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetFrameWithWeaponData((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData)), out frameID, out weaponID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponID);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponMod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetWeaponMod((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), (List<Tuple<ModSht, int>>) objectTranslator.GetObject(L, 3, typeof (List<Tuple<ModSht, int>>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFrameMod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetFrameMod((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), (List<Tuple<ModSht, int>>) objectTranslator.GetObject(L, 3, typeof (List<Tuple<ModSht, int>>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBattleModBuffs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, int> modLvDict;
      Dictionary<int, int> battleModBuffs = ((IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1)).GetBattleModBuffs((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), out modLvDict);
      objectTranslator.Push(L, (object) battleModBuffs);
      objectTranslator.Push(L, (object) modLvDict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponRivenAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      Dictionary<int, (Type, float)> resultDict = (Dictionary<int, (Type, float)>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, (Type, float)>));
      bool weaponRivenAttr = csObj.GetWeaponRivenAttr(weaponData, ref resultDict);
      XLua.LuaDLL.Lua.lua_pushboolean(L, weaponRivenAttr);
      objectTranslator.Push(L, (object) resultDict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFrameRivenAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      Dictionary<int, (Type, float)> resultDict = (Dictionary<int, (Type, float)>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, (Type, float)>));
      bool frameRivenAttr = csObj.GetFrameRivenAttr(frameData, ref resultDict);
      XLua.LuaDLL.Lua.lua_pushboolean(L, frameRivenAttr);
      objectTranslator.Push(L, (object) resultDict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitAccessoryData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      Dictionary<int, FrameAccessorySht> unitAccessoryData = csObj.GetUnitAccessoryData(frameData, val);
      objectTranslator.Push(L, (object) unitAccessoryData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCommonAccSht(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrStrategyInterface csObj = (IUnitAttrStrategyInterface) objectTranslator.FastGetCSObj(L, 1);
      CommonAccessoryType val1;
      objectTranslator.Get(L, 2, out val1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
      FriendCampUnitType val2;
      objectTranslator.Get(L, 4, out val2);
      FrameCommonAccessorySht commonAccSht = csObj.GetCommonAccSht(val1, frameData, val2);
      objectTranslator.Push(L, (object) commonAccSht);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
