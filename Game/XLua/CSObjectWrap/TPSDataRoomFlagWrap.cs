// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRoomFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRoomFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RoomFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RoomFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RoomFlag), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RoomFlag.Null);
    Utils.RegisterObject(L, translator, -4, "Start", (object) RoomFlag.Start);
    Utils.RegisterObject(L, translator, -4, "End", (object) RoomFlag.End);
    Utils.RegisterObject(L, translator, -4, "Peace", (object) RoomFlag.Peace);
    Utils.RegisterObject(L, translator, -4, "Big", (object) RoomFlag.Big);
    Utils.RegisterObject(L, translator, -4, "Medium", (object) RoomFlag.Medium);
    Utils.RegisterObject(L, translator, -4, "Small", (object) RoomFlag.Small);
    Utils.RegisterObject(L, translator, -4, "Treasure", (object) RoomFlag.Treasure);
    Utils.RegisterObject(L, translator, -4, "Boss", (object) RoomFlag.Boss);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRoomFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RoomFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRoomFlag(L, (RoomFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Start"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Start);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "End"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.End);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Peace);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Big"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Big);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Medium"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Medium);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Small"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Small);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Treasure"))
        {
          objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Treasure);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Boss"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RoomFlag!");
        objectTranslator.PushTPSDataRoomFlag(L, RoomFlag.Boss);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RoomFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
