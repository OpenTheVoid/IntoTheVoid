// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRoundTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRoundTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RoundType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RoundType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RoundType), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RoundType.Null);
    Utils.RegisterObject(L, translator, -4, "RoundType_Single", (object) RoundType.RoundType_Single);
    Utils.RegisterObject(L, translator, -4, "RoundType_ABC", (object) RoundType.RoundType_ABC);
    Utils.RegisterObject(L, translator, -4, "RoundType_A", (object) RoundType.RoundType_A);
    Utils.RegisterObject(L, translator, -4, "RoundType_ABCX", (object) RoundType.RoundType_ABCX);
    Utils.RegisterObject(L, translator, -4, "RoundType_ABCX2", (object) RoundType.RoundType_ABCX2);
    Utils.RegisterObject(L, translator, -4, "RoundType_A8", (object) RoundType.RoundType_A8);
    Utils.RegisterObject(L, translator, -4, "RoundType_ABCD", (object) RoundType.RoundType_ABCD);
    Utils.RegisterObject(L, translator, -4, "RoundType_Pet", (object) RoundType.RoundType_Pet);
    Utils.RegisterObject(L, translator, -4, "RoundType_ABCD2", (object) RoundType.RoundType_ABCD2);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RoundType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRoundTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RoundType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRoundType(L, (RoundType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_Single"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_Single);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_ABC"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_ABC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_A"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_A);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_ABCX"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_ABCX);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_ABCX2"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_ABCX2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_A8"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_A8);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_ABCD"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_ABCD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_Pet"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_Pet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RoundType_ABCD2"))
        {
          objectTranslator.PushTPSDataRoundType(L, RoundType.RoundType_ABCD2);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RoundType!");
        objectTranslator.PushTPSDataRoundType(L, RoundType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RoundType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
