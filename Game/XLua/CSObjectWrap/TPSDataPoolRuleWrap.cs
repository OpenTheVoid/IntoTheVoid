// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPoolRuleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPoolRuleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PoolRule), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PoolRule), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PoolRule), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PoolRule.Null);
    Utils.RegisterObject(L, translator, -4, "LootSubItem", (object) PoolRule.LootSubItem);
    Utils.RegisterObject(L, translator, -4, "TiledQuest", (object) PoolRule.TiledQuest);
    Utils.RegisterObject(L, translator, -4, "Rotate", (object) PoolRule.Rotate);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PoolRule.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPoolRuleWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PoolRule), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPoolRule(L, (PoolRule) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPoolRule(L, PoolRule.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LootSubItem"))
        {
          objectTranslator.PushTPSDataPoolRule(L, PoolRule.LootSubItem);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TiledQuest"))
        {
          objectTranslator.PushTPSDataPoolRule(L, PoolRule.TiledQuest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Rotate"))
        {
          objectTranslator.PushTPSDataPoolRule(L, PoolRule.Rotate);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PoolRule!");
        objectTranslator.PushTPSDataPoolRule(L, PoolRule.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PoolRule! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
