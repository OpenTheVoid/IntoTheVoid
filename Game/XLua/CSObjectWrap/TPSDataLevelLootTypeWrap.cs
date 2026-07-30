// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelLootTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelLootTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LevelLootType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LevelLootType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LevelLootType), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LevelLootType.Null);
    Utils.RegisterObject(L, translator, -4, "Ccard", (object) LevelLootType.Ccard);
    Utils.RegisterObject(L, translator, -4, "Tcard1", (object) LevelLootType.Tcard1);
    Utils.RegisterObject(L, translator, -4, "Tcard2", (object) LevelLootType.Tcard2);
    Utils.RegisterObject(L, translator, -4, "Pcard", (object) LevelLootType.Pcard);
    Utils.RegisterObject(L, translator, -4, "Relic", (object) LevelLootType.Relic);
    Utils.RegisterObject(L, translator, -4, "Cupgrade", (object) LevelLootType.Cupgrade);
    Utils.RegisterObject(L, translator, -4, "Cure", (object) LevelLootType.Cure);
    Utils.RegisterObject(L, translator, -4, "RelicShop", (object) LevelLootType.RelicShop);
    Utils.RegisterObject(L, translator, -4, "RelicChest", (object) LevelLootType.RelicChest);
    Utils.RegisterObject(L, translator, -4, "ExCard", (object) LevelLootType.ExCard);
    Utils.RegisterObject(L, translator, -4, "Guarantee", (object) LevelLootType.Guarantee);
    Utils.RegisterObject(L, translator, -4, "Chest", (object) LevelLootType.Chest);
    Utils.RegisterObject(L, translator, -4, "PassReward", (object) LevelLootType.PassReward);
    Utils.RegisterObject(L, translator, -4, "Empty", (object) LevelLootType.Empty);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LevelLootType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLevelLootTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LevelLootType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLevelLootType(L, (LevelLootType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ccard"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Ccard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tcard1"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Tcard1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tcard2"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Tcard2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Pcard"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Pcard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Relic"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Relic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cupgrade"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Cupgrade);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cure"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Cure);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RelicShop"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.RelicShop);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RelicChest"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.RelicChest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ExCard"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.ExCard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Guarantee"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Guarantee);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chest"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Chest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PassReward"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.PassReward);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Empty"))
        {
          objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.Empty);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LevelLootType!");
        objectTranslator.PushTPSDataLevelLootType(L, LevelLootType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LevelLootType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
