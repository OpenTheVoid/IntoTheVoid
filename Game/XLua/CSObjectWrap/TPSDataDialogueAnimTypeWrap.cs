// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDialogueAnimTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDialogueAnimTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DialogueAnimType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DialogueAnimType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DialogueAnimType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DialogueAnimType.Null);
    Utils.RegisterObject(L, translator, -4, "AllStop", (object) DialogueAnimType.AllStop);
    Utils.RegisterObject(L, translator, -4, "OnlyPlayer", (object) DialogueAnimType.OnlyPlayer);
    Utils.RegisterObject(L, translator, -4, "Characters", (object) DialogueAnimType.Characters);
    Utils.RegisterObject(L, translator, -4, "AllContinue", (object) DialogueAnimType.AllContinue);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DialogueAnimType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDialogueAnimTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DialogueAnimType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDialogueAnimType(L, (DialogueAnimType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AllStop"))
        {
          objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.AllStop);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "OnlyPlayer"))
        {
          objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.OnlyPlayer);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Characters"))
        {
          objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.Characters);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AllContinue"))
        {
          objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.AllContinue);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DialogueAnimType!");
        objectTranslator.PushTPSDataDialogueAnimType(L, DialogueAnimType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DialogueAnimType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
