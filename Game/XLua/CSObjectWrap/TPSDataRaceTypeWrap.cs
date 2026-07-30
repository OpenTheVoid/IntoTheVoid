// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRaceTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRaceTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RaceType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RaceType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RaceType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RaceType.Null);
    Utils.RegisterObject(L, translator, -4, "Beast", (object) RaceType.Beast);
    Utils.RegisterObject(L, translator, -4, "Yevil", (object) RaceType.Yevil);
    Utils.RegisterObject(L, translator, -4, "Artifact", (object) RaceType.Artifact);
    Utils.RegisterObject(L, translator, -4, "VoidBeing", (object) RaceType.VoidBeing);
    Utils.RegisterObject(L, translator, -4, "Elder", (object) RaceType.Elder);
    Utils.RegisterObject(L, translator, -4, "God", (object) RaceType.God);
    Utils.RegisterObject(L, translator, -4, "AnimalPet01", (object) RaceType.AnimalPet01);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RaceType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRaceTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RaceType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRaceType(L, (RaceType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Beast"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.Beast);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Yevil"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.Yevil);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Artifact"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.Artifact);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "VoidBeing"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.VoidBeing);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Elder"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.Elder);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "God"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.God);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AnimalPet01"))
        {
          objectTranslator.PushTPSDataRaceType(L, RaceType.AnimalPet01);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RaceType!");
        objectTranslator.PushTPSDataRaceType(L, RaceType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RaceType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
