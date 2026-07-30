// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataStatsCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataStatsCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (StatsCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (StatsCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (StatsCategory), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) StatsCategory.Null);
    Utils.RegisterObject(L, translator, -4, "StatsMainFlow", (object) StatsCategory.StatsMainFlow);
    Utils.RegisterObject(L, translator, -4, "StatsLevel", (object) StatsCategory.StatsLevel);
    Utils.RegisterObject(L, translator, -4, "StatsChallenge", (object) StatsCategory.StatsChallenge);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) StatsCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataStatsCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (StatsCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataStatsCategory(L, (StatsCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataStatsCategory(L, StatsCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StatsMainFlow"))
        {
          objectTranslator.PushTPSDataStatsCategory(L, StatsCategory.StatsMainFlow);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StatsLevel"))
        {
          objectTranslator.PushTPSDataStatsCategory(L, StatsCategory.StatsLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StatsChallenge"))
        {
          objectTranslator.PushTPSDataStatsCategory(L, StatsCategory.StatsChallenge);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.StatsCategory!");
        objectTranslator.PushTPSDataStatsCategory(L, StatsCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.StatsCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
