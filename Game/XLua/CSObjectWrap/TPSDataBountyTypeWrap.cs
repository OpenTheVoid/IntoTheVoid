// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBountyTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBountyTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BountyType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BountyType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BountyType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BountyType.Null);
    Utils.RegisterObject(L, translator, -4, "ActivityDayBounty", (object) BountyType.ActivityDayBounty);
    Utils.RegisterObject(L, translator, -4, "ActivityDayExtralBounty", (object) BountyType.ActivityDayExtralBounty);
    Utils.RegisterObject(L, translator, -4, "ActivityWeekBounty", (object) BountyType.ActivityWeekBounty);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BountyType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBountyTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BountyType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBountyType(L, (BountyType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBountyType(L, BountyType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ActivityDayBounty"))
        {
          objectTranslator.PushTPSDataBountyType(L, BountyType.ActivityDayBounty);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ActivityDayExtralBounty"))
        {
          objectTranslator.PushTPSDataBountyType(L, BountyType.ActivityDayExtralBounty);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ActivityWeekBounty"))
        {
          objectTranslator.PushTPSDataBountyType(L, BountyType.ActivityWeekBounty);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BountyType!");
        objectTranslator.PushTPSDataBountyType(L, BountyType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BountyType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
