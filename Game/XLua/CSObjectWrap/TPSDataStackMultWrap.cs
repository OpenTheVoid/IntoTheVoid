// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataStackMultWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataStackMultWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (StackMult), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (StackMult), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (StackMult), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) StackMult.Null);
    Utils.RegisterObject(L, translator, -4, "StackMult1", (object) StackMult.StackMult1);
    Utils.RegisterObject(L, translator, -4, "StackMult2", (object) StackMult.StackMult2);
    Utils.RegisterObject(L, translator, -4, "StackMult3", (object) StackMult.StackMult3);
    Utils.RegisterObject(L, translator, -4, "StackMult4", (object) StackMult.StackMult4);
    Utils.RegisterObject(L, translator, -4, "StackMult5", (object) StackMult.StackMult5);
    Utils.RegisterObject(L, translator, -4, "StackMult6", (object) StackMult.StackMult6);
    Utils.RegisterObject(L, translator, -4, "StackMult7", (object) StackMult.StackMult7);
    Utils.RegisterObject(L, translator, -4, "StackMult8", (object) StackMult.StackMult8);
    Utils.RegisterObject(L, translator, -4, "StackMult9", (object) StackMult.StackMult9);
    Utils.RegisterObject(L, translator, -4, "StackMult10", (object) StackMult.StackMult10);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) StackMult.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataStackMultWrap.__CastFrom));
    Utils.EndClassRegister(typeof (StackMult), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataStackMult(L, (StackMult) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult1"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult2"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult3"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult4"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult5"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult6"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult7"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult7);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult8"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult9"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult9);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "StackMult10"))
        {
          objectTranslator.PushTPSDataStackMult(L, StackMult.StackMult10);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.StackMult!");
        objectTranslator.PushTPSDataStackMult(L, StackMult.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.StackMult! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
