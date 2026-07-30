// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDirectorTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDirectorTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DirectorType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DirectorType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DirectorType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DirectorType.Null);
    Utils.RegisterObject(L, translator, -4, "Instantaneous", (object) DirectorType.Instantaneous);
    Utils.RegisterObject(L, translator, -4, "Continuous", (object) DirectorType.Continuous);
    Utils.RegisterObject(L, translator, -4, "InstantaneousBoss", (object) DirectorType.InstantaneousBoss);
    Utils.RegisterObject(L, translator, -4, "ContinuousFast", (object) DirectorType.ContinuousFast);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DirectorType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDirectorTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DirectorType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDirectorType(L, (DirectorType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDirectorType(L, DirectorType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Instantaneous"))
        {
          objectTranslator.PushTPSDataDirectorType(L, DirectorType.Instantaneous);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Continuous"))
        {
          objectTranslator.PushTPSDataDirectorType(L, DirectorType.Continuous);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InstantaneousBoss"))
        {
          objectTranslator.PushTPSDataDirectorType(L, DirectorType.InstantaneousBoss);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ContinuousFast"))
        {
          objectTranslator.PushTPSDataDirectorType(L, DirectorType.ContinuousFast);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DirectorType!");
        objectTranslator.PushTPSDataDirectorType(L, DirectorType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DirectorType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
