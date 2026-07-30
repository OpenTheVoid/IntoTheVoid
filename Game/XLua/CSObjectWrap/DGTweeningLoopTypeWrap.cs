// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningLoopTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningLoopTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (LoopType), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (LoopType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (LoopType), L, (lua_CSFunction) null, 4, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Restart", (object) LoopType.Restart);
    XLua.Utils.RegisterObject(L, translator, -4, "Yoyo", (object) LoopType.Yoyo);
    XLua.Utils.RegisterObject(L, translator, -4, "Incremental", (object) LoopType.Incremental);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningLoopTypeWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (LoopType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningLoopType(L, (LoopType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Restart"))
        {
          objectTranslator.PushDGTweeningLoopType(L, LoopType.Restart);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Yoyo"))
        {
          objectTranslator.PushDGTweeningLoopType(L, LoopType.Yoyo);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Incremental"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.LoopType!");
        objectTranslator.PushDGTweeningLoopType(L, LoopType.Incremental);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.LoopType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
