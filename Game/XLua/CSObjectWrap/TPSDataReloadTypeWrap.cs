// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataReloadTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataReloadTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ReloadType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ReloadType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ReloadType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ReloadType.Null);
    Utils.RegisterObject(L, translator, -4, "BarTime", (object) ReloadType.BarTime);
    Utils.RegisterObject(L, translator, -4, "CellTime", (object) ReloadType.CellTime);
    Utils.RegisterObject(L, translator, -4, "CellCur", (object) ReloadType.CellCur);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ReloadType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataReloadTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ReloadType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataReloadType(L, (ReloadType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataReloadType(L, ReloadType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BarTime"))
        {
          objectTranslator.PushTPSDataReloadType(L, ReloadType.BarTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CellTime"))
        {
          objectTranslator.PushTPSDataReloadType(L, ReloadType.CellTime);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CellCur"))
        {
          objectTranslator.PushTPSDataReloadType(L, ReloadType.CellCur);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ReloadType!");
        objectTranslator.PushTPSDataReloadType(L, ReloadType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ReloadType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
