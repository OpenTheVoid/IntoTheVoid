// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataModCardTraitWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataModCardTraitWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ModCardTrait), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ModCardTrait), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ModCardTrait), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ModCardTrait.Null);
    Utils.RegisterObject(L, translator, -4, "CvsWeaponELMT0", (object) ModCardTrait.CvsWeaponELMT0);
    Utils.RegisterObject(L, translator, -4, "CvsFrameELMT3", (object) ModCardTrait.CvsFrameELMT3);
    Utils.RegisterObject(L, translator, -4, "RmvFrameELMT0", (object) ModCardTrait.RmvFrameELMT0);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ModCardTrait.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataModCardTraitWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ModCardTrait), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataModCardTrait(L, (ModCardTrait) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataModCardTrait(L, ModCardTrait.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CvsWeaponELMT0"))
        {
          objectTranslator.PushTPSDataModCardTrait(L, ModCardTrait.CvsWeaponELMT0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CvsFrameELMT3"))
        {
          objectTranslator.PushTPSDataModCardTrait(L, ModCardTrait.CvsFrameELMT3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RmvFrameELMT0"))
        {
          objectTranslator.PushTPSDataModCardTrait(L, ModCardTrait.RmvFrameELMT0);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ModCardTrait!");
        objectTranslator.PushTPSDataModCardTrait(L, ModCardTrait.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ModCardTrait! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
