// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataConditionTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataConditionTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ConditionTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ConditionTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ConditionTag), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ConditionTag.Null);
    Utils.RegisterObject(L, translator, -4, "Equal", (object) ConditionTag.Equal);
    Utils.RegisterObject(L, translator, -4, "NotEqual", (object) ConditionTag.NotEqual);
    Utils.RegisterObject(L, translator, -4, "Greater", (object) ConditionTag.Greater);
    Utils.RegisterObject(L, translator, -4, "NotLess", (object) ConditionTag.NotLess);
    Utils.RegisterObject(L, translator, -4, "Less", (object) ConditionTag.Less);
    Utils.RegisterObject(L, translator, -4, "NotGreater", (object) ConditionTag.NotGreater);
    Utils.RegisterObject(L, translator, -4, "Complex", (object) ConditionTag.Complex);
    Utils.RegisterObject(L, translator, -4, "GetFull", (object) ConditionTag.GetFull);
    Utils.RegisterObject(L, translator, -4, "Probability", (object) ConditionTag.Probability);
    Utils.RegisterObject(L, translator, -4, "EndlessContinue", (object) ConditionTag.EndlessContinue);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ConditionTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataConditionTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ConditionTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataConditionTag(L, (ConditionTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Equal"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Equal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NotEqual"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.NotEqual);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Greater"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Greater);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NotLess"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.NotLess);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Less"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Less);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NotGreater"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.NotGreater);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Complex"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Complex);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GetFull"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.GetFull);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Probability"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.Probability);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EndlessContinue"))
        {
          objectTranslator.PushTPSDataConditionTag(L, ConditionTag.EndlessContinue);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ConditionTag!");
        objectTranslator.PushTPSDataConditionTag(L, ConditionTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ConditionTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
