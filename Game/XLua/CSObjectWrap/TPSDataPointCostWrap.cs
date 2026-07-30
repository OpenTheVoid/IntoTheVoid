// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPointCostWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPointCostWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PointCost), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PointCost), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PointCost), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PointCost.Null);
    Utils.RegisterObject(L, translator, -4, "PeacePoint", (object) PointCost.PeacePoint);
    Utils.RegisterObject(L, translator, -4, "BattlePoint", (object) PointCost.BattlePoint);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PointCost.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPointCostWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PointCost), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPointCost(L, (PointCost) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPointCost(L, PointCost.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PeacePoint"))
        {
          objectTranslator.PushTPSDataPointCost(L, PointCost.PeacePoint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BattlePoint"))
        {
          objectTranslator.PushTPSDataPointCost(L, PointCost.BattlePoint);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PointCost!");
        objectTranslator.PushTPSDataPointCost(L, PointCost.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PointCost! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
