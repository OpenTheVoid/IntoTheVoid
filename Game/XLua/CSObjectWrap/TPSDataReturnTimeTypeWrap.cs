// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataReturnTimeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataReturnTimeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ReturnTimeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ReturnTimeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ReturnTimeType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ReturnTimeType.Null);
    Utils.RegisterObject(L, translator, -4, "MonthReturn", (object) ReturnTimeType.MonthReturn);
    Utils.RegisterObject(L, translator, -4, "SeasonReturn", (object) ReturnTimeType.SeasonReturn);
    Utils.RegisterObject(L, translator, -4, "HalfYearReturn", (object) ReturnTimeType.HalfYearReturn);
    Utils.RegisterObject(L, translator, -4, "YearReturn", (object) ReturnTimeType.YearReturn);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ReturnTimeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataReturnTimeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ReturnTimeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataReturnTimeType(L, (ReturnTimeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MonthReturn"))
        {
          objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.MonthReturn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SeasonReturn"))
        {
          objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.SeasonReturn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HalfYearReturn"))
        {
          objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.HalfYearReturn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "YearReturn"))
        {
          objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.YearReturn);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ReturnTimeType!");
        objectTranslator.PushTPSDataReturnTimeType(L, ReturnTimeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ReturnTimeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
