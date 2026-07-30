// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.AnimTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class AnimTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AnimType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AnimType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AnimType), L, (lua_CSFunction) null, 19, 0, 0);
    Utils.RegisterObject(L, translator, -4, "LocalPosition", (object) AnimType.LocalPosition);
    Utils.RegisterObject(L, translator, -4, "Position", (object) AnimType.Position);
    Utils.RegisterObject(L, translator, -4, "LocalScale", (object) AnimType.LocalScale);
    Utils.RegisterObject(L, translator, -4, "LocalRotate", (object) AnimType.LocalRotate);
    Utils.RegisterObject(L, translator, -4, "Rotate", (object) AnimType.Rotate);
    Utils.RegisterObject(L, translator, -4, "LocalRotation", (object) AnimType.LocalRotation);
    Utils.RegisterObject(L, translator, -4, "Rotation", (object) AnimType.Rotation);
    Utils.RegisterObject(L, translator, -4, "Color", (object) AnimType.Color);
    Utils.RegisterObject(L, translator, -4, "Alpha", (object) AnimType.Alpha);
    Utils.RegisterObject(L, translator, -4, "UGUI_Color", (object) AnimType.UGUI_Color);
    Utils.RegisterObject(L, translator, -4, "UGUI_Alpha", (object) AnimType.UGUI_Alpha);
    Utils.RegisterObject(L, translator, -4, "UGUI_AnchoredPosition", (object) AnimType.UGUI_AnchoredPosition);
    Utils.RegisterObject(L, translator, -4, "UGUI_SizeDetal", (object) AnimType.UGUI_SizeDetal);
    Utils.RegisterObject(L, translator, -4, "Custom_Vector4", (object) AnimType.Custom_Vector4);
    Utils.RegisterObject(L, translator, -4, "Custom_Vector3", (object) AnimType.Custom_Vector3);
    Utils.RegisterObject(L, translator, -4, "Custom_Vector2", (object) AnimType.Custom_Vector2);
    Utils.RegisterObject(L, translator, -4, "Custom_Float", (object) AnimType.Custom_Float);
    Utils.RegisterObject(L, translator, -4, "Blink", (object) AnimType.Blink);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(AnimTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AnimType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushAnimType(L, (AnimType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LocalPosition"))
        {
          objectTranslator.PushAnimType(L, AnimType.LocalPosition);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Position"))
        {
          objectTranslator.PushAnimType(L, AnimType.Position);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LocalScale"))
        {
          objectTranslator.PushAnimType(L, AnimType.LocalScale);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LocalRotate"))
        {
          objectTranslator.PushAnimType(L, AnimType.LocalRotate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rotate"))
        {
          objectTranslator.PushAnimType(L, AnimType.Rotate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LocalRotation"))
        {
          objectTranslator.PushAnimType(L, AnimType.LocalRotation);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rotation"))
        {
          objectTranslator.PushAnimType(L, AnimType.Rotation);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Color"))
        {
          objectTranslator.PushAnimType(L, AnimType.Color);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Alpha"))
        {
          objectTranslator.PushAnimType(L, AnimType.Alpha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UGUI_Color"))
        {
          objectTranslator.PushAnimType(L, AnimType.UGUI_Color);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UGUI_Alpha"))
        {
          objectTranslator.PushAnimType(L, AnimType.UGUI_Alpha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UGUI_AnchoredPosition"))
        {
          objectTranslator.PushAnimType(L, AnimType.UGUI_AnchoredPosition);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UGUI_SizeDetal"))
        {
          objectTranslator.PushAnimType(L, AnimType.UGUI_SizeDetal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom_Vector4"))
        {
          objectTranslator.PushAnimType(L, AnimType.Custom_Vector4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom_Vector3"))
        {
          objectTranslator.PushAnimType(L, AnimType.Custom_Vector3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom_Vector2"))
        {
          objectTranslator.PushAnimType(L, AnimType.Custom_Vector2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom_Float"))
        {
          objectTranslator.PushAnimType(L, AnimType.Custom_Float);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Blink"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for AnimType!");
        objectTranslator.PushAnimType(L, AnimType.Blink);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for AnimType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
