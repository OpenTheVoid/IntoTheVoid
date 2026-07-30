// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataActivityTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataActivityTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ActivityType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ActivityType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ActivityType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ActivityType.Null);
    Utils.RegisterObject(L, translator, -4, "ShootingRange", (object) ActivityType.ShootingRange);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ActivityType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataActivityTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ActivityType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataActivityType(L, (ActivityType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataActivityType(L, ActivityType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ShootingRange"))
        {
          objectTranslator.PushTPSDataActivityType(L, ActivityType.ShootingRange);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ActivityType!");
        objectTranslator.PushTPSDataActivityType(L, ActivityType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ActivityType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
