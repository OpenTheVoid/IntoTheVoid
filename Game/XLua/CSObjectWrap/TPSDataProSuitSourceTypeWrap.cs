// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataProSuitSourceTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataProSuitSourceTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ProSuitSourceType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ProSuitSourceType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ProSuitSourceType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ProSuitSourceType.Null);
    Utils.RegisterObject(L, translator, -4, "ProSuitSource_BattlePass", (object) ProSuitSourceType.ProSuitSource_BattlePass);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ProSuitSourceType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataProSuitSourceTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ProSuitSourceType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataProSuitSourceType(L, (ProSuitSourceType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataProSuitSourceType(L, ProSuitSourceType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ProSuitSource_BattlePass"))
        {
          objectTranslator.PushTPSDataProSuitSourceType(L, ProSuitSourceType.ProSuitSource_BattlePass);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ProSuitSourceType!");
        objectTranslator.PushTPSDataProSuitSourceType(L, ProSuitSourceType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ProSuitSourceType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
