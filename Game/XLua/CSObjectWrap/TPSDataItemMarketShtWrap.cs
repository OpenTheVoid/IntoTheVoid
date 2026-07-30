// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataItemMarketShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataItemMarketShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ItemMarketSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 9, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataItemMarketShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "InputID", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_InputID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ItemType", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_ItemType));
    Utils.RegisterFunc(L, -2, "MarketShowCategory", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_MarketShowCategory));
    Utils.RegisterFunc(L, -2, "TradePrice", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_TradePrice));
    Utils.RegisterFunc(L, -2, "DealAmount", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_DealAmount));
    Utils.RegisterFunc(L, -2, "SellTax", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_SellTax));
    Utils.RegisterFunc(L, -2, "BuyTax", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_BuyTax));
    Utils.RegisterFunc(L, -2, "DealPledge", new lua_CSFunction(TPSDataItemMarketShtWrap._g_get_DealPledge));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataItemMarketShtWrap.__CreateInstance), 1, 0, 0);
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
        ItemMarketSht o = new ItemMarketSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ItemMarketSht constructor!");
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
  private static int _g_get_InputID(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InputID);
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
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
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
      ItemMarketSht csObj = (ItemMarketSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataItemType(L, csObj.ItemType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MarketShowCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemMarketSht csObj = (ItemMarketSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMarketShowCategory(L, csObj.MarketShowCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TradePrice(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TradePrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DealAmount(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DealAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SellTax(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SellTax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuyTax(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BuyTax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DealPledge(IntPtr L)
  {
    try
    {
      ItemMarketSht csObj = (ItemMarketSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DealPledge);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
