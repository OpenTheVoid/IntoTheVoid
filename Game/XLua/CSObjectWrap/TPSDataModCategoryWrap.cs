// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataModCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataModCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ModCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ModCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ModCategory), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ModCategory.Null);
    Utils.RegisterObject(L, translator, -4, "WeaponMod", (object) ModCategory.WeaponMod);
    Utils.RegisterObject(L, translator, -4, "FrameMod", (object) ModCategory.FrameMod);
    Utils.RegisterObject(L, translator, -4, "MechaMod", (object) ModCategory.MechaMod);
    Utils.RegisterObject(L, translator, -4, "ServantMod", (object) ModCategory.ServantMod);
    Utils.RegisterObject(L, translator, -4, "RivenMod", (object) ModCategory.RivenMod);
    Utils.RegisterObject(L, translator, -4, "TowerMod", (object) ModCategory.TowerMod);
    Utils.RegisterObject(L, translator, -4, "ReactorMod", (object) ModCategory.ReactorMod);
    Utils.RegisterObject(L, translator, -4, "RivendMod", (object) ModCategory.RivendMod);
    Utils.RegisterObject(L, translator, -4, "AFKTowerMod", (object) ModCategory.AFKTowerMod);
    Utils.RegisterObject(L, translator, -4, "FrameRivenMod", (object) ModCategory.FrameRivenMod);
    Utils.RegisterObject(L, translator, -4, "PetMod", (object) ModCategory.PetMod);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ModCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataModCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ModCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataModCategory(L, (ModCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.WeaponMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.FrameMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MechaMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.MechaMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ServantMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.ServantMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RivenMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.RivenMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TowerMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.TowerMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReactorMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.ReactorMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RivendMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.RivendMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AFKTowerMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.AFKTowerMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameRivenMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.FrameRivenMod);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PetMod"))
        {
          objectTranslator.PushTPSDataModCategory(L, ModCategory.PetMod);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ModCategory!");
        objectTranslator.PushTPSDataModCategory(L, ModCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ModCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
