// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillModuleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillModuleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillModule), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillModule), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillModule), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillModule.Null);
    Utils.RegisterObject(L, translator, -4, "Char", (object) SkillModule.Char);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) SkillModule.Enemy);
    Utils.RegisterObject(L, translator, -4, "Drone", (object) SkillModule.Drone);
    Utils.RegisterObject(L, translator, -4, "Envmt", (object) SkillModule.Envmt);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) SkillModule.Weapon);
    Utils.RegisterObject(L, translator, -4, "Interaction", (object) SkillModule.Interaction);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillModule.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillModuleWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillModule), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillModule(L, (SkillModule) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Char"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Char);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drone"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Drone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Envmt"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Envmt);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interaction"))
        {
          objectTranslator.PushTPSDataSkillModule(L, SkillModule.Interaction);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillModule!");
        objectTranslator.PushTPSDataSkillModule(L, SkillModule.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillModule! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
