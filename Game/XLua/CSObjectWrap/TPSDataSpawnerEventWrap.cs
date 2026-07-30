// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSpawnerEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSpawnerEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SpawnerEvent), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SpawnerEvent), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SpawnerEvent), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SpawnerEvent.Null);
    Utils.RegisterObject(L, translator, -4, "QuestEvent", (object) SpawnerEvent.QuestEvent);
    Utils.RegisterObject(L, translator, -4, "WaveEvent", (object) SpawnerEvent.WaveEvent);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent1", (object) SpawnerEvent.EntitySpawnerEvent1);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent2", (object) SpawnerEvent.EntitySpawnerEvent2);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent3", (object) SpawnerEvent.EntitySpawnerEvent3);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent4", (object) SpawnerEvent.EntitySpawnerEvent4);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent5", (object) SpawnerEvent.EntitySpawnerEvent5);
    Utils.RegisterObject(L, translator, -4, "EntitySpawnerEvent6", (object) SpawnerEvent.EntitySpawnerEvent6);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SpawnerEvent.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSpawnerEventWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SpawnerEvent), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSpawnerEvent(L, (SpawnerEvent) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QuestEvent"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.QuestEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WaveEvent"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.WaveEvent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent1"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent2"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent3"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent4"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent5"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EntitySpawnerEvent6"))
        {
          objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.EntitySpawnerEvent6);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SpawnerEvent!");
        objectTranslator.PushTPSDataSpawnerEvent(L, SpawnerEvent.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SpawnerEvent! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
