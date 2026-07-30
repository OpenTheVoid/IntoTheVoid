// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSNetNetworkStateWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Net;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSNetNetworkStateWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (NetworkState), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (NetworkState), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (NetworkState), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "ReadlyConnect", (object) NetworkState.ReadlyConnect);
    Utils.RegisterObject(L, translator, -4, "Connecting", (object) NetworkState.Connecting);
    Utils.RegisterObject(L, translator, -4, "Connected", (object) NetworkState.Connected);
    Utils.RegisterObject(L, translator, -4, "ConnectBreak", (object) NetworkState.ConnectBreak);
    Utils.RegisterObject(L, translator, -4, "FaildToConnect", (object) NetworkState.FaildToConnect);
    Utils.RegisterObject(L, translator, -4, "NetworkError", (object) NetworkState.NetworkError);
    Utils.RegisterObject(L, translator, -4, "HandShakeing", (object) NetworkState.HandShakeing);
    Utils.RegisterObject(L, translator, -4, "HandShaked", (object) NetworkState.HandShaked);
    Utils.RegisterObject(L, translator, -4, "EntryConnected", (object) NetworkState.EntryConnected);
    Utils.RegisterObject(L, translator, -4, "InConnecting", (object) NetworkState.InConnecting);
    Utils.RegisterObject(L, translator, -4, "NetBreaked", (object) NetworkState.NetBreaked);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSNetNetworkStateWrap.__CastFrom));
    Utils.EndClassRegister(typeof (NetworkState), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSNetNetworkState(L, (NetworkState) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReadlyConnect"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.ReadlyConnect);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Connecting"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.Connecting);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Connected"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.Connected);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ConnectBreak"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.ConnectBreak);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FaildToConnect"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.FaildToConnect);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NetworkError"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.NetworkError);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandShakeing"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.HandShakeing);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HandShaked"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.HandShaked);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntryConnected"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.EntryConnected);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InConnecting"))
        {
          objectTranslator.PushTPSNetNetworkState(L, NetworkState.InConnecting);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NetBreaked"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Net.NetworkState!");
        objectTranslator.PushTPSNetNetworkState(L, NetworkState.NetBreaked);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Net.NetworkState! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
