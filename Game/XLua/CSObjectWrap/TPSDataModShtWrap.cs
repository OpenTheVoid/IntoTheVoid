// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataModShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataModShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ModSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 11, 41, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataModShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataModShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetAscendDescribeLg", new lua_CSFunction(TPSDataModShtWrap._m_GetAscendDescribeLg));
    Utils.RegisterFunc(L, -3, "GetBPColorTypeDescLg", new lua_CSFunction(TPSDataModShtWrap._m_GetBPColorTypeDescLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataModShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -3, "GetModLanguageDes", new lua_CSFunction(TPSDataModShtWrap._m_GetModLanguageDes));
    Utils.RegisterFunc(L, -3, "GetBPModLanguageDes", new lua_CSFunction(TPSDataModShtWrap._m_GetBPModLanguageDes));
    Utils.RegisterFunc(L, -3, "GetModLanguageDesByItemData", new lua_CSFunction(TPSDataModShtWrap._m_GetModLanguageDesByItemData));
    Utils.RegisterFunc(L, -3, "GetModLanguageByID", new lua_CSFunction(TPSDataModShtWrap._m_GetModLanguageByID));
    Utils.RegisterFunc(L, -3, "GetModAscendDes", new lua_CSFunction(TPSDataModShtWrap._m_GetModAscendDes));
    Utils.RegisterFunc(L, -3, "ModAttributeIsStatic", new lua_CSFunction(TPSDataModShtWrap._m_ModAttributeIsStatic));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataModShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataModShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ModSlotType", new lua_CSFunction(TPSDataModShtWrap._g_get_ModSlotType));
    Utils.RegisterFunc(L, -2, "ModShow", new lua_CSFunction(TPSDataModShtWrap._g_get_ModShow));
    Utils.RegisterFunc(L, -2, "WhereToufang", new lua_CSFunction(TPSDataModShtWrap._g_get_WhereToufang));
    Utils.RegisterFunc(L, -2, "PrimeIfnot", new lua_CSFunction(TPSDataModShtWrap._g_get_PrimeIfnot));
    Utils.RegisterFunc(L, -2, "JumpItemId", new lua_CSFunction(TPSDataModShtWrap._g_get_JumpItemId));
    Utils.RegisterFunc(L, -2, "SetNumber", new lua_CSFunction(TPSDataModShtWrap._g_get_SetNumber));
    Utils.RegisterFunc(L, -2, "BasePoint", new lua_CSFunction(TPSDataModShtWrap._g_get_BasePoint));
    Utils.RegisterFunc(L, -2, "Tips", new lua_CSFunction(TPSDataModShtWrap._g_get_Tips));
    Utils.RegisterFunc(L, -2, "Rare", new lua_CSFunction(TPSDataModShtWrap._g_get_Rare));
    Utils.RegisterFunc(L, -2, "PolarityType", new lua_CSFunction(TPSDataModShtWrap._g_get_PolarityType));
    Utils.RegisterFunc(L, -2, "TechTreeBuffTypeList", new lua_CSFunction(TPSDataModShtWrap._g_get_TechTreeBuffTypeList));
    Utils.RegisterFunc(L, -2, "TechTreeBuffTypeValue", new lua_CSFunction(TPSDataModShtWrap._g_get_TechTreeBuffTypeValue));
    Utils.RegisterFunc(L, -2, "UnitID", new lua_CSFunction(TPSDataModShtWrap._g_get_UnitID));
    Utils.RegisterFunc(L, -2, "Sametype", new lua_CSFunction(TPSDataModShtWrap._g_get_Sametype));
    Utils.RegisterFunc(L, -2, "LogSameType", new lua_CSFunction(TPSDataModShtWrap._g_get_LogSameType));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataModShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "ModCategory", new lua_CSFunction(TPSDataModShtWrap._g_get_ModCategory));
    Utils.RegisterFunc(L, -2, "ModType", new lua_CSFunction(TPSDataModShtWrap._g_get_ModType));
    Utils.RegisterFunc(L, -2, "UIModType", new lua_CSFunction(TPSDataModShtWrap._g_get_UIModType));
    Utils.RegisterFunc(L, -2, "ModCardTrait", new lua_CSFunction(TPSDataModShtWrap._g_get_ModCardTrait));
    Utils.RegisterFunc(L, -2, "ModAttributeType", new lua_CSFunction(TPSDataModShtWrap._g_get_ModAttributeType));
    Utils.RegisterFunc(L, -2, "MaxLv", new lua_CSFunction(TPSDataModShtWrap._g_get_MaxLv));
    Utils.RegisterFunc(L, -2, "ModBuff", new lua_CSFunction(TPSDataModShtWrap._g_get_ModBuff));
    Utils.RegisterFunc(L, -2, "Electricity", new lua_CSFunction(TPSDataModShtWrap._g_get_Electricity));
    Utils.RegisterFunc(L, -2, "ElementPick", new lua_CSFunction(TPSDataModShtWrap._g_get_ElementPick));
    Utils.RegisterFunc(L, -2, "TriggerType", new lua_CSFunction(TPSDataModShtWrap._g_get_TriggerType));
    Utils.RegisterFunc(L, -2, "AttributeType", new lua_CSFunction(TPSDataModShtWrap._g_get_AttributeType));
    Utils.RegisterFunc(L, -2, "ModValueMultApply", new lua_CSFunction(TPSDataModShtWrap._g_get_ModValueMultApply));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataModShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataModShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "AscendDescribe", new lua_CSFunction(TPSDataModShtWrap._g_get_AscendDescribe));
    Utils.RegisterFunc(L, -2, "BPColorTypeDesc", new lua_CSFunction(TPSDataModShtWrap._g_get_BPColorTypeDesc));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataModShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "BackIcon", new lua_CSFunction(TPSDataModShtWrap._g_get_BackIcon));
    Utils.RegisterFunc(L, -2, "RivenTypePool", new lua_CSFunction(TPSDataModShtWrap._g_get_RivenTypePool));
    Utils.RegisterFunc(L, -2, "CombinationId", new lua_CSFunction(TPSDataModShtWrap._g_get_CombinationId));
    Utils.RegisterFunc(L, -2, "AdditionObject", new lua_CSFunction(TPSDataModShtWrap._g_get_AdditionObject));
    Utils.RegisterFunc(L, -2, "ExchangeCan", new lua_CSFunction(TPSDataModShtWrap._g_get_ExchangeCan));
    Utils.RegisterFunc(L, -2, "ExchangeBaseWeight", new lua_CSFunction(TPSDataModShtWrap._g_get_ExchangeBaseWeight));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataModShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        ModSht o = new ModSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ModSht constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((ModSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((ModSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAscendDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string ascendDescribeLg = ((ModSht) objectTranslator.FastGetCSObj(L, 1)).GetAscendDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, ascendDescribeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPColorTypeDescLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bpColorTypeDescLg = ((ModSht) objectTranslator.FastGetCSObj(L, 1)).GetBPColorTypeDescLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bpColorTypeDescLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModLanguageDes(IntPtr L)
  {
    try
    {
      string modLanguageDes = ((ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetModLanguageDes(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, modLanguageDes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPModLanguageDes(IntPtr L)
  {
    try
    {
      string bpModLanguageDes = ((ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBPModLanguageDes(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bpModLanguageDes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModLanguageDesByItemData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      FriendCampUnitType val;
      objectTranslator.Get(L, 2, out val);
      ItemData itemData = (ItemData) objectTranslator.GetObject(L, 3, typeof (ItemData));
      int modLv = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      string languageDesByItemData = csObj.GetModLanguageDesByItemData(val, itemData, modLv);
      XLua.LuaDLL.Lua.lua_pushstring(L, languageDesByItemData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModLanguageByID(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      int id = num1;
      int modLv = num2;
      int num3 = flag ? 1 : 0;
      string modLanguageById = csObj.GetModLanguageByID(id, modLv, num3 != 0);
      XLua.LuaDLL.Lua.lua_pushstring(L, modLanguageById);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModAscendDes(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int modLv = num1;
      int compLv = num2;
      string modAscendDes = csObj.GetModAscendDes(modLv, compLv);
      XLua.LuaDLL.Lua.lua_pushstring(L, modAscendDes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ModAttributeIsStatic(IntPtr L)
  {
    try
    {
      bool stackPos = ((ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModAttributeIsStatic();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModSlotType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModSlotType(L, csObj.ModSlotType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModShow(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WhereToufang(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WhereToufang);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrimeIfnot(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.PrimeIfnot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JumpItemId(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.JumpItemId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SetNumber(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SetNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BasePoint(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.BasePoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tips(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Tips);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rare(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PolarityType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPolarityType(L, csObj.PolarityType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TechTreeBuffTypeList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TechTreeBuffTypeList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TechTreeBuffTypeValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TechTreeBuffTypeValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnitID(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UnitID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Sametype(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Sametype);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LogSameType(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LogSameType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModCategory(L, csObj.ModCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModType(L, csObj.ModType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UIModType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModType(L, csObj.UIModType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModCardTrait(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataModCardTrait(L, csObj.ModCardTrait);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModAttributeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModAttributeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxLv(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModBuff(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ModBuff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Electricity(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Electricity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ElementPick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataElementFlag(L, csObj.ElementPick);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TriggerType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TriggerType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AscendDescribe(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.AscendDescribe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BPColorTypeDesc(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BPColorTypeDesc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BackIcon(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BackIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenTypePool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RivenTypePool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CombinationId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CombinationId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AdditionObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ModSht csObj = (ModSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AdditionObject);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExchangeCan(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExchangeCan);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExchangeBaseWeight(IntPtr L)
  {
    try
    {
      ModSht csObj = (ModSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExchangeBaseWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
