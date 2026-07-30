// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWildOfferFilterActionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWildOfferFilterActionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (WildOfferFilterAction), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (WildOfferFilterAction), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (WildOfferFilterAction), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) WildOfferFilterAction.Null);
    Utils.RegisterObject(L, translator, -4, "CategoryFilter", (object) WildOfferFilterAction.CategoryFilter);
    Utils.RegisterObject(L, translator, -4, "CharacterFilter", (object) WildOfferFilterAction.CharacterFilter);
    Utils.RegisterObject(L, translator, -4, "EntityFilter", (object) WildOfferFilterAction.EntityFilter);
    Utils.RegisterObject(L, translator, -4, "ModFilter", (object) WildOfferFilterAction.ModFilter);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) WildOfferFilterAction.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataWildOfferFilterActionWrap.__CastFrom));
    Utils.EndClassRegister(typeof (WildOfferFilterAction), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataWildOfferFilterAction(L, (WildOfferFilterAction) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CategoryFilter"))
        {
          objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.CategoryFilter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CharacterFilter"))
        {
          objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.CharacterFilter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntityFilter"))
        {
          objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.EntityFilter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModFilter"))
        {
          objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.ModFilter);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.WildOfferFilterAction!");
        objectTranslator.PushTPSDataWildOfferFilterAction(L, WildOfferFilterAction.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.WildOfferFilterAction! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
