// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDungeonStyleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDungeonStyleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DungeonStyle), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DungeonStyle), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DungeonStyle), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DungeonStyle.Null);
    Utils.RegisterObject(L, translator, -4, "Gold", (object) DungeonStyle.Gold);
    Utils.RegisterObject(L, translator, -4, "ModStack", (object) DungeonStyle.ModStack);
    Utils.RegisterObject(L, translator, -4, "Exp", (object) DungeonStyle.Exp);
    Utils.RegisterObject(L, translator, -4, "Chest", (object) DungeonStyle.Chest);
    Utils.RegisterObject(L, translator, -4, "RivenRerollStuff", (object) DungeonStyle.RivenRerollStuff);
    Utils.RegisterObject(L, translator, -4, "SupportChallenge", (object) DungeonStyle.SupportChallenge);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DungeonStyle.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDungeonStyleWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DungeonStyle), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDungeonStyle(L, (DungeonStyle) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gold"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.Gold);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ModStack"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.ModStack);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Exp"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.Exp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chest"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.Chest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RivenRerollStuff"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.RivenRerollStuff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SupportChallenge"))
        {
          objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.SupportChallenge);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DungeonStyle!");
        objectTranslator.PushTPSDataDungeonStyle(L, DungeonStyle.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DungeonStyle! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
