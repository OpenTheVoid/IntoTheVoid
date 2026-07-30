// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWeaponTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWeaponTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (WeaponType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (WeaponType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (WeaponType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) WeaponType.Null);
    Utils.RegisterObject(L, translator, -4, "WeaponDmg", (object) WeaponType.WeaponDmg);
    Utils.RegisterObject(L, translator, -4, "WeaponCharge", (object) WeaponType.WeaponCharge);
    Utils.RegisterObject(L, translator, -4, "WeaponRange", (object) WeaponType.WeaponRange);
    Utils.RegisterObject(L, translator, -4, "WeaponHeavy", (object) WeaponType.WeaponHeavy);
    Utils.RegisterObject(L, translator, -4, "WeaponMain", (object) WeaponType.WeaponMain);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) WeaponType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataWeaponTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (WeaponType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataWeaponType(L, (WeaponType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponDmg"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.WeaponDmg);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponCharge"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.WeaponCharge);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponRange"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.WeaponRange);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponHeavy"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.WeaponHeavy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponMain"))
        {
          objectTranslator.PushTPSDataWeaponType(L, WeaponType.WeaponMain);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.WeaponType!");
        objectTranslator.PushTPSDataWeaponType(L, WeaponType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.WeaponType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
