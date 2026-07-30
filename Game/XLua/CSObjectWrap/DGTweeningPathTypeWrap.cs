// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningPathTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningPathTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (PathType), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (PathType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (PathType), L, (lua_CSFunction) null, 4, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Linear", (object) DG.Tweening.PathType.Linear);
    XLua.Utils.RegisterObject(L, translator, -4, "CatmullRom", (object) DG.Tweening.PathType.CatmullRom);
    XLua.Utils.RegisterObject(L, translator, -4, "CubicBezier", (object) DG.Tweening.PathType.CubicBezier);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningPathTypeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (PathType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningPathType(L, (DG.Tweening.PathType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Linear"))
        {
          objectTranslator.PushDGTweeningPathType(L, DG.Tweening.PathType.Linear);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CatmullRom"))
        {
          objectTranslator.PushDGTweeningPathType(L, DG.Tweening.PathType.CatmullRom);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CubicBezier"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.PathType!");
        objectTranslator.PushDGTweeningPathType(L, DG.Tweening.PathType.CubicBezier);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.PathType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
