// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialTestEnumWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialTestEnumWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TestEnum), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TestEnum), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TestEnum), L, (lua_CSFunction) null, 3, 0, 0);
    Utils.RegisterObject(L, translator, -4, "E1", (object) TestEnum.E1);
    Utils.RegisterObject(L, translator, -4, "E2", (object) TestEnum.E2);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TutorialTestEnumWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TestEnum), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTutorialTestEnum(L, (TestEnum) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "E1"))
        {
          objectTranslator.PushTutorialTestEnum(L, TestEnum.E1);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "E2"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for Tutorial.TestEnum!");
        objectTranslator.PushTutorialTestEnum(L, TestEnum.E2);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for Tutorial.TestEnum! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
