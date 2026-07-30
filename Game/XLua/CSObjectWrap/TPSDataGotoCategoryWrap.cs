// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGotoCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGotoCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GotoCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GotoCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GotoCategory), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) GotoCategory.Null);
    Utils.RegisterObject(L, translator, -4, "SuperValue", (object) GotoCategory.SuperValue);
    Utils.RegisterObject(L, translator, -4, "GiftPurchase", (object) GotoCategory.GiftPurchase);
    Utils.RegisterObject(L, translator, -4, "ItemExchange", (object) GotoCategory.ItemExchange);
    Utils.RegisterObject(L, translator, -4, "PassCard", (object) GotoCategory.PassCard);
    Utils.RegisterObject(L, translator, -4, "MonthCard", (object) GotoCategory.MonthCard);
    Utils.RegisterObject(L, translator, -4, "Rebate", (object) GotoCategory.Rebate);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) GotoCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataGotoCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GotoCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataGotoCategory(L, (GotoCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SuperValue"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.SuperValue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GiftPurchase"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.GiftPurchase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ItemExchange"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.ItemExchange);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PassCard"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.PassCard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MonthCard"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.MonthCard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rebate"))
        {
          objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.Rebate);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.GotoCategory!");
        objectTranslator.PushTPSDataGotoCategory(L, GotoCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.GotoCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
