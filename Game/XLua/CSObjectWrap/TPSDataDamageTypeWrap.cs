// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDamageTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDamageTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DamageType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DamageType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DamageType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DamageType.Null);
    Utils.RegisterObject(L, translator, -4, "DotBuffDamageFormula", (object) DamageType.DotBuffDamageFormula);
    Utils.RegisterObject(L, translator, -4, "FrameDotBuffDamageFormula", (object) DamageType.FrameDotBuffDamageFormula);
    Utils.RegisterObject(L, translator, -4, "SkillNDamageFormula", (object) DamageType.SkillNDamageFormula);
    Utils.RegisterObject(L, translator, -4, "ElementEnemyDotFormula", (object) DamageType.ElementEnemyDotFormula);
    Utils.RegisterObject(L, translator, -4, "ElementWeaponDotExplode", (object) DamageType.ElementWeaponDotExplode);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DamageType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDamageTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DamageType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDamageType(L, (DamageType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DotBuffDamageFormula"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.DotBuffDamageFormula);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameDotBuffDamageFormula"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.FrameDotBuffDamageFormula);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillNDamageFormula"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.SkillNDamageFormula);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ElementEnemyDotFormula"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.ElementEnemyDotFormula);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ElementWeaponDotExplode"))
        {
          objectTranslator.PushTPSDataDamageType(L, DamageType.ElementWeaponDotExplode);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DamageType!");
        objectTranslator.PushTPSDataDamageType(L, DamageType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DamageType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
