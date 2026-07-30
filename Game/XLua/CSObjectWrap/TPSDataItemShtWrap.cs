// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataItemShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataItemShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ItemSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 56, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataItemShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataItemShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetBPColorTypeDescLg", new lua_CSFunction(TPSDataItemShtWrap._m_GetBPColorTypeDescLg));
    Utils.RegisterFunc(L, -3, "GetLogDescribeLg", new lua_CSFunction(TPSDataItemShtWrap._m_GetLogDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataItemShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataItemShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataItemShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "ItemType", new lua_CSFunction(TPSDataItemShtWrap._g_get_ItemType));
    Utils.RegisterFunc(L, -2, "ItemCategory", new lua_CSFunction(TPSDataItemShtWrap._g_get_ItemCategory));
    Utils.RegisterFunc(L, -2, "Toufang", new lua_CSFunction(TPSDataItemShtWrap._g_get_Toufang));
    Utils.RegisterFunc(L, -2, "PrimeIf", new lua_CSFunction(TPSDataItemShtWrap._g_get_PrimeIf));
    Utils.RegisterFunc(L, -2, "Rare", new lua_CSFunction(TPSDataItemShtWrap._g_get_Rare));
    Utils.RegisterFunc(L, -2, "InstantUse", new lua_CSFunction(TPSDataItemShtWrap._g_get_InstantUse));
    Utils.RegisterFunc(L, -2, "Usable", new lua_CSFunction(TPSDataItemShtWrap._g_get_Usable));
    Utils.RegisterFunc(L, -2, "Track", new lua_CSFunction(TPSDataItemShtWrap._g_get_Track));
    Utils.RegisterFunc(L, -2, "TimeLimit", new lua_CSFunction(TPSDataItemShtWrap._g_get_TimeLimit));
    Utils.RegisterFunc(L, -2, "Sale", new lua_CSFunction(TPSDataItemShtWrap._g_get_Sale));
    Utils.RegisterFunc(L, -2, "Trade", new lua_CSFunction(TPSDataItemShtWrap._g_get_Trade));
    Utils.RegisterFunc(L, -2, "SilentGain", new lua_CSFunction(TPSDataItemShtWrap._g_get_SilentGain));
    Utils.RegisterFunc(L, -2, "SilentGain2", new lua_CSFunction(TPSDataItemShtWrap._g_get_SilentGain2));
    Utils.RegisterFunc(L, -2, "Amount", new lua_CSFunction(TPSDataItemShtWrap._g_get_Amount));
    Utils.RegisterFunc(L, -2, "Interactive1", new lua_CSFunction(TPSDataItemShtWrap._g_get_Interactive1));
    Utils.RegisterFunc(L, -2, "Interactive2", new lua_CSFunction(TPSDataItemShtWrap._g_get_Interactive2));
    Utils.RegisterFunc(L, -2, "SourceID", new lua_CSFunction(TPSDataItemShtWrap._g_get_SourceID));
    Utils.RegisterFunc(L, -2, "RedemptionValue", new lua_CSFunction(TPSDataItemShtWrap._g_get_RedemptionValue));
    Utils.RegisterFunc(L, -2, "LinkChestPoolID", new lua_CSFunction(TPSDataItemShtWrap._g_get_LinkChestPoolID));
    Utils.RegisterFunc(L, -2, "Value", new lua_CSFunction(TPSDataItemShtWrap._g_get_Value));
    Utils.RegisterFunc(L, -2, "SellingPrice", new lua_CSFunction(TPSDataItemShtWrap._g_get_SellingPrice));
    Utils.RegisterFunc(L, -2, "RoguePrice", new lua_CSFunction(TPSDataItemShtWrap._g_get_RoguePrice));
    Utils.RegisterFunc(L, -2, "UpCost", new lua_CSFunction(TPSDataItemShtWrap._g_get_UpCost));
    Utils.RegisterFunc(L, -2, "RankCost", new lua_CSFunction(TPSDataItemShtWrap._g_get_RankCost));
    Utils.RegisterFunc(L, -2, "MaxNum", new lua_CSFunction(TPSDataItemShtWrap._g_get_MaxNum));
    Utils.RegisterFunc(L, -2, "FloorID", new lua_CSFunction(TPSDataItemShtWrap._g_get_FloorID));
    Utils.RegisterFunc(L, -2, "FloorAmount", new lua_CSFunction(TPSDataItemShtWrap._g_get_FloorAmount));
    Utils.RegisterFunc(L, -2, "Destructible", new lua_CSFunction(TPSDataItemShtWrap._g_get_Destructible));
    Utils.RegisterFunc(L, -2, "DestructedID", new lua_CSFunction(TPSDataItemShtWrap._g_get_DestructedID));
    Utils.RegisterFunc(L, -2, "DestructedAmount", new lua_CSFunction(TPSDataItemShtWrap._g_get_DestructedAmount));
    Utils.RegisterFunc(L, -2, "Prefab", new lua_CSFunction(TPSDataItemShtWrap._g_get_Prefab));
    Utils.RegisterFunc(L, -2, "ResBigPic", new lua_CSFunction(TPSDataItemShtWrap._g_get_ResBigPic));
    Utils.RegisterFunc(L, -2, "CutJump", new lua_CSFunction(TPSDataItemShtWrap._g_get_CutJump));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "Icon2", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon2));
    Utils.RegisterFunc(L, -2, "Icon3", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon3));
    Utils.RegisterFunc(L, -2, "Icon4", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon4));
    Utils.RegisterFunc(L, -2, "Icon5", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon5));
    Utils.RegisterFunc(L, -2, "Icon6", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon6));
    Utils.RegisterFunc(L, -2, "Icon7", new lua_CSFunction(TPSDataItemShtWrap._g_get_Icon7));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataItemShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataItemShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "BPColorTypeDesc", new lua_CSFunction(TPSDataItemShtWrap._g_get_BPColorTypeDesc));
    Utils.RegisterFunc(L, -2, "LogDescribe", new lua_CSFunction(TPSDataItemShtWrap._g_get_LogDescribe));
    Utils.RegisterFunc(L, -2, "LinkID", new lua_CSFunction(TPSDataItemShtWrap._g_get_LinkID));
    Utils.RegisterFunc(L, -2, "LinkChestID", new lua_CSFunction(TPSDataItemShtWrap._g_get_LinkChestID));
    Utils.RegisterFunc(L, -2, "UseToCraftItem", new lua_CSFunction(TPSDataItemShtWrap._g_get_UseToCraftItem));
    Utils.RegisterFunc(L, -2, "WhichNode", new lua_CSFunction(TPSDataItemShtWrap._g_get_WhichNode));
    Utils.RegisterFunc(L, -2, "ShowLog", new lua_CSFunction(TPSDataItemShtWrap._g_get_ShowLog));
    Utils.RegisterFunc(L, -2, "ShowModeInitialValue", new lua_CSFunction(TPSDataItemShtWrap._g_get_ShowModeInitialValue));
    Utils.RegisterFunc(L, -2, "WheelItemID", new lua_CSFunction(TPSDataItemShtWrap._g_get_WheelItemID));
    Utils.RegisterFunc(L, -2, "RGSetID", new lua_CSFunction(TPSDataItemShtWrap._g_get_RGSetID));
    Utils.RegisterFunc(L, -2, "PointLinkEquipItemID", new lua_CSFunction(TPSDataItemShtWrap._g_get_PointLinkEquipItemID));
    Utils.RegisterFunc(L, -2, "AlchemyID", new lua_CSFunction(TPSDataItemShtWrap._g_get_AlchemyID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataItemShtWrap.__CreateInstance), 1, 0, 0);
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
        ItemSht o = new ItemSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ItemSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((ItemSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((ItemSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBPColorTypeDescLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string bpColorTypeDescLg = ((ItemSht) objectTranslator.FastGetCSObj(L, 1)).GetBPColorTypeDescLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, bpColorTypeDescLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLogDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string logDescribeLg = ((ItemSht) objectTranslator.FastGetCSObj(L, 1)).GetLogDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, logDescribeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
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
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataItemType(L, csObj.ItemType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataItemCategory(L, csObj.ItemCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Toufang(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Toufang);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PrimeIf(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PrimeIf);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rare(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Rare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InstantUse(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InstantUse);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Usable(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Usable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Track(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Track);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TimeLimit(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TimeLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Sale(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Sale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Trade(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Trade);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SilentGain(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SilentGain);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SilentGain2(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SilentGain2);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Amount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Interactive1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataItemInteractive(L, csObj.Interactive1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Interactive2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataItemInteractive(L, csObj.Interactive2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SourceID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SourceID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RedemptionValue(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RedemptionValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkChestPoolID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkChestPoolID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Value(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SellingPrice(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SellingPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoguePrice(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoguePrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpCost(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UpCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RankCost(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RankCost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxNum(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FloorID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FloorID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FloorAmount(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FloorAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Destructible(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Destructible);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DestructedID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DestructedID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DestructedAmount(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DestructedAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Prefab(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Prefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ResBigPic(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ResBigPic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CutJump(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CutJump);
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
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon2(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon3(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon4(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon5(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon6(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon7(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BPColorTypeDesc(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.BPColorTypeDesc);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LogDescribe(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.LogDescribe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkChestID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkChestID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseToCraftItem(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UseToCraftItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WhichNode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemSht csObj = (ItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WhichNode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowLog(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowLog);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModeInitialValue(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModeInitialValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WheelItemID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WheelItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RGSetID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RGSetID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PointLinkEquipItemID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PointLinkEquipItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AlchemyID(IntPtr L)
  {
    try
    {
      ItemSht csObj = (ItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AlchemyID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
