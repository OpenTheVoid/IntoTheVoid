// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataModValueMultApplyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataModValueMultApplyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ModValueMultApply), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ModValueMultApply), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ModValueMultApply), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ModValueMultApply.Null);
    Utils.RegisterObject(L, translator, -4, "ModValueMult", (object) ModValueMultApply.ModValueMult);
    Utils.RegisterObject(L, translator, -4, "ModValueAdd", (object) ModValueMultApply.ModValueAdd);
    Utils.RegisterObject(L, translator, -4, "ModValueAddMult", (object) ModValueMultApply.ModValueAddMult);
    Utils.RegisterObject(L, translator, -4, "ModBaseValueAdd", (object) ModValueMultApply.ModBaseValueAdd);
    Utils.RegisterObject(L, translator, -4, "ModValueDR", (object) ModValueMultApply.ModValueDR);
    Utils.RegisterObject(L, translator, -4, "ModValueGeoSum", (object) ModValueMultApply.ModValueGeoSum);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ModValueMultApply.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataModValueMultApplyWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ModValueMultApply), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataModValueMultApply(L, (ModValueMultApply) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModValueMult"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModValueMult);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModValueAdd"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModValueAdd);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModValueAddMult"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModValueAddMult);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModBaseValueAdd"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModBaseValueAdd);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModValueDR"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModValueDR);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModValueGeoSum"))
        {
          objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.ModValueGeoSum);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ModValueMultApply!");
        objectTranslator.PushTPSDataModValueMultApply(L, ModValueMultApply.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ModValueMultApply! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
