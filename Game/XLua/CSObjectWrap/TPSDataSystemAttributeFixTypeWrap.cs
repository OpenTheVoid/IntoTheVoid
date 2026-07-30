// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSystemAttributeFixTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSystemAttributeFixTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SystemAttributeFixType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SystemAttributeFixType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SystemAttributeFixType), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SystemAttributeFixType.Null);
    Utils.RegisterObject(L, translator, -4, "ChargeWeaponElementFlagDmgFix", (object) SystemAttributeFixType.ChargeWeaponElementFlagDmgFix);
    Utils.RegisterObject(L, translator, -4, "ChargeDmgRangeFix", (object) SystemAttributeFixType.ChargeDmgRangeFix);
    Utils.RegisterObject(L, translator, -4, "ChargeCritFix", (object) SystemAttributeFixType.ChargeCritFix);
    Utils.RegisterObject(L, translator, -4, "ChargeCritMultFix", (object) SystemAttributeFixType.ChargeCritMultFix);
    Utils.RegisterObject(L, translator, -4, "ChargeTriggerRateFix", (object) SystemAttributeFixType.ChargeTriggerRateFix);
    Utils.RegisterObject(L, translator, -4, "RangeWeaponElementFlagDmgFix", (object) SystemAttributeFixType.RangeWeaponElementFlagDmgFix);
    Utils.RegisterObject(L, translator, -4, "RangeDmgRangeFix", (object) SystemAttributeFixType.RangeDmgRangeFix);
    Utils.RegisterObject(L, translator, -4, "RangeCritFix", (object) SystemAttributeFixType.RangeCritFix);
    Utils.RegisterObject(L, translator, -4, "RangeCritMultFix", (object) SystemAttributeFixType.RangeCritMultFix);
    Utils.RegisterObject(L, translator, -4, "RangeTriggerRateFix", (object) SystemAttributeFixType.RangeTriggerRateFix);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SystemAttributeFixType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSystemAttributeFixTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SystemAttributeFixType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSystemAttributeFixType(L, (SystemAttributeFixType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeWeaponElementFlagDmgFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.ChargeWeaponElementFlagDmgFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeDmgRangeFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.ChargeDmgRangeFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeCritFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.ChargeCritFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeCritMultFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.ChargeCritMultFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeTriggerRateFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.ChargeTriggerRateFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RangeWeaponElementFlagDmgFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.RangeWeaponElementFlagDmgFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RangeDmgRangeFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.RangeDmgRangeFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RangeCritFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.RangeCritFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RangeCritMultFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.RangeCritMultFix);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RangeTriggerRateFix"))
        {
          objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.RangeTriggerRateFix);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SystemAttributeFixType!");
        objectTranslator.PushTPSDataSystemAttributeFixType(L, SystemAttributeFixType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SystemAttributeFixType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
