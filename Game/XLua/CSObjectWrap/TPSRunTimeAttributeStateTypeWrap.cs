// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAttributeStateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeAttributeStateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AttributeStateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AttributeStateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AttributeStateType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Const", (object) AttributeStateType.Const);
    Utils.RegisterObject(L, translator, -4, "Base", (object) AttributeStateType.Base);
    Utils.RegisterObject(L, translator, -4, "BuffAdd", (object) AttributeStateType.BuffAdd);
    Utils.RegisterObject(L, translator, -4, "Final", (object) AttributeStateType.Final);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeAttributeStateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AttributeStateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeAttributeStateType(L, (AttributeStateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Const"))
        {
          objectTranslator.PushTPSRunTimeAttributeStateType(L, AttributeStateType.Const);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Base"))
        {
          objectTranslator.PushTPSRunTimeAttributeStateType(L, AttributeStateType.Base);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BuffAdd"))
        {
          objectTranslator.PushTPSRunTimeAttributeStateType(L, AttributeStateType.BuffAdd);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Final"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.AttributeStateType!");
        objectTranslator.PushTPSRunTimeAttributeStateType(L, AttributeStateType.Final);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.AttributeStateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
