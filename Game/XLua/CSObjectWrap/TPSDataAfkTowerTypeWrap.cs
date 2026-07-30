// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAfkTowerTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAfkTowerTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AfkTowerType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AfkTowerType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AfkTowerType), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AfkTowerType.Null);
    Utils.RegisterObject(L, translator, -4, "AfkTower1", (object) AfkTowerType.AfkTower1);
    Utils.RegisterObject(L, translator, -4, "AfkTower2", (object) AfkTowerType.AfkTower2);
    Utils.RegisterObject(L, translator, -4, "AfkTower3", (object) AfkTowerType.AfkTower3);
    Utils.RegisterObject(L, translator, -4, "AfkTower4", (object) AfkTowerType.AfkTower4);
    Utils.RegisterObject(L, translator, -4, "AfkTower5", (object) AfkTowerType.AfkTower5);
    Utils.RegisterObject(L, translator, -4, "AfkTower6", (object) AfkTowerType.AfkTower6);
    Utils.RegisterObject(L, translator, -4, "AfkTower7", (object) AfkTowerType.AfkTower7);
    Utils.RegisterObject(L, translator, -4, "AfkTower8", (object) AfkTowerType.AfkTower8);
    Utils.RegisterObject(L, translator, -4, "AfkTower9", (object) AfkTowerType.AfkTower9);
    Utils.RegisterObject(L, translator, -4, "AfkTower10", (object) AfkTowerType.AfkTower10);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AfkTowerType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAfkTowerTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AfkTowerType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAfkTowerType(L, (AfkTowerType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower1"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower2"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower3"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower4"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower5"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower6"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower7"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower7);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower8"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower9"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower9);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTower10"))
        {
          objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.AfkTower10);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AfkTowerType!");
        objectTranslator.PushTPSDataAfkTowerType(L, AfkTowerType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AfkTowerType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
