// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.CursorFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class CursorFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CursorFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CursorFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CursorFlag), L, (lua_CSFunction) null, 16 /*0x10*/, 0, 0);
    Utils.RegisterObject(L, translator, -4, "none", (object) CursorFlag.none);
    Utils.RegisterObject(L, translator, -4, "System", (object) CursorFlag.System);
    Utils.RegisterObject(L, translator, -4, "Video", (object) CursorFlag.Video);
    Utils.RegisterObject(L, translator, -4, "CutScene", (object) CursorFlag.CutScene);
    Utils.RegisterObject(L, translator, -4, "Dialogue", (object) CursorFlag.Dialogue);
    Utils.RegisterObject(L, translator, -4, "SettingUI", (object) CursorFlag.SettingUI);
    Utils.RegisterObject(L, translator, -4, "Keycode", (object) CursorFlag.Keycode);
    Utils.RegisterObject(L, translator, -4, "CheatCommand", (object) CursorFlag.CheatCommand);
    Utils.RegisterObject(L, translator, -4, "Cinema", (object) CursorFlag.Cinema);
    Utils.RegisterObject(L, translator, -4, "Wheel", (object) CursorFlag.Wheel);
    Utils.RegisterObject(L, translator, -4, "GuideMask", (object) CursorFlag.GuideMask);
    Utils.RegisterObject(L, translator, -4, "Chat", (object) CursorFlag.Chat);
    Utils.RegisterObject(L, translator, -4, "QuestDetailUI", (object) CursorFlag.QuestDetailUI);
    Utils.RegisterObject(L, translator, -4, "ReviveUI", (object) CursorFlag.ReviveUI);
    Utils.RegisterObject(L, translator, -4, "SupportWheel", (object) CursorFlag.SupportWheel);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(CursorFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CursorFlag), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushCursorFlag(L, (CursorFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "none"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.none);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "System"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.System);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Video"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Video);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CutScene"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.CutScene);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dialogue"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Dialogue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SettingUI"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.SettingUI);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Keycode"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Keycode);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CheatCommand"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.CheatCommand);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cinema"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Cinema);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wheel"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Wheel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "GuideMask"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.GuideMask);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Chat"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.Chat);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "QuestDetailUI"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.QuestDetailUI);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ReviveUI"))
        {
          objectTranslator.PushCursorFlag(L, CursorFlag.ReviveUI);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SupportWheel"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for CursorFlag!");
        objectTranslator.PushCursorFlag(L, CursorFlag.SupportWheel);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for CursorFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
