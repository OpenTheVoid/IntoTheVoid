// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaBuffFlagEnumWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaBuffFlagEnumWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BuffFlagEnum), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BuffFlagEnum), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BuffFlagEnum), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "AddFlag", (object) BuffFlagEnum.AddFlag);
    Utils.RegisterObject(L, translator, -4, "RemoveFlag", (object) BuffFlagEnum.RemoveFlag);
    Utils.RegisterObject(L, translator, -4, "ResetTimerFlag", (object) BuffFlagEnum.ResetTimerFlag);
    Utils.RegisterObject(L, translator, -4, "RefreshLayerFlag", (object) BuffFlagEnum.RefreshLayerFlag);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaBuffFlagEnumWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BuffFlagEnum), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaBuffFlagEnum(L, (BuffFlagEnum) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddFlag"))
        {
          objectTranslator.PushTPSLuaBuffFlagEnum(L, BuffFlagEnum.AddFlag);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RemoveFlag"))
        {
          objectTranslator.PushTPSLuaBuffFlagEnum(L, BuffFlagEnum.RemoveFlag);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ResetTimerFlag"))
        {
          objectTranslator.PushTPSLuaBuffFlagEnum(L, BuffFlagEnum.ResetTimerFlag);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RefreshLayerFlag"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.BuffFlagEnum!");
        objectTranslator.PushTPSLuaBuffFlagEnum(L, BuffFlagEnum.RefreshLayerFlag);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.BuffFlagEnum! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
