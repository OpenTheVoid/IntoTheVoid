// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTokenTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTokenTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TPSData.TokenType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TPSData.TokenType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TPSData.TokenType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TPSData.TokenType.Null);
    Utils.RegisterObject(L, translator, -4, "Ordinary", (object) TPSData.TokenType.Ordinary);
    Utils.RegisterObject(L, translator, -4, "Elite", (object) TPSData.TokenType.Elite);
    Utils.RegisterObject(L, translator, -4, "Epic", (object) TPSData.TokenType.Epic);
    Utils.RegisterObject(L, translator, -4, "Puny", (object) TPSData.TokenType.Puny);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TPSData.TokenType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTokenTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TPSData.TokenType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTokenType(L, (TPSData.TokenType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ordinary"))
        {
          objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.Ordinary);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Elite"))
        {
          objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.Elite);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Epic"))
        {
          objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.Epic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Puny"))
        {
          objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.Puny);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TokenType!");
        objectTranslator.PushTPSDataTokenType(L, TPSData.TokenType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TokenType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
