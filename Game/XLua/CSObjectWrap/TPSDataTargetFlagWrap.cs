// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTargetFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTargetFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TargetFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TargetFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TargetFlag), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TargetFlag.Null);
    Utils.RegisterObject(L, translator, -4, "Player", (object) TargetFlag.Player);
    Utils.RegisterObject(L, translator, -4, "Drone", (object) TargetFlag.Drone);
    Utils.RegisterObject(L, translator, -4, "Team", (object) TargetFlag.Team);
    Utils.RegisterObject(L, translator, -4, "Owner", (object) TargetFlag.Owner);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTargetFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TargetFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTargetFlag(L, (TargetFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTargetFlag(L, TargetFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Player"))
        {
          objectTranslator.PushTPSDataTargetFlag(L, TargetFlag.Player);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drone"))
        {
          objectTranslator.PushTPSDataTargetFlag(L, TargetFlag.Drone);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Team"))
        {
          objectTranslator.PushTPSDataTargetFlag(L, TargetFlag.Team);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Owner"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TargetFlag!");
        objectTranslator.PushTPSDataTargetFlag(L, TargetFlag.Owner);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TargetFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
