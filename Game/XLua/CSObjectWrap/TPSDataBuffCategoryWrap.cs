// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBuffCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBuffCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BuffCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BuffCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BuffCategory), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BuffCategory.Null);
    Utils.RegisterObject(L, translator, -4, "Neutral", (object) BuffCategory.Neutral);
    Utils.RegisterObject(L, translator, -4, "Positive", (object) BuffCategory.Positive);
    Utils.RegisterObject(L, translator, -4, "Negative", (object) BuffCategory.Negative);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BuffCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBuffCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BuffCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBuffCategory(L, (BuffCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBuffCategory(L, BuffCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Neutral"))
        {
          objectTranslator.PushTPSDataBuffCategory(L, BuffCategory.Neutral);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Positive"))
        {
          objectTranslator.PushTPSDataBuffCategory(L, BuffCategory.Positive);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Negative"))
        {
          objectTranslator.PushTPSDataBuffCategory(L, BuffCategory.Negative);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BuffCategory!");
        objectTranslator.PushTPSDataBuffCategory(L, BuffCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BuffCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
