// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFrameSuitShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFrameSuitShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (FrameSuitSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 12, 51, 0);
    Utils.RegisterFunc(L, -3, "GetSuitNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetSuitNameLg));
    Utils.RegisterFunc(L, -3, "GetSuitDescLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetSuitDescLg));
    Utils.RegisterFunc(L, -3, "GetANameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetANameLg));
    Utils.RegisterFunc(L, -3, "GetBNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetBNameLg));
    Utils.RegisterFunc(L, -3, "GetCNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetCNameLg));
    Utils.RegisterFunc(L, -3, "GetDNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetDNameLg));
    Utils.RegisterFunc(L, -3, "GetENameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetENameLg));
    Utils.RegisterFunc(L, -3, "GetFNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetFNameLg));
    Utils.RegisterFunc(L, -3, "GetGNameLg", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetGNameLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -3, "GetSkinDefaultColor", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetSkinDefaultColor));
    Utils.RegisterFunc(L, -3, "GetCommonAccDefaultColor", new lua_CSFunction(TPSDataFrameSuitShtWrap._m_GetCommonAccDefaultColor));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "LinkCommonItemID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_LinkCommonItemID));
    Utils.RegisterFunc(L, -2, "ProItemID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ProItemID));
    Utils.RegisterFunc(L, -2, "ProSuitSource", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ProSuitSource));
    Utils.RegisterFunc(L, -2, "ProSuitSource02", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ProSuitSource02));
    Utils.RegisterFunc(L, -2, "FrameID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_FrameID));
    Utils.RegisterFunc(L, -2, "FrameUIID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_FrameUIID));
    Utils.RegisterFunc(L, -2, "ShopItemID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ShopItemID));
    Utils.RegisterFunc(L, -2, "ShowRole", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ShowRole));
    Utils.RegisterFunc(L, -2, "CharacterUIID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_CharacterUIID));
    Utils.RegisterFunc(L, -2, "ResID", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ResID));
    Utils.RegisterFunc(L, -2, "SuitOrder", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_SuitOrder));
    Utils.RegisterFunc(L, -2, "Prefab", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Prefab));
    Utils.RegisterFunc(L, -2, "PrefabShow", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_PrefabShow));
    Utils.RegisterFunc(L, -2, "PrefabCity", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_PrefabCity));
    Utils.RegisterFunc(L, -2, "StartTimeline", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_StartTimeline));
    Utils.RegisterFunc(L, -2, "SuitBUFF", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_SuitBUFF));
    Utils.RegisterFunc(L, -2, "ShowModeInitialValue", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ShowModeInitialValue));
    Utils.RegisterFunc(L, -2, "SuitName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_SuitName));
    Utils.RegisterFunc(L, -2, "SuitDesc", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_SuitDesc));
    Utils.RegisterFunc(L, -2, "ValidColor", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ValidColor));
    Utils.RegisterFunc(L, -2, "ACost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ACost));
    Utils.RegisterFunc(L, -2, "BCost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_BCost));
    Utils.RegisterFunc(L, -2, "CCost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_CCost));
    Utils.RegisterFunc(L, -2, "DCost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_DCost));
    Utils.RegisterFunc(L, -2, "ECost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_ECost));
    Utils.RegisterFunc(L, -2, "FCost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_FCost));
    Utils.RegisterFunc(L, -2, "GCost", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_GCost));
    Utils.RegisterFunc(L, -2, "AName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_AName));
    Utils.RegisterFunc(L, -2, "BName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_BName));
    Utils.RegisterFunc(L, -2, "CName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_CName));
    Utils.RegisterFunc(L, -2, "DName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_DName));
    Utils.RegisterFunc(L, -2, "EName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_EName));
    Utils.RegisterFunc(L, -2, "FName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_FName));
    Utils.RegisterFunc(L, -2, "GName", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_GName));
    Utils.RegisterFunc(L, -2, "IsShow", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_IsShow));
    Utils.RegisterFunc(L, -2, "DefaultZoom", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_DefaultZoom));
    Utils.RegisterFunc(L, -2, "MinMaxZoom", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_MinMaxZoom));
    Utils.RegisterFunc(L, -2, "DefaultY", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_DefaultY));
    Utils.RegisterFunc(L, -2, "MinMaxY", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_MinMaxY));
    Utils.RegisterFunc(L, -2, "SuitAxis", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_SuitAxis));
    Utils.RegisterFunc(L, -2, "Link_A", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_A));
    Utils.RegisterFunc(L, -2, "Link_R", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_R));
    Utils.RegisterFunc(L, -2, "Link_P", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_P));
    Utils.RegisterFunc(L, -2, "Link_A5", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_A5));
    Utils.RegisterFunc(L, -2, "Link_A4", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_A4));
    Utils.RegisterFunc(L, -2, "Link_QTE", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_QTE));
    Utils.RegisterFunc(L, -2, "Link_SkillSummoner", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Link_SkillSummoner));
    Utils.RegisterFunc(L, -2, "Voice", new lua_CSFunction(TPSDataFrameSuitShtWrap._g_get_Voice));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataFrameSuitShtWrap.__CreateInstance), 1, 0, 0);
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
        FrameSuitSht o = new FrameSuitSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.FrameSuitSht constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSuitNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string suitNameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetSuitNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, suitNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSuitDescLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string suitDescLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetSuitDescLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, suitDescLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetANameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string anameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetANameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, anameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bnameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetBNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string cnameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetCNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, cnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string dnameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetDNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, dnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetENameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string enameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetENameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, enameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string fnameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetFNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, fnameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string gnameLg = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetGNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, gnameLg);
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
  private static int _m_GetSkinDefaultColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color skinDefaultColor = ((FrameSuitSht) objectTranslator.FastGetCSObj(L, 1)).GetSkinDefaultColor(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.PushUnityEngineColor(L, skinDefaultColor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCommonAccDefaultColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      AccessoryType val;
      objectTranslator.Get(L, 2, out val);
      int commonAccShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int areaID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      Color commonAccDefaultColor = csObj.GetCommonAccDefaultColor(val, commonAccShtID, areaID);
      objectTranslator.PushUnityEngineColor(L, commonAccDefaultColor);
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
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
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
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkCommonItemID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkCommonItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProItemID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ProItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProSuitSource(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataProSuitSourceType(L, csObj.ProSuitSource);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProSuitSource02(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ProSuitSource02);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameUIID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameUIID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopItemID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowRole(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowRole);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterUIID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CharacterUIID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResID(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitOrder(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SuitOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Prefab(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Prefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabShow(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PrefabShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrefabCity(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PrefabCity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartTimeline(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartTimeline);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitBUFF(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SuitBUFF);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModeInitialValue(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModeInitialValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SuitName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitDesc(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SuitDesc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ValidColor(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ValidColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ACost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ACost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BCost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CCost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DCost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ECost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ECost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FCost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GCost(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.AName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.CName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.DName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.EName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.FName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GName(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsShow(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultZoom(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DefaultZoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinMaxZoom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MinMaxZoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DefaultY(IntPtr L)
  {
    try
    {
      FrameSuitSht csObj = (FrameSuitSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DefaultY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MinMaxY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MinMaxY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitAxis(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SuitAxis);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_A(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_A);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_R(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_R);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_P(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_P);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_A5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_A5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_A4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_A4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_QTE(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_QTE);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Link_SkillSummoner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Link_SkillSummoner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Voice(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameSuitSht csObj = (FrameSuitSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Voice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
