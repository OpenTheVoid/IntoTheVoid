// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataShopItemRotateShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataShopItemRotateShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShopItemRotateSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 12, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataShopItemRotateShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "IsActive", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_IsActive));
    Utils.RegisterFunc(L, -2, "ShopCategoryType", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_ShopCategoryType));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "Price", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_Price));
    Utils.RegisterFunc(L, -2, "CurrencyType", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_CurrencyType));
    Utils.RegisterFunc(L, -2, "ShopNum", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_ShopNum));
    Utils.RegisterFunc(L, -2, "StorageNum", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_StorageNum));
    Utils.RegisterFunc(L, -2, "Quota", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_Quota));
    Utils.RegisterFunc(L, -2, "EventID", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_EventID));
    Utils.RegisterFunc(L, -2, "SeasonNum", new lua_CSFunction(TPSDataShopItemRotateShtWrap._g_get_SeasonNum));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataShopItemRotateShtWrap.__CreateInstance), 1, 0, 0);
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
        ShopItemRotateSht o = new ShopItemRotateSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.ShopItemRotateSht constructor!");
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsActive(IntPtr L)
  {
    try
    {
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShopCategoryType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShopItemRotateSht csObj = (ShopItemRotateSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataShopCategoryType(L, csObj.ShopCategoryType);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Price);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCurrency(L, csObj.CurrencyType);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StorageNum);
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
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Quota);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EventID(IntPtr L)
  {
    try
    {
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EventID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SeasonNum(IntPtr L)
  {
    try
    {
      ShopItemRotateSht csObj = (ShopItemRotateSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SeasonNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
