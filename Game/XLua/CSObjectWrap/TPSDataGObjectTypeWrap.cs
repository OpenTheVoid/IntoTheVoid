// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataGObjectTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataGObjectTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GObjectType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GObjectType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GObjectType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) GObjectType.Null);
    Utils.RegisterObject(L, translator, -4, "Other", (object) GObjectType.Other);
    Utils.RegisterObject(L, translator, -4, "Room", (object) GObjectType.Room);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) GObjectType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataGObjectTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GObjectType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataGObjectType(L, (GObjectType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataGObjectType(L, GObjectType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Other"))
        {
          objectTranslator.PushTPSDataGObjectType(L, GObjectType.Other);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Room"))
        {
          objectTranslator.PushTPSDataGObjectType(L, GObjectType.Room);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.GObjectType!");
        objectTranslator.PushTPSDataGObjectType(L, GObjectType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.GObjectType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
