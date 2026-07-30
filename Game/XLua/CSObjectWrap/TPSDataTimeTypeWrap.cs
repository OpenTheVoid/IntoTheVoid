// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTimeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTimeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TimeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TimeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TimeType), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TimeType.Null);
    Utils.RegisterObject(L, translator, -4, "Week", (object) TimeType.Week);
    Utils.RegisterObject(L, translator, -4, "Month", (object) TimeType.Month);
    Utils.RegisterObject(L, translator, -4, "Day", (object) TimeType.Day);
    Utils.RegisterObject(L, translator, -4, "Hour", (object) TimeType.Hour);
    Utils.RegisterObject(L, translator, -4, "Minute", (object) TimeType.Minute);
    Utils.RegisterObject(L, translator, -4, "Second", (object) TimeType.Second);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TimeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTimeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TimeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTimeType(L, (TimeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Week"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Week);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Month"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Month);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Day"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Day);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hour"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Hour);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Minute"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Minute);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Second"))
        {
          objectTranslator.PushTPSDataTimeType(L, TimeType.Second);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TimeType!");
        objectTranslator.PushTPSDataTimeType(L, TimeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TimeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
