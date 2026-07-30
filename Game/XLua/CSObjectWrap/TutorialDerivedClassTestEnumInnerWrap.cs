// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialDerivedClassTestEnumInnerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialDerivedClassTestEnumInnerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DerivedClass.TestEnumInner), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DerivedClass.TestEnumInner), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DerivedClass.TestEnumInner), L, (lua_CSFunction) null, 3, 0, 0);
    Utils.RegisterObject(L, translator, -4, "E3", (object) DerivedClass.TestEnumInner.E3);
    Utils.RegisterObject(L, translator, -4, "E4", (object) DerivedClass.TestEnumInner.E4);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TutorialDerivedClassTestEnumInnerWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DerivedClass.TestEnumInner), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTutorialDerivedClassTestEnumInner(L, (DerivedClass.TestEnumInner) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "E3"))
        {
          objectTranslator.PushTutorialDerivedClassTestEnumInner(L, DerivedClass.TestEnumInner.E3);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "E4"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for Tutorial.DerivedClass.TestEnumInner!");
        objectTranslator.PushTutorialDerivedClassTestEnumInner(L, DerivedClass.TestEnumInner.E4);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for Tutorial.DerivedClass.TestEnumInner! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
