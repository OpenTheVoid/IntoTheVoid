// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBuffTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBuffTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BuffType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BuffType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BuffType), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BuffType.Null);
    Utils.RegisterObject(L, translator, -4, "Buff", (object) BuffType.Buff);
    Utils.RegisterObject(L, translator, -4, "Debuff", (object) BuffType.Debuff);
    Utils.RegisterObject(L, translator, -4, "Relic", (object) BuffType.Relic);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) BuffType.Enemy);
    Utils.RegisterObject(L, translator, -4, "Cardbuff", (object) BuffType.Cardbuff);
    Utils.RegisterObject(L, translator, -4, "Dmg0", (object) BuffType.Dmg0);
    Utils.RegisterObject(L, translator, -4, "Dmg1", (object) BuffType.Dmg1);
    Utils.RegisterObject(L, translator, -4, "Dmg2", (object) BuffType.Dmg2);
    Utils.RegisterObject(L, translator, -4, "Dmg3", (object) BuffType.Dmg3);
    Utils.RegisterObject(L, translator, -4, "Dmg4", (object) BuffType.Dmg4);
    Utils.RegisterObject(L, translator, -4, "Dmg5", (object) BuffType.Dmg5);
    Utils.RegisterObject(L, translator, -4, "Dmg6", (object) BuffType.Dmg6);
    Utils.RegisterObject(L, translator, -4, "Mod", (object) BuffType.Mod);
    Utils.RegisterObject(L, translator, -4, "State", (object) BuffType.State);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BuffType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBuffTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BuffType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBuffType(L, (BuffType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Buff"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Buff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Debuff"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Debuff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Relic"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Relic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cardbuff"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Cardbuff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg0"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg1"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg2"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg3"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg4"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg5"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg6"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Dmg6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mod"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.Mod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "State"))
        {
          objectTranslator.PushTPSDataBuffType(L, BuffType.State);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BuffType!");
        objectTranslator.PushTPSDataBuffType(L, BuffType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BuffType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
