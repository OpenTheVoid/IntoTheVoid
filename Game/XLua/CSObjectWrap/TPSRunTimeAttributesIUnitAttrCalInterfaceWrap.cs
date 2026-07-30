// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAttributesIUnitAttrCalInterfaceWrap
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

public class TPSRunTimeAttributesIUnitAttrCalInterfaceWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (IUnitAttrCalInterface);
    Utils.BeginObjectRegister(type, L, translator, 0, 10, 0, 0);
    Utils.RegisterFunc(L, -3, "GetUnitFinalOutAttr", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitFinalOutAttr));
    Utils.RegisterFunc(L, -3, "GetUnitFinalOutAttrs", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitFinalOutAttrs));
    Utils.RegisterFunc(L, -3, "GetUnitSkinPrefab", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitSkinPrefab));
    Utils.RegisterFunc(L, -3, "GetUnitFrameData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitFrameData));
    Utils.RegisterFunc(L, -3, "GetUnitWeaponData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitWeaponData));
    Utils.RegisterFunc(L, -3, "GetUnitAccessoryData", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetUnitAccessoryData));
    Utils.RegisterFunc(L, -3, "GetCommonAccSht", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetCommonAccSht));
    Utils.RegisterFunc(L, -3, "GetWeaponMod", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetWeaponMod));
    Utils.RegisterFunc(L, -3, "GetFrameMod", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetFrameMod));
    Utils.RegisterFunc(L, -3, "GetBattleModBuffs", new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap._m_GetBattleModBuffs));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeAttributesIUnitAttrCalInterfaceWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.RunTime.Attributes.IUnitAttrCalInterface does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFinalOutAttr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<AttributeType>(L, 3) && objectTranslator.Assignable<FriendCampUnitType>(L, 4))
      {
        ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        AttributeType val1;
        objectTranslator.Get(L, 3, out val1);
        FriendCampUnitType val2;
        objectTranslator.Get(L, 4, out val2);
        float unitFinalOutAttr = csObj.GetUnitFinalOutAttr(frameData, val1, val2);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitFinalOutAttr);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<ItemData>(L, 2))
        {
          if (objectTranslator.Assignable<ItemData>(L, 3))
          {
            if (objectTranslator.Assignable<AttributeType>(L, 4))
            {
              if (objectTranslator.Assignable<FriendCampUnitType>(L, 5))
              {
                ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
                ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
                AttributeType val3;
                objectTranslator.Get(L, 4, out val3);
                FriendCampUnitType val4;
                objectTranslator.Get(L, 5, out val4);
                float charaBase;
                float weaponBase;
                float frameBase;
                float modAdd;
                float modMult;
                float unitFinalOutAttr = csObj.GetUnitFinalOutAttr(frameData, weaponData, val3, out charaBase, out weaponBase, out frameBase, out modAdd, out modMult, val4);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitFinalOutAttr);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) charaBase);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) weaponBase);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) frameBase);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modAdd);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modMult);
                return 6;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Attributes.IUnitAttrCalInterface.GetUnitFinalOutAttr!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFinalOutAttrs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
      List<AttributeType> attrs = (List<AttributeType>) objectTranslator.GetObject(L, 4, typeof (List<AttributeType>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 5, out val);
      Dictionary<int, UnitFinalOutAttrResult> unitFinalOutAttrs = csObj.GetUnitFinalOutAttrs(frameData, weaponData, attrs, val);
      objectTranslator.Push(L, (object) unitFinalOutAttrs);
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      FrameSuitSht unitSkinPrefab = csObj.GetUnitSkinPrefab(frameData, val);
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      int frameShtID;
      int frameItemID;
      int rank;
      int exp;
      bool unitFrameData = csObj.GetUnitFrameData(frameData, out frameShtID, out frameItemID, out rank, out exp, val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, unitFrameData);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameShtID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, frameItemID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rank);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, exp);
      return 5;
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      int weaponID;
      int weaponSeqID;
      int weaponItemID;
      int weaponLv;
      int weaponRank;
      csObj.GetUnitWeaponData(frameData, out weaponID, out weaponSeqID, out weaponItemID, out weaponLv, out weaponRank, val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponSeqID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponItemID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponLv);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, weaponRank);
      return 5;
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponMod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      List<Tuple<ModSht, int>> modList = (List<Tuple<ModSht, int>>) objectTranslator.GetObject(L, 3, typeof (List<Tuple<ModSht, int>>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 4, out val);
      csObj.GetWeaponMod(frameData, modList, val);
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      List<Tuple<ModSht, int>> modList = (List<Tuple<ModSht, int>>) objectTranslator.GetObject(L, 3, typeof (List<Tuple<ModSht, int>>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 4, out val);
      csObj.GetFrameMod(frameData, modList, val);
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
      IUnitAttrCalInterface csObj = (IUnitAttrCalInterface) objectTranslator.FastGetCSObj(L, 1);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      Dictionary<int, int> modLvDict;
      Dictionary<int, int> battleModBuffs = csObj.GetBattleModBuffs(frameData, out modLvDict, val);
      objectTranslator.Push(L, (object) battleModBuffs);
      objectTranslator.Push(L, (object) modLvDict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
