// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataElementFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataElementFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ElementFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ElementFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ElementFlag), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ElementFlag.Null);
    Utils.RegisterObject(L, translator, -4, "ELMT0", (object) ElementFlag.ELMT0);
    Utils.RegisterObject(L, translator, -4, "ELMT1", (object) ElementFlag.ELMT1);
    Utils.RegisterObject(L, translator, -4, "ELMT2", (object) ElementFlag.ELMT2);
    Utils.RegisterObject(L, translator, -4, "ELMT3", (object) ElementFlag.ELMT3);
    Utils.RegisterObject(L, translator, -4, "ELMT4", (object) ElementFlag.ELMT4);
    Utils.RegisterObject(L, translator, -4, "ELMT5", (object) ElementFlag.ELMT5);
    Utils.RegisterObject(L, translator, -4, "ELMT6", (object) ElementFlag.ELMT6);
    Utils.RegisterObject(L, translator, -4, "ELMT7", (object) ElementFlag.ELMT7);
    Utils.RegisterObject(L, translator, -4, "ELMT8", (object) ElementFlag.ELMT8);
    Utils.RegisterObject(L, translator, -4, "ELMT9", (object) ElementFlag.ELMT9);
    Utils.RegisterObject(L, translator, -4, "ELMT10", (object) ElementFlag.ELMT10);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataElementFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ElementFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataElementFlag(L, (ElementFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT0"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT1"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT2"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT3"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT4"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT5"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT6"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT7"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT7);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT8"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT9"))
        {
          objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT9);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ELMT10"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ElementFlag!");
        objectTranslator.PushTPSDataElementFlag(L, ElementFlag.ELMT10);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ElementFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
