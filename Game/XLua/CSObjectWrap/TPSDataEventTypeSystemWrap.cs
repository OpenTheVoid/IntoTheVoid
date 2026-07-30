// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEventTypeSystemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEventTypeSystemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EventTypeSystem), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EventTypeSystem), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EventTypeSystem), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EventTypeSystem.Null);
    Utils.RegisterObject(L, translator, -4, "EventInfinite", (object) EventTypeSystem.EventInfinite);
    Utils.RegisterObject(L, translator, -4, "EventInterval", (object) EventTypeSystem.EventInterval);
    Utils.RegisterObject(L, translator, -4, "EventTrigger", (object) EventTypeSystem.EventTrigger);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EventTypeSystem.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEventTypeSystemWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EventTypeSystem), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEventTypeSystem(L, (EventTypeSystem) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEventTypeSystem(L, EventTypeSystem.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EventInfinite"))
        {
          objectTranslator.PushTPSDataEventTypeSystem(L, EventTypeSystem.EventInfinite);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EventInterval"))
        {
          objectTranslator.PushTPSDataEventTypeSystem(L, EventTypeSystem.EventInterval);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EventTrigger"))
        {
          objectTranslator.PushTPSDataEventTypeSystem(L, EventTypeSystem.EventTrigger);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EventTypeSystem!");
        objectTranslator.PushTPSDataEventTypeSystem(L, EventTypeSystem.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EventTypeSystem! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
