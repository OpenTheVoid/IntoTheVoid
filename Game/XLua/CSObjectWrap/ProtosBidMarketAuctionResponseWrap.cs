// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosBidMarketAuctionResponseWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosBidMarketAuctionResponseWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (BidMarketAuctionResponse);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 6, 6);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "AuctionID", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_AuctionID));
    Utils.RegisterFunc(L, -2, "TopPrice", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_TopPrice));
    Utils.RegisterFunc(L, -2, "FinishedAt", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_FinishedAt));
    Utils.RegisterFunc(L, -2, "UpdateInfo", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_UpdateInfo));
    Utils.RegisterFunc(L, -2, "ErrorCode", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_ErrorCode));
    Utils.RegisterFunc(L, -2, "BidPrice", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_BidPrice));
    Utils.RegisterFunc(L, -1, "AuctionID", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_AuctionID));
    Utils.RegisterFunc(L, -1, "TopPrice", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_TopPrice));
    Utils.RegisterFunc(L, -1, "FinishedAt", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_FinishedAt));
    Utils.RegisterFunc(L, -1, "UpdateInfo", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_UpdateInfo));
    Utils.RegisterFunc(L, -1, "ErrorCode", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_ErrorCode));
    Utils.RegisterFunc(L, -1, "BidPrice", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._s_set_BidPrice));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosBidMarketAuctionResponseWrap.__CreateInstance), 7, 2, 0);
    Utils.RegisterObject(L, translator, -4, "AuctionIDFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "TopPriceFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "FinishedAtFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "UpdateInfoFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "ErrorCodeFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "BidPriceFieldNumber", (object) 6);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosBidMarketAuctionResponseWrap._g_get_Descriptor));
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
        BidMarketAuctionResponse o = new BidMarketAuctionResponse();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<BidMarketAuctionResponse>(L, 2))
        {
          BidMarketAuctionResponse o = new BidMarketAuctionResponse((BidMarketAuctionResponse) objectTranslator.GetObject(L, 2, typeof (BidMarketAuctionResponse)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BidMarketAuctionResponse constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BidMarketAuctionResponse o = ((BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<BidMarketAuctionResponse>(L, 2))
        {
          BidMarketAuctionResponse other = (BidMarketAuctionResponse) objectTranslator.GetObject(L, 2, typeof (BidMarketAuctionResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BidMarketAuctionResponse.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<BidMarketAuctionResponse>(L, 2))
      {
        BidMarketAuctionResponse other = (BidMarketAuctionResponse) objectTranslator.GetObject(L, 2, typeof (BidMarketAuctionResponse));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.BidMarketAuctionResponse.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BidMarketAuctionResponse.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) BidMarketAuctionResponse.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AuctionID(IntPtr L)
  {
    try
    {
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.AuctionID);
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
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TopPrice);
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
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.FinishedAt);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ErrorCode(IntPtr L)
  {
    try
    {
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ErrorCode);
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
      BidMarketAuctionResponse csObj = (BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BidPrice);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AuctionID(IntPtr L)
  {
    try
    {
      ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AuctionID = XLua.LuaDLL.Lua.lua_toint64(L, 2);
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
      ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TopPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FinishedAt = XLua.LuaDLL.Lua.lua_toint64(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BidMarketAuctionResponse) objectTranslator.FastGetCSObj(L, 1)).UpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ErrorCode(IntPtr L)
  {
    try
    {
      ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ErrorCode = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((BidMarketAuctionResponse) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BidPrice = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
