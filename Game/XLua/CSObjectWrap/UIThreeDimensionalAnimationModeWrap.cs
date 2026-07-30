// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalAnimationModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalAnimationModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AnimationMode), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AnimationMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AnimationMode), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "None", (object) AnimationMode.None);
    Utils.RegisterObject(L, translator, -4, "AnimatorController", (object) AnimationMode.AnimatorController);
    Utils.RegisterObject(L, translator, -4, "PlayableAPI", (object) AnimationMode.PlayableAPI);
    Utils.RegisterObject(L, translator, -4, "MixPlayableAPI", (object) AnimationMode.MixPlayableAPI);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(UIThreeDimensionalAnimationModeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AnimationMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushUIThreeDimensionalAnimationMode(L, (AnimationMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushUIThreeDimensionalAnimationMode(L, AnimationMode.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AnimatorController"))
        {
          objectTranslator.PushUIThreeDimensionalAnimationMode(L, AnimationMode.AnimatorController);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayableAPI"))
        {
          objectTranslator.PushUIThreeDimensionalAnimationMode(L, AnimationMode.PlayableAPI);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MixPlayableAPI"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for UI.ThreeDimensional.AnimationMode!");
        objectTranslator.PushUIThreeDimensionalAnimationMode(L, AnimationMode.MixPlayableAPI);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for UI.ThreeDimensional.AnimationMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
