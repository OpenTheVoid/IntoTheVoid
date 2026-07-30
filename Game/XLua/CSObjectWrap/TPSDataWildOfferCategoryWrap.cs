// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWildOfferCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWildOfferCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (WildOfferCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (WildOfferCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (WildOfferCategory), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) WildOfferCategory.Null);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) WildOfferCategory.Weapon);
    Utils.RegisterObject(L, translator, -4, "WeaponBlueprint", (object) WildOfferCategory.WeaponBlueprint);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) WildOfferCategory.Frame);
    Utils.RegisterObject(L, translator, -4, "FrameBlueprint", (object) WildOfferCategory.FrameBlueprint);
    Utils.RegisterObject(L, translator, -4, "Mod", (object) WildOfferCategory.Mod);
    Utils.RegisterObject(L, translator, -4, "Material", (object) WildOfferCategory.Material);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) WildOfferCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataWildOfferCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (WildOfferCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataWildOfferCategory(L, (WildOfferCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponBlueprint"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.WeaponBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameBlueprint"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.FrameBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mod"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.Mod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Material"))
        {
          objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.Material);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.WildOfferCategory!");
        objectTranslator.PushTPSDataWildOfferCategory(L, WildOfferCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.WildOfferCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
