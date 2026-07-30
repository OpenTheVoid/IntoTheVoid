// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningAutoPlayWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningAutoPlayWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (AutoPlay), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (AutoPlay), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (AutoPlay), L, (lua_CSFunction) null, 5, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "None", (object) AutoPlay.None);
    XLua.Utils.RegisterObject(L, translator, -4, "AutoPlaySequences", (object) AutoPlay.AutoPlaySequences);
    XLua.Utils.RegisterObject(L, translator, -4, "AutoPlayTweeners", (object) AutoPlay.AutoPlayTweeners);
    XLua.Utils.RegisterObject(L, translator, -4, "All", (object) AutoPlay.All);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningAutoPlayWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (AutoPlay), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningAutoPlay(L, (AutoPlay) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushDGTweeningAutoPlay(L, AutoPlay.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AutoPlaySequences"))
        {
          objectTranslator.PushDGTweeningAutoPlay(L, AutoPlay.AutoPlaySequences);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AutoPlayTweeners"))
        {
          objectTranslator.PushDGTweeningAutoPlay(L, AutoPlay.AutoPlayTweeners);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "All"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.AutoPlay!");
        objectTranslator.PushDGTweeningAutoPlay(L, AutoPlay.All);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.AutoPlay! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
