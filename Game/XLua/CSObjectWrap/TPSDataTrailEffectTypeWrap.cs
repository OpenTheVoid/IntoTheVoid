// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTrailEffectTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTrailEffectTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TrailEffectType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TrailEffectType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TrailEffectType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TrailEffectType.Null);
    Utils.RegisterObject(L, translator, -4, "DashTrail", (object) TrailEffectType.DashTrail);
    Utils.RegisterObject(L, translator, -4, "WPTrail", (object) TrailEffectType.WPTrail);
    Utils.RegisterObject(L, translator, -4, "SkillTrail", (object) TrailEffectType.SkillTrail);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TrailEffectType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTrailEffectTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TrailEffectType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTrailEffectType(L, (TrailEffectType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTrailEffectType(L, TrailEffectType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DashTrail"))
        {
          objectTranslator.PushTPSDataTrailEffectType(L, TrailEffectType.DashTrail);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WPTrail"))
        {
          objectTranslator.PushTPSDataTrailEffectType(L, TrailEffectType.WPTrail);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillTrail"))
        {
          objectTranslator.PushTPSDataTrailEffectType(L, TrailEffectType.SkillTrail);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TrailEffectType!");
        objectTranslator.PushTPSDataTrailEffectType(L, TrailEffectType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TrailEffectType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
