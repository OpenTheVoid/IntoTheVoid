// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeBattleCalculateOperateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Battle;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeBattleCalculateOperateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CalculateOperateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CalculateOperateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CalculateOperateType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "ToBeContinue", (object) CalculateOperateType.ToBeContinue);
    Utils.RegisterObject(L, translator, -4, "BackToMain", (object) CalculateOperateType.BackToMain);
    Utils.RegisterObject(L, translator, -4, "EndOfTime", (object) CalculateOperateType.EndOfTime);
    Utils.RegisterObject(L, translator, -4, "RepeatFight", (object) CalculateOperateType.RepeatFight);
    Utils.RegisterObject(L, translator, -4, "AfkToMap", (object) CalculateOperateType.AfkToMap);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeBattleCalculateOperateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CalculateOperateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, (CalculateOperateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ToBeContinue"))
        {
          objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, CalculateOperateType.ToBeContinue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BackToMain"))
        {
          objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, CalculateOperateType.BackToMain);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EndOfTime"))
        {
          objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, CalculateOperateType.EndOfTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RepeatFight"))
        {
          objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, CalculateOperateType.RepeatFight);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkToMap"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.Battle.CalculateOperateType!");
        objectTranslator.PushTPSRunTimeBattleCalculateOperateType(L, CalculateOperateType.AfkToMap);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.Battle.CalculateOperateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
