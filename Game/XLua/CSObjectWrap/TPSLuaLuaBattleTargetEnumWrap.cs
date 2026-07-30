// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaLuaBattleTargetEnumWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaLuaBattleTargetEnumWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LuaBattleTargetEnum), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LuaBattleTargetEnum), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LuaBattleTargetEnum), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LuaBattleTargetEnum.Null);
    Utils.RegisterObject(L, translator, -4, "Boss", (object) LuaBattleTargetEnum.Boss);
    Utils.RegisterObject(L, translator, -4, "Drone", (object) LuaBattleTargetEnum.Drone);
    Utils.RegisterObject(L, translator, -4, "Character", (object) LuaBattleTargetEnum.Character);
    Utils.RegisterObject(L, translator, -4, "Team", (object) LuaBattleTargetEnum.Team);
    Utils.RegisterObject(L, translator, -4, "Player", (object) LuaBattleTargetEnum.Player);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaLuaBattleTargetEnumWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LuaBattleTargetEnum), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, (LuaBattleTargetEnum) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Boss"))
        {
          objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Boss);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drone"))
        {
          objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Drone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Character"))
        {
          objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Character);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Team"))
        {
          objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Team);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Player"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.LuaBattleTargetEnum!");
        objectTranslator.PushTPSLuaLuaBattleTargetEnum(L, LuaBattleTargetEnum.Player);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.LuaBattleTargetEnum! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
