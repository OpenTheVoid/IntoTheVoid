// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDungeonAlternateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDungeonAlternateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DungeonAlternateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DungeonAlternateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DungeonAlternateType), L, (lua_CSFunction) null, 15, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DungeonAlternateType.Null);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_Permanent", (object) DungeonAlternateType.HandBookDungeon_Permanent);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_Challenge", (object) DungeonAlternateType.HandBookDungeon_Challenge);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_TimeLimit", (object) DungeonAlternateType.HandBookDungeon_TimeLimit);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_SpecialGift", (object) DungeonAlternateType.HandBookDungeon_SpecialGift);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_PlaceRotate", (object) DungeonAlternateType.HandBookDungeon_PlaceRotate);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_DailyParadox", (object) DungeonAlternateType.HandBookDungeon_DailyParadox);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_ParadoxZone", (object) DungeonAlternateType.HandBookDungeon_ParadoxZone);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_AngelStrike", (object) DungeonAlternateType.HandBookDungeon_AngelStrike);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_OverrideNode", (object) DungeonAlternateType.HandBookDungeon_OverrideNode);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_RewardLevel", (object) DungeonAlternateType.HandBookDungeon_RewardLevel);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_NightmarishInvasion", (object) DungeonAlternateType.HandBookDungeon_NightmarishInvasion);
    Utils.RegisterObject(L, translator, -4, "HandBookDungeon_ExtremeTest", (object) DungeonAlternateType.HandBookDungeon_ExtremeTest);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DungeonAlternateType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDungeonAlternateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DungeonAlternateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDungeonAlternateType(L, (DungeonAlternateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_Permanent"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_Permanent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_Challenge"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_Challenge);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_TimeLimit"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_TimeLimit);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_SpecialGift"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_SpecialGift);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_PlaceRotate"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_PlaceRotate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_DailyParadox"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_DailyParadox);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_ParadoxZone"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_ParadoxZone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_AngelStrike"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_AngelStrike);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_OverrideNode"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_OverrideNode);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_RewardLevel"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_RewardLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_NightmarishInvasion"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_NightmarishInvasion);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandBookDungeon_ExtremeTest"))
        {
          objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.HandBookDungeon_ExtremeTest);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DungeonAlternateType!");
        objectTranslator.PushTPSDataDungeonAlternateType(L, DungeonAlternateType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DungeonAlternateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
