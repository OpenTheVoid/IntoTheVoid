// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEventInfiniteTimeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEventInfiniteTimeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EventInfiniteTimeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EventInfiniteTimeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EventInfiniteTimeType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EventInfiniteTimeType.Null);
    Utils.RegisterObject(L, translator, -4, "Event", (object) EventInfiniteTimeType.Event);
    Utils.RegisterObject(L, translator, -4, "Shop", (object) EventInfiniteTimeType.Shop);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EventInfiniteTimeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEventInfiniteTimeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EventInfiniteTimeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEventInfiniteTimeType(L, (EventInfiniteTimeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEventInfiniteTimeType(L, EventInfiniteTimeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Event"))
        {
          objectTranslator.PushTPSDataEventInfiniteTimeType(L, EventInfiniteTimeType.Event);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Shop"))
        {
          objectTranslator.PushTPSDataEventInfiniteTimeType(L, EventInfiniteTimeType.Shop);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EventInfiniteTimeType!");
        objectTranslator.PushTPSDataEventInfiniteTimeType(L, EventInfiniteTimeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EventInfiniteTimeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
