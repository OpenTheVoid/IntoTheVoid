// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataChangeRuleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataChangeRuleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ChangeRule), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ChangeRule), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ChangeRule), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ChangeRule.Null);
    Utils.RegisterObject(L, translator, -4, "Add", (object) ChangeRule.Add);
    Utils.RegisterObject(L, translator, -4, "Multiply", (object) ChangeRule.Multiply);
    Utils.RegisterObject(L, translator, -4, "BothwayAdd", (object) ChangeRule.BothwayAdd);
    Utils.RegisterObject(L, translator, -4, "BothwayMultiply", (object) ChangeRule.BothwayMultiply);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ChangeRule.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataChangeRuleWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ChangeRule), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataChangeRule(L, (ChangeRule) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataChangeRule(L, ChangeRule.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Add"))
        {
          objectTranslator.PushTPSDataChangeRule(L, ChangeRule.Add);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Multiply"))
        {
          objectTranslator.PushTPSDataChangeRule(L, ChangeRule.Multiply);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BothwayAdd"))
        {
          objectTranslator.PushTPSDataChangeRule(L, ChangeRule.BothwayAdd);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BothwayMultiply"))
        {
          objectTranslator.PushTPSDataChangeRule(L, ChangeRule.BothwayMultiply);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ChangeRule!");
        objectTranslator.PushTPSDataChangeRule(L, ChangeRule.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ChangeRule! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
