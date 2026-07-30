// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDroneTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDroneTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DroneType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DroneType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DroneType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DroneType.Null);
    Utils.RegisterObject(L, translator, -4, "AttackDrone", (object) DroneType.AttackDrone);
    Utils.RegisterObject(L, translator, -4, "TankDrone", (object) DroneType.TankDrone);
    Utils.RegisterObject(L, translator, -4, "SuppotDrone", (object) DroneType.SuppotDrone);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DroneType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDroneTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DroneType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDroneType(L, (DroneType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDroneType(L, DroneType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AttackDrone"))
        {
          objectTranslator.PushTPSDataDroneType(L, DroneType.AttackDrone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TankDrone"))
        {
          objectTranslator.PushTPSDataDroneType(L, DroneType.TankDrone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SuppotDrone"))
        {
          objectTranslator.PushTPSDataDroneType(L, DroneType.SuppotDrone);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DroneType!");
        objectTranslator.PushTPSDataDroneType(L, DroneType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DroneType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
