// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFurSubCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFurSubCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FurSubCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FurSubCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FurSubCategory), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) FurSubCategory.Null);
    Utils.RegisterObject(L, translator, -4, "GroundDecoration", (object) FurSubCategory.GroundDecoration);
    Utils.RegisterObject(L, translator, -4, "StandDecoration", (object) FurSubCategory.StandDecoration);
    Utils.RegisterObject(L, translator, -4, "WallDecoration", (object) FurSubCategory.WallDecoration);
    Utils.RegisterObject(L, translator, -4, "CeilingDecoration", (object) FurSubCategory.CeilingDecoration);
    Utils.RegisterObject(L, translator, -4, "SmallTable", (object) FurSubCategory.SmallTable);
    Utils.RegisterObject(L, translator, -4, "MiddleTable", (object) FurSubCategory.MiddleTable);
    Utils.RegisterObject(L, translator, -4, "LargeTable", (object) FurSubCategory.LargeTable);
    Utils.RegisterObject(L, translator, -4, "ProductDevice", (object) FurSubCategory.ProductDevice);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) FurSubCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataFurSubCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FurSubCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataFurSubCategory(L, (FurSubCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GroundDecoration"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.GroundDecoration);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StandDecoration"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.StandDecoration);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WallDecoration"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.WallDecoration);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CeilingDecoration"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.CeilingDecoration);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SmallTable"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.SmallTable);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MiddleTable"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.MiddleTable);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LargeTable"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.LargeTable);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ProductDevice"))
        {
          objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.ProductDevice);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.FurSubCategory!");
        objectTranslator.PushTPSDataFurSubCategory(L, FurSubCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.FurSubCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
