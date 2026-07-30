// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCampEnmTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCampEnmTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CampEnmType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CampEnmType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CampEnmType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CampEnmType.Null);
    Utils.RegisterObject(L, translator, -4, "QD", (object) CampEnmType.QD);
    Utils.RegisterObject(L, translator, -4, "XK", (object) CampEnmType.XK);
    Utils.RegisterObject(L, translator, -4, "TG", (object) CampEnmType.TG);
    Utils.RegisterObject(L, translator, -4, "HL", (object) CampEnmType.HL);
    Utils.RegisterObject(L, translator, -4, "WW", (object) CampEnmType.WW);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CampEnmType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCampEnmTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CampEnmType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCampEnmType(L, (CampEnmType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QD"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.QD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "XK"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.XK);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TG"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.TG);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HL"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.HL);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WW"))
        {
          objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.WW);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CampEnmType!");
        objectTranslator.PushTPSDataCampEnmType(L, CampEnmType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CampEnmType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
