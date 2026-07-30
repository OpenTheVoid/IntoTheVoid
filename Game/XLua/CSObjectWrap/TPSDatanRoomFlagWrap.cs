// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDatanRoomFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDatanRoomFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (nRoomFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (nRoomFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (nRoomFlag), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) nRoomFlag.Null);
    Utils.RegisterObject(L, translator, -4, "Start", (object) nRoomFlag.Start);
    Utils.RegisterObject(L, translator, -4, "Fight", (object) nRoomFlag.Fight);
    Utils.RegisterObject(L, translator, -4, "Peace", (object) nRoomFlag.Peace);
    Utils.RegisterObject(L, translator, -4, "BossRecovery", (object) nRoomFlag.BossRecovery);
    Utils.RegisterObject(L, translator, -4, "Treasure", (object) nRoomFlag.Treasure);
    Utils.RegisterObject(L, translator, -4, "BossFight", (object) nRoomFlag.BossFight);
    Utils.RegisterObject(L, translator, -4, "Shop", (object) nRoomFlag.Shop);
    Utils.RegisterObject(L, translator, -4, "EliteFight", (object) nRoomFlag.EliteFight);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDatanRoomFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (nRoomFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDatanRoomFlag(L, (nRoomFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Start"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Start);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fight"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Fight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Peace);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BossRecovery"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.BossRecovery);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Treasure"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Treasure);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BossFight"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.BossFight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Shop"))
        {
          objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.Shop);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EliteFight"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.nRoomFlag!");
        objectTranslator.PushTPSDatanRoomFlag(L, nRoomFlag.EliteFight);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.nRoomFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
