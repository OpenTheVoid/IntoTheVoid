// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataProductionTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataProductionTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ProductionTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ProductionTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ProductionTag), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ProductionTag.Null);
    Utils.RegisterObject(L, translator, -4, "Device", (object) ProductionTag.Device);
    Utils.RegisterObject(L, translator, -4, "Resource", (object) ProductionTag.Resource);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ProductionTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataProductionTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ProductionTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataProductionTag(L, (ProductionTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataProductionTag(L, ProductionTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Device"))
        {
          objectTranslator.PushTPSDataProductionTag(L, ProductionTag.Device);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Resource"))
        {
          objectTranslator.PushTPSDataProductionTag(L, ProductionTag.Resource);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ProductionTag!");
        objectTranslator.PushTPSDataProductionTag(L, ProductionTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ProductionTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
