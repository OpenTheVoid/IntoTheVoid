// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosMarketAuctionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosMarketAuctionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (MarketAuction);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 10, 10);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosMarketAuctionWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosMarketAuctionWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosMarketAuctionWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosMarketAuctionWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosMarketAuctionWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosMarketAuctionWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosMarketAuctionWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "StartingPrice", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_StartingPrice));
    Utils.RegisterFunc(L, -2, "BuyoutPrice", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_BuyoutPrice));
    Utils.RegisterFunc(L, -2, "TopPrice", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_TopPrice));
    Utils.RegisterFunc(L, -2, "ShownAt", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_ShownAt));
    Utils.RegisterFunc(L, -2, "ModPackItem", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_ModPackItem));
    Utils.RegisterFunc(L, -2, "FinishedAt", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_FinishedAt));
    Utils.RegisterFunc(L, -2, "BidPrice", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_BidPrice));
    Utils.RegisterFunc(L, -2, "PetSliceItem", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_PetSliceItem));
    Utils.RegisterFunc(L, -1, "ID", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_ID));
    Utils.RegisterFunc(L, -1, "ItemID", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_ItemID));
    Utils.RegisterFunc(L, -1, "StartingPrice", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_StartingPrice));
    Utils.RegisterFunc(L, -1, "BuyoutPrice", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_BuyoutPrice));
    Utils.RegisterFunc(L, -1, "TopPrice", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_TopPrice));
    Utils.RegisterFunc(L, -1, "ShownAt", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_ShownAt));
    Utils.RegisterFunc(L, -1, "ModPackItem", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_ModPackItem));
    Utils.RegisterFunc(L, -1, "FinishedAt", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_FinishedAt));
    Utils.RegisterFunc(L, -1, "BidPrice", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_BidPrice));
    Utils.RegisterFunc(L, -1, "PetSliceItem", new lua_CSFunction(ProtosMarketAuctionWrap._s_set_PetSliceItem));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosMarketAuctionWrap.__CreateInstance), 11, 2, 0);
    Utils.RegisterObject(L, translator, -4, "IDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ItemIDFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "StartingPriceFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "BuyoutPriceFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "TopPriceFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "ShownAtFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "ModPackItemFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "FinishedAtFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "BidPriceFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "PetSliceItemFieldNumber", (object) 10);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosMarketAuctionWrap._g_get_Descriptor));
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
        MarketAuction o = new MarketAuction();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<MarketAuction>(L, 2))
        {
          MarketAuction o = new MarketAuction((MarketAuction) objectTranslator.GetObject(L, 2, typeof (MarketAuction)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MarketAuction constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MarketAuction o = ((MarketAuction) objectTranslator.FastGetCSObj(L, 1)).Clone();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MarketAuction csObj = (MarketAuction) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = csObj.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<MarketAuction>(L, 2))
        {
          MarketAuction other = (MarketAuction) objectTranslator.GetObject(L, 2, typeof (MarketAuction));
          bool stackPos = csObj.Equals(other);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MarketAuction.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MarketAuction) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSize(IntPtr L)
  {
    try
    {
      int size = ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, size);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeFrom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MarketAuction csObj = (MarketAuction) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<MarketAuction>(L, 2))
      {
        MarketAuction other = (MarketAuction) objectTranslator.GetObject(L, 2, typeof (MarketAuction));
        csObj.MergeFrom(other);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CodedInputStream>(L, 2))
        {
          CodedInputStream input = (CodedInputStream) objectTranslator.GetObject(L, 2, typeof (CodedInputStream));
          csObj.MergeFrom(input);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.MarketAuction.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) MarketAuction.Parser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Descriptor(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) MarketAuction.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.ID);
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
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartingPrice(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StartingPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuyoutPrice(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BuyoutPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TopPrice(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TopPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShownAt(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.ShownAt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModPackItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MarketAuction csObj = (MarketAuction) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModPackItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FinishedAt(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.FinishedAt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BidPrice(IntPtr L)
  {
    try
    {
      MarketAuction csObj = (MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BidPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PetSliceItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MarketAuction csObj = (MarketAuction) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PetSliceItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ID(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ID = XLua.LuaDLL.Lua.lua_toint64(L, 2);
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
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StartingPrice(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartingPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BuyoutPrice(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BuyoutPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TopPrice(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TopPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ShownAt(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShownAt = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ModPackItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MarketAuction) objectTranslator.FastGetCSObj(L, 1)).ModPackItem = (ModPackItem) objectTranslator.GetObject(L, 2, typeof (ModPackItem));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FinishedAt(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FinishedAt = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BidPrice(IntPtr L)
  {
    try
    {
      ((MarketAuction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BidPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PetSliceItem(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MarketAuction) objectTranslator.FastGetCSObj(L, 1)).PetSliceItem = (PetSliceItem) objectTranslator.GetObject(L, 2, typeof (PetSliceItem));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
