// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCheatAddExpTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCheatAddExpTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CheatAddExpType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CheatAddExpType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CheatAddExpType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CheatAddExpType.Null);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) CheatAddExpType.Frame);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) CheatAddExpType.Weapon);
    Utils.RegisterObject(L, translator, -4, "Servant", (object) CheatAddExpType.Servant);
    Utils.RegisterObject(L, translator, -4, "Mecha", (object) CheatAddExpType.Mecha);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CheatAddExpType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCheatAddExpTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CheatAddExpType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCheatAddExpType(L, (CheatAddExpType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Servant"))
        {
          objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.Servant);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mecha"))
        {
          objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.Mecha);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CheatAddExpType!");
        objectTranslator.PushTPSDataCheatAddExpType(L, CheatAddExpType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CheatAddExpType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
