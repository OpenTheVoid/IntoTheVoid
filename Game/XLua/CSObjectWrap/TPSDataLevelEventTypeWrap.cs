// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelEventTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelEventTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LevelEventType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LevelEventType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LevelEventType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LevelEventType.Null);
    Utils.RegisterObject(L, translator, -4, "TrapEvent", (object) LevelEventType.TrapEvent);
    Utils.RegisterObject(L, translator, -4, "EnemyEvent", (object) LevelEventType.EnemyEvent);
    Utils.RegisterObject(L, translator, -4, "TimeEvent", (object) LevelEventType.TimeEvent);
    Utils.RegisterObject(L, translator, -4, "HiddenRoomEvent", (object) LevelEventType.HiddenRoomEvent);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LevelEventType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLevelEventTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LevelEventType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLevelEventType(L, (LevelEventType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TrapEvent"))
        {
          objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.TrapEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnemyEvent"))
        {
          objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.EnemyEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TimeEvent"))
        {
          objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.TimeEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HiddenRoomEvent"))
        {
          objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.HiddenRoomEvent);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LevelEventType!");
        objectTranslator.PushTPSDataLevelEventType(L, LevelEventType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LevelEventType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
