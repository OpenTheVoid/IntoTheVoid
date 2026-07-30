// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillInteractiveWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillInteractiveWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillInteractive), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillInteractive), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillInteractive), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillInteractive.Null);
    Utils.RegisterObject(L, translator, -4, "MoveMode", (object) SkillInteractive.MoveMode);
    Utils.RegisterObject(L, translator, -4, "RunMode", (object) SkillInteractive.RunMode);
    Utils.RegisterObject(L, translator, -4, "Press", (object) SkillInteractive.Press);
    Utils.RegisterObject(L, translator, -4, "Release", (object) SkillInteractive.Release);
    Utils.RegisterObject(L, translator, -4, "Passivity", (object) SkillInteractive.Passivity);
    Utils.RegisterObject(L, translator, -4, "Accumulate", (object) SkillInteractive.Accumulate);
    Utils.RegisterObject(L, translator, -4, "Click", (object) SkillInteractive.Click);
    Utils.RegisterObject(L, translator, -4, "Down", (object) SkillInteractive.Down);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillInteractive.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillInteractiveWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillInteractive), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillInteractive(L, (SkillInteractive) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MoveMode"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.MoveMode);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RunMode"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.RunMode);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Press"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Press);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Release"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Release);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Passivity"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Passivity);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Accumulate"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Accumulate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Click"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Click);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Down"))
        {
          objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.Down);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillInteractive!");
        objectTranslator.PushTPSDataSkillInteractive(L, SkillInteractive.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillInteractive! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
