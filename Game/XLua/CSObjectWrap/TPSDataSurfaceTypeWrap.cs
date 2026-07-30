// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSurfaceTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSurfaceTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SurfaceType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SurfaceType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SurfaceType), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SurfaceType.Null);
    Utils.RegisterObject(L, translator, -4, "Metal", (object) SurfaceType.Metal);
    Utils.RegisterObject(L, translator, -4, "Wood", (object) SurfaceType.Wood);
    Utils.RegisterObject(L, translator, -4, "Stone", (object) SurfaceType.Stone);
    Utils.RegisterObject(L, translator, -4, "Cloth", (object) SurfaceType.Cloth);
    Utils.RegisterObject(L, translator, -4, "Soil", (object) SurfaceType.Soil);
    Utils.RegisterObject(L, translator, -4, "Ceramic", (object) SurfaceType.Ceramic);
    Utils.RegisterObject(L, translator, -4, "Glass", (object) SurfaceType.Glass);
    Utils.RegisterObject(L, translator, -4, "Gemstone", (object) SurfaceType.Gemstone);
    Utils.RegisterObject(L, translator, -4, "Void", (object) SurfaceType.Void);
    Utils.RegisterObject(L, translator, -4, "Mech", (object) SurfaceType.Mech);
    Utils.RegisterObject(L, translator, -4, "Flesh", (object) SurfaceType.Flesh);
    Utils.RegisterObject(L, translator, -4, "Energy", (object) SurfaceType.Energy);
    Utils.RegisterObject(L, translator, -4, "Interaction", (object) SurfaceType.Interaction);
    Utils.RegisterObject(L, translator, -4, "Tiangong", (object) SurfaceType.Tiangong);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SurfaceType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSurfaceTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SurfaceType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSurfaceType(L, (SurfaceType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Metal"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Metal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wood"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Wood);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Stone"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Stone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cloth"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Cloth);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Soil"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Soil);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ceramic"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Ceramic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Glass"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Glass);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gemstone"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Gemstone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Void"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Void);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mech"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Mech);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Flesh"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Flesh);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Energy"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Energy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interaction"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Interaction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tiangong"))
        {
          objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.Tiangong);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SurfaceType!");
        objectTranslator.PushTPSDataSurfaceType(L, SurfaceType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SurfaceType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
