// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBPQuestTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBPQuestTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BPQuestType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BPQuestType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BPQuestType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BPQuestType.Null);
    Utils.RegisterObject(L, translator, -4, "BPNormal", (object) BPQuestType.BPNormal);
    Utils.RegisterObject(L, translator, -4, "BPWeekly", (object) BPQuestType.BPWeekly);
    Utils.RegisterObject(L, translator, -4, "BPFreeChallenge", (object) BPQuestType.BPFreeChallenge);
    Utils.RegisterObject(L, translator, -4, "BPAdvancedChallenge", (object) BPQuestType.BPAdvancedChallenge);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BPQuestType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBPQuestTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BPQuestType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBPQuestType(L, (BPQuestType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BPNormal"))
        {
          objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.BPNormal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BPWeekly"))
        {
          objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.BPWeekly);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BPFreeChallenge"))
        {
          objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.BPFreeChallenge);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BPAdvancedChallenge"))
        {
          objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.BPAdvancedChallenge);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BPQuestType!");
        objectTranslator.PushTPSDataBPQuestType(L, BPQuestType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BPQuestType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
