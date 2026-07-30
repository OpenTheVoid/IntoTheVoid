// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGuildMissionTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGuildMissionTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GuildMissionTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GuildMissionTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GuildMissionTag), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) GuildMissionTag.Null);
    Utils.RegisterObject(L, translator, -4, "Side_KillEnemy", (object) GuildMissionTag.Side_KillEnemy);
    Utils.RegisterObject(L, translator, -4, "Side_HeadShot", (object) GuildMissionTag.Side_HeadShot);
    Utils.RegisterObject(L, translator, -4, "FinishAnyNormalLevel", (object) GuildMissionTag.FinishAnyNormalLevel);
    Utils.RegisterObject(L, translator, -4, "ShopAnyPurchase", (object) GuildMissionTag.ShopAnyPurchase);
    Utils.RegisterObject(L, translator, -4, "GuildDonateCount", (object) GuildMissionTag.GuildDonateCount);
    Utils.RegisterObject(L, translator, -4, "GuildDonateDiffItem", (object) GuildMissionTag.GuildDonateDiffItem);
    Utils.RegisterObject(L, translator, -4, "GuildHaveDonateItem", (object) GuildMissionTag.GuildHaveDonateItem);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) GuildMissionTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataGuildMissionTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GuildMissionTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataGuildMissionTag(L, (GuildMissionTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Side_KillEnemy"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.Side_KillEnemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Side_HeadShot"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.Side_HeadShot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FinishAnyNormalLevel"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.FinishAnyNormalLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ShopAnyPurchase"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.ShopAnyPurchase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuildDonateCount"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.GuildDonateCount);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuildDonateDiffItem"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.GuildDonateDiffItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuildHaveDonateItem"))
        {
          objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.GuildHaveDonateItem);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.GuildMissionTag!");
        objectTranslator.PushTPSDataGuildMissionTag(L, GuildMissionTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.GuildMissionTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
