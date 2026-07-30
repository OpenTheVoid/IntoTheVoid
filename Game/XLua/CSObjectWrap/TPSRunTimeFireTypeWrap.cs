// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeFireTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeFireTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FireType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FireType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FireType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "AutoFire", (object) FireType.AutoFire);
    Utils.RegisterObject(L, translator, -4, "FixedFire", (object) FireType.FixedFire);
    Utils.RegisterObject(L, translator, -4, "BothFire", (object) FireType.BothFire);
    Utils.RegisterObject(L, translator, -4, "Fire4", (object) FireType.Fire4);
    Utils.RegisterObject(L, translator, -4, "Fire6", (object) FireType.Fire6);
    Utils.RegisterObject(L, translator, -4, "Count", (object) FireType.Count);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeFireTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FireType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeFireType(L, (FireType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AutoFire"))
        {
          objectTranslator.PushTPSRunTimeFireType(L, FireType.AutoFire);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FixedFire"))
        {
          objectTranslator.PushTPSRunTimeFireType(L, FireType.FixedFire);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BothFire"))
        {
          objectTranslator.PushTPSRunTimeFireType(L, FireType.BothFire);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fire4"))
        {
          objectTranslator.PushTPSRunTimeFireType(L, FireType.Fire4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fire6"))
        {
          objectTranslator.PushTPSRunTimeFireType(L, FireType.Fire6);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Count"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.FireType!");
        objectTranslator.PushTPSRunTimeFireType(L, FireType.Count);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.FireType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
