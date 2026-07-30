// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPushpinTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPushpinTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PushpinType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PushpinType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PushpinType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PushpinType.Null);
    Utils.RegisterObject(L, translator, -4, "Teleport", (object) PushpinType.Teleport);
    Utils.RegisterObject(L, translator, -4, "NearTP", (object) PushpinType.NearTP);
    Utils.RegisterObject(L, translator, -4, "FloorHideTP", (object) PushpinType.FloorHideTP);
    Utils.RegisterObject(L, translator, -4, "FloorHideNearTP", (object) PushpinType.FloorHideNearTP);
    Utils.RegisterObject(L, translator, -4, "GuideLine", (object) PushpinType.GuideLine);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PushpinType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPushpinTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PushpinType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPushpinType(L, (PushpinType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Teleport"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.Teleport);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NearTP"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.NearTP);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FloorHideTP"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.FloorHideTP);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FloorHideNearTP"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.FloorHideNearTP);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuideLine"))
        {
          objectTranslator.PushTPSDataPushpinType(L, PushpinType.GuideLine);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PushpinType!");
        objectTranslator.PushTPSDataPushpinType(L, PushpinType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PushpinType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
