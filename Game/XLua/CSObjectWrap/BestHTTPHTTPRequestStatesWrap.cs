// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.BestHTTPHTTPRequestStatesWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BestHTTP;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class BestHTTPHTTPRequestStatesWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (HTTPRequestStates), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (HTTPRequestStates), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (HTTPRequestStates), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Initial", (object) HTTPRequestStates.Initial);
    Utils.RegisterObject(L, translator, -4, "Queued", (object) HTTPRequestStates.Queued);
    Utils.RegisterObject(L, translator, -4, "Processing", (object) HTTPRequestStates.Processing);
    Utils.RegisterObject(L, translator, -4, "Finished", (object) HTTPRequestStates.Finished);
    Utils.RegisterObject(L, translator, -4, "Error", (object) HTTPRequestStates.Error);
    Utils.RegisterObject(L, translator, -4, "Aborted", (object) HTTPRequestStates.Aborted);
    Utils.RegisterObject(L, translator, -4, "ConnectionTimedOut", (object) HTTPRequestStates.ConnectionTimedOut);
    Utils.RegisterObject(L, translator, -4, "TimedOut", (object) HTTPRequestStates.TimedOut);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(BestHTTPHTTPRequestStatesWrap.__CastFrom));
    Utils.EndClassRegister(typeof (HTTPRequestStates), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushBestHTTPHTTPRequestStates(L, (HTTPRequestStates) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Initial"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Initial);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Queued"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Queued);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Processing"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Processing);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Finished"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Finished);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Error"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Error);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Aborted"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.Aborted);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ConnectionTimedOut"))
        {
          objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.ConnectionTimedOut);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TimedOut"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for BestHTTP.HTTPRequestStates!");
        objectTranslator.PushBestHTTPHTTPRequestStates(L, HTTPRequestStates.TimedOut);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for BestHTTP.HTTPRequestStates! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
