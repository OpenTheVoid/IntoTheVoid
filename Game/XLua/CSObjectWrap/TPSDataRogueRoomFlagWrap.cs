// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRogueRoomFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRogueRoomFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RogueRoomFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RogueRoomFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RogueRoomFlag), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RogueRoomFlag.Null);
    Utils.RegisterObject(L, translator, -4, "Start", (object) RogueRoomFlag.Start);
    Utils.RegisterObject(L, translator, -4, "End", (object) RogueRoomFlag.End);
    Utils.RegisterObject(L, translator, -4, "Fight", (object) RogueRoomFlag.Fight);
    Utils.RegisterObject(L, translator, -4, "Fight_Main", (object) RogueRoomFlag.Fight_Main);
    Utils.RegisterObject(L, translator, -4, "Peace", (object) RogueRoomFlag.Peace);
    Utils.RegisterObject(L, translator, -4, "Peace_Main", (object) RogueRoomFlag.Peace_Main);
    Utils.RegisterObject(L, translator, -4, "Peace_Side", (object) RogueRoomFlag.Peace_Side);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRogueRoomFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RogueRoomFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRogueRoomFlag(L, (RogueRoomFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Start"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Start);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "End"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.End);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fight"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Fight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fight_Main"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Fight_Main);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Peace);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace_Main"))
        {
          objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Peace_Main);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace_Side"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RogueRoomFlag!");
        objectTranslator.PushTPSDataRogueRoomFlag(L, RogueRoomFlag.Peace_Side);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RogueRoomFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
