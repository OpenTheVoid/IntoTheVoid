// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRogueRoomTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRogueRoomTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RogueRoomType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RogueRoomType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RogueRoomType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RogueRoomType.Null);
    Utils.RegisterObject(L, translator, -4, "Fight", (object) RogueRoomType.Fight);
    Utils.RegisterObject(L, translator, -4, "Elite", (object) RogueRoomType.Elite);
    Utils.RegisterObject(L, translator, -4, "Boss", (object) RogueRoomType.Boss);
    Utils.RegisterObject(L, translator, -4, "Parkour", (object) RogueRoomType.Parkour);
    Utils.RegisterObject(L, translator, -4, "Puzzle", (object) RogueRoomType.Puzzle);
    Utils.RegisterObject(L, translator, -4, "LimitTimeClear", (object) RogueRoomType.LimitTimeClear);
    Utils.RegisterObject(L, translator, -4, "Peace", (object) RogueRoomType.Peace);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RogueRoomType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRogueRoomTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RogueRoomType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRogueRoomType(L, (RogueRoomType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fight"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Fight);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Elite"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Elite);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Boss"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Boss);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Parkour"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Parkour);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Puzzle"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Puzzle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LimitTimeClear"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.LimitTimeClear);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Peace"))
        {
          objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.Peace);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RogueRoomType!");
        objectTranslator.PushTPSDataRogueRoomType(L, RogueRoomType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RogueRoomType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
