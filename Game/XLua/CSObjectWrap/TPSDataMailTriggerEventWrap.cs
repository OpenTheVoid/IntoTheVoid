// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataMailTriggerEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataMailTriggerEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (MailTriggerEvent), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (MailTriggerEvent), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (MailTriggerEvent), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) MailTriggerEvent.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) MailTriggerEvent.Normal);
    Utils.RegisterObject(L, translator, -4, "LostEvent", (object) MailTriggerEvent.LostEvent);
    Utils.RegisterObject(L, translator, -4, "MarketOrderPayment", (object) MailTriggerEvent.MarketOrderPayment);
    Utils.RegisterObject(L, translator, -4, "MarketAuctionBidFailed", (object) MailTriggerEvent.MarketAuctionBidFailed);
    Utils.RegisterObject(L, translator, -4, "MarketAuctionBidSucceed", (object) MailTriggerEvent.MarketAuctionBidSucceed);
    Utils.RegisterObject(L, translator, -4, "MarketAuctionPayment", (object) MailTriggerEvent.MarketAuctionPayment);
    Utils.RegisterObject(L, translator, -4, "MarketAuctionFailed", (object) MailTriggerEvent.MarketAuctionFailed);
    Utils.RegisterObject(L, translator, -4, "MarketOrderCancel", (object) MailTriggerEvent.MarketOrderCancel);
    Utils.RegisterObject(L, translator, -4, "MarketAuctionOverBid", (object) MailTriggerEvent.MarketAuctionOverBid);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) MailTriggerEvent.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataMailTriggerEventWrap.__CastFrom));
    Utils.EndClassRegister(typeof (MailTriggerEvent), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataMailTriggerEvent(L, (MailTriggerEvent) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LostEvent"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.LostEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketOrderPayment"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketOrderPayment);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketAuctionBidFailed"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketAuctionBidFailed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketAuctionBidSucceed"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketAuctionBidSucceed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketAuctionPayment"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketAuctionPayment);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketAuctionFailed"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketAuctionFailed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketOrderCancel"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketOrderCancel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MarketAuctionOverBid"))
        {
          objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MarketAuctionOverBid);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.MailTriggerEvent!");
        objectTranslator.PushTPSDataMailTriggerEvent(L, MailTriggerEvent.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.MailTriggerEvent! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
