// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeGameEventGameSettingTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeGameEventGameSettingTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (GameSettingTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (GameSettingTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (GameSettingTag), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Control", (object) GameSettingTag.Control);
    Utils.RegisterObject(L, translator, -4, "Sound", (object) GameSettingTag.Sound);
    Utils.RegisterObject(L, translator, -4, "Graphic", (object) GameSettingTag.Graphic);
    Utils.RegisterObject(L, translator, -4, "GamePlay", (object) GameSettingTag.GamePlay);
    Utils.RegisterObject(L, translator, -4, "Notification", (object) GameSettingTag.Notification);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeGameEventGameSettingTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (GameSettingTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, (GameSettingTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Control"))
        {
          objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, GameSettingTag.Control);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Sound"))
        {
          objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, GameSettingTag.Sound);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Graphic"))
        {
          objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, GameSettingTag.Graphic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GamePlay"))
        {
          objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, GameSettingTag.GamePlay);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Notification"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.GameEvent.GameSettingTag!");
        objectTranslator.PushTPSRunTimeGameEventGameSettingTag(L, GameSettingTag.Notification);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.GameEvent.GameSettingTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
