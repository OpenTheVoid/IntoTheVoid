// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBoostSystemWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBoostSystemWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BoostSystem), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BoostSystem), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BoostSystem), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BoostSystem.Null);
    Utils.RegisterObject(L, translator, -4, "Player", (object) BoostSystem.Player);
    Utils.RegisterObject(L, translator, -4, "Reactor", (object) BoostSystem.Reactor);
    Utils.RegisterObject(L, translator, -4, "MonthPass", (object) BoostSystem.MonthPass);
    Utils.RegisterObject(L, translator, -4, "Gift", (object) BoostSystem.Gift);
    Utils.RegisterObject(L, translator, -4, "Weekly", (object) BoostSystem.Weekly);
    Utils.RegisterObject(L, translator, -4, "Level", (object) BoostSystem.Level);
    Utils.RegisterObject(L, translator, -4, "NetBar", (object) BoostSystem.NetBar);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BoostSystem.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBoostSystemWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BoostSystem), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBoostSystem(L, (BoostSystem) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Player"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Player);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Reactor"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Reactor);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MonthPass"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.MonthPass);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gift"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Gift);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weekly"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Weekly);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Level"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.Level);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NetBar"))
        {
          objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.NetBar);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BoostSystem!");
        objectTranslator.PushTPSDataBoostSystem(L, BoostSystem.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BoostSystem! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
