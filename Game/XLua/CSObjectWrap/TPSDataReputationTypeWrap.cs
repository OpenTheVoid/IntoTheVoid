// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataReputationTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataReputationTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ReputationType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ReputationType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ReputationType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ReputationType.Null);
    Utils.RegisterObject(L, translator, -4, "ReputationA", (object) ReputationType.ReputationA);
    Utils.RegisterObject(L, translator, -4, "ReputationB", (object) ReputationType.ReputationB);
    Utils.RegisterObject(L, translator, -4, "ReputationC", (object) ReputationType.ReputationC);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ReputationType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataReputationTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ReputationType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataReputationType(L, (ReputationType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataReputationType(L, ReputationType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReputationA"))
        {
          objectTranslator.PushTPSDataReputationType(L, ReputationType.ReputationA);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReputationB"))
        {
          objectTranslator.PushTPSDataReputationType(L, ReputationType.ReputationB);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReputationC"))
        {
          objectTranslator.PushTPSDataReputationType(L, ReputationType.ReputationC);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ReputationType!");
        objectTranslator.PushTPSDataReputationType(L, ReputationType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ReputationType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
