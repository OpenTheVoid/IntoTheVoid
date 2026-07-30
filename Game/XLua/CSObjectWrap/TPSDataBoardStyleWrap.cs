// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBoardStyleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBoardStyleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BoardStyle), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BoardStyle), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BoardStyle), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BoardStyle.Null);
    Utils.RegisterObject(L, translator, -4, "PictureBoard", (object) BoardStyle.PictureBoard);
    Utils.RegisterObject(L, translator, -4, "TextBoard", (object) BoardStyle.TextBoard);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BoardStyle.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBoardStyleWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BoardStyle), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBoardStyle(L, (BoardStyle) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBoardStyle(L, BoardStyle.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PictureBoard"))
        {
          objectTranslator.PushTPSDataBoardStyle(L, BoardStyle.PictureBoard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TextBoard"))
        {
          objectTranslator.PushTPSDataBoardStyle(L, BoardStyle.TextBoard);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BoardStyle!");
        objectTranslator.PushTPSDataBoardStyle(L, BoardStyle.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BoardStyle! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
