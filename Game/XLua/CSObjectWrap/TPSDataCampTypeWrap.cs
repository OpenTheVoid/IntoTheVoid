// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCampTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCampTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CampType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CampType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CampType), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CampType.Null);
    Utils.RegisterObject(L, translator, -4, "Char", (object) CampType.Char);
    Utils.RegisterObject(L, translator, -4, "Enemy", (object) CampType.Enemy);
    Utils.RegisterObject(L, translator, -4, "Neutrality", (object) CampType.Neutrality);
    Utils.RegisterObject(L, translator, -4, "Drone", (object) CampType.Drone);
    Utils.RegisterObject(L, translator, -4, "EnemyBuilding", (object) CampType.EnemyBuilding);
    Utils.RegisterObject(L, translator, -4, "CharBuilding", (object) CampType.CharBuilding);
    Utils.RegisterObject(L, translator, -4, "Interaction", (object) CampType.Interaction);
    Utils.RegisterObject(L, translator, -4, "Mecha", (object) CampType.Mecha);
    Utils.RegisterObject(L, translator, -4, "Servant", (object) CampType.Servant);
    Utils.RegisterObject(L, translator, -4, "Tower", (object) CampType.Tower);
    Utils.RegisterObject(L, translator, -4, "TianLC", (object) CampType.TianLC);
    Utils.RegisterObject(L, translator, -4, "Pet", (object) CampType.Pet);
    Utils.RegisterObject(L, translator, -4, "AfkTower", (object) CampType.AfkTower);
    Utils.RegisterObject(L, translator, -4, "TeamSupport", (object) CampType.TeamSupport);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CampType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCampTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CampType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCampType(L, (CampType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Char"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Char);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Enemy"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Enemy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Neutrality"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Neutrality);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drone"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Drone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnemyBuilding"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.EnemyBuilding);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CharBuilding"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.CharBuilding);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interaction"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Interaction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mecha"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Mecha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Servant"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Servant);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tower"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Tower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TianLC"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.TianLC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Pet"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.Pet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.AfkTower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TeamSupport"))
        {
          objectTranslator.PushTPSDataCampType(L, CampType.TeamSupport);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CampType!");
        objectTranslator.PushTPSDataCampType(L, CampType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CampType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
