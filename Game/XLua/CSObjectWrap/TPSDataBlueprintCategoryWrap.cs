// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBlueprintCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBlueprintCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BlueprintCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BlueprintCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BlueprintCategory), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BlueprintCategory.Null);
    Utils.RegisterObject(L, translator, -4, "WeaponBlueprint", (object) BlueprintCategory.WeaponBlueprint);
    Utils.RegisterObject(L, translator, -4, "FrameBlueprint", (object) BlueprintCategory.FrameBlueprint);
    Utils.RegisterObject(L, translator, -4, "MechaBlueprint", (object) BlueprintCategory.MechaBlueprint);
    Utils.RegisterObject(L, translator, -4, "ServantBlueprint", (object) BlueprintCategory.ServantBlueprint);
    Utils.RegisterObject(L, translator, -4, "OtherBlueprint", (object) BlueprintCategory.OtherBlueprint);
    Utils.RegisterObject(L, translator, -4, "TowerBlueprint", (object) BlueprintCategory.TowerBlueprint);
    Utils.RegisterObject(L, translator, -4, "AccessoryBlueprint", (object) BlueprintCategory.AccessoryBlueprint);
    Utils.RegisterObject(L, translator, -4, "WeaponPartBlueprint", (object) BlueprintCategory.WeaponPartBlueprint);
    Utils.RegisterObject(L, translator, -4, "FurnitureBlueprint", (object) BlueprintCategory.FurnitureBlueprint);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BlueprintCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBlueprintCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BlueprintCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBlueprintCategory(L, (BlueprintCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.WeaponBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.FrameBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MechaBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.MechaBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ServantBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.ServantBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OtherBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.OtherBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TowerBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.TowerBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AccessoryBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.AccessoryBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponPartBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.WeaponPartBlueprint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FurnitureBlueprint"))
        {
          objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.FurnitureBlueprint);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BlueprintCategory!");
        objectTranslator.PushTPSDataBlueprintCategory(L, BlueprintCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BlueprintCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
