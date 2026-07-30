// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataStateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataStateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (StateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (StateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (StateType), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) StateType.Null);
    Utils.RegisterObject(L, translator, -4, "Stun", (object) StateType.Stun);
    Utils.RegisterObject(L, translator, -4, "Root", (object) StateType.Root);
    Utils.RegisterObject(L, translator, -4, "Silence", (object) StateType.Silence);
    Utils.RegisterObject(L, translator, -4, "Invincible", (object) StateType.Invincible);
    Utils.RegisterObject(L, translator, -4, "Invisible", (object) StateType.Invisible);
    Utils.RegisterObject(L, translator, -4, "UnArm", (object) StateType.UnArm);
    Utils.RegisterObject(L, translator, -4, "Ghost", (object) StateType.Ghost);
    Utils.RegisterObject(L, translator, -4, "Falter", (object) StateType.Falter);
    Utils.RegisterObject(L, translator, -4, "LockedUp", (object) StateType.LockedUp);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) StateType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataStateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (StateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataStateType(L, (StateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Stun"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Stun);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Root"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Root);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Silence"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Silence);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Invincible"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Invincible);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Invisible"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Invisible);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UnArm"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.UnArm);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ghost"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Ghost);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Falter"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.Falter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LockedUp"))
        {
          objectTranslator.PushTPSDataStateType(L, StateType.LockedUp);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.StateType!");
        objectTranslator.PushTPSDataStateType(L, StateType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.StateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
