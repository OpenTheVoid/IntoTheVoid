// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaUIEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaUIEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (UIEvent), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (UIEvent), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (UIEvent), L, (lua_CSFunction) null, 16 /*0x10*/, 0, 0);
    Utils.RegisterObject(L, translator, -4, "OnOpen", (object) UIEvent.OnOpen);
    Utils.RegisterObject(L, translator, -4, "OnOpened", (object) UIEvent.OnOpened);
    Utils.RegisterObject(L, translator, -4, "OnRecycle", (object) UIEvent.OnRecycle);
    Utils.RegisterObject(L, translator, -4, "OnRecycled", (object) UIEvent.OnRecycled);
    Utils.RegisterObject(L, translator, -4, "OnClose", (object) UIEvent.OnClose);
    Utils.RegisterObject(L, translator, -4, "OnClosed", (object) UIEvent.OnClosed);
    Utils.RegisterObject(L, translator, -4, "OnHide", (object) UIEvent.OnHide);
    Utils.RegisterObject(L, translator, -4, "OnShow", (object) UIEvent.OnShow);
    Utils.RegisterObject(L, translator, -4, "OnInit", (object) UIEvent.OnInit);
    Utils.RegisterObject(L, translator, -4, "OnDestroy", (object) UIEvent.OnDestroy);
    Utils.RegisterObject(L, translator, -4, "OnRefresh", (object) UIEvent.OnRefresh);
    Utils.RegisterObject(L, translator, -4, "OnStartEnterAnim", (object) UIEvent.OnStartEnterAnim);
    Utils.RegisterObject(L, translator, -4, "OnCompleteEnterAnim", (object) UIEvent.OnCompleteEnterAnim);
    Utils.RegisterObject(L, translator, -4, "OnStartExitAnim", (object) UIEvent.OnStartExitAnim);
    Utils.RegisterObject(L, translator, -4, "OnCompleteExitAnim", (object) UIEvent.OnCompleteExitAnim);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaUIEventWrap.__CastFrom));
    Utils.EndClassRegister(typeof (UIEvent), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaUIEvent(L, (UIEvent) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnOpen"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnOpen);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnOpened"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnOpened);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnRecycle"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnRecycle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnRecycled"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnRecycled);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnClose"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnClose);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnClosed"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnClosed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnHide"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnHide);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnShow"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnShow);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnInit"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnInit);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnDestroy"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnDestroy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnRefresh"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnRefresh);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnStartEnterAnim"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnStartEnterAnim);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnCompleteEnterAnim"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnCompleteEnterAnim);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnStartExitAnim"))
        {
          objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnStartExitAnim);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnCompleteExitAnim"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.UIEvent!");
        objectTranslator.PushTPSLuaUIEvent(L, UIEvent.OnCompleteExitAnim);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.UIEvent! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
