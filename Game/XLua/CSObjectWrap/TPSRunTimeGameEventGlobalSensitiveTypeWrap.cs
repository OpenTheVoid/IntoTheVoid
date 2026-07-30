// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeGameEventGlobalSensitiveTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeGameEventGlobalSensitiveTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GlobalSensitiveType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GlobalSensitiveType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GlobalSensitiveType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Low", (object) GlobalSensitiveType.Low);
    Utils.RegisterObject(L, translator, -4, "Middle", (object) GlobalSensitiveType.Middle);
    Utils.RegisterObject(L, translator, -4, "High", (object) GlobalSensitiveType.High);
    Utils.RegisterObject(L, translator, -4, "Custom", (object) GlobalSensitiveType.Custom);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeGameEventGlobalSensitiveTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GlobalSensitiveType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, (GlobalSensitiveType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Low"))
        {
          objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, GlobalSensitiveType.Low);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Middle"))
        {
          objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, GlobalSensitiveType.Middle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "High"))
        {
          objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, GlobalSensitiveType.High);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.GameEvent.GlobalSensitiveType!");
        objectTranslator.PushTPSRunTimeGameEventGlobalSensitiveType(L, GlobalSensitiveType.Custom);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.GameEvent.GlobalSensitiveType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
