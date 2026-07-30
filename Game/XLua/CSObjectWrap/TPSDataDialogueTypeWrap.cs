// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDialogueTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDialogueTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DialogueType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DialogueType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DialogueType), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DialogueType.Null);
    Utils.RegisterObject(L, translator, -4, "Out", (object) DialogueType.Out);
    Utils.RegisterObject(L, translator, -4, "Inside", (object) DialogueType.Inside);
    Utils.RegisterObject(L, translator, -4, "InsideBattle", (object) DialogueType.InsideBattle);
    Utils.RegisterObject(L, translator, -4, "DogGuide", (object) DialogueType.DogGuide);
    Utils.RegisterObject(L, translator, -4, "MaskGuide", (object) DialogueType.MaskGuide);
    Utils.RegisterObject(L, translator, -4, "NPC", (object) DialogueType.NPC);
    Utils.RegisterObject(L, translator, -4, "SimpleBattle", (object) DialogueType.SimpleBattle);
    Utils.RegisterObject(L, translator, -4, "OpenNpc", (object) DialogueType.OpenNpc);
    Utils.RegisterObject(L, translator, -4, "MapChat", (object) DialogueType.MapChat);
    Utils.RegisterObject(L, translator, -4, "Bubble", (object) DialogueType.Bubble);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DialogueType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDialogueTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DialogueType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDialogueType(L, (DialogueType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Out"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.Out);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Inside"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.Inside);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InsideBattle"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.InsideBattle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DogGuide"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.DogGuide);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaskGuide"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.MaskGuide);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NPC"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.NPC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SimpleBattle"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.SimpleBattle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OpenNpc"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.OpenNpc);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MapChat"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.MapChat);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Bubble"))
        {
          objectTranslator.PushTPSDataDialogueType(L, DialogueType.Bubble);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DialogueType!");
        objectTranslator.PushTPSDataDialogueType(L, DialogueType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DialogueType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
