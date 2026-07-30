// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDungeonTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDungeonTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DungeonType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DungeonType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DungeonType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DungeonType.Null);
    Utils.RegisterObject(L, translator, -4, "ResourceDungeon", (object) DungeonType.ResourceDungeon);
    Utils.RegisterObject(L, translator, -4, "EventDungeon", (object) DungeonType.EventDungeon);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DungeonType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDungeonTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DungeonType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDungeonType(L, (DungeonType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDungeonType(L, DungeonType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ResourceDungeon"))
        {
          objectTranslator.PushTPSDataDungeonType(L, DungeonType.ResourceDungeon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EventDungeon"))
        {
          objectTranslator.PushTPSDataDungeonType(L, DungeonType.EventDungeon);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DungeonType!");
        objectTranslator.PushTPSDataDungeonType(L, DungeonType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DungeonType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
