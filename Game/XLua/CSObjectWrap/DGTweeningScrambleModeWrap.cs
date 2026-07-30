// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningScrambleModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningScrambleModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (ScrambleMode), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (ScrambleMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (ScrambleMode), L, (lua_CSFunction) null, 7, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "None", (object) ScrambleMode.None);
    XLua.Utils.RegisterObject(L, translator, -4, "All", (object) ScrambleMode.All);
    XLua.Utils.RegisterObject(L, translator, -4, "Uppercase", (object) ScrambleMode.Uppercase);
    XLua.Utils.RegisterObject(L, translator, -4, "Lowercase", (object) ScrambleMode.Lowercase);
    XLua.Utils.RegisterObject(L, translator, -4, "Numerals", (object) ScrambleMode.Numerals);
    XLua.Utils.RegisterObject(L, translator, -4, "Custom", (object) ScrambleMode.Custom);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningScrambleModeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (ScrambleMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningScrambleMode(L, (ScrambleMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "All"))
        {
          objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.All);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Uppercase"))
        {
          objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.Uppercase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Lowercase"))
        {
          objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.Lowercase);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Numerals"))
        {
          objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.Numerals);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.ScrambleMode!");
        objectTranslator.PushDGTweeningScrambleMode(L, ScrambleMode.Custom);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.ScrambleMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
