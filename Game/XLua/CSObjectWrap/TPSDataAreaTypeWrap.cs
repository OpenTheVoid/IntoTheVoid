// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAreaTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAreaTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AreaType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AreaType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AreaType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AreaType.Null);
    Utils.RegisterObject(L, translator, -4, "Global", (object) AreaType.Global);
    Utils.RegisterObject(L, translator, -4, "Private", (object) AreaType.Private);
    Utils.RegisterObject(L, translator, -4, "Player", (object) AreaType.Player);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AreaType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAreaTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AreaType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAreaType(L, (AreaType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAreaType(L, AreaType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Global"))
        {
          objectTranslator.PushTPSDataAreaType(L, AreaType.Global);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Private"))
        {
          objectTranslator.PushTPSDataAreaType(L, AreaType.Private);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Player"))
        {
          objectTranslator.PushTPSDataAreaType(L, AreaType.Player);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AreaType!");
        objectTranslator.PushTPSDataAreaType(L, AreaType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AreaType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
