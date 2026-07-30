// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.KeywordOperateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class KeywordOperateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (KeywordOperateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (KeywordOperateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (KeywordOperateType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "MaskMoveOperate", (object) KeywordOperateType.MaskMoveOperate);
    Utils.RegisterObject(L, translator, -4, "MaskFadeOperate", (object) KeywordOperateType.MaskFadeOperate);
    Utils.RegisterObject(L, translator, -4, "MaskHideOperate", (object) KeywordOperateType.MaskHideOperate);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(KeywordOperateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (KeywordOperateType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushKeywordOperateType(L, (KeywordOperateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaskMoveOperate"))
        {
          objectTranslator.PushKeywordOperateType(L, KeywordOperateType.MaskMoveOperate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaskFadeOperate"))
        {
          objectTranslator.PushKeywordOperateType(L, KeywordOperateType.MaskFadeOperate);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaskHideOperate"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for KeywordOperateType!");
        objectTranslator.PushKeywordOperateType(L, KeywordOperateType.MaskHideOperate);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for KeywordOperateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
