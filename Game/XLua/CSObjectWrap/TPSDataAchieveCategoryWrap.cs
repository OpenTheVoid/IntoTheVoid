// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAchieveCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAchieveCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AchieveCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AchieveCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AchieveCategory), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AchieveCategory.Null);
    Utils.RegisterObject(L, translator, -4, "MainFlow", (object) AchieveCategory.MainFlow);
    Utils.RegisterObject(L, translator, -4, "Challenge", (object) AchieveCategory.Challenge);
    Utils.RegisterObject(L, translator, -4, "Special", (object) AchieveCategory.Special);
    Utils.RegisterObject(L, translator, -4, "Transaction", (object) AchieveCategory.Transaction);
    Utils.RegisterObject(L, translator, -4, "Build", (object) AchieveCategory.Build);
    Utils.RegisterObject(L, translator, -4, "MR", (object) AchieveCategory.MR);
    Utils.RegisterObject(L, translator, -4, "Level", (object) AchieveCategory.Level);
    Utils.RegisterObject(L, translator, -4, "Daily", (object) AchieveCategory.Daily);
    Utils.RegisterObject(L, translator, -4, "System", (object) AchieveCategory.System);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AchieveCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAchieveCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AchieveCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAchieveCategory(L, (AchieveCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MainFlow"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.MainFlow);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Challenge"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Challenge);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Special"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Special);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Transaction"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Transaction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Build"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Build);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MR"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.MR);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Level"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Level);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Daily"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.Daily);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "System"))
        {
          objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.System);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AchieveCategory!");
        objectTranslator.PushTPSDataAchieveCategory(L, AchieveCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AchieveCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
