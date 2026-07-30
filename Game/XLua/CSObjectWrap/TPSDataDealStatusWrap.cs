// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDealStatusWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDealStatusWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DealStatus), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DealStatus), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DealStatus), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DealStatus.Null);
    Utils.RegisterObject(L, translator, -4, "Created", (object) DealStatus.Created);
    Utils.RegisterObject(L, translator, -4, "Matched", (object) DealStatus.Matched);
    Utils.RegisterObject(L, translator, -4, "Completed", (object) DealStatus.Completed);
    Utils.RegisterObject(L, translator, -4, "Deleted", (object) DealStatus.Deleted);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DealStatus.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDealStatusWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DealStatus), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDealStatus(L, (DealStatus) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDealStatus(L, DealStatus.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Created"))
        {
          objectTranslator.PushTPSDataDealStatus(L, DealStatus.Created);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Matched"))
        {
          objectTranslator.PushTPSDataDealStatus(L, DealStatus.Matched);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Completed"))
        {
          objectTranslator.PushTPSDataDealStatus(L, DealStatus.Completed);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Deleted"))
        {
          objectTranslator.PushTPSDataDealStatus(L, DealStatus.Deleted);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DealStatus!");
        objectTranslator.PushTPSDataDealStatus(L, DealStatus.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DealStatus! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
