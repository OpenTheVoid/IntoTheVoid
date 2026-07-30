// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFixModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFixModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FixMode), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FixMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FixMode), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) FixMode.Null);
    Utils.RegisterObject(L, translator, -4, "AddInteraction", (object) FixMode.AddInteraction);
    Utils.RegisterObject(L, translator, -4, "AddQuestPool", (object) FixMode.AddQuestPool);
    Utils.RegisterObject(L, translator, -4, "AddQuestGoTo", (object) FixMode.AddQuestGoTo);
    Utils.RegisterObject(L, translator, -4, "AddQuestOpen", (object) FixMode.AddQuestOpen);
    Utils.RegisterObject(L, translator, -4, "AddQuestPoolGoTo", (object) FixMode.AddQuestPoolGoTo);
    Utils.RegisterObject(L, translator, -4, "AddNode", (object) FixMode.AddNode);
    Utils.RegisterObject(L, translator, -4, "HardLevelUnlockQuestPool", (object) FixMode.HardLevelUnlockQuestPool);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) FixMode.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataFixModeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FixMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataFixMode(L, (FixMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddInteraction"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddInteraction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddQuestPool"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddQuestPool);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddQuestGoTo"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddQuestGoTo);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddQuestOpen"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddQuestOpen);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddQuestPoolGoTo"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddQuestPoolGoTo);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AddNode"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.AddNode);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HardLevelUnlockQuestPool"))
        {
          objectTranslator.PushTPSDataFixMode(L, FixMode.HardLevelUnlockQuestPool);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.FixMode!");
        objectTranslator.PushTPSDataFixMode(L, FixMode.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.FixMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
