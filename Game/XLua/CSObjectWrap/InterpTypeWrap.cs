// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InterpTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InterpTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (InterpType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (InterpType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (InterpType), L, (lua_CSFunction) null, 34, 0, 0);
    Utils.RegisterEnumType(L, typeof (InterpType));
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(InterpTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (InterpType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushInterpType(L, (InterpType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        try
        {
          objectTranslator.TranslateToEnumToTop(L, typeof (InterpType), 1);
          break;
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"cast to {typeof (InterpType)?.ToString()} exception:{ex?.ToString()}");
        }
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for InterpType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
