// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAchieveCompleteTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAchieveCompleteTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AchieveCompleteType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AchieveCompleteType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AchieveCompleteType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AchieveCompleteType.Null);
    Utils.RegisterObject(L, translator, -4, "ServerCondition", (object) AchieveCompleteType.ServerCondition);
    Utils.RegisterObject(L, translator, -4, "QuestLink", (object) AchieveCompleteType.QuestLink);
    Utils.RegisterObject(L, translator, -4, "QuestCondition", (object) AchieveCompleteType.QuestCondition);
    Utils.RegisterObject(L, translator, -4, "AchievementCondition", (object) AchieveCompleteType.AchievementCondition);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AchieveCompleteType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAchieveCompleteTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AchieveCompleteType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAchieveCompleteType(L, (AchieveCompleteType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ServerCondition"))
        {
          objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.ServerCondition);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QuestLink"))
        {
          objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.QuestLink);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QuestCondition"))
        {
          objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.QuestCondition);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AchievementCondition"))
        {
          objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.AchievementCondition);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AchieveCompleteType!");
        objectTranslator.PushTPSDataAchieveCompleteType(L, AchieveCompleteType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AchieveCompleteType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
