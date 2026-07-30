// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTimeEnterCDWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTimeEnterCDWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TimeEnterCD), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TimeEnterCD), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TimeEnterCD), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TimeEnterCD.Null);
    Utils.RegisterObject(L, translator, -4, "Completed", (object) TimeEnterCD.Completed);
    Utils.RegisterObject(L, translator, -4, "Clicked", (object) TimeEnterCD.Clicked);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TimeEnterCD.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTimeEnterCDWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TimeEnterCD), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTimeEnterCD(L, (TimeEnterCD) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTimeEnterCD(L, TimeEnterCD.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Completed"))
        {
          objectTranslator.PushTPSDataTimeEnterCD(L, TimeEnterCD.Completed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Clicked"))
        {
          objectTranslator.PushTPSDataTimeEnterCD(L, TimeEnterCD.Clicked);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TimeEnterCD!");
        objectTranslator.PushTPSDataTimeEnterCD(L, TimeEnterCD.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TimeEnterCD! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
