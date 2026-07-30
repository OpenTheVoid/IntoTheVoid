// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningTweenTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningTweenTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (TweenType), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (TweenType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (TweenType), L, (lua_CSFunction) null, 4, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Tweener", (object) TweenType.Tweener);
    XLua.Utils.RegisterObject(L, translator, -4, "Sequence", (object) TweenType.Sequence);
    XLua.Utils.RegisterObject(L, translator, -4, "Callback", (object) TweenType.Callback);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningTweenTypeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (TweenType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningTweenType(L, (TweenType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tweener"))
        {
          objectTranslator.PushDGTweeningTweenType(L, TweenType.Tweener);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Sequence"))
        {
          objectTranslator.PushDGTweeningTweenType(L, TweenType.Sequence);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Callback"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.TweenType!");
        objectTranslator.PushDGTweeningTweenType(L, TweenType.Callback);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.TweenType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
