// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAfkTowerGroupTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAfkTowerGroupTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AfkTowerGroupType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AfkTowerGroupType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AfkTowerGroupType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) AfkTowerGroupType.Null);
    Utils.RegisterObject(L, translator, -4, "AfkTowerGroupA", (object) AfkTowerGroupType.AfkTowerGroupA);
    Utils.RegisterObject(L, translator, -4, "AfkTowerGroupB", (object) AfkTowerGroupType.AfkTowerGroupB);
    Utils.RegisterObject(L, translator, -4, "AfkTowerGroupC", (object) AfkTowerGroupType.AfkTowerGroupC);
    Utils.RegisterObject(L, translator, -4, "AfkTowerGroupD", (object) AfkTowerGroupType.AfkTowerGroupD);
    Utils.RegisterObject(L, translator, -4, "AfkTowerGroupE", (object) AfkTowerGroupType.AfkTowerGroupE);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) AfkTowerGroupType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataAfkTowerGroupTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AfkTowerGroupType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataAfkTowerGroupType(L, (AfkTowerGroupType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTowerGroupA"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.AfkTowerGroupA);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTowerGroupB"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.AfkTowerGroupB);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTowerGroupC"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.AfkTowerGroupC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTowerGroupD"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.AfkTowerGroupD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AfkTowerGroupE"))
        {
          objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.AfkTowerGroupE);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.AfkTowerGroupType!");
        objectTranslator.PushTPSDataAfkTowerGroupType(L, AfkTowerGroupType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.AfkTowerGroupType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
