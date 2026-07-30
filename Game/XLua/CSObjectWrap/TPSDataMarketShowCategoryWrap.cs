// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataMarketShowCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataMarketShowCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (MarketShowCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (MarketShowCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (MarketShowCategory), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) MarketShowCategory.Null);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) MarketShowCategory.Weapon);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) MarketShowCategory.Frame);
    Utils.RegisterObject(L, translator, -4, "Mod", (object) MarketShowCategory.Mod);
    Utils.RegisterObject(L, translator, -4, "Chest", (object) MarketShowCategory.Chest);
    Utils.RegisterObject(L, translator, -4, "SupportGroup", (object) MarketShowCategory.SupportGroup);
    Utils.RegisterObject(L, translator, -4, "RivenMod", (object) MarketShowCategory.RivenMod);
    Utils.RegisterObject(L, translator, -4, "PetSlice", (object) MarketShowCategory.PetSlice);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) MarketShowCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataMarketShowCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (MarketShowCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataMarketShowCategory(L, (MarketShowCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mod"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.Mod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chest"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.Chest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SupportGroup"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.SupportGroup);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RivenMod"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.RivenMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PetSlice"))
        {
          objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.PetSlice);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.MarketShowCategory!");
        objectTranslator.PushTPSDataMarketShowCategory(L, MarketShowCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.MarketShowCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
