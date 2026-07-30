// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.BestHTTPHTTPMethodsWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BestHTTP;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class BestHTTPHTTPMethodsWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (HTTPMethods), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (HTTPMethods), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (HTTPMethods), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Get", (object) HTTPMethods.Get);
    Utils.RegisterObject(L, translator, -4, "Head", (object) HTTPMethods.Head);
    Utils.RegisterObject(L, translator, -4, "Post", (object) HTTPMethods.Post);
    Utils.RegisterObject(L, translator, -4, "Put", (object) HTTPMethods.Put);
    Utils.RegisterObject(L, translator, -4, "Delete", (object) HTTPMethods.Delete);
    Utils.RegisterObject(L, translator, -4, "Patch", (object) HTTPMethods.Patch);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(BestHTTPHTTPMethodsWrap.__CastFrom));
    Utils.EndClassRegister(typeof (HTTPMethods), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushBestHTTPHTTPMethods(L, (HTTPMethods) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Get"))
        {
          objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Get);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Head"))
        {
          objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Head);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Post"))
        {
          objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Post);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Put"))
        {
          objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Put);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Delete"))
        {
          objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Delete);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Patch"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for BestHTTP.HTTPMethods!");
        objectTranslator.PushBestHTTPHTTPMethods(L, HTTPMethods.Patch);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for BestHTTP.HTTPMethods! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
