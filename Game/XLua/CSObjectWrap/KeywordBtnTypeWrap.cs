// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.KeywordBtnTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class KeywordBtnTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (KeywordBtnType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (KeywordBtnType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (KeywordBtnType), L, (lua_CSFunction) null, 38, 0, 0);
    Utils.RegisterEnumType(L, typeof (KeywordBtnType));
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(KeywordBtnTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (KeywordBtnType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushKeywordBtnType(L, (KeywordBtnType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        try
        {
          objectTranslator.TranslateToEnumToTop(L, typeof (KeywordBtnType), 1);
          break;
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"cast to {typeof (KeywordBtnType)?.ToString()} exception:{ex?.ToString()}");
        }
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for KeywordBtnType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
