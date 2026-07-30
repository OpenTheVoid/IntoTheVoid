// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataMaterialTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataMaterialTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (MaterialType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (MaterialType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (MaterialType), L, (lua_CSFunction) null, 16 /*0x10*/, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) MaterialType.Null);
    Utils.RegisterObject(L, translator, -4, "Void", (object) MaterialType.Void);
    Utils.RegisterObject(L, translator, -4, "Mech", (object) MaterialType.Mech);
    Utils.RegisterObject(L, translator, -4, "Flesh", (object) MaterialType.Flesh);
    Utils.RegisterObject(L, translator, -4, "Energy", (object) MaterialType.Energy);
    Utils.RegisterObject(L, translator, -4, "Interaction", (object) MaterialType.Interaction);
    Utils.RegisterObject(L, translator, -4, "Wood", (object) MaterialType.Wood);
    Utils.RegisterObject(L, translator, -4, "Stone", (object) MaterialType.Stone);
    Utils.RegisterObject(L, translator, -4, "Cloth", (object) MaterialType.Cloth);
    Utils.RegisterObject(L, translator, -4, "Soil", (object) MaterialType.Soil);
    Utils.RegisterObject(L, translator, -4, "Ceramic", (object) MaterialType.Ceramic);
    Utils.RegisterObject(L, translator, -4, "Glass", (object) MaterialType.Glass);
    Utils.RegisterObject(L, translator, -4, "Gemstone", (object) MaterialType.Gemstone);
    Utils.RegisterObject(L, translator, -4, "Tiangong", (object) MaterialType.Tiangong);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) MaterialType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataMaterialTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (MaterialType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataMaterialType(L, (MaterialType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Void"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Void);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mech"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Mech);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Flesh"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Flesh);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Energy"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Energy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interaction"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Interaction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wood"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Wood);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Stone"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Stone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cloth"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Cloth);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Soil"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Soil);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ceramic"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Ceramic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Glass"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Glass);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gemstone"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Gemstone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tiangong"))
        {
          objectTranslator.PushTPSDataMaterialType(L, MaterialType.Tiangong);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.MaterialType!");
        objectTranslator.PushTPSDataMaterialType(L, MaterialType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.MaterialType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
