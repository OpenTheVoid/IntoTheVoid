// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLimitsTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLimitsTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LimitsType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LimitsType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LimitsType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LimitsType.Null);
    Utils.RegisterObject(L, translator, -4, "ALL", (object) LimitsType.ALL);
    Utils.RegisterObject(L, translator, -4, "TowerLevel", (object) LimitsType.TowerLevel);
    Utils.RegisterObject(L, translator, -4, "ExceptBase", (object) LimitsType.ExceptBase);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LimitsType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLimitsTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LimitsType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLimitsType(L, (LimitsType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLimitsType(L, LimitsType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ALL"))
        {
          objectTranslator.PushTPSDataLimitsType(L, LimitsType.ALL);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TowerLevel"))
        {
          objectTranslator.PushTPSDataLimitsType(L, LimitsType.TowerLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ExceptBase"))
        {
          objectTranslator.PushTPSDataLimitsType(L, LimitsType.ExceptBase);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LimitsType!");
        objectTranslator.PushTPSDataLimitsType(L, LimitsType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LimitsType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
