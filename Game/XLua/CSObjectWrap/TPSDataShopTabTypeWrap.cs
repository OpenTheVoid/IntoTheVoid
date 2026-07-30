// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataShopTabTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataShopTabTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ShopTabType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ShopTabType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ShopTabType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ShopTabType.Null);
    Utils.RegisterObject(L, translator, -4, "MainLevel", (object) ShopTabType.MainLevel);
    Utils.RegisterObject(L, translator, -4, "SecondLevel", (object) ShopTabType.SecondLevel);
    Utils.RegisterObject(L, translator, -4, "SecondItemsLevel", (object) ShopTabType.SecondItemsLevel);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ShopTabType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataShopTabTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ShopTabType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataShopTabType(L, (ShopTabType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataShopTabType(L, ShopTabType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MainLevel"))
        {
          objectTranslator.PushTPSDataShopTabType(L, ShopTabType.MainLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SecondLevel"))
        {
          objectTranslator.PushTPSDataShopTabType(L, ShopTabType.SecondLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SecondItemsLevel"))
        {
          objectTranslator.PushTPSDataShopTabType(L, ShopTabType.SecondItemsLevel);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ShopTabType!");
        objectTranslator.PushTPSDataShopTabType(L, ShopTabType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ShopTabType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
