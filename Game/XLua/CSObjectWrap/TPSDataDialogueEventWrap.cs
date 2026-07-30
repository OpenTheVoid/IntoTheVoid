// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDialogueEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDialogueEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DialogueEvent), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DialogueEvent), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DialogueEvent), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DialogueEvent.Null);
    Utils.RegisterObject(L, translator, -4, "None", (object) DialogueEvent.None);
    Utils.RegisterObject(L, translator, -4, "Spawn", (object) DialogueEvent.Spawn);
    Utils.RegisterObject(L, translator, -4, "DialogueEvent1", (object) DialogueEvent.DialogueEvent1);
    Utils.RegisterObject(L, translator, -4, "DialogueEvent2", (object) DialogueEvent.DialogueEvent2);
    Utils.RegisterObject(L, translator, -4, "DialogueEvent3", (object) DialogueEvent.DialogueEvent3);
    Utils.RegisterObject(L, translator, -4, "Cutscene0", (object) DialogueEvent.Cutscene0);
    Utils.RegisterObject(L, translator, -4, "Cutscene1", (object) DialogueEvent.Cutscene1);
    Utils.RegisterObject(L, translator, -4, "Cutscene2", (object) DialogueEvent.Cutscene2);
    Utils.RegisterObject(L, translator, -4, "Cutscene3", (object) DialogueEvent.Cutscene3);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DialogueEvent.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDialogueEventWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DialogueEvent), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDialogueEvent(L, (DialogueEvent) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Spawn"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Spawn);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DialogueEvent1"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.DialogueEvent1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DialogueEvent2"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.DialogueEvent2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DialogueEvent3"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.DialogueEvent3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cutscene0"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Cutscene0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cutscene1"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Cutscene1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cutscene2"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Cutscene2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cutscene3"))
        {
          objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.Cutscene3);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DialogueEvent!");
        objectTranslator.PushTPSDataDialogueEvent(L, DialogueEvent.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DialogueEvent! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
