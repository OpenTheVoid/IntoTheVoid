// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTimeCostEnergyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTimeCostEnergyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TimeCostEnergy), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TimeCostEnergy), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TimeCostEnergy), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TimeCostEnergy.Null);
    Utils.RegisterObject(L, translator, -4, "Clicked", (object) TimeCostEnergy.Clicked);
    Utils.RegisterObject(L, translator, -4, "Completed", (object) TimeCostEnergy.Completed);
    Utils.RegisterObject(L, translator, -4, "None", (object) TimeCostEnergy.None);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TimeCostEnergy.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTimeCostEnergyWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TimeCostEnergy), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTimeCostEnergy(L, (TimeCostEnergy) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTimeCostEnergy(L, TimeCostEnergy.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Clicked"))
        {
          objectTranslator.PushTPSDataTimeCostEnergy(L, TimeCostEnergy.Clicked);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Completed"))
        {
          objectTranslator.PushTPSDataTimeCostEnergy(L, TimeCostEnergy.Completed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSDataTimeCostEnergy(L, TimeCostEnergy.None);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TimeCostEnergy!");
        objectTranslator.PushTPSDataTimeCostEnergy(L, TimeCostEnergy.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TimeCostEnergy! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
