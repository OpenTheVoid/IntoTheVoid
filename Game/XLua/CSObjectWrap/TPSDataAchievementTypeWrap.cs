// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAchievementTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAchievementTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AchievementType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AchievementType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AchievementType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AchievementType.Null);
    Utils.RegisterObject(L, translator, -4, "CreepKill", (object) AchievementType.CreepKill);
    Utils.RegisterObject(L, translator, -4, "CharDied", (object) AchievementType.CharDied);
    Utils.RegisterObject(L, translator, -4, "BattleTime", (object) AchievementType.BattleTime);
    Utils.RegisterObject(L, translator, -4, "CurrentHp", (object) AchievementType.CurrentHp);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AchievementType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAchievementTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AchievementType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAchievementType(L, (AchievementType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAchievementType(L, AchievementType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CreepKill"))
        {
          objectTranslator.PushTPSDataAchievementType(L, AchievementType.CreepKill);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CharDied"))
        {
          objectTranslator.PushTPSDataAchievementType(L, AchievementType.CharDied);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BattleTime"))
        {
          objectTranslator.PushTPSDataAchievementType(L, AchievementType.BattleTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CurrentHp"))
        {
          objectTranslator.PushTPSDataAchievementType(L, AchievementType.CurrentHp);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AchievementType!");
        objectTranslator.PushTPSDataAchievementType(L, AchievementType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AchievementType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
