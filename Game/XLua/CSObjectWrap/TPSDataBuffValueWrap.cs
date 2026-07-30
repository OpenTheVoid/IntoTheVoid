// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBuffValueWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBuffValueWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BuffValue), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BuffValue), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BuffValue), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BuffValue.Null);
    Utils.RegisterObject(L, translator, -4, "Val1", (object) BuffValue.Val1);
    Utils.RegisterObject(L, translator, -4, "Val2", (object) BuffValue.Val2);
    Utils.RegisterObject(L, translator, -4, "Val3", (object) BuffValue.Val3);
    Utils.RegisterObject(L, translator, -4, "Val4", (object) BuffValue.Val4);
    Utils.RegisterObject(L, translator, -4, "Val5", (object) BuffValue.Val5);
    Utils.RegisterObject(L, translator, -4, "Val6", (object) BuffValue.Val6);
    Utils.RegisterObject(L, translator, -4, "Val7", (object) BuffValue.Val7);
    Utils.RegisterObject(L, translator, -4, "Val8", (object) BuffValue.Val8);
    Utils.RegisterObject(L, translator, -4, "Val9", (object) BuffValue.Val9);
    Utils.RegisterObject(L, translator, -4, "Val10", (object) BuffValue.Val10);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BuffValue.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBuffValueWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BuffValue), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBuffValue(L, (BuffValue) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val1"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val2"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val3"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val4"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val5"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val6"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val7"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val7);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val8"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val9"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val9);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Val10"))
        {
          objectTranslator.PushTPSDataBuffValue(L, BuffValue.Val10);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BuffValue!");
        objectTranslator.PushTPSDataBuffValue(L, BuffValue.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BuffValue! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
