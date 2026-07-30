// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSpawnerTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSpawnerTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SpawnerType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SpawnerType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SpawnerType), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SpawnerType.Null);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) SpawnerType.Enemy);
    Utils.RegisterObject(L, translator, -4, "Entity", (object) SpawnerType.Entity);
    Utils.RegisterObject(L, translator, -4, "Boss", (object) SpawnerType.Boss);
    Utils.RegisterObject(L, translator, -4, "MiniBoss", (object) SpawnerType.MiniBoss);
    Utils.RegisterObject(L, translator, -4, "Trash", (object) SpawnerType.Trash);
    Utils.RegisterObject(L, translator, -4, "Trap", (object) SpawnerType.Trap);
    Utils.RegisterObject(L, translator, -4, "Challenge", (object) SpawnerType.Challenge);
    Utils.RegisterObject(L, translator, -4, "Interaction", (object) SpawnerType.Interaction);
    Utils.RegisterObject(L, translator, -4, "VastLandRogue", (object) SpawnerType.VastLandRogue);
    Utils.RegisterObject(L, translator, -4, "FarEnemy", (object) SpawnerType.FarEnemy);
    Utils.RegisterObject(L, translator, -4, "Bounty", (object) SpawnerType.Bounty);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SpawnerType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSpawnerTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SpawnerType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSpawnerType(L, (SpawnerType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Entity"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Entity);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Boss"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Boss);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MiniBoss"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.MiniBoss);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Trash"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Trash);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Trap"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Trap);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Challenge"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Challenge);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interaction"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Interaction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "VastLandRogue"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.VastLandRogue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FarEnemy"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.FarEnemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Bounty"))
        {
          objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.Bounty);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SpawnerType!");
        objectTranslator.PushTPSDataSpawnerType(L, SpawnerType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SpawnerType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
