// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRuneTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRuneTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RuneType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RuneType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RuneType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RuneType.Null);
    Utils.RegisterObject(L, translator, -4, "RuneA", (object) RuneType.RuneA);
    Utils.RegisterObject(L, translator, -4, "RuneB", (object) RuneType.RuneB);
    Utils.RegisterObject(L, translator, -4, "RuneC", (object) RuneType.RuneC);
    Utils.RegisterObject(L, translator, -4, "RuneD", (object) RuneType.RuneD);
    Utils.RegisterObject(L, translator, -4, "RuneE", (object) RuneType.RuneE);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RuneType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRuneTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RuneType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRuneType(L, (RuneType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RuneA"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.RuneA);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RuneB"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.RuneB);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RuneC"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.RuneC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RuneD"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.RuneD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RuneE"))
        {
          objectTranslator.PushTPSDataRuneType(L, RuneType.RuneE);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RuneType!");
        objectTranslator.PushTPSDataRuneType(L, RuneType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RuneType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
