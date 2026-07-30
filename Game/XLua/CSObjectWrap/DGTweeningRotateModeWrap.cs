// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningRotateModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningRotateModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (RotateMode), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (RotateMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (RotateMode), L, (lua_CSFunction) null, 5, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Fast", (object) RotateMode.Fast);
    XLua.Utils.RegisterObject(L, translator, -4, "FastBeyond360", (object) RotateMode.FastBeyond360);
    XLua.Utils.RegisterObject(L, translator, -4, "WorldAxisAdd", (object) RotateMode.WorldAxisAdd);
    XLua.Utils.RegisterObject(L, translator, -4, "LocalAxisAdd", (object) RotateMode.LocalAxisAdd);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningRotateModeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (RotateMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningRotateMode(L, (RotateMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fast"))
        {
          objectTranslator.PushDGTweeningRotateMode(L, RotateMode.Fast);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FastBeyond360"))
        {
          objectTranslator.PushDGTweeningRotateMode(L, RotateMode.FastBeyond360);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WorldAxisAdd"))
        {
          objectTranslator.PushDGTweeningRotateMode(L, RotateMode.WorldAxisAdd);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LocalAxisAdd"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.RotateMode!");
        objectTranslator.PushDGTweeningRotateMode(L, RotateMode.LocalAxisAdd);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.RotateMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
