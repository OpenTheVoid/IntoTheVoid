// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataChapterTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataChapterTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ChapterType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ChapterType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ChapterType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ChapterType.Null);
    Utils.RegisterObject(L, translator, -4, "Adventure", (object) ChapterType.Adventure);
    Utils.RegisterObject(L, translator, -4, "Resources", (object) ChapterType.Resources);
    Utils.RegisterObject(L, translator, -4, "PlayTest", (object) ChapterType.PlayTest);
    Utils.RegisterObject(L, translator, -4, "Main", (object) ChapterType.Main);
    Utils.RegisterObject(L, translator, -4, "Side", (object) ChapterType.Side);
    Utils.RegisterObject(L, translator, -4, "Char", (object) ChapterType.Char);
    Utils.RegisterObject(L, translator, -4, "SubPlot", (object) ChapterType.SubPlot);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ChapterType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataChapterTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ChapterType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataChapterType(L, (ChapterType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Adventure"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Adventure);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Resources"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Resources);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PlayTest"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.PlayTest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Main"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Main);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Side"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Side);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Char"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.Char);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SubPlot"))
        {
          objectTranslator.PushTPSDataChapterType(L, ChapterType.SubPlot);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ChapterType!");
        objectTranslator.PushTPSDataChapterType(L, ChapterType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ChapterType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
