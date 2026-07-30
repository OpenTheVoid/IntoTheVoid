// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaUseInterTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaUseInterTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (UseInterType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (UseInterType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (UseInterType), L, (lua_CSFunction) null, 3, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Fungus", (object) UseInterType.Fungus);
    Utils.RegisterObject(L, translator, -4, "RelicDrop", (object) UseInterType.RelicDrop);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaUseInterTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (UseInterType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaUseInterType(L, (UseInterType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fungus"))
        {
          objectTranslator.PushTPSLuaUseInterType(L, UseInterType.Fungus);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RelicDrop"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.UseInterType!");
        objectTranslator.PushTPSLuaUseInterType(L, UseInterType.RelicDrop);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.UseInterType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
