// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataMapTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataMapTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (MapType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (MapType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (MapType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) MapType.Null);
    Utils.RegisterObject(L, translator, -4, "Num", (object) MapType.Num);
    Utils.RegisterObject(L, translator, -4, "City", (object) MapType.City);
    Utils.RegisterObject(L, translator, -4, "TowerDefence", (object) MapType.TowerDefence);
    Utils.RegisterObject(L, translator, -4, "Battle", (object) MapType.Battle);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) MapType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataMapTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (MapType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataMapType(L, (MapType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataMapType(L, MapType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Num"))
        {
          objectTranslator.PushTPSDataMapType(L, MapType.Num);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "City"))
        {
          objectTranslator.PushTPSDataMapType(L, MapType.City);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TowerDefence"))
        {
          objectTranslator.PushTPSDataMapType(L, MapType.TowerDefence);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Battle"))
        {
          objectTranslator.PushTPSDataMapType(L, MapType.Battle);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.MapType!");
        objectTranslator.PushTPSDataMapType(L, MapType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.MapType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
