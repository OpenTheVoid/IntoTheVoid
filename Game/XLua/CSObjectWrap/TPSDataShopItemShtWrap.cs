// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataShopItemShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataShopItemShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShopItemSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 32 /*0x20*/, 0);
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataShopItemShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataShopItemShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "Default", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Default));
    Utils.RegisterFunc(L, -2, "MainTabCategory", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_MainTabCategory));
    Utils.RegisterFunc(L, -2, "ShopShowWeight", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShopShowWeight));
    Utils.RegisterFunc(L, -2, "ShopItemType", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShopItemType));
    Utils.RegisterFunc(L, -2, "ReputationRank", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ReputationRank));
    Utils.RegisterFunc(L, -2, "LvtoBuy", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_LvtoBuy));
    Utils.RegisterFunc(L, -2, "BundleType", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_BundleType));
    Utils.RegisterFunc(L, -2, "SuitVoice", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_SuitVoice));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "ShareStorageID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShareStorageID));
    Utils.RegisterFunc(L, -2, "MainItemID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_MainItemID));
    Utils.RegisterFunc(L, -2, "ShopNum", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShopNum));
    Utils.RegisterFunc(L, -2, "StorageNum", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_StorageNum));
    Utils.RegisterFunc(L, -2, "ForbidBound", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ForbidBound));
    Utils.RegisterFunc(L, -2, "CurrencyType", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_CurrencyType));
    Utils.RegisterFunc(L, -2, "Price", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Price));
    Utils.RegisterFunc(L, -2, "Discount", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Discount));
    Utils.RegisterFunc(L, -2, "ShowQuota", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShowQuota));
    Utils.RegisterFunc(L, -2, "Quota", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Quota));
    Utils.RegisterFunc(L, -2, "QuestRequirement", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_QuestRequirement));
    Utils.RegisterFunc(L, -2, "ShowVideoResID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShowVideoResID));
    Utils.RegisterFunc(L, -2, "ShowResourceID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShowResourceID));
    Utils.RegisterFunc(L, -2, "ShowPicResID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_ShowPicResID));
    Utils.RegisterFunc(L, -2, "Goto", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Goto));
    Utils.RegisterFunc(L, -2, "UseDiscount", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_UseDiscount));
    Utils.RegisterFunc(L, -2, "BluePrintShopID", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_BluePrintShopID));
    Utils.RegisterFunc(L, -2, "Gifts", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Gifts));
    Utils.RegisterFunc(L, -2, "FakePrice", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_FakePrice));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "GuildScaleLv", new lua_CSFunction(TPSDataShopItemShtWrap._g_get_GuildScaleLv));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataShopItemShtWrap.__CreateInstance), 1, 0, 0);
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
        ShopItemSht o = new ShopItemSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ShopItemSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((ShopItemSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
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
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Default(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Default);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MainTabCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemSht csObj = (ShopItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MainTabCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopShowWeight(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopShowWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopItemType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemSht csObj = (ShopItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataShopItemType(L, csObj.ShopItemType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ReputationRank(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ReputationRank);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LvtoBuy(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LvtoBuy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BundleType(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BundleType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitVoice(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SuitVoice);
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
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemSht csObj = (ShopItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShareStorageID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShareStorageID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MainItemID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MainItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopNum(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShopNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StorageNum(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StorageNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ForbidBound(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ForbidBound);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrencyType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemSht csObj = (ShopItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCurrency(L, csObj.CurrencyType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Price(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Price);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Discount(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Discount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowQuota(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowQuota);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Quota(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Quota);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestRequirement(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.QuestRequirement);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowVideoResID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowVideoResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowResourceID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowResourceID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowPicResID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowPicResID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Goto(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Goto);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseDiscount(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UseDiscount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BluePrintShopID(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BluePrintShopID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Gifts(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemSht csObj = (ShopItemSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Gifts);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FakePrice(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FakePrice);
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
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GuildScaleLv(IntPtr L)
  {
    try
    {
      ShopItemSht csObj = (ShopItemSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GuildScaleLv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
