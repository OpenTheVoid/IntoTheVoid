// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineAnimatorControllerParameterTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineAnimatorControllerParameterTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AnimatorControllerParameterType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AnimatorControllerParameterType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AnimatorControllerParameterType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Float", (object) AnimatorControllerParameterType.Float);
    Utils.RegisterObject(L, translator, -4, "Int", (object) AnimatorControllerParameterType.Int);
    Utils.RegisterObject(L, translator, -4, "Bool", (object) AnimatorControllerParameterType.Bool);
    Utils.RegisterObject(L, translator, -4, "Trigger", (object) AnimatorControllerParameterType.Trigger);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(UnityEngineAnimatorControllerParameterTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AnimatorControllerParameterType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, (AnimatorControllerParameterType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Float"))
        {
          objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, AnimatorControllerParameterType.Float);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Int"))
        {
          objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, AnimatorControllerParameterType.Int);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Bool"))
        {
          objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, AnimatorControllerParameterType.Bool);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Trigger"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for UnityEngine.AnimatorControllerParameterType!");
        objectTranslator.PushUnityEngineAnimatorControllerParameterType(L, AnimatorControllerParameterType.Trigger);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for UnityEngine.AnimatorControllerParameterType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
