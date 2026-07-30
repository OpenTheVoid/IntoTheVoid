// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningPathModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningPathModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (PathMode), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (PathMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (PathMode), L, (lua_CSFunction) null, 5, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Ignore", (object) PathMode.Ignore);
    XLua.Utils.RegisterObject(L, translator, -4, "Full3D", (object) PathMode.Full3D);
    XLua.Utils.RegisterObject(L, translator, -4, "TopDown2D", (object) PathMode.TopDown2D);
    XLua.Utils.RegisterObject(L, translator, -4, "Sidescroller2D", (object) PathMode.Sidescroller2D);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningPathModeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (PathMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningPathMode(L, (PathMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ignore"))
        {
          objectTranslator.PushDGTweeningPathMode(L, PathMode.Ignore);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Full3D"))
        {
          objectTranslator.PushDGTweeningPathMode(L, PathMode.Full3D);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TopDown2D"))
        {
          objectTranslator.PushDGTweeningPathMode(L, PathMode.TopDown2D);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Sidescroller2D"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.PathMode!");
        objectTranslator.PushDGTweeningPathMode(L, PathMode.Sidescroller2D);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.PathMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
