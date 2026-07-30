// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeQuestStageTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Quest;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeQuestStageTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (StageType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (StageType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (StageType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Exception", (object) StageType.Exception);
    Utils.RegisterObject(L, translator, -4, "Task", (object) StageType.Task);
    Utils.RegisterObject(L, translator, -4, "Extra", (object) StageType.Extra);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeQuestStageTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (StageType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeQuestStageType(L, (StageType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Exception"))
        {
          objectTranslator.PushTPSRunTimeQuestStageType(L, StageType.Exception);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Task"))
        {
          objectTranslator.PushTPSRunTimeQuestStageType(L, StageType.Task);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Extra"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.Quest.StageType!");
        objectTranslator.PushTPSRunTimeQuestStageType(L, StageType.Extra);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.Quest.StageType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
