// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBrandTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBrandTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BrandType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BrandType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BrandType), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BrandType.Null);
    Utils.RegisterObject(L, translator, -4, "EC", (object) BrandType.EC);
    Utils.RegisterObject(L, translator, -4, "SI", (object) BrandType.SI);
    Utils.RegisterObject(L, translator, -4, "BF", (object) BrandType.BF);
    Utils.RegisterObject(L, translator, -4, "VV", (object) BrandType.VV);
    Utils.RegisterObject(L, translator, -4, "LZ", (object) BrandType.LZ);
    Utils.RegisterObject(L, translator, -4, "Roads", (object) BrandType.Roads);
    Utils.RegisterObject(L, translator, -4, "Wanderer", (object) BrandType.Wanderer);
    Utils.RegisterObject(L, translator, -4, "SkyLine", (object) BrandType.SkyLine);
    Utils.RegisterObject(L, translator, -4, "SP", (object) BrandType.SP);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BrandType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBrandTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BrandType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBrandType(L, (BrandType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EC"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.EC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SI"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.SI);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BF"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.BF);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "VV"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.VV);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LZ"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.LZ);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Roads"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.Roads);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wanderer"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.Wanderer);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkyLine"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.SkyLine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SP"))
        {
          objectTranslator.PushTPSDataBrandType(L, BrandType.SP);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BrandType!");
        objectTranslator.PushTPSDataBrandType(L, BrandType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BrandType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
