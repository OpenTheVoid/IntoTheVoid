// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPuzzleTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPuzzleTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PuzzleType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PuzzleType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PuzzleType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PuzzleType.Null);
    Utils.RegisterObject(L, translator, -4, "OneTouchDraw", (object) PuzzleType.OneTouchDraw);
    Utils.RegisterObject(L, translator, -4, "LockPicking", (object) PuzzleType.LockPicking);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PuzzleType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPuzzleTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PuzzleType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPuzzleType(L, (PuzzleType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPuzzleType(L, PuzzleType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OneTouchDraw"))
        {
          objectTranslator.PushTPSDataPuzzleType(L, PuzzleType.OneTouchDraw);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LockPicking"))
        {
          objectTranslator.PushTPSDataPuzzleType(L, PuzzleType.LockPicking);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PuzzleType!");
        objectTranslator.PushTPSDataPuzzleType(L, PuzzleType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PuzzleType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
