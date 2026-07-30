// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataActivationTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataActivationTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ActivationType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ActivationType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ActivationType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ActivationType.Null);
    Utils.RegisterObject(L, translator, -4, "Initial", (object) ActivationType.Initial);
    Utils.RegisterObject(L, translator, -4, "Room", (object) ActivationType.Room);
    Utils.RegisterObject(L, translator, -4, "Encounter", (object) ActivationType.Encounter);
    Utils.RegisterObject(L, translator, -4, "Lock", (object) ActivationType.Lock);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ActivationType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataActivationTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ActivationType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataActivationType(L, (ActivationType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataActivationType(L, ActivationType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Initial"))
        {
          objectTranslator.PushTPSDataActivationType(L, ActivationType.Initial);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Room"))
        {
          objectTranslator.PushTPSDataActivationType(L, ActivationType.Room);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Encounter"))
        {
          objectTranslator.PushTPSDataActivationType(L, ActivationType.Encounter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Lock"))
        {
          objectTranslator.PushTPSDataActivationType(L, ActivationType.Lock);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ActivationType!");
        objectTranslator.PushTPSDataActivationType(L, ActivationType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ActivationType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
