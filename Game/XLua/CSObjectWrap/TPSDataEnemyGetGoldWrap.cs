// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnemyGetGoldWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnemyGetGoldWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EnemyGetGold), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EnemyGetGold), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EnemyGetGold), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EnemyGetGold.Null);
    Utils.RegisterObject(L, translator, -4, "Down", (object) EnemyGetGold.Down);
    Utils.RegisterObject(L, translator, -4, "Acquire", (object) EnemyGetGold.Acquire);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EnemyGetGold.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEnemyGetGoldWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EnemyGetGold), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEnemyGetGold(L, (EnemyGetGold) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEnemyGetGold(L, EnemyGetGold.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Down"))
        {
          objectTranslator.PushTPSDataEnemyGetGold(L, EnemyGetGold.Down);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Acquire"))
        {
          objectTranslator.PushTPSDataEnemyGetGold(L, EnemyGetGold.Acquire);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EnemyGetGold!");
        objectTranslator.PushTPSDataEnemyGetGold(L, EnemyGetGold.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EnemyGetGold! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
