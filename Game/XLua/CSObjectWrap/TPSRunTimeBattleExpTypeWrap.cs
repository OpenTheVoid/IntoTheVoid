// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeBattleExpTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Battle;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeBattleExpTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ExpType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ExpType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ExpType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) ExpType.Weapon);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) ExpType.Frame);
    Utils.RegisterObject(L, translator, -4, "Mecha", (object) ExpType.Mecha);
    Utils.RegisterObject(L, translator, -4, "Servant", (object) ExpType.Servant);
    Utils.RegisterObject(L, translator, -4, "Pet", (object) ExpType.Pet);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeBattleExpTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ExpType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeBattleExpType(L, (ExpType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSRunTimeBattleExpType(L, ExpType.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSRunTimeBattleExpType(L, ExpType.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mecha"))
        {
          objectTranslator.PushTPSRunTimeBattleExpType(L, ExpType.Mecha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Servant"))
        {
          objectTranslator.PushTPSRunTimeBattleExpType(L, ExpType.Servant);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Pet"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.Battle.ExpType!");
        objectTranslator.PushTPSRunTimeBattleExpType(L, ExpType.Pet);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.Battle.ExpType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
