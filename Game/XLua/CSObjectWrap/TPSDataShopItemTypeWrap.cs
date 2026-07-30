// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataShopItemTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataShopItemTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ShopItemType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ShopItemType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ShopItemType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ShopItemType.Null);
    Utils.RegisterObject(L, translator, -4, "NormalPackage", (object) ShopItemType.NormalPackage);
    Utils.RegisterObject(L, translator, -4, "MonthPass", (object) ShopItemType.MonthPass);
    Utils.RegisterObject(L, translator, -4, "BattlePass", (object) ShopItemType.BattlePass);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ShopItemType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataShopItemTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ShopItemType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataShopItemType(L, (ShopItemType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataShopItemType(L, ShopItemType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NormalPackage"))
        {
          objectTranslator.PushTPSDataShopItemType(L, ShopItemType.NormalPackage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MonthPass"))
        {
          objectTranslator.PushTPSDataShopItemType(L, ShopItemType.MonthPass);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BattlePass"))
        {
          objectTranslator.PushTPSDataShopItemType(L, ShopItemType.BattlePass);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ShopItemType!");
        objectTranslator.PushTPSDataShopItemType(L, ShopItemType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ShopItemType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
